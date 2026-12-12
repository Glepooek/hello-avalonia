using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia.BasicMvvmSample.ViewModels
{
    /// <summary>
    /// A view model using CommunityToolkit.Mvvm source generators.
    /// </summary>
    public partial class ToolkitViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Greeting))]
        private string? _name;

        public string Greeting =>
            string.IsNullOrEmpty(Name)
                ? "你好，来自 Avalonia.Samples 的问候"
                : $"你好，{Name}";
    }
}