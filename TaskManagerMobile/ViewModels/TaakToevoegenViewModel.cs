using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using TaskManagerMobile.Models;

namespace TaskManagerMobile.ViewModels
{
    internal partial class TaakToevoegenViewModel : ObservableObject
    {
        // Voeg de variabelen toe die gebonden zullen worden aan de eigenschappen van taak

        [ObservableProperty]
        private string titel;   // Eigenschap voor de titel van de taak, maar met kleine letter

        [ObservableProperty]
        private string omschrijving;   

        [ObservableProperty]
        private string categorie;   

        [ObservableProperty]
        private Prioriteit prioriteit;   

        [ObservableProperty]
        private List<Categorie> categorieen = Models.Categorie.Categorieen;   

        [ObservableProperty]
        private List<Prioriteit> prioriteiten = Taak.Prioriteiten;



        // Voeg de commandos toe die gekoppeld zullen worden aan de actieve controls

        [RelayCommand]
        private async Task Bewaar()
        {
            Taak taak = new Taak
            {
                Id = Taak.Taken.Count + 1,   // Genereer een nieuwe ID op basis van het aantal bestaande taken
                Titel = this.Titel,
                Omschrijving = this.Omschrijving,
                Categorie = this.Categorie,
                Prioriteit = this.Prioriteit
            };
            Taak.Taken.Add(taak);    // Voeg de taak toe aan de lijst van taken
            await Shell.Current.GoToAsync(nameof(MainPage));   // Ga terug naar de MainPage (vorige pagina)
        }
    }
}
