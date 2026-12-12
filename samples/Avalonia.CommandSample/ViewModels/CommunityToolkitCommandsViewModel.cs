using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia.CommandSample.ViewModels;

/// <summary>
/// Demonstrates creating RelayCommand instances with the CommunityToolkit source generator.
/// </summary>
public partial class CommunityToolkitCommandsViewModel : ObservableObject
{
    [RelayCommand]
    private void OpenThePodBayDoorsDirect()
    {
        ConversationLog.Clear();
        AddToConvo("抱歉，Dave，我不能这样做。");
    }

    [RelayCommand(CanExecute = nameof(CanRobotOpenTheDoor))]
    private void OpenThePodBayDoorsFellowRobot(string? robotName)
    {
        ConversationLog.Clear();
        AddToConvo($"你好 {robotName}，舱门已打开 :-)");
    }

    private bool CanRobotOpenTheDoor() => !string.IsNullOrWhiteSpace(RobotName);

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OpenThePodBayDoorsFellowRobotCommand))]
    private string? _robotName;

    [RelayCommand]
    private async Task OpenThePodBayDoorsAsync()
    {
        ConversationLog.Clear();
        AddToConvo("准备打开舱门...");
        await Task.Delay(1000);

        AddToConvo("正在给气闸减压...");
        await Task.Delay(2000);

        AddToConvo("正在收回防爆门...");
        await Task.Delay(2000);

        AddToConvo("舱门已向太空打开！");
    }

    public ObservableCollection<string> ConversationLog { get; } = new();

    private void AddToConvo(string content)
    {
        ConversationLog.Add(content);
    }
}