namespace Avalonia.BasicDataTemplateSample.Models
{
    public class Person
    {
        public string? FirstName { get; init; }

        public string? LastName { get; init; }

        public int Age { get; init; }

        public Sex Sex { get; init; }

        public string SexText => Sex switch
        {
            Sex.Female => "女",
            Sex.Male => "男",
            _ => "其他",
        };

        // The default data template shows whatever ToString() returns when no template matches.
        public override string ToString()
        {
            return $"{LastName}{FirstName}（{Age} 岁，{SexText}）";
        }
    }
}