using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.DialogManagerSample.Services;
using Avalonia.DialogManagerSample.ViewModels.Shared;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia.DialogManagerSample.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase, IDialogParticipant
    {
        /// <summary>
        /// Gets the list of results shown in the window.
        /// </summary>
        public ObservableCollection<string> Results { get; } = ["程序已启动，等待输入。"];

        /// <summary>
        /// A command used to select some files.
        /// </summary>
        [RelayCommand]
        private async Task SelectFilesAsync()
        {
            var results = await this.OpenFileDialogAsync("选择一些文件");

            if (results is null)
                return;

            foreach (var result in results)
            {
                Results.Insert(0, $"已添加文件：{result}");
            }
        }

        /// <summary>
        /// Gets a command that asks the user for their username.
        /// </summary>
        /// <remarks>
        /// The current username is used as the default value of the input field.
        /// </remarks>
        [RelayCommand]
        private async Task AskForUsernameAsync()
        {
            // Set up the dialog view model.
            var dialogViewModel = new InputDialogViewModel("请输入你的名字：", Environment.UserName);
            var userName = await this.ShowDialogWindow<string?>("问题", dialogViewModel);

            Results.Add(
                string.IsNullOrEmpty(userName)
                    ? "对话框已取消。"
                    : $"用户“{userName}”输入了名字。");
        }

        /// <summary>
        /// Gets a context that can send notifications.
        /// </summary>
        public NotificationContext NotificationContext { get; } = new NotificationContext();

        /// <summary>
        /// Gets a command that shows an information notification.
        /// </summary>
        [RelayCommand]
        private void ShowInformation()
        {
            NotificationContext.ShowInfo("信息", "这是一条信息。");
        }

        /// <summary>
        /// Gets a command that shows an error notification.
        /// </summary>
        [RelayCommand]
        private void ShowError()
        {
            NotificationContext.ShowError("错误", "出了点问题。:-(");
        }
    }
}