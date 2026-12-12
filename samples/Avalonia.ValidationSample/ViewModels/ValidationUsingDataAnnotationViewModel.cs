using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia.ValidationSample.ViewModels
{
    /// <summary>
    /// Validation using DataAnnotations together with ObservableValidator.
    /// </summary>
    public partial class ValidationUsingDataAnnotationViewModel : ObservableValidator
    {
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required]
        [EmailAddress]
        private string? _eMail;
    }
}