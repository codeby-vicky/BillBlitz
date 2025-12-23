using BillBlitz.Core;
using BillBlitz.Services; // Import the Service
using System;

namespace BillBlitz.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        // ... (Keep existing properties: TotalSales, TotalExpenses, etc.) ...
        private double _totalSales;
        public double TotalSales
        {
            get => _totalSales;
            set { _totalSales = value; OnPropertyChanged(); UpdateCharts(); }
        }

        private double _totalExpenses;
        public double TotalExpenses
        {
            get => _totalExpenses;
            set { _totalExpenses = value; OnPropertyChanged(); UpdateCharts(); }
        }

        // ... (Keep ProfitPercent, SalesGeometry, BarHeights properties) ...
        private double _profitPercent;
        public double ProfitPercent { get => _profitPercent; set { _profitPercent = value; OnPropertyChanged(); } }
        private string _salesGeometry;
        public string SalesGeometry { get => _salesGeometry; set { _salesGeometry = value; OnPropertyChanged(); } }
        private double _salesBarHeight;
        public double SalesBarHeight { get => _salesBarHeight; set { _salesBarHeight = value; OnPropertyChanged(); } }
        private double _expenseBarHeight;
        public double ExpenseBarHeight { get => _expenseBarHeight; set { _expenseBarHeight = value; OnPropertyChanged(); } }

        public DashboardViewModel()
        {
            // REAL TIME DATA LOADING
            // Whenever we open the dashboard, pull the latest numbers from DataService
            LoadDashboardData(DataService.CurrentTotalSales, DataService.CurrentTotalExpenses);
        }

        public void LoadDashboardData(double sales, double expenses)
        {
            TotalSales = sales;
            TotalExpenses = expenses;
        }

        private void UpdateCharts()
        {
            // ... (Keep your existing math logic here exactly as before) ...
            // 1. Calculate Profit %
            double total = TotalSales + TotalExpenses;
            if (total == 0)
            {
                // Handle empty state
                ProfitPercent = 0;
                SalesGeometry = "M 90,90 L 90,0 A 90,90 0 1 1 89.99 0 Z"; // Full circle (grey/default)
                SalesBarHeight = 10;
                ExpenseBarHeight = 10;
                return;
            }

            ProfitPercent = Math.Round((TotalSales / total) * 100);
            SalesGeometry = CalculateDonutSlice(TotalSales, total);

            double max = Math.Max(TotalSales, TotalExpenses);
            double containerHeight = 150;
            SalesBarHeight = (TotalSales / max) * containerHeight;
            ExpenseBarHeight = (TotalExpenses / max) * containerHeight;
        }

        private string CalculateDonutSlice(double value, double total)
        {
            // ... (Keep your existing SVG math logic) ...
            if (value >= total) return "M 90,90 L 90,0 A 90,90 0 1 1 89.99 0 Z";

            double radius = 90;
            double centerX = 90;
            double centerY = 90;

            double percentage = value / total;
            double angleInDegrees = percentage * 360;
            double angleInRadians = (angleInDegrees - 90) * (Math.PI / 180.0);

            double endX = centerX + radius * Math.Cos(angleInRadians);
            double endY = centerY + radius * Math.Sin(angleInRadians);

            string largeArcFlag = angleInDegrees > 180 ? "1" : "0";

            return $"M {centerX},{centerY} L {centerX},{centerY - radius} A {radius},{radius} 0 {largeArcFlag} 1 {endX},{endY} Z";
        }
    }
}