using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagerMobile.Models
{
    internal enum Prioriteit { Laag, Middel, Hoog, Dringend}

    internal class Taak
    {
        internal int Id { get; set; }   // Toegevoegd uit goede gewoonte, en voor later gebruik
        internal string Titel { get; set; }
        internal string Omschrijving { get; set; }
        internal string Categorie { get; set; }
        internal Prioriteit Prioriteit { get; set; }
        internal bool IsBeeindigd { get; set; } = false;

        internal static List<Taak> Taken = new List<Taak> {
            new Taak { Id=1, Categorie = "EHB", Titel="Cursus .NET MAUI", Omschrijving = "Module 2 voorbereiden" , Prioriteit = Prioriteit.Dringend},
            new Taak { Id=2, Categorie = "EHB", Titel="Rest API ontwikkelen", Omschrijving = "Endpoints implementeren", Prioriteit = Prioriteit.Middel, IsBeeindigd=true },
            new Taak { Id=3, Categorie = "Thuis", Titel="Documentatie lezen", Omschrijving = "Netwerk aanpassen en router configureren", Prioriteit=Prioriteit.Hoog} };

        internal static List<string> Categorieen = new List<string>{"EHB", "Thuis", "Werk" };
        internal static List<Prioriteit> Prioriteiten = Enum.GetValues(typeof(Prioriteit)).Cast<Prioriteit>().ToList();
    }
}
