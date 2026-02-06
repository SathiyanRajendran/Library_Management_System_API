using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Models
{
    public class Loan: IValidatableObject
    {
        public int Id { get; set; }
        [Required]
        public int CopyId { get; set; }
        public virtual Copy Copy { get; set; }
        [Required]
        public int MemberId { get; set; }
        public virtual Member Member { get; set; }
        [Required]
        public DateTime BorrowDate { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DueDate <= BorrowDate)
            {
                yield return new ValidationResult(
                    "Due date must be later than borrow date",
                    new[] { nameof(DueDate) }
                );
            }
            if (ReturnDate.HasValue && ReturnDate < BorrowDate)
            {
                yield return new ValidationResult(
                    "Return date cannot be earlier than borrow date",
                    new[] { nameof(ReturnDate) }
                );
            }
        }
    }
}
