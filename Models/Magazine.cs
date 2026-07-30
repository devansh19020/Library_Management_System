namespace LibraryManagementSystem.Models
{
    public class Magazine
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Author { get; set; } = "";

        public string Category { get; set; } = "";

        public string Date { get; set; } = "";

        public bool IsBorrowed { get; set; }
    }
}