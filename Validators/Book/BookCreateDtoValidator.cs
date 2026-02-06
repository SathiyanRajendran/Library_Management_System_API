using FluentValidation;
using Library_Management_System.DTOs.Book;

namespace Library_Management_System.Validators.Book
{
    public class BookCreateDtoValidator:AbstractValidator<BookCreateDto>
    {
        public BookCreateDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Author)
                .NotEmpty();

            RuleFor(x => x.ISBN)
                .Matches(@"^\d{13}$")
                .WithMessage("ISBN must be 13 digits");
        }
    }
}
