using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Models
{
    [Index(nameof(Barcode), IsUnique = true)]
    public class Copy
    {
        public int Id { get; set; }

        [Required]
        // Foreign key
        public int BookId { get; set; }
        // Navigation property
        public virtual Book Book { get; set; }
        [Required]
        [MaxLength(50)]
        public string Barcode { get; set; }
        public Status Status { get; set; }
        public virtual ICollection<Loan> Loans { get; set; }
        
    }
    public enum Status
    {
        Available,
        Loaned,
        Lost
    }
}
