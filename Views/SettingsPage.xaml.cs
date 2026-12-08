using TaskManagerMobile.Models;
using TaskManagerMobile.ViewModels;

namespace TaskManagerMobile;

public partial class SettingsPage : ContentPage
{
    internal SettingsPage()
	{
        InitializeComponent();
        BindingContext = new SettingsViewModel();
    }

}