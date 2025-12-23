using BillBlitz.Core;
using BillBlitz.Models;
using BillBlitz.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Threading.Tasks; // Required for async

namespace BillBlitz.ViewModels
{
    public class ExpenseInvoiceViewModel : ViewModelBase
    {
        // 1. Header Details
        private string _payeeName;
        public string PayeeName { get => _payeeName; set { _payeeName = value; OnPropertyChanged(); } }

        private DateTime _expenseDate = DateTime.Now;
        public DateTime ExpenseDate { get => _expenseDate; set { _expenseDate = value; OnPropertyChanged(); } }

        private string _remarks;
        public string Remarks { get => _remarks; set { _remarks = value; OnPropertyChanged(); } }

        // 2. Input Fields for new item
        private string _category;
        public string Category { get => _category; set { _category = value; OnPropertyChanged(); } }

        private double _amount;
        public double Amount { get => _amount; set { _amount = value; OnPropertyChanged(); } }

        // 3. List & Totals
        public ObservableCollection<InvoiceItem> CurrentExpenses { get; } = new ObservableCollection<InvoiceItem>();

        private double _totalExpense;
        public double TotalExpense { get => _totalExpense; set { _totalExpense = value; OnPropertyChanged(); } }

        // 4. Commands
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand ClearCommand { get; }

        public ExpenseInvoiceViewModel()
        {
            AddCommand = new RelayCommand(ExecuteAdd, CanExecuteAdd);
            DeleteCommand = new RelayCommand(ExecuteDelete);
            SaveCommand = new RelayCommand(ExecuteSave, CanExecuteSave);
            ClearCommand = new RelayCommand(ExecuteClear);
        }

        private void ExecuteAdd(object parameter)
        {
            if (string.IsNullOrWhiteSpace(Category) || Amount <= 0) return;

            // FIX: Since 'Total' is read-only, we set Quantity=1 and Rate=Amount.
            // The model will automatically calculate Total as 1 * Amount.
            CurrentExpenses.Add(new InvoiceItem
            {
                SNo = CurrentExpenses.Count + 1,
                ItemName = Category,
                Quantity = 1,      // Fix: Default quantity
                Rate = Amount      // Fix: Amount goes to Rate
            });

            // Reset inputs
            Category = string.Empty;
            Amount = 0;
            UpdateTotal();
        }

        private bool CanExecuteAdd(object parameter) => !string.IsNullOrWhiteSpace(Category) && Amount > 0;

        private void ExecuteDelete(object parameter)
        {
            if (parameter is InvoiceItem item)
            {
                CurrentExpenses.Remove(item);
                // Re-index
                for (int i = 0; i < CurrentExpenses.Count; i++) CurrentExpenses[i].SNo = i + 1;
                UpdateTotal();
            }
        }

        private void UpdateTotal()
        {
            TotalExpense = CurrentExpenses.Sum(x => x.Total);
        }

        private async void ExecuteSave(object parameter)
        {
            if (CurrentExpenses.Count == 0) return;

            try
            {
                // Loop through items and save each to Supabase
                foreach (var item in CurrentExpenses)
                {
                    var expenseModel = new ExpenseModel
                    {
                        Category = item.ItemName + (string.IsNullOrEmpty(PayeeName) ? "" : $" ({PayeeName})"),
                        Amount = item.Total,
                        CreatedAt = ExpenseDate
                    };

                    // 1. Save to Cloud
                    await SupabaseService.Instance.SaveExpense(expenseModel);

                    // 2. Update Local Dashboard
                    DataService.AddExpense(item.Total);
                }

                MessageBox.Show($"Expenses successfully saved! Total: ₹{TotalExpense:N2}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                ExecuteClear(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving expenses: {ex.Message}", "Error");
            }
        }

        private bool CanExecuteSave(object parameter) => CurrentExpenses.Count > 0;

        private void ExecuteClear(object parameter)
        {
            PayeeName = string.Empty;
            Remarks = string.Empty;
            Category = string.Empty;
            Amount = 0;
            CurrentExpenses.Clear();
            UpdateTotal();
        }
    }
}