using System.Collections.Generic;
using Avalonia.FuncDataTemplateSample.Models;

namespace Avalonia.FuncDataTemplateSample.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        public List<Person> People { get; } =
        [
            new Person
            {
                FirstName = "建国",
                LastName = "王",
                Sex = Sex.Male,
            },
            new Person
            {
                FirstName = "小明",
                LastName = "李",
                Sex = Sex.Male,
            },
            new Person
            {
                FirstName = "小美",
                LastName = "张",
                Sex = Sex.Female,
            },
        ];
    }
}