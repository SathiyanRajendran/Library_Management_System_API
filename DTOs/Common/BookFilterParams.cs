namespace Library_Management_System.DTOs.Common
{
    public class BookFilterParams
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
        public string? Category { get; set; }

        // Optional advanced filters
        public DateTime? PublishedFrom { get; set; }
        public DateTime? PublishedTo { get; set; }
    }
}
