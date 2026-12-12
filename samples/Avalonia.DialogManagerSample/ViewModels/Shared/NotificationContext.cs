using Avalonia.Controls.Notifications;
using Avalonia.DialogManagerSample.Services;

namespace Avalonia.DialogManagerSample.ViewModels.Shared;

/// <summary>
/// This class is a helper for any view model that wants to send notifications to the UI.
/// </summary>
public class NotificationContext : IDialogParticipant
{
    /// <summary>
    /// Shows an information notification.
    /// </summary>
    /// <param name="title">The title to display.</param>
    /// <param name="message">The message to display.</param>
    public void ShowInfo(string title, string message)
    {
        this.ShowNotificationMessage(title, message);
    }

    /// <summary>
    /// Shows an error notification.
    /// </summary>
    /// <param name="title">The title to display.</param>
    /// <param name="message">The message to display.</param>
    public void ShowError(string title, string message)
    {
        this.ShowNotificationMessage(title, message, NotificationType.Error);
    }
}