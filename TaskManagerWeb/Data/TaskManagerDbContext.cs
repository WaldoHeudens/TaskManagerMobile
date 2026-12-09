using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagerWeb.Models;

namespace TaskManagerWeb.Data
{
    public class TaskManagerDbContext: IdentityDbContext<IdentityUser>
    {
        public DbSet<Taak> Taken { get; set; }
        public DbSet<Categorie> Categorieen { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Definieer de default connectiestring voor je project in je localhost
            string connectionString = "Server=(localdb)\\mssqllocaldb;Database=TaskManagerDb;Trusted_Connection=true;MultipleActiveResultSets=true";

            // Om de connectiestring te gebruiken die in je User Secrets moet je
            // - een ConnectionString toevoegen aan de User Secrets van dit Model-project (deze class library)
            // - de nodige PackageReferences toevoegen aan je projectfile ("Microsoft.Extensions.Configuration"-files:
            //      Zie de projectfile van dit project) voor de juiste .NET versie 
            // - moet je een geschikte configuratie bouwen met de ConfigurationBuilder().Build():
            if (!optionsBuilder.IsConfigured)
            {
                try
                {
                    var config = new ConfigurationBuilder()
                                        .SetBasePath(AppContext.BaseDirectory)  // De directory van de Model-Library, niet van het uitvoerend project
                                        .AddJsonFile("appsettings.json", optional: true) // Haal de connectionstring uit de Json-file
                                        .AddUserSecrets<TaskManagerDbContext>(optional: true) // Voeg de User Secrets toe
                                        .AddEnvironmentVariables()
                                        .Build();

                    string con = config.GetConnectionString("ServerConnection"); // ServerConnection is de naam die ik in mijn User Secrets aan de connectionstring heb gegeven
                    
                    // Haal volgende statements uit commentaar om te werken met de Connection Strings in User Secrets
                    //if (!con.IsNullOrEmpty())
                    //    connectionString = con;
                }
                catch (Exception ex) { }
            }

            optionsBuilder.UseSqlServer(connectionString);
        }

        public async Task Seeder(TaskManagerDbContext context, UserManager<IdentityUser> usermanager)
        {
            await Database.MigrateAsync();

            await Categorie.Seeder(context);
            await Taak.Seeder(context);
        }
    }
}
