using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.BasicViewLocatorSample.ViewModels;

namespace Avalonia.BasicViewLocatorSample
{
    /// <summary>
    /// Maps a ViewModel type to the View with the same name in the Views namespace.
    /// </summary>
    public class ViewLocator : IDataTemplate
    {
        public Control Build(object? data)
        {
            if (data is null)
            {
                return new TextBlock { Text = "数据为 null" };
            }

            // FirstPageViewModel -> FirstPageView
            var name = data.GetType().FullName!.Replace("ViewModel", "View");
            var type = Type.GetType(name);

            if (type is not null)
            {
                return (Control)Activator.CreateInstance(type)!;
            }

            return new TextBlock { Text = "未找到视图：" + name };
        }

        public bool Match(object? data)
        {
            return data is ViewModelBase;
        }
    }
}