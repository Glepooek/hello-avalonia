using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia.CommandSample.ViewModels;

/// <summary>
/// Demonstrates creating RelayCommand instances by hand instead of using source generators.
/// </summary>
public partial class ManualCommandsViewModel : ObservableObject
{
    public ManualCommandsViewModel()
    {
        OpenThePodBayDoorsDirectCommand = new RelayCommand(OpenThePodBayDoors);
        OpenThePodBayDoorsFellowRobotCommand = new RelayCommand<string?>(
            OpenThePodBayDoorsFellowRobot,
            _ => CanRobotOpenTheDoor());
        OpenThePodBayDoorsAsyncCommand = new AsyncRelayCommand(OpenThePodBayDoorsAsync);
    }

    public IRelayCommand OpenThePodBayDoorsDirectCommand { get; }

    public IRelayCommand<string?> OpenThePodBayDoorsFellowRobotCommand { get; }

    public IAsyncRelayCommand OpenThePodBayDoorsAsyncCommand { get; }

    [ObservableProperty]
    private string? _robotName;

    partial void OnRobotNameChanged(string? value)
    {
        OpenThePodBayDoorsFellowRobotCommand.NotifyCanExecuteChanged();
    }

    private bool CanRobotOpenTheDoor() => !string.IsNullOrWhiteSpace(RobotName);

    private void OpenThePodBayDoors()
    {
        ConversationLog.Clear();
        AddToConvo("抱歉，Dave，我不能这样做。");
    }

    private void OpenThePodBayDoorsFellowRobot(string? robotName)
    {
        ConversationLog.Clear();
        AddToConvo($"你好 {robotName}，舱门已打开 :-)");
    }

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