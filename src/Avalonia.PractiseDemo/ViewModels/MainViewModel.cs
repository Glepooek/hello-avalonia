using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia.PractiseDemo.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";
}
