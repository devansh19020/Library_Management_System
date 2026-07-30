namespace LibraryManagementSystem.Models
{
    public class UserAnalytics
    {
        public int TotalBooksBorrowed { get; set; }

        public int TotalMagazinesBorrowed { get; set; }

        public int TotalNewspapersRead { get; set; }

        public Dictionary<string, int> BookGenres { get; set; }
            = new Dictionary<string, int>();

        public Dictionary<string, int> MagazinePreferences { get; set; }
            = new Dictionary<string, int>();
    }
}