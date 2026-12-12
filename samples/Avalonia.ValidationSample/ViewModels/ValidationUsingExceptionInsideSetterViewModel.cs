using System;

namespace Avalonia.ValidationSample.ViewModels
{
    /// <summary>
    /// Validation by throwing an exception inside the property setter.
    /// </summary>
    public class ValidationUsingExceptionInsideSetterViewModel : ViewModelBase
    {
        private string? _eMail;

        public string? EMail
        {
            get => _eMail;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException(nameof(EMail), "此字段为必填项");
                }

                if (!value.Contains('@'))
                {
                    throw new ArgumentException("请输入有效的电子邮件地址", nameof(EMail));
                }

                SetProperty(ref _eMail, value);
            }
        }
    }
}