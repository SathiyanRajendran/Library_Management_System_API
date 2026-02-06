using Library_Management_System.Models;

namespace Library_Management_System.Services.Interfaces
{
    public interface ITokenService
    {
        Task<string> GenerateTokenAsync(User user);
    }
}
