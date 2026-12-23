using CommunityToolkit.Mvvm.ComponentModel;

namespace Gapy.Desktop.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private string welcomeMessage = "Gestão financeira local, com privacidade desde o início.";
}
