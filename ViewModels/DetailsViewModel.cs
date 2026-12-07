using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using TaskManagerMobile.Models;

namespace TaskManagerMobile.ViewModels
{
    internal partial class DetailsViewModel : ObservableObject
    {
        Taak _taak;
        internal DetailsViewModel(Taak taak)
        {
            this.Titel = taak.Titel;
            this.Omschrijving = taak.Omschrijving;
            this.Categorie = taak.Categorie;
            this.Prioriteit = taak.Prioriteit;
            this.IsBeeindigd = taak.IsBeeindigd;
            this._taak = taak;
        }   

        // Voeg de variabelen toe die gebonden zullen worden aan de eigenschappen van taak

        [ObservableProperty]
        private string titel;   // Eigenschap voor de titel van de taak, maar met kleine letter

        [ObservableProperty]
        private string omschrijving;   

        [ObservableProperty]
        private bool isBeeindigd;   

        [ObservableProperty]
        private string categorie;   

        [ObservableProperty]
        private Prioriteit prioriteit;   

        [ObservableProperty]
        private List<string> categorieen = Taak.Categorieen;   

        [ObservableProperty]
        private List<Prioriteit> prioriteiten = Taak.Prioriteiten;



        // Voeg de commandos toe die gekoppeld zullen worden aan de actieve controls

        [RelayCommand]
        private async Task Bewaar()
        {
            _taak.Titel = this.Titel;
            _taak.Omschrijving = this.Omschrijving;
            _taak.Categorie = this.Categorie;
            _taak.Prioriteit = this.Prioriteit;
            _taak.IsBeeindigd = this.IsBeeindigd;
            await Application.Current.MainPage.Navigation.PopAsync();   // Ga terug naar de MainPage (vorige pagina)
        }
    }
}
