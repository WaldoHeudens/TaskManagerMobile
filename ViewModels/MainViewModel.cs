//using Android.Content;
//using AndroidX.ConstraintLayout.Core.Parser;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using TaskManagerMobile.Models;

namespace TaskManagerMobile.ViewModels
{
    internal partial class MainViewModel: ObservableObject
    {
        internal MainViewModel()
        {
            taken = [.. Taak.Taken.OrderByDescending(t=>t.IsBeeindigd)
                                    .ThenByDescending(t => t.Prioriteit)];  // Haal de lijst van taken op uit de Taak-klasse>
        }


        [ObservableProperty]
        ObservableCollection<Taak> taken;   

        [ObservableProperty]
        private string titel;

        [ObservableProperty]
        private string omschrijving;

        [ObservableProperty]
        private string categorie;

        [ObservableProperty]
        private Prioriteit prioriteit;

        [RelayCommand]
        private async Task TaakToevoegen()
        {
            await Shell.Current.GoToAsync(nameof(TaakToevoegenPage));
        }

        [RelayCommand]
        private async void Bewerk(Taak taak)
        {
            await Shell.Current.GoToAsync(nameof(DetailsPage), new Dictionary<string, object>{["SelectedTaak"] = taak});
        }


        [RelayCommand]
        private async Task Verwijder(Taak taak)
        {
            if (await Application.Current.MainPage.DisplayAlertAsync("Taak verwijderen", "Ben je zeker dat je deze taak wil verwijderen?", "Ja", "Nee"))
            {
                // Open en sluit even een nieuwe view om de mainpage te verversen, zodat de verwijderde taak niet meer zichtbaar is.
                // Ik veronderstel dat dit niet de meest elegante manier is, maar het werkt wel.

                await Application.Current.MainPage.Navigation.PushAsync(new DetailsPage(taak));
                Taak.Taken.Remove(taak);
                taken = [.. Taak.Taken.OrderByDescending(t=>t.IsBeeindigd)
                                    .ThenByDescending(t => t.Prioriteit)];  // Haal de lijst van taken op uit de Taak-klasse>
                await Application.Current.MainPage.Navigation.PopAsync();   // Ga terug naar de MainPage (vorige pagina)
            }
        }

    }
}
