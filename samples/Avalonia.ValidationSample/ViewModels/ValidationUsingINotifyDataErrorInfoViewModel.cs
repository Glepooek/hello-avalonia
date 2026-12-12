using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia.ValidationSample.ViewModels
{
    /// <summary>
    /// Validation implemented manually through INotifyDataErrorInfo.
    /// </summary>
    public partial class ValidationUsingINotifyDataErrorInfoViewModel : ViewModelBase, INotifyDataErrorInfo
    {
        private readonly Dictionary<string, List<ValidationResult>> _errors = new();

        public ValidationUsingINotifyDataErrorInfoViewModel()
        {
            ValidateEMail();
        }

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public bool HasErrors => _errors.Count > 0;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                return _errors.Values.SelectMany(errors => errors);
            }

            return _errors.TryGetValue(propertyName, out var result)
                ? result
                : Array.Empty<ValidationResult>();
        }

        protected void ClearErrors(string? propertyName = null)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                _errors.Clear();
            }
            else
            {
                _errors.Remove(propertyName);
            }

            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
            OnPropertyChanged(nameof(HasErrors));
        }

        protected void AddError(string propertyName, string errorMessage)
        {
            if (!_errors.TryGetValue(propertyName, out var propertyErrors))
            {
                propertyErrors = new List<ValidationResult>();
                _errors.Add(propertyName, propertyErrors);
            }

            propertyErrors.Add(new ValidationResult(errorMessage));

            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
            OnPropertyChanged(nameof(HasErrors));
        }

        [ObservableProperty]
        private string? _eMail;

        partial void OnEMailChanged(string? value)
        {
            ValidateEMail();
        }

        private void ValidateEMail()
        {
            ClearErrors(nameof(EMail));

            if (string.IsNullOrEmpty(EMail))
            {
                AddError(nameof(EMail), "此字段为必填项");
            }

            if (EMail is null || !EMail.Contains('@'))
            {
                AddError(nameof(EMail), "请包含 @ 符号");
            }
        }
    }
}