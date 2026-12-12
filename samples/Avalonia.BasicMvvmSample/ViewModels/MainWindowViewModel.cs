namespace Avalonia.BasicMvvmSample.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        public SimpleViewModel SimpleViewModel { get; } = new();

        public ToolkitViewModel ToolkitViewModel { get; } = new();
    }
}