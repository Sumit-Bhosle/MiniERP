using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;


namespace MiniERP.Web.Models
{
    
    public class PurchaseOrder
    {
        [Key]
        public int PurchaseOrderId { get; set; }

        [Required, StringLength(100)]
        public string SupplierName { get; set; } = string.Empty;

        public int ItemId { get; set; }

        [ForeignKey("ItemId")]
        [ValidateNever]
        public Item Item { get; set; } = null!;

        public int Quantity { get; set; }

        [DataType(DataType.Currency)]
        public decimal TotalPrice { get; set; }
    }
}
