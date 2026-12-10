using TaskManagerMobile.Models;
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
        }
    }
}
