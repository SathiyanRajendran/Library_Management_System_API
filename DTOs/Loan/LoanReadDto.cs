namespace Library_Management_System.DTOs.Loan
{
    public class LoanReadDto
    {
        public int Id { get; set; }
        public string MemberName { get; set; }
        public string BookTitle { get; set; }
        public string Barcode { get; set; }

        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
