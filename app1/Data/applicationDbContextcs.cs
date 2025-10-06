using app1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace app1.Data
{
    internal class applicationDbContextcs : DbContext

    {
        public DbSet<Categories> categories { get; set; }
        public DbSet<products> products { get; set; }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        {

          
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.;Database=EF12;TrustServerCertificate=True;Trusted_connection=True");
        }
    }
}
