using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManagerMobile.Models;

namespace TaskManagerMobile.ViewModels
{
    internal partial class MainViewModel: ObservableObject
    {
        [ObservableProperty]
        private List<Taak> taken = Taak.Taken;   // Haal de lijst van taken op uit de Taak-klasse>

        [ObservableProperty]
        private string titel;

        [ObservableProperty]
        private string omschrijving;

        [ObservableProperty]
        private string categorie;

        [ObservableProperty]
        private Prioriteit prioriteit;

        [ObservableProperty]
        private bool isBeeindigd;

        [RelayCommand]
        private async Task TaakToevoegen()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new TaakToevoegenPage());
        }
    }
}
