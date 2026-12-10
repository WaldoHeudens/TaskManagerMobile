using TaskManagerMobile.Models;
using TaskManagerMobile.ViewModels;

namespace TaskManagerMobile;

public partial class TaakToevoegenPage : ContentPage
{
    public TaakToevoegenPage()
	{
        InitializeComponent();
        BindingContext = new TaakToevoegenViewModel();
    }

}