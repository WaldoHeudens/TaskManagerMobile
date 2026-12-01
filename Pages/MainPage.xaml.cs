using TaskManagerMobile.Models;

namespace TaskManagerMobile
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            cvTaken.ItemsSource = Taak.Taken;
        }

        private async void TaakToevoegenClicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new TaakToevoegenPage());   // Ga naar de TaakToevoegenPage
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            cvTaken.ItemsSource = null;
            cvTaken.ItemsSource = Taak.Taken;   // Update de CollectionView met de nieuwste taken
        }
    }
}
