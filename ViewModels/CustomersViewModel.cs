using BillBlitz.Core;
using BillBlitz.Models;
using BillBlitz.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Threading.Tasks;
using System.Linq;

namespace BillBlitz.ViewModels
{
    public class CustomersViewModel : ViewModelBase
    {
        // Inputs
        private string _name; public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
        private string _phone; public string Phone { get => _phone; set { _phone = value; OnPropertyChanged(); } }
        private string _email; public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }
        private string _address; public string Address { get => _address; set { _address = value; OnPropertyChanged(); } }

        // The List
        public ObservableCollection<CustomerModel> CustomersList { get; } = new ObservableCollection<CustomerModel>();

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public CustomersViewModel()
        {
            AddCommand = new RelayCommand(ExecuteAdd, CanExecuteAdd);
            DeleteCommand = new RelayCommand(ExecuteDelete);

            LoadData();
        }

        private async void LoadData()
        {
            var customers = await SupabaseService.Instance.GetCustomers();

            Application.Current.Dispatcher.Invoke(() =>
            {
                CustomersList.Clear();
                foreach (var c in customers)
                {
                    CustomersList.Add(c);
                }
            });
        }

        private async void ExecuteAdd(object parameter)
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone)) return;

            var newCustomer = new CustomerModel
            {
                Name = Name,
                Phone = Phone,
                Email = Email,
                Address = Address,
                CreatedAt = System.DateTime.UtcNow
            };

            // 1. Optimistic Update (Show immediately)
            CustomersList.Add(newCustomer);

            // 2. Clear Inputs
            Name = "";
            Phone = "";
            Email = "";
            Address = "";

            try
            {
                // 3. Save to Cloud
                await SupabaseService.Instance.SaveCustomer(newCustomer);
                // Reload to get IDs if needed
                // LoadData(); 
            }
            catch
            {
                CustomersList.Remove(newCustomer);
                MessageBox.Show("Failed to save customer. Check internet connection.");
            }
        }

        private bool CanExecuteAdd(object parameter)
        {
            // Name and Phone are mandatory
            return !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);
        }

        private async void ExecuteDelete(object parameter)
        {
            if (parameter is CustomerModel customer)
            {
                if (MessageBox.Show($"Delete customer '{customer.Name}'?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    CustomersList.Remove(customer);
                    await SupabaseService.Instance.DeleteCustomer(customer.Id);
                }
            }
        }
    }
}