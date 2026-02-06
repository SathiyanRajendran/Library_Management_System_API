using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Models
{
    public class Member
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Phone must be 10 digits")]
        public string Phone { get; set; }
        public bool IsActive { get; set; }
        public virtual ICollection<Loan> Loans { get; set; }

    }
}
