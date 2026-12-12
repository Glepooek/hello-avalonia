using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia.CalendarDatePickerEx.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    /// <summary>
    /// Gets or sets the selected date.
    /// </summary>
    [ObservableProperty]
    private DateTime? _selectedDate;
}