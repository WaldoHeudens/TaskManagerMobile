using TaskManagerMobile.Models;
using TaskManagerMobile.ViewModels;

namespace TaskManagerMobile
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainViewModel();
        }

        protected override void OnAppearing()
        // Zorg ervoor dat de CollectionView de meest recente lijst van taken toont wanneer de pagina verschijnt
        {
            base.OnAppearing();
            cvTaken.ItemsSource = null;
            cvTaken.ItemsSource = Taak.Taken;   // Zorg ervoor dat de CollectionView de meest recente lijst van taken toont
        }
    }
}
