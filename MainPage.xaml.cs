namespace TaskManagerMobile
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnWelcomeClicked(object sender, EventArgs e)
        {
            await DisplayAlertAsync(
                "Welkom",
                "Je eerste MAUI-applicatie werkt!",
                "OK");
        }
    }
}
