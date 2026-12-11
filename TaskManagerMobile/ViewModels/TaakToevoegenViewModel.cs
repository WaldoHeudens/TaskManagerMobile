using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManagerMobile.Models;
using TaskManagerMobile.Services;

namespace TaskManagerMobile.ViewModels
{
    internal partial class TaakToevoegenViewModel : ObservableObject
    {
        private readonly ApiService _apiService = new();

        // Voeg de variabelen toe die gebonden zullen worden aan de eigenschappen van taak
        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string errorMessage;

        [ObservableProperty]
        private string titel;   // Eigenschap voor de titel van de taak, maar met kleine letter

        [ObservableProperty]
        private string omschrijving;   

        [ObservableProperty]
        private Categorie categorie;   

        [ObservableProperty]
        private Prioriteit prioriteit;   

        [ObservableProperty]
        private List<Categorie> categorieen = Models.Categorie.Categorieen;   

        [ObservableProperty]
        private List<Prioriteit> prioriteiten = Taak.Prioriteiten;


        [RelayCommand]
        private async Task Bewaar()
        {
            Taak taak = new Taak
            {
                Id = Taak.Taken.Count + 1,   // Genereer een nieuwe ID op basis van het aantal bestaande taken
                Titel = this.Titel,
                Omschrijving = this.Omschrijving,
                Categorie = this.Categorie.Naam,
                Prioriteit = this.Prioriteit,
                IsBeeindigd = false
            };
            Taak.Taken.Add(taak);    // Voeg de taak toe aan de lijst van taken

            if (IsBusy)
                return;
            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                var result = await _apiService.PostTaakAsync(taak);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Fout bij ophalen van taken: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }

            await Shell.Current.GoToAsync("//MainPage"); // Ga terug naar de MainPage (vorige pagina)
        }
    }
}
