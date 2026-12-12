using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia.BasicViewLocatorSample.ViewModels
{
    public partial class SecondPageViewModel : PageViewModelBase
    {
        [ObservableProperty]
        private string? _mailAddress;

        [ObservableProperty]
        private string? _password;

        private bool _canNavigateNext;

        public override bool CanNavigateNext
        {
            get => _canNavigateNext;
            protected set => SetProperty(ref _canNavigateNext, value);
        }

        public override bool CanNavigatePrevious
        {
            get => true;
            protected set => throw new NotSupportedException();
        }

        partial void OnMailAddressChanged(string? value)
        {
            UpdateCanNavigateNext();
        }

        partial void OnPasswordChanged(string? value)
        {
            UpdateCanNavigateNext();
        }

        private void UpdateCanNavigateNext()
        {
            CanNavigateNext =
                !string.IsNullOrEmpty(MailAddress)
                && MailAddress.Contains('@')
                && !string.IsNullOrEmpty(Password);
        }
    }
}