using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class projectcontext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=202-8\\SQLDERS; Database=ETicaretDB; Trusted_Connection=true ; TrustServerCertificate=true");
        }

        public DbSet<Ogrenci> ogrencis { get; set; }

        public DbSet<Ogretmen> Ogretmens { get; set; }

        public DbSet<Mudur> Mudurs { get; set; } 
    }
}
