namespace Avalonia.CommandSample.ViewModels;

public class MainViewModel : ViewModelBase
{
    public ManualCommandsViewModel ManualCommandsViewModel { get; } = new();

    public CommunityToolkitCommandsViewModel CommunityToolkitCommandsViewModel { get; } = new();
}