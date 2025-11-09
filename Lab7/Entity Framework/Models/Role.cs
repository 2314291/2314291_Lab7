using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity_Framework.Models 
{
    [Table("Role")]
    public class Role
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(1000)]
        public string RoleName { get; set; }

        [StringLength(3000)]
        public string Path { get; set; }

        [StringLength(3000)]
        public string Notes { get; set; }

        public virtual ICollection<RoleAccount> RoleAccounts { get; set; }

        public Role()
        {
            RoleAccounts = new HashSet<RoleAccount>();
        }
    }
}
