using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Models
{
    public class AgriConnectDBContext : DbContext
    {
        public AgriConnectDBContext(DbContextOptions<AgriConnectDBContext> options) : base(options)
        {
        }
        public DbSet<Farmer> FarmerDetails { get; set; }

        public DbSet<Supplier> SupplierDetails { get; set; }

        //public DbSet<Officer> OfficerDetails { get; set; }

        //public DbSet<Admin> AdminDetails { get; set; }
        //public DbSet<Orders> Orders { get; set; }
        //public DbSet<SupplyRequest> SupplyRequest { get; set; }
        //publcic DbSet<Quotaions> Quotaions { get; set; }

    }
}
