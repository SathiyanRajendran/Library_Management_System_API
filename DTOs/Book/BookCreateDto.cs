namespace Library_Management_System.DTOs.Book
{
    public class BookCreateDto
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public DateTime? PublishedDate { get; set; }
    }
}
