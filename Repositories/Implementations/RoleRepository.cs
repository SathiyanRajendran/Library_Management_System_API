using Library_Management_System.DataContext;
using Library_Management_System.Models;
using Library_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.Repositories.Implementations
{
    public class RoleRepository : Repository<Role>,IRoleRepository
    {
        private readonly LibraryDbContext _context;
        public RoleRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Role?> GetRoleWithPermissionsAsync(string roleName)
        {
            return await _context.Roles
                .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
                .FirstOrDefaultAsync(r => r.Name == roleName);
        }
    }
}
