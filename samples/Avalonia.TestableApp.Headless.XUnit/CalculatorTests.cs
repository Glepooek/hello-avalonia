using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.TestableApp.ViewModels;
using Avalonia.TestableApp.Views;
using Xunit;

namespace Avalonia.TestableApp.Headless.XUnit;

public class CalculatorTests
{
    [AvaloniaFact]
    public void Should_Add_Numbers()
    {
        var window = new MainWindow
        {
            DataContext = new MainWindowViewModel()
        };

        window.Show();

        // Type into the first operand by simulating keyboard input.
        window.FirstOperandInput.Focus();
        window.KeyTextInput("10");

        // Or write directly to the control's text.
        window.SecondOperandInput.Text = "20";

        // Raise a click on the button through the keyboard.
        window.AddButton.Focus();
        window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);

        Assert.Equal("30", window.ResultBox.Text);
    }

    [AvaloniaFact]
    public void Cannot_Divide_By_Zero()
    {
        var window = new MainWindow
        {
            DataContext = new MainWindowViewModel()
        };

        window.Show();

        window.SecondOperandInput.Text = "10";
        window.SecondOperandInput.Text = "0";

        window.DivideButton.Focus();
        window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);

        Assert.Equal("不能除以零！", window.ResultBox.Text);
    }
}