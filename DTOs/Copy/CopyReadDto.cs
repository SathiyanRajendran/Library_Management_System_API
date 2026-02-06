namespace Library_Management_System.DTOs.Copy
{
    public class CopyReadDto
    {
        public int Id { get; set; }
        public string Barcode { get; set; }
        public string Status { get; set; }     // enum → string
        public string BookTitle { get; set; }
    }
}
