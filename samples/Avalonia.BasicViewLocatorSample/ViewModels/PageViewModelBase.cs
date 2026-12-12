namespace Avalonia.BasicViewLocatorSample.ViewModels
{
    /// <summary>
    /// Base class for pages that can be navigated through the wizard.
    /// </summary>
    public abstract class PageViewModelBase : ViewModelBase
    {
        public abstract bool CanNavigateNext { get; protected set; }

        public abstract bool CanNavigatePrevious { get; protected set; }
    }
}