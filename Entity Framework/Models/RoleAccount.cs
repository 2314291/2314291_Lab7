using Entity_Framework.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity_Framework.Models
{
    [Table("RoleAccount")]
    public class RoleAccount
    {
        [Key, Column(Order = 0)]
        [StringLength(100)]
        public string AccountName { get; set; }

        [Key, Column(Order = 1)]
        public int RoleID { get; set; }

        public bool Actived { get; set; } = true;

        [StringLength(3000)]
        public string Notes { get; set; }

        [ForeignKey("AccountName")]
        public virtual Account Account { get; set; }

        [ForeignKey("RoleID")]
        public virtual Role Role { get; set; }
    }
}
