using System.ComponentModel.DataAnnotations;

namespace MiniERP.Web.Models
{
    public class Item
    {
        public int ItemId { get; set; }

        [Required, StringLength(100)]
        public string ItemName { get; set; } = string.Empty;

        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        public int Quantity { get; set; }

        [DataType(DataType.Currency)]
        public decimal UnitPrice { get; set; }
    }
}
