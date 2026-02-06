namespace Library_Management_System.DTOs.Common
{
    public class PaginationParams
    {
        private const int MaxPageSize = 50;

        public int PageNumber { get; set; } = 1; //Property 1

        private int _pageSize = 10;
        public int PageSize  //Property 2
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }
    }
}
