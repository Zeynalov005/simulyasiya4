using Bilet2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Bilet2.DAL
{
    public class AppDbContext: DbContext
    {       public  AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }        public DbSet<Slide> Slides { get; set; }    }
}
