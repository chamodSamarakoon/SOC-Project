using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnect.Data.Models
{
    [Table("Quotation")]
    public class Quotation
    {
        public int QuotationID { get; set; }
        public int RequestID { get; set; }
        public string? SupplierNIC { get; set; }
        public string? ItemName { get; set; }
        public int? Quantity { get; set; }
        public decimal Price { get; set; }
        public string? Location { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string? QuotationStatus { get; set; }
    }
}