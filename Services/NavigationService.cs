using System.Windows.Controls;

namespace BillBlitz.Services
{
    public static class NavigationService
    {
        // Assign this in MainWindow.xaml.cs
        public static Frame? AppFrame { get; set; }

        public static void Navigate(Page page)
        {
            if (AppFrame == null) return;
            AppFrame.Navigate(page);
        }

        public static void Navigate<TPage>() where TPage : Page, new()
        {
            Navigate(new TPage());
        }

        public static void GoBack()
        {
            if (AppFrame?.CanGoBack == true) AppFrame.GoBack();
        }
    }
}
