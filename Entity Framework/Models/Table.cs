using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity_Framework.Models
{
    [Table("Table")]
    public class Table
    {
        [Key]
        public int ID { get; set; }

        [Required, StringLength(200)]
        public string TableCode { get; set; }

        [StringLength(1000)]
        public string Name { get; set; }

        public int? Status { get; set; }
        public int? Seats { get; set; }

        [Required]
        public int HallID { get; set; }

        // 🔹 Navigation Property: Mỗi Table có thể có nhiều Invoice
        public virtual ICollection<Invoice> Invoices { get; set; }

        public Table()
        {
            Invoices = new HashSet<Invoice>();
        }
    }
}
