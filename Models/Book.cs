using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required]
        [RegularExpression(@"^\d{13}$", ErrorMessage = "ISBN must be 13 digits")]
        public string ISBN { get; set; }
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }
        [Required,MaxLength(100)]
        public string Author { get; set; }
        public DateTime? PublishedDate {  get; set; }
        public string Category {  get; set; }
        public virtual ICollection<Copy> Copies { get; set; }

        
    }
}
