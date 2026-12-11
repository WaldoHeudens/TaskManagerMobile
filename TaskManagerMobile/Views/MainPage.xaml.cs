using CommunityToolkit.Mvvm.Input;
using TaskManagerMobile.Models;
using TaskManagerMobile.Services;
using TaskManagerMobile.ViewModels;

namespace TaskManagerMobile
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel _viewModel;
        public MainPage()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        // Zorg ervoor dat de CollectionView de meest recente lijst van taken toont wanneer de pagina verschijnt
        {
            base.OnAppearing();
            await _viewModel.GetTakenCommand.ExecuteAsync(null);

            //Haal de categorieen ook op om een up-to-date-lijst te gebruiken in de andere views
            // Voeg de commandos toe die gekoppeld zullen worden aan de actieve controls
            // Dit mag met vertraging gebeuren omdat de categorienlijst niet onmiddelijk nodig is.

            while (_viewModel.IsBusy)
            {
                Task.Delay(1000);
            }
            try
            {
                var categorieen = await (new ApiService()).GetCategorieenAsync();
                Categorie.Categorieen.Clear();
                foreach (var categorie in categorieen)
                {
                    Categorie.Categorieen.Add(categorie);
                }
            }
            catch 
            {
            }


        }
    }
}
