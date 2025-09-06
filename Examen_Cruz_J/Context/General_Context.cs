using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_Cruz_J.Context
{
    public class General_Context : DbContext
    {
        public DbSet<Models.Futbol> Futbolista => Set<Models.Futbol>();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //WINDOWS AUTHENTICATION
           optionsBuilder.UseSqlServer("Server=PC15_LAB1;Database=FUTBOL;Trusted_Connection=True;TrustServerCertificate=True;");

            //SQL SERVER AUTHENTICATION
            //optionsBuilder.UseSqlServer("Server=PC15_LAB1;Database=CRUD_ISTLC;User Id=sa;Password=R3pr3s3ntac10n3s.2024;TrustServerCertificate=True;");
        }
    }

}

