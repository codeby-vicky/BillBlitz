using BillBlitz.Models; // Required for ActivityItem
using System;
using System.Collections.ObjectModel;

namespace BillBlitz.Services
{
    // Local runtime model for Sales Invoice
    public class SaleTransaction
    {
        public string CustomerName { get; set; }
        public string MobileNo { get; set; }
        public string InvoiceId { get; set; }
        public double TotalAmount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public ObservableCollection<InvoiceItem> Items { get; set; } = new ObservableCollection<InvoiceItem>();
        public string Address { get; set; }
        public string Email { get; set; }
        public string GSTIN { get; set; }
    }

    public static class DataService
    {
        // 1. FIX: Define the Missing Event
        public static event Action<ActivityItem> OnActivityAdded;

        // Running totals
        public static double CurrentTotalSales { get; private set; } = 0;
        public static double CurrentTotalExpenses { get; private set; } = 0;

        public static ObservableCollection<SaleTransaction> SalesLedger { get; } = new ObservableCollection<SaleTransaction>();

        // Method: Add Sale (Manual Invoice)
        public static void AddSale(SaleTransaction sale)
        {
            SalesLedger.Add(sale);
            CurrentTotalSales += sale.TotalAmount;

            // Trigger Activity Update
            NotifyActivity("Invoice Generated", $"Customer: {sale.CustomerName}", $"₹{sale.TotalAmount}");
        }

        // Method: Add Expense
        public static void AddExpense(double amount)
        {
            CurrentTotalExpenses += amount;
            NotifyActivity("Expense Added", "Manual Entry", $"₹{amount}");
        }

        // Method: AI Billing Update (Now triggers event)
        public static void UpdateTotalSale(double amount)
        {
            CurrentTotalSales += amount;
            NotifyActivity("AI Bill Generated", "Auto-parsed", $"₹{amount}");
        }

        public static void ResetTotals()
        {
            CurrentTotalSales = 0;
            CurrentTotalExpenses = 0;
            SalesLedger.Clear();
        }

        // Helper to fire the event safely
        private static void NotifyActivity(string title, string desc, string amount)
        {
            OnActivityAdded?.Invoke(new ActivityItem
            {
                Title = title,
                Description = $"{desc} - {amount}",
                Time = DateTime.Now.ToString("hh:mm tt")
            });
        }
    }
}