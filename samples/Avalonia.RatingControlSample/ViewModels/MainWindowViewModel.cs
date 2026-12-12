using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia.RatingControlSample.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        /// <summary>
        /// Gets or sets the number of stars. The default value is 6.
        /// </summary>
        [ObservableProperty]
        private int _numberOfStars = 6;

        /// <summary>
        /// Gets or sets the current rating value. The initial value is 2 and it must be between 0 and 5.
        /// </summary>
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Range(0, 5)]
        private int _ratingValue = 2;
    }
}