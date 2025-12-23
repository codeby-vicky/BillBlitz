using BillBlitz.Core;

namespace BillBlitz.Services
{
    public class CompanyDetails : ViewModelBase
    {
        private string _companyName = "My Company";
        public string CompanyName { get => _companyName; set { _companyName = value; OnPropertyChanged(); } }

        private string _phone = "9876543210";
        public string Phone { get => _phone; set { _phone = value; OnPropertyChanged(); } }

        private string _address = "123, Business Street, City";
        public string Address { get => _address; set { _address = value; OnPropertyChanged(); } }

        private string _email = "info@business.com";
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }

        private string _website = "www.website.com";
        public string Website { get => _website; set { _website = value; OnPropertyChanged(); } }

        private string _gstin = "22AAAAA0000A1Z5";
        public string GSTIN { get => _gstin; set { _gstin = value; OnPropertyChanged(); } }

        private string _logoPath;
        public string LogoPath { get => _logoPath; set { _logoPath = value; OnPropertyChanged(); } }
    }

    public static class CompanyStore
    {
        // This SINGLE instance is shared by the whole app
        public static CompanyDetails Instance { get; } = new CompanyDetails();
    }
}