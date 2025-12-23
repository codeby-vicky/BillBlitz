using Newtonsoft.Json;
using System;

namespace BillBlitz.Models
{
    public class InventoryItemModel
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("owner_id")]
        public string OwnerId { get; set; }

        [JsonProperty("item_name")]
        public string ItemName { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("unit")] // e.g., "kg", "pcs", "liters"
        public string Unit { get; set; }

        [JsonProperty("price")] // Rate per unit
        public double Price { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}