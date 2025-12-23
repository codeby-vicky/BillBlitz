using BillBlitz.Core;
using BillBlitz.Services;
using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using BillBlitz.Models;
using System.Threading.Tasks;

namespace BillBlitz.ViewModels
{
    public class AboutViewModel : ViewModelBase
    {
        // Link directly to the Live Singleton Instance
        public CompanyDetails Details => CompanyStore.Instance;

        // Edit Mode Flags 
        private bool _isEditingName; public bool IsEditingName { get => _isEditingName; set { _isEditingName = value; OnPropertyChanged(); } }
        private bool _isEditingPhone; public bool IsEditingPhone { get => _isEditingPhone; set { _isEditingPhone = value; OnPropertyChanged(); } }
        private bool _isEditingAddress; public bool IsEditingAddress { get => _isEditingAddress; set { _isEditingAddress = value; OnPropertyChanged(); } }
        private bool _isEditingEmail; public bool IsEditingEmail { get => _isEditingEmail; set { _isEditingEmail = value; OnPropertyChanged(); } }
        private bool _isEditingWeb; public bool IsEditingWeb { get => _isEditingWeb; set { _isEditingWeb = value; OnPropertyChanged(); } }
        private bool _isEditingGST; public bool IsEditingGST { get => _isEditingGST; set { _isEditingGST = value; OnPropertyChanged(); } }

        // Image Display
        private ImageSource _logoSource;
        public ImageSource LogoSource { get => _logoSource; set { _logoSource = value; OnPropertyChanged(); } }

        public ICommand UploadLogoCommand { get; }
        public ICommand ToggleEditCommand { get; }

        public AboutViewModel()
        {
            UploadLogoCommand = new RelayCommand(ExecuteUpload);
            ToggleEditCommand = new RelayCommand(ExecuteToggleEdit);

            LoadProfileData();
        }

        private async void LoadProfileData()
        {
            await Task.Delay(1);

            var profile = await SupabaseService.Instance.LoadCompanyProfile();

            if (profile != null)
            {
                // Mapping data loaded from Supabase to local observable model
                Details.CompanyName = profile.CompanyName;
                Details.Phone = profile.Phone;
                Details.Address = profile.Address;
                Details.Email = profile.Email;
                Details.Website = profile.Website;
                Details.GSTIN = profile.GSTIN;
                Details.LogoPath = profile.LogoPath;
            }

            if (!string.IsNullOrEmpty(Details.LogoPath)) LoadImage(Details.LogoPath);
        }

        private async void ExecuteToggleEdit(object parameter)
        {
            string field = parameter as string;

            if (field == "Save")
            {
                await SaveChangesToSupabase();
                IsEditingName = IsEditingPhone = IsEditingAddress = IsEditingEmail = IsEditingWeb = IsEditingGST = false;
                return;
            }

            switch (field)
            {
                case "Name": IsEditingName = !IsEditingName; break;
                case "Phone": IsEditingPhone = !IsEditingPhone; break;
                case "Address": IsEditingAddress = !IsEditingAddress; break;
                case "Email": IsEditingEmail = !IsEditingEmail; break;
                case "Web": IsEditingWeb = !IsEditingWeb; break;
                case "GST": IsEditingGST = !IsEditingGST; break;
            }
        }

        // <<< Helper Method 1: Saves data to Supabase (Called by Save) >>>
        private async Task SaveChangesToSupabase()
        {
            // Gather data from the Live Singleton instance 
            var profileToSave = new CompanyProfileModel
            {
                // Mapping local PascalCase names; [JsonProperty] handles lowercase conversion
                CompanyName = Details.CompanyName,
                Phone = Details.Phone,
                Address = Details.Address,
                Email = Details.Email,
                Website = Details.Website,
                GSTIN = Details.GSTIN,
                LogoPath = Details.LogoPath
            };

            await SupabaseService.Instance.SaveCompanyProfile(profileToSave);
            MessageBox.Show("Details saved permanently to Supabase!", "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // <<< Helper Method 2: Executes file dialog and saves path (Called by UploadLogoCommand) >>>
        private void ExecuteUpload(object parameter)
        {
            Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg";

            if (openFileDialog.ShowDialog() == true)
            {
                CompanyStore.Instance.LogoPath = openFileDialog.FileName;
                LoadImage(CompanyStore.Instance.LogoPath);
            }
        }

        // <<< Helper Method 3: Loads image path into ImageSource (Called by LoadProfileData) >>>
        private void LoadImage(string path)
        {
            try
            {
                var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(path);
                bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                LogoSource = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load image: " + ex.Message);
            }
        }
    }
}