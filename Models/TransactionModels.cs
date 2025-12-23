using Newtonsoft.Json;
using System;

namespace BillBlitz.Models
{
    public class InvoiceModel
    {
        [JsonProperty("owner_id")]
        public string OwnerId { get; set; }

        [JsonProperty("invoice_number")]
        public string InvoiceNumber { get; set; }

        [JsonProperty("customer_name")]
        public string CustomerName { get; set; }

        [JsonProperty("grand_total")]
        public double GrandTotal { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }
    }

    public class ExpenseModel
    {
        [JsonProperty("owner_id")]
        public string OwnerId { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("amount")]
        public double Amount { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }
    }

    // For the Sidebar UI
    public class ActivityItem
    {
        public string Title { get; set; } // e.g., "Sale: ₹5000"
        public string Description { get; set; } // e.g., "Customer: John"
        public string Time { get; set; } // e.g., "10:30 AM"
    }
}