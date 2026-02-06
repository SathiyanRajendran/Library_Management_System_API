using Library_Management_System.DataContext;
using Library_Management_System.Models;
using Library_Management_System.Repositories.Implementations;
using Library_Management_System.Repositories.Interfaces;
using Library_Management_System.UOW.Interaces;

namespace Library_Management_System.UOW.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LibraryDbContext _context;
        public IRepository<Book> Books { get; }
        public IRoleRepository Roles { get; }

        public UnitOfWork(LibraryDbContext context)
        {
           _context = context;
            Books = new Repository<Book>(context);
            Roles = new RoleRepository(context);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public void Dispose()
        => _context.Dispose();
    }
}
