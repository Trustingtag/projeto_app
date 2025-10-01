using Microsoft.EntityFrameworkCore;
using projeto_app.Models;

namespace projeto_app.Data
{
    public class BancoContext : DbContext
    {
        public DbSet<ComputadorModels> Computadores { get; set; }
        public DbSet<SalaModels> Salas { get; set; }
        public DbSet<MensagemModels> Mensagens { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Ajuste a connection string conforme seu ambiente
            optionsBuilder.UseMySql("server=localhost;database=projeto_ds;user=root;password=", new MySqlServerVersion(new Version(8, 0, 0)));
        }
    }
}