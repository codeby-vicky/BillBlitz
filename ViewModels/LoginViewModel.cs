using BillBlitz.Core;
using BillBlitz.Services;
using System;
using System.Windows;
using System.Windows.Controls; // Required for PasswordBox
using System.Windows.Input; // Required for ICommand
using System.Threading.Tasks; // Required for async

namespace BillBlitz.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        public event Action LoginSuccessful;

        // --- Properties ---

        // 1. Username (For display/session name)
        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
                LoginCommand.RaiseCanExecuteChanged();
                SignUpCommand.RaiseCanExecuteChanged();
            }
        }

        // 2. Email (Read/Write to prevent crash)
        private string _email;
        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
                LoginCommand.RaiseCanExecuteChanged();
                SignUpCommand.RaiseCanExecuteChanged();
            }
        }

        public RelayCommand LoginCommand { get; }
        public RelayCommand SignUpCommand { get; } // Enables "Sign Up Here" link

        public LoginViewModel()
        {
            // Login button disabled until email is typed
            LoginCommand = new RelayCommand(ExecuteLogin, CanExecuteAuth);

            // SignUp button always enabled to show validation errors
            SignUpCommand = new RelayCommand(ExecuteSignUp);
        }

        // --- LOGIC ---

        private async void ExecuteLogin(object parameter)
        {
            await PerformAuth(parameter, isSignUp: false);
        }

        private async void ExecuteSignUp(object parameter)
        {
            await PerformAuth(parameter, isSignUp: true);
        }

        private async Task PerformAuth(object parameter, bool isSignUp)
        {
            string loginEmail = Email;
            string loginPassword = "";

            // 1. Securely get password from View (PasswordBox)
            if (parameter is PasswordBox pb)
            {
                loginPassword = pb.Password;
            }
            // Fallback for testing if no PasswordBox is bound (e.g. hardcoded)
            else
            {
                // In production, force user to use PasswordBox. 
                // For now, if empty, we prompt them.
            }

            // 2. Validation
            if (string.IsNullOrWhiteSpace(loginEmail) || !loginEmail.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(loginPassword))
            {
                MessageBox.Show("Please enter your password.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                bool isSuccess = false;

                if (isSignUp)
                {
                    // --- CALL SUPABASE SIGN UP ---
                    isSuccess = await SupabaseService.Instance.SignUp(loginEmail, loginPassword);
                }
                else
                {
                    // --- CALL SUPABASE SIGN IN ---
                    isSuccess = await SupabaseService.Instance.SignIn(loginEmail, loginPassword);
                }

                if (isSuccess)
                {
                    // Update local session
                    if (string.IsNullOrWhiteSpace(Username))
                    {
                        UserSession.Username = loginEmail.Split('@')[0];
                    }
                    else
                    {
                        UserSession.Username = Username;
                    }

                    UserSession.Email = loginEmail;

                    // Navigate to Dashboard
                    LoginSuccessful?.Invoke();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Authentication failed: {ex.Message}", "Auth Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanExecuteAuth(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Email);
        }
    }
}