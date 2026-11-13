using Domain.AccountsPayable;
using Domain.BillingStatements;
using Domain.Clients;
using Domain.Companies;
using Domain.DocumentExpirations;
using Domain.Expenses;
using Domain.Incidents;
using Domain.Invoices;
using Domain.Maintenances;
using Domain.MonthlyOperations;
using Domain.Trips;
using Domain.Trucks;
using Domain.Users;
using Domain.Worksites;
using Microsoft.EntityFrameworkCore;
using Domain.BillingStatementWorksites;
using Domain.AccountPayablePayments;
using Domain.InvoicePayments;
using Domain.TruckScheduledMaintenances;
using Domain.TruckTires;
using Domain.WorksitePrices;
using Domain.Pages;
using Domain.RolePermissions;
using Domain.Roles;
using Domain.UserRoles;

namespace DAL
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Company> Company { get; set; }
        public DbSet<Client> Client { get; set; }
        public DbSet<Worksite> Worksite { get; set; }
        public DbSet<WorksitePrice> WorksitePrice { get; set; }
        public DbSet<Truck> Truck { get; set; }
        public DbSet<TruckScheduledMaintenance> TruckScheduledMaintenance { get; set; }
        public DbSet<TruckTire> TruckTire { get; set; }
        public DbSet<MonthlyOperation> MonthlyOperation { get; set; }
        public DbSet<Maintenance> Maintenance { get; set; }
        public DbSet<Incident> Incident { get; set; }
        public DbSet<DocumentExpiration> DocumentExpiration { get; set; }
        public DbSet<Trip> Trip { get; set; }
        public DbSet<BillingStatement> BillingStatement { get; set; }
        public DbSet<BillingStatementWorksite> BillingStatementWorksite { get; set; }
        public DbSet<Invoice> Invoice { get; set; }
        public DbSet<InvoicePayment> InvoicePayment { get; set; }
        public DbSet<Expense> Expense { get; set; }
        public DbSet<AccountPayable> AccountPayable { get; set; }
        public DbSet<AccountPayablePayment> AccountPayablePayment { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<Page> Page { get; set; }
        public DbSet<RolePermission> RolePermission { get; set; }
        public DbSet<UserRole> UserRole { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
