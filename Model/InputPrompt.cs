namespace PIWebExtractLib.Model
{
    public class InputPrompt
    {
        public string? AuthorName { get; set; }
        public string? University { get; set; }
        public string? Affiliation { get; set; }

        public InputPrompt() { }

        public InputPrompt(string? authorName, string? university, string? affiliation)
        {
            AuthorName = authorName;
            University = university;
            Affiliation = affiliation;
        }
    }
}
