using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity_Framework.Models
{
    [Table("InvoiceDetails")]
    public class InvoiceDetail
    {
        [Key]
        public int ID { get; set; }

        public int InvoiceID { get; set; }
        public int FoodID { get; set; }

        public int Quantity { get; set; }    // ✅ Thêm lại dòng này
        public double Price { get; set; }    // Giá 1 món

        [ForeignKey("InvoiceID")]
        public virtual Invoice Invoice { get; set; }

        [ForeignKey("FoodID")]
        public virtual Food Food { get; set; }

        [NotMapped]
        public double Total => Price * Quantity; // ✅ Tổng tiền cho 1 dòng
    }
}
