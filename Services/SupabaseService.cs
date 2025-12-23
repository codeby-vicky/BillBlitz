using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using BillBlitz.Models;
using System.Net.Http.Headers;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Net;

namespace BillBlitz.Services
{
    public class SupabaseService
    {
        // 🚨 KEYS
        private const string SupabaseUrl = "https://tqyorxvctwusduvvvuoo.supabase.co";
        private const string SupabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InRxeW9yeHZjdHd1c2R1dnZ2dW9vIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI2OTAzOTksImV4cCI6MjA3ODI2NjM5OX0.93oWfMvItbJAu1a794GXJyHiskAuwfR7wu1CR2JMPIY";

        public static SupabaseService Instance { get; } = new SupabaseService();

        private readonly HttpClient _client;
        public string CurrentUserId { get; private set; }
        private int _currentProfileId = 0;

        // Auth Structures
        private class AuthResponse { public string access_token { get; set; } public User user { get; set; } }
        private class User { public string id { get; set; } public string email { get; set; } }

        public SupabaseService()
        {
            _client = new HttpClient();
            _client.BaseAddress = new Uri(SupabaseUrl + "/rest/v1/");
            _client.DefaultRequestHeaders.TryAddWithoutValidation("apikey", SupabaseKey);
            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public void SetAuthenticatedUser(string jwtToken, string userId)
        {
            CurrentUserId = userId;
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
        }

        // --- AUTH: SIGN IN ---
        public async Task<bool> SignIn(string email, string password)
        {
            return await ExecuteAuthRequest(email, password, "token?grant_type=password");
        }

        // --- AUTH: SIGN UP (NEW) ---
        public async Task<bool> SignUp(string email, string password)
        {
            return await ExecuteAuthRequest(email, password, "signup");
        }

        private async Task<bool> ExecuteAuthRequest(string email, string password, string endpoint)
        {
            try
            {
                var payload = new { email = email, password = password };
                string json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                string authUrl = $"{SupabaseUrl}/auth/v1/{endpoint}";

                // Clear auth header to prevent conflict during login/signup
                _client.DefaultRequestHeaders.Authorization = null;

                var response = await _client.PostAsync(authUrl, content);
                string responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var authData = JsonConvert.DeserializeObject<AuthResponse>(responseString);

                    // Note: For SignUp, Supabase might require email confirmation before giving a token.
                    // If access_token is null, it means "Check your email".
                    if (authData.access_token != null)
                    {
                        SetAuthenticatedUser(authData.access_token, authData.user.id);
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Registration successful! Please check your email to confirm your account.", "Confirmation Sent");
                        return false; // Return false to stop auto-login until they confirm
                    }
                }
                else
                {
                    MessageBox.Show($"Action Failed: {response.ReasonPhrase}\n{responseString}", "Error");
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection Error: {ex.Message}", "Network Error");
                return false;
            }
        }

        // --- DATA OPERATIONS ---
        public async Task<CompanyProfileModel> LoadCompanyProfile()
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return null;
            string endpoint = $"companies?owner_id=eq.{CurrentUserId}";
            var response = await _client.GetAsync(endpoint);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var profiles = JsonConvert.DeserializeObject<List<CompanyProfileModel>>(json);
                var profile = profiles.FirstOrDefault();
                if (profile != null) _currentProfileId = profile.id;
                return profile;
            }
            return null;
        }

        public async Task SaveCompanyProfile(CompanyProfileModel profile)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return;
            profile.OwnerId = CurrentUserId;
            string jsonContent = JsonConvert.SerializeObject(profile);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            if (_currentProfileId == 0)
                await _client.PostAsync("companies", content);
            else
            {
                var request = new HttpRequestMessage(new HttpMethod("PATCH"), _client.BaseAddress + $"companies?id=eq.{_currentProfileId}") { Content = content };
                if (_client.DefaultRequestHeaders.Authorization != null) request.Headers.Authorization = _client.DefaultRequestHeaders.Authorization;
                await _client.SendAsync(request);
            }
        }

        // --- AUTH: SIGN OUT ---
        public void SignOut()
        {
            // Clear the stored User ID
            CurrentUserId = null;
            _currentProfileId = 0;

            // Remove the Authorization Header so future requests fail until login
            _client.DefaultRequestHeaders.Authorization = null;
        }

        // --- INVOICE OPERATIONS ---
        public async Task SaveInvoice(InvoiceModel invoice)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return;
            invoice.OwnerId = CurrentUserId;

            string json = JsonConvert.SerializeObject(invoice);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _client.PostAsync("invoices", content);
        }

        public async Task<List<InvoiceModel>> GetInvoices()
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return new List<InvoiceModel>();

            // Fetch invoices for this user
            string endpoint = $"invoices?owner_id=eq.{CurrentUserId}&order=created_at.desc";
            var response = await _client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<InvoiceModel>>(json) ?? new List<InvoiceModel>();
            }
            return new List<InvoiceModel>();
        }

        // --- EXPENSE OPERATIONS ---
        public async Task SaveExpense(ExpenseModel expense)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return;
            expense.OwnerId = CurrentUserId;

            string json = JsonConvert.SerializeObject(expense);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _client.PostAsync("expenses", content);
        }

        public async Task<List<ExpenseModel>> GetExpenses()
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return new List<ExpenseModel>();

            string endpoint = $"expenses?owner_id=eq.{CurrentUserId}&order=created_at.desc";
            var response = await _client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<ExpenseModel>>(json) ?? new List<ExpenseModel>();
            }
            return new List<ExpenseModel>();
        }

        // --- INVENTORY OPERATIONS ---

        public async Task<List<InventoryItemModel>> GetInventory()
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return new List<InventoryItemModel>();

            string endpoint = $"inventory?owner_id=eq.{CurrentUserId}&order=item_name.asc";
            var response = await _client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<InventoryItemModel>>(json) ?? new List<InventoryItemModel>();
            }
            return new List<InventoryItemModel>();
        }

        public async Task SaveInventoryItem(InventoryItemModel item)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return;
            item.OwnerId = CurrentUserId;

            string json = JsonConvert.SerializeObject(item);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Assuming 'inventory' is the table name in Supabase
            await _client.PostAsync("inventory", content);
        }

        public async Task DeleteInventoryItem(int id)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return;
            string endpoint = $"inventory?id=eq.{id}";
            await _client.DeleteAsync(endpoint);
        }

        // --- CUSTOMER OPERATIONS ---

        public async Task<List<CustomerModel>> GetCustomers()
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return new List<CustomerModel>();

            // Fetch customers ordered by name
            string endpoint = $"customers?owner_id=eq.{CurrentUserId}&order=name.asc";
            var response = await _client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<CustomerModel>>(json) ?? new List<CustomerModel>();
            }
            return new List<CustomerModel>();
        }

        public async Task SaveCustomer(CustomerModel customer)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return;
            customer.OwnerId = CurrentUserId;

            string json = JsonConvert.SerializeObject(customer);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Assuming 'customers' is the table name
            await _client.PostAsync("customers", content);
        }

        public async Task DeleteCustomer(int id)
        {
            if (string.IsNullOrEmpty(CurrentUserId)) return;
            string endpoint = $"customers?id=eq.{id}";
            await _client.DeleteAsync(endpoint);
        }
    }
}