using TaskManagerMobile.Models;
using TaskManagerMobile.ViewModels;

namespace TaskManagerMobile;

public partial class TaakToevoegenPage : ContentPage
{
    private readonly TaakToevoegenViewModel _viewModel;

    public TaakToevoegenPage()
	{
        InitializeComponent();
        _viewModel = new TaakToevoegenViewModel();
        BindingContext = _viewModel;
    }
}