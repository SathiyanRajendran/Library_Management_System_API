using Library_Management_System.DTOs.Auth;

namespace Library_Management_System.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
    }

}
