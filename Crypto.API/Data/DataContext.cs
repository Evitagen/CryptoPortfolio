using System.IO;
using Crypto.API.Helpers;
using Crypto.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Crypto.API.Data
{
    public class DataContext : DbContext
    {
        public DataContext()
        {

        }

        public DataContext(DbContextOptions<DataContext> options) : base(options) { }


        public DbSet<User> Users { get; set; }
        public DbSet<Portfolio> Portfolio { get; set; }
        public DbSet<CoinsHodle> CoinsHodle { get; set; }
        public DbSet<Transactions> Transactions { get; set; }
        public DbSet<CoinNames> CoinNames { get; set; }
        public DbSet<PriceHistory> PriceHistory { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Only apply the fallback when DI has not configured the context.
            if (optionsBuilder.IsConfigured) return;

            var server = API_KEY_COINMCAP.serverNameDev;
            var port = API_KEY_COINMCAP.portDev;
            var user = API_KEY_COINMCAP.userDev;
            var password = API_KEY_COINMCAP.passwordDev;
            var database = API_KEY_COINMCAP.databaseDev;

            optionsBuilder.UseSqlServer($"Server={server},{port};Database={database};User ID={user};Password={password};MultipleActiveResultSets=true;TrustServerCertificate=True");

        }


    }

}