using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity_Framework.Models
{
    [Table("Invoice")]
    public class Invoice
    {
        [Key]
        public int ID { get; set; }

        [StringLength(1000)]
        public string Name { get; set; }

        [Required]
        public int TableID { get; set; }

        public int? Total { get; set; }

        public double? Discount { get; set; }

        public double? Tax { get; set; }

        public int? Status { get; set; }

        [Required, StringLength(100)]
        public string AccountID { get; set; }

        public DateTime? CheckoutDate { get; set; }

        // 🔹 Navigation properties
        [ForeignKey("TableID")]
        public virtual Table Table { get; set; }

        [ForeignKey("AccountID")]
        public virtual Account Account { get; set; }

        public virtual ICollection<InvoiceDetail> InvoiceDetails { get; set; }

        public Invoice()
        {
            InvoiceDetails = new HashSet<InvoiceDetail>();
        }
    }
}
