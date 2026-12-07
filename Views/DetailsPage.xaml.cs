using TaskManagerMobile.Models;
using TaskManagerMobile.ViewModels;

namespace TaskManagerMobile;

public partial class DetailsPage : ContentPage
{
    internal DetailsPage(Taak taak)
	{
        InitializeComponent();
        BindingContext = new DetailsViewModel(taak);
    }

}