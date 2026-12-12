using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia.ValueConversionSample.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private decimal? _number1 = 2;

        [ObservableProperty]
        private decimal? _number2 = 3;

        [ObservableProperty]
        private string _operator = "+";

        public string[] AvailableMathOperators { get; } = ["+", "-", "*", "/"];
    }
}