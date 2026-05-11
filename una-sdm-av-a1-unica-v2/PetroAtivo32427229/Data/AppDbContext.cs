using Microsoft.EntityFrameworkCore;
using PetroAtivo32427229.Models;

namespace PetroAtivo32427229.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Ativo> Ativos { get; set; }
    }
}