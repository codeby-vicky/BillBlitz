using BillBlitz.Core;
using Newtonsoft.Json; // Required for JsonProperty attributes
using System;

namespace BillBlitz.Models
{
    // Maps to the 'companies' table in Supabase
    public class CompanyProfileModel
    {
        // Primary Key (managed by Supabase)
        public int id { get; set; } = 0;

        // <<< FIX CS1061: Use JsonProperty to map OwnerId to lowercase owner_id in DB >>>
        [JsonProperty("owner_id")]
        public string OwnerId { get; set; }

        // Mapped Columns (PascalCase in C# mapped to lowercase in DB)
        [JsonProperty("name")]
        public string CompanyName { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("gstin")]
        public string GSTIN { get; set; }

        [JsonProperty("website")]
        public string Website { get; set; }

        [JsonProperty("logo_path")]
        public string LogoPath { get; set; }
    }
}