using Library_Management_System.Models;

namespace Library_Management_System.Repositories.Interfaces
{
    public interface IRoleRepository : IRepository<Role>
    {
        Task<Role?> GetRoleWithPermissionsAsync(string roleName);
    }
}
