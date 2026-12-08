using TaskManagerMobile.Models;
using TaskManagerMobile.ViewModels;

namespace TaskManagerMobile;

public partial class DetailsPage : ContentPage, IQueryAttributable
{
	public DetailsPage()
	{
		InitializeComponent();
		BindingContext = new DetailsViewModel();
	}

	internal DetailsPage(Taak taak)
	{
		InitializeComponent();
		BindingContext = new DetailsViewModel(taak);
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (BindingContext is IQueryAttributable receiver)
		{
			receiver.ApplyQueryAttributes(query);
		}
	}
}
