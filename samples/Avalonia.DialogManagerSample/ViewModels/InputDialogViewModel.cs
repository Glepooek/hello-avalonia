using System.ComponentModel.DataAnnotations;
using Avalonia.DialogManagerSample.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia.DialogManagerSample.ViewModels;

public partial class InputDialogViewModel : ViewModelBase, IDialogParticipant
{
    /// <summary>
    /// Creates a new input dialog view model.
    /// </summary>
    /// <param name="prompt">The prompt text to display.</param>
    /// <param name="defaultValue">The default value to display.</param>
    public InputDialogViewModel(string prompt = "请输入内容：", string? defaultValue = null)
    {
        _promptText = prompt;
        _inputText = defaultValue;
    }

    /// <summary>
    /// Gets or sets the prompt text to display.
    /// </summary>
    [ObservableProperty]
    private string _promptText;

    /// <summary>
    /// Gets or sets the text that the user has entered.
    /// </summary>
    [ObservableProperty]
    [Required]
    [NotifyCanExecuteChangedFor(nameof(ReturnResultCommand))]
    private string? _inputText;

    /// <summary>
    /// Gets a command to return the result.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReturnResult))]
    private void ReturnResult()
    {
        this.ReturnResultFromDialogWindow(InputText);
    }

    private bool CanReturnResult() => !string.IsNullOrEmpty(InputText);

    /// <summary>
    /// Gets a command to cancel the input.
    /// </summary>
    [RelayCommand]
    private void Cancel()
    {
        this.ReturnResultFromDialogWindow(null);
    }
}