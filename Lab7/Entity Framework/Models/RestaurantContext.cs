using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace Entity_Framework.Models
{
    public class RestaurantContext : DbContext
    {
        public RestaurantContext() : base("name=RestaurantContext") { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Food> Foods { get; set; }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RoleAccount> RoleAccounts { get; set; }

        public DbSet<Table> Tables { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceDetail> InvoiceDetails { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Food → Category
            modelBuilder.Entity<Food>()
                .HasRequired(f => f.Category)
                .WithMany()
                .HasForeignKey(f => f.FoodCategoryId)
                .WillCascadeOnDelete(true);

            // RoleAccount → Account
            modelBuilder.Entity<RoleAccount>()
                .HasRequired(ra => ra.Account)
                .WithMany(a => a.RoleAccounts)
                .HasForeignKey(ra => ra.AccountName)
                .WillCascadeOnDelete(true);

            // RoleAccount → Role
            modelBuilder.Entity<RoleAccount>()
                .HasRequired(ra => ra.Role)
                .WithMany(r => r.RoleAccounts)
                .HasForeignKey(ra => ra.RoleID)
                .WillCascadeOnDelete(true);

            // Invoice → Table
            modelBuilder.Entity<Invoice>()
                .HasRequired(i => i.Table)
                .WithMany(t => t.Invoices)
                .HasForeignKey(i => i.TableID)
                .WillCascadeOnDelete(false);

            // Invoice → Account
            modelBuilder.Entity<Invoice>()
                .HasRequired(i => i.Account)
                .WithMany()
                .HasForeignKey(i => i.AccountID)
                .WillCascadeOnDelete(false);

            // InvoiceDetail → Invoice
            modelBuilder.Entity<InvoiceDetail>()
                .HasRequired(d => d.Invoice)
                .WithMany(i => i.InvoiceDetails)
                .HasForeignKey(d => d.InvoiceID)
                .WillCascadeOnDelete(true);

            // InvoiceDetail → Food
            modelBuilder.Entity<InvoiceDetail>()
                .HasRequired(d => d.Food)
                .WithMany()
                .HasForeignKey(d => d.FoodID)
                .WillCascadeOnDelete(false);
        }
    }
}
