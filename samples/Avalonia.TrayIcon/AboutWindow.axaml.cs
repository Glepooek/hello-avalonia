using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Avalonia.TrayIcon
{
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();
        }

        public void SetActivationMode(ActivationMode mode)
        {
            lblActivationMode.Content = mode switch
            {
                ActivationMode.Click => "通过点击托盘图标激活",
                ActivationMode.MenuItem => "通过选择菜单项激活",
                _ => "未知激活方式",
            };
        }

        private void cmdClose_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}