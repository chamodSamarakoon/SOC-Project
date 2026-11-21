using AgriConnect.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Data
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
        //public DbSet<SupplyReq> supplyRequest { get; set; }
        public DbSet<Quotation> QuotationDetails { get; set; }

    }
}
