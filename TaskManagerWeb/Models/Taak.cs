using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TaskManagerWeb.Data;

namespace TaskManagerWeb.Models
{
    public enum Prioriteit { Laag, Middel, Hoog, Dringend}

    public class Taak
    {
        public int Id { get; set; }   // Toegevoegd uit goede gewoonte, en voor later gebruik
        public  string Titel { get; set; }
        public  string Omschrijving { get; set; }

        [ForeignKey ("Categorieen")]
        public int CategorieId { get; set; }
        public  Categorie? Categorie { get; set; }
        public  Prioriteit Prioriteit { get; set; }
        public  bool IsBeeindigd { get; set; } = false;
        public DateTime IsDeleted { get; set; } = DateTime.MaxValue; 

        public static List<string> Categorieen = new List<string>{"EHB", "Thuis", "Werk" };
        public static List<Prioriteit> Prioriteiten = Enum.GetValues(typeof(Prioriteit)).Cast<Prioriteit>().ToList();


        public static async Task Seeder(TaskManagerDbContext context)
        {
            if (!context.Taken.Any())
            {
                Categorie[] categorieen = context.Categorieen.ToArray();
                context.Taken.AddRange(new List<Taak> {
                    new Taak { Categorie = categorieen[0], Titel="-", Omschrijving="-", Prioriteit=Prioriteit.Laag, IsDeleted=DateTime.Now },
                    new Taak { Categorie = categorieen[1], Titel="Cursus .NET MAUI", Omschrijving = "Module 2 voorbereiden" , Prioriteit = Prioriteit.Dringend},
                    new Taak { Categorie = categorieen[1], Titel="Rest API ontwikkelen", Omschrijving = "Endpoints implementeren", Prioriteit = Prioriteit.Middel, IsBeeindigd=true },
                    new Taak { Categorie = categorieen[2], Titel="Documentatie lezen", Omschrijving = "Netwerk aanpassen en router configureren", Prioriteit=Prioriteit.Hoog} });
                await context.SaveChangesAsync();
            }
        }

    }
}
