using System.Collections.Generic;

namespace BillBlitz.Models
{
    public class InvoiceItem
    {
        public int SNo { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public double Rate { get; set; }
        public double Total => Quantity * Rate;
    }

    public class GeneratedInvoiceData
    {
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public List<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    }
}