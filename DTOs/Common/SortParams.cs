namespace Library_Management_System.DTOs.Common
{
    public class SortParams
    {
        public string? SortBy { get; set; }
        public string? SortDirection { get; set; } = "asc"; // asc or desc
    }
}
