namespace Avalonia.FuncDataTemplateSample.Models
{
    public class Person
    {
        public string? FirstName { get; init; }

        public string? LastName { get; init; }

        public Sex Sex { get; init; }

        public string SexText => Sex switch
        {
            Sex.Female => "女",
            Sex.Male => "男",
            _ => "其他",
        };

        // Override ToString() so the default text representation is readable.
        public override string ToString()
        {
            return $"{LastName}{FirstName}";
        }
    }
}