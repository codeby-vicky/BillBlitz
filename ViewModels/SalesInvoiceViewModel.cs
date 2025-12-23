using BillBlitz.Core;
using BillBlitz.Models;
using BillBlitz.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows;
using System;

namespace BillBlitz.ViewModels
{
    public class SalesInvoiceViewModel : ViewModelBase
    {
        // Customer Details
        private string _customerName;
        public string CustomerName { get => _customerName; set { _customerName = value; OnPropertyChanged(); } }

        private string _mobileNo;
        public string MobileNo { get => _mobileNo; set { _mobileNo = value; OnPropertyChanged(); } }

        private string _address;
        public string Address { get => _address; set { _address = value; OnPropertyChanged(); } }

        private string _email;
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }

        private string _gstin;
        public string GSTIN { get => _gstin; set { _gstin = value; OnPropertyChanged(); } }


        // Item Input Fields
        private string _itemName;
        public string ItemName { get => _itemName; set { _itemName = value; OnPropertyChanged(); } }

        private double _rate;
        public double Rate { get => _rate; set { _rate = value; OnPropertyChanged(); CalculateItemTotal(); } }

        private double _quantity;
        public double Quantity { get => _quantity; set { _quantity = value; OnPropertyChanged(); CalculateItemTotal(); } }

        // Item Total Display
        private double _itemTotal;
        public double ItemTotal { get => _itemTotal; set { _itemTotal = value; OnPropertyChanged(); } }

        // Ledger
        public ObservableCollection<InvoiceItem> CurrentItems { get; } = new ObservableCollection<InvoiceItem>();

        // Grand Totals
        private double _subTotal;
        public double SubTotal { get => _subTotal; set { _subTotal = value; OnPropertyChanged(); } }

        private double _grandTotal;
        public double GrandTotal { get => _grandTotal; set { _grandTotal = value; OnPropertyChanged(); } }

        public ICommand AddItemCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteItemCommand { get; } // NEW: For DataGrid Delete Button
        public ICommand NewInvoiceCommand { get; } // NEW: For clearing the form

        public SalesInvoiceViewModel()
        {
            AddItemCommand = new RelayCommand(ExecuteAddItem, CanExecuteAddItem);
            SaveCommand = new RelayCommand(ExecuteSave, CanExecuteSave);
            DeleteItemCommand = new RelayCommand(ExecuteDeleteItem); // Initialize Delete
            NewInvoiceCommand = new RelayCommand(ExecuteNewInvoice); // Initialize New
        }

        private void CalculateItemTotal()
        {
            // Safety check for invalid input
            if (Rate < 0 || Quantity < 0) { ItemTotal = 0; return; }
            ItemTotal = Rate * Quantity;
        }

        private void RecalculateGrandTotals()
        {
            SubTotal = CurrentItems.Sum(i => i.Total);
            GrandTotal = SubTotal;
        }

        private void ExecuteAddItem(object parameter)
        {
            if (string.IsNullOrWhiteSpace(ItemName) || ItemTotal <= 0) return;

            CurrentItems.Add(new InvoiceItem
            {
                SNo = CurrentItems.Count + 1,
                ItemName = ItemName,
                Quantity = (int)Quantity,
                Rate = Rate,
            });

            // Reset input fields
            ItemName = string.Empty;
            Rate = 0;
            Quantity = 0;
            ItemTotal = 0;

            RecalculateGrandTotals();
        }

        private void ExecuteDeleteItem(object parameter)
        {
            if (parameter is InvoiceItem itemToDelete)
            {
                CurrentItems.Remove(itemToDelete);
                // Re-index SNo after deletion
                for (int i = 0; i < CurrentItems.Count; i++)
                {
                    CurrentItems[i].SNo = i + 1;
                }
                RecalculateGrandTotals();
            }
        }

        private void ExecuteSave(object parameter)
        {
            if (CurrentItems.Count == 0 || string.IsNullOrWhiteSpace(CustomerName) || string.IsNullOrWhiteSpace(MobileNo))
            {
                MessageBox.Show("Please complete customer details and add at least one item.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var transaction = new SaleTransaction
            {
                CustomerName = CustomerName,
                MobileNo = MobileNo,
                Address = Address,
                Email = Email,
                GSTIN = GSTIN,
                TotalAmount = GrandTotal,
                InvoiceId = "SI-" + DateTime.Now.Ticks.ToString().Substring(10),
                Items = CurrentItems // Note: This stores a reference to the list
            };

            DataService.AddSale(transaction);
            MessageBox.Show($"Invoice {transaction.InvoiceId} saved successfully! Total: ₹{GrandTotal:N2}", "Success");

            // Optional: Clear form after successful save
            ExecuteNewInvoice(null);
        }

        private void ExecuteNewInvoice(object parameter)
        {
            // Clear all fields and lists
            CustomerName = string.Empty;
            MobileNo = string.Empty;
            Address = string.Empty;
            Email = string.Empty;
            GSTIN = string.Empty;

            CurrentItems.Clear();
            RecalculateGrandTotals();
        }

        private bool CanExecuteAddItem(object parameter)
        {
            return !string.IsNullOrWhiteSpace(ItemName) && ItemTotal > 0;
        }

        private bool CanExecuteSave(object parameter)
        {
            return CurrentItems.Count > 0 && !string.IsNullOrWhiteSpace(CustomerName) && !string.IsNullOrWhiteSpace(MobileNo);
        }
    }
}