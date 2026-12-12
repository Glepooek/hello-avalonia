using System;

namespace Avalonia.BasicViewLocatorSample.ViewModels
{
    public class FirstPageViewModel : PageViewModelBase
    {
        public string Title => "欢迎使用向导示例。";

        public string Message => "点击“下一步”开始注册。";

        public override bool CanNavigateNext
        {
            get => true;
            protected set => throw new NotSupportedException();
        }

        public override bool CanNavigatePrevious
        {
            get => false;
            protected set => throw new NotSupportedException();
        }
    }
}