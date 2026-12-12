using System;
using Avalonia.IDataTemplateSample.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia.IDataTemplateSample.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        /// <summary>
        /// Gets or sets the selected shape type.
        /// </summary>
        [ObservableProperty]
        private ShapeType _selectedShape = ShapeType.RedCircle;

        /// <summary>
        /// Gets all available shape types.
        /// </summary>
        public ShapeType[] AvailableShapes { get; } = Enum.GetValues<ShapeType>();
    }
}