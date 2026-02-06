using Library_Management_System.Models;
using Library_Management_System.Repositories.Interfaces;

namespace Library_Management_System.UOW.Interaces
{
    public interface IUnitOfWork
    {
        IRepository<Book> Books { get; }

        IRoleRepository Roles { get; }
        Task SaveChangesAsync();
    }
}
