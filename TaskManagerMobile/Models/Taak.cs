using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TaskManagerMobile.Models
{
    internal enum Prioriteit { Laag, Middel, Hoog, Dringend}

    internal class Taak
    {
        public int Id { get; set; }   
        public string Titel { get; set; }
        public string Omschrijving { get; set; }
        public string Categorie { get; set; }
        public Prioriteit Prioriteit { get; set; }
        public bool IsBeeindigd { get; set; } = false;


        //internal static List<Taak> Taken = new List<Taak> {
        //    new Taak { Id=1, Categorie = "EHB", Titel="Cursus .NET MAUI", Omschrijving = "Module 2 voorbereiden" , Prioriteit = Prioriteit.Dringend},
        //    new Taak { Id=2, Categorie = "EHB", Titel="Rest API ontwikkelen", Omschrijving = "Endpoints implementeren", Prioriteit = Prioriteit.Middel, IsBeeindigd=true },
        //    new Taak { Id=3, Categorie = "Thuis", Titel="Documentatie lezen", Omschrijving = "Netwerk aanpassen en router configureren", Prioriteit=Prioriteit.Hoog} };


        // We voorzien lege lijsten die gevuld zullen worden via de API. De lijsten worden gevuld in de MainPage.xaml.cs bij het opstarten van de app.

        internal static List<Taak> Taken = new();

        internal static List<Prioriteit> Prioriteiten = Enum.GetValues(typeof(Prioriteit)).Cast<Prioriteit>().ToList();
    }
}
