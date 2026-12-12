using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Avalonia.BasicMvvmSample.ViewModels
{
    /// <summary>
    /// A hand-written view model implementing INotifyPropertyChanged directly.
    /// </summary>
    public class SimpleViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void RaisePropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string? _name;

        public string? Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(Greeting));
                }
            }
        }

        public string Greeting =>
            string.IsNullOrEmpty(Name)
                ? "你好，来自 Avalonia.Samples 的问候"
                : $"你好，{Name}";
    }
}