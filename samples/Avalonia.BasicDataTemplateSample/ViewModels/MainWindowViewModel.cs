using System.Collections.Generic;
using Avalonia.BasicDataTemplateSample.Models;

namespace Avalonia.BasicDataTemplateSample.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        /// <summary>
        /// A list of Person objects; it can contain Student and Teacher items as well.
        /// </summary>
        public List<Person> People { get; } =
        [
            new Teacher
            {
                FirstName = "建国",
                LastName = "王",
                Age = 55,
                Sex = Sex.Male,
                Subject = "数学",
            },
            new Student
            {
                FirstName = "小明",
                LastName = "李",
                Age = 17,
                Sex = Sex.Male,
                Grade = 12,
            },
            new Student
            {
                FirstName = "小美",
                LastName = "张",
                Age = 12,
                Sex = Sex.Female,
                Grade = 6,
            },
        ];
    }
}