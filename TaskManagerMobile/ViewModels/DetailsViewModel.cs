using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using TaskManagerMobile.Models;

namespace TaskManagerMobile.ViewModels
{
    internal partial class DetailsViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private Taak selectedTaak;

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("SelectedTaak", out var value)
                && value is Taak taak)
            {
                LoadTaak(taak);
            }
                                           }

        internal DetailsViewModel()
        {
        }

        internal DetailsViewModel(Taak taak)
        {
            LoadTaak(taak);
        }

        private void LoadTaak(Taak taak)
        {
            Titel = taak.Titel;
            Omschrijving = taak.Omschrijving;
            Categorie = taak.Categorie;
            Prioriteit = taak.Prioriteit;
            IsBeeindigd = taak.IsBeeindigd;
            SelectedTaak = taak;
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
        private List<Categorie> categorieen = Models.Categorie.Categorieen;

        [ObservableProperty]
        private List<Taak> taken = Taak.Taken;

        [ObservableProperty]
        private List<Prioriteit> prioriteiten = Taak.Prioriteiten;



        // Voeg de commandos toe die gekoppeld zullen worden aan de actieve controls

        [RelayCommand]
        private async Task Bewaar()
        {
            SelectedTaak.Titel = this.Titel;
            SelectedTaak.Omschrijving = this.Omschrijving;
            SelectedTaak.Categorie = this.Categorie;
            SelectedTaak.Prioriteit = this.Prioriteit;
            SelectedTaak.IsBeeindigd = this.IsBeeindigd;
            await Shell.Current.GoToAsync("..");   // Ga terug naar de MainPage (vorige pagina)
        }
    }
}
