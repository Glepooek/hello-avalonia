using Avalonia.Appium.Common;
using Xunit;

namespace Avalonia.TestableApp.Appium;

public class CalculatorTests
{
    private const string App = "Avalonia.TestableApp";

    [AppiumFact(App)]
    public void Should_Add_Numbers()
    {
        using var app = new AppSession(App);

        // Controls are found by their AutomationId.
        var firstOperandInput = app.ById("FirstOperandInput");
        var secondOperandInput = app.ById("SecondOperandInput");
        var addButton = app.ById("AddButton");

        firstOperandInput.Clear();
        app.TypeInto(firstOperandInput, "10");
        secondOperandInput.Clear();
        app.TypeInto(secondOperandInput, "20");

        addButton.Click();

        Assert.Equal("30", app.ById("ResultBox").Text);
    }

    [AppiumFact(App)]
    public void Cannot_Divide_By_Zero()
    {
        using var app = new AppSession(App);

        var firstOperandInput = app.ById("FirstOperandInput");
        var secondOperandInput = app.ById("SecondOperandInput");
        var divideButton = app.ById("DivideButton");

        firstOperandInput.Clear();
        app.TypeInto(firstOperandInput, "10");
        secondOperandInput.Clear();
        app.TypeInto(secondOperandInput, "0");

        divideButton.Click();

        Assert.Equal("不能除以零！", app.ById("ResultBox").Text);
    }
}