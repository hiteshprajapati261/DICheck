using Microsoft.EntityFrameworkCore;
using PractilePreparation.Domain;
using PractilePreparation.Domain.Entity;

namespace PractilePreparation.Repositoy
{
    public class PractilePreparationDbContext : DbContext
    {
        public PractilePreparationDbContext(DbContextOptions<PractilePreparationDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Order> Orders { get; set; }    
        public DbSet<OrderDetail> OrderDetails { get; set; }
    }
}