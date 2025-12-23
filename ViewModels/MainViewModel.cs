using BillBlitz.Core;
using BillBlitz.Services;
using BillBlitz.Models;
using BillBlitz.Views;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Linq;
using System.Collections.Generic;
using System;

namespace BillBlitz.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public const string DashboardViewName = "Dashboard";
        public const string BillingViewName = "Billing";
        public const string SalesInvoiceViewName = "SalesInvoice";
        public const string ExpenseInvoiceViewName = "ExpenseInvoice";
        public const string InventoryViewName = "Inventory";
        public const string CustomersViewName = "Customers";
        public const string AboutViewName = "About";

        private Visibility _sidebarVisibility = Visibility.Collapsed;
        public Visibility SidebarVisibility { get => _sidebarVisibility; set { _sidebarVisibility = value; OnPropertyChanged(); } }

        private string _currentUser; public string CurrentUser { get => _currentUser; set { _currentUser = value; OnPropertyChanged(); } }
        private string _currentEmail; public string CurrentEmail { get => _currentEmail; set { _currentEmail = value; OnPropertyChanged(); } }
        private UserControl _currentView; public UserControl CurrentView { get => _currentView; set { _currentView = value; OnPropertyChanged(); } }

        // Sidebar List
        public ObservableCollection<ActivityItem> RecentActivities { get; } = new ObservableCollection<ActivityItem>();

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel()
        {
            NavigateCommand = new RelayCommand(ExecuteNavigate);
            LogoutCommand = new RelayCommand(ExecuteLogout);

            // ➤ SUBSCRIBE TO LIVE UPDATES
            DataService.OnActivityAdded += HandleNewActivity;

            RunAppSequence();
        }

        // ➤ NEW: Adds the item to the top of the list instantly
        private void HandleNewActivity(ActivityItem item)
        {
            // Use Dispatcher to ensure UI thread update
            Application.Current.Dispatcher.Invoke(() =>
            {
                RecentActivities.Insert(0, item);

                // Keep list small (max 10 items)
                if (RecentActivities.Count > 10) RecentActivities.RemoveAt(10);
            });
        }

        private async void RunAppSequence()
        {
            SidebarVisibility = Visibility.Collapsed;
            CurrentView = new SplashView();
            await Task.Delay(3000);
            ShowLogin();
        }

        private void ShowLogin()
        {
            var loginVm = new LoginViewModel();
            loginVm.LoginSuccessful += async () =>
            {
                CurrentUser = UserSession.Username;
                CurrentEmail = UserSession.Email;
                SidebarVisibility = Visibility.Visible;

                await LoadUserData();

                ExecuteNavigate(DashboardViewName);
            };

            CurrentView = new LoginView { DataContext = loginVm };
        }

        private async Task LoadUserData()
        {
            var invoices = await SupabaseService.Instance.GetInvoices();
            var expenses = await SupabaseService.Instance.GetExpenses();

            double totalSales = invoices.Sum(x => x.GrandTotal);
            double totalExpenses = expenses.Sum(x => x.Amount);

            DataService.ResetTotals();
            // Update totals without triggering "New Activity" event (internal update)
            // Ideally we separate logic, but for now we rely on the ViewModel logic

            // Populate Sidebar History
            RecentActivities.Clear();
            var allActivity = new List<dynamic>();
            foreach (var inv in invoices) allActivity.Add(new { Date = inv.CreatedAt, Title = $"Invoice {inv.InvoiceNumber}", Detail = inv.CustomerName });
            foreach (var exp in expenses) allActivity.Add(new { Date = exp.CreatedAt, Title = $"Exp: {exp.Category}", Detail = $"₹{exp.Amount}" });

            var recent = allActivity.OrderByDescending(x => x.Date).Take(10);

            foreach (var item in recent)
            {
                RecentActivities.Add(new ActivityItem
                {
                    Title = item.Title,
                    Description = item.Detail,
                    Time = item.Date.ToLocalTime().ToString("dd MMM")
                });
            }
        }

        private void ExecuteLogout(object parameter)
        {
            SupabaseService.Instance.SignOut();
            UserSession.Username = null;
            UserSession.Email = null;
            RecentActivities.Clear();
            DataService.ResetTotals();

            SidebarVisibility = Visibility.Collapsed;
            ShowLogin();
        }

        private void ExecuteNavigate(object parameter)
        {
            if (parameter is string viewName)
            {
                switch (viewName)
                {
                    case DashboardViewName: CurrentView = new DashboardView(); break;
                    case BillingViewName: CurrentView = new BillingView(); break;
                    case SalesInvoiceViewName: CurrentView = new SalesInvoiceView(); break;
                    case ExpenseInvoiceViewName: CurrentView = new ExpenseInvoiceView(); break;
                    case InventoryViewName: CurrentView = new InventoryView(); break;
                    case CustomersViewName: CurrentView = new CustomersView(); break;
                    case AboutViewName: CurrentView = new AboutView(); break;
                }
            }
        }
    }
}