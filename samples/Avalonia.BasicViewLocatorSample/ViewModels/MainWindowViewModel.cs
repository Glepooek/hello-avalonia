using System;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia.BasicViewLocatorSample.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly PageViewModelBase[] _pages =
        [
            new FirstPageViewModel(),
            new SecondPageViewModel(),
            new ThirdPageViewModel(),
        ];

        [ObservableProperty]
        private PageViewModelBase _currentPage;

        public MainWindowViewModel()
        {
            CurrentPage = _pages[0];
        }

        private bool CanNavigateNext => CurrentPage.CanNavigateNext;

        private bool CanNavigatePrevious => CurrentPage.CanNavigatePrevious;

        [RelayCommand(CanExecute = nameof(CanNavigateNext))]
        private void NavigateNext()
        {
            var index = Array.IndexOf(_pages, CurrentPage) + 1;
            if (index < _pages.Length)
            {
                CurrentPage = _pages[index];
            }
        }

        [RelayCommand(CanExecute = nameof(CanNavigatePrevious))]
        private void NavigatePrevious()
        {
            var index = Array.IndexOf(_pages, CurrentPage) - 1;
            if (index >= 0)
            {
                CurrentPage = _pages[index];
            }
        }

        partial void OnCurrentPageChanged(PageViewModelBase? oldValue, PageViewModelBase newValue)
        {
            if (oldValue is not null)
            {
                oldValue.PropertyChanged -= OnCurrentPagePropertyChanged;
            }

            newValue.PropertyChanged += OnCurrentPagePropertyChanged;
            NavigateNextCommand.NotifyCanExecuteChanged();
            NavigatePreviousCommand.NotifyCanExecuteChanged();
        }

        private void OnCurrentPagePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(PageViewModelBase.CanNavigateNext)
                or nameof(PageViewModelBase.CanNavigatePrevious))
            {
                NavigateNextCommand.NotifyCanExecuteChanged();
                NavigatePreviousCommand.NotifyCanExecuteChanged();
            }
        }
    }
}