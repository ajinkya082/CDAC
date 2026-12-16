using _01Demo_EFCore.Models;
using Microsoft.EntityFrameworkCore;

namespace _01Demo_EFCore.DAL
{
    public class CdacDbContext:DbContext
    {
        public DbSet<Customer> customers{ get; set; }

        public CdacDbContext(DbContextOptions options):base(options)
        {

        }
    }
}
