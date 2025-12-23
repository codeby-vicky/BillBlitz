using Newtonsoft.Json;
using System;

namespace BillBlitz.Models
{
    public class CustomerModel
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("owner_id")]
        public string OwnerId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        // Placeholder for "Total Sale" (To be implemented with advanced queries later)
        public double TotalSales { get; set; } = 0;

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}