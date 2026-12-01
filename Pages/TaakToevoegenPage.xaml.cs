using TaskManagerMobile.Models;

namespace TaskManagerMobile;

public partial class TaakToevoegenPage : ContentPage
{
    public TaakToevoegenPage()
	{
        InitializeComponent();

        pkCategories.ItemsSource = Taak.Categorieen;	// Vul de picker met de categorieën uit de Taak-klasse
        pkPrioriteiten.ItemsSource = Enum.GetValues(typeof(Prioriteit)).Cast<Prioriteit>().ToList();	// Vul de picker met de prioriteiten uit de Prioriteit-enum
    }

    private void btBewaar_Clicked(object sender, EventArgs e)
    {
        Taak taak = new Taak
        {
            Titel = tbTitel.Text,
            Omschrijving = tbOmschrijving.Text,
            Categorie = pkCategories.SelectedItem?.ToString() ?? "",
            Prioriteit = (Prioriteit)pkPrioriteiten.SelectedItem
        };
        Taak.Taken.Add(taak);	 // Voeg de taak toe aan de lijst van taken
        Navigation.PopAsync();   // Ga terug naar de MainPage (vorige pagina)
    }
}