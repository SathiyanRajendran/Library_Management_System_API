using AutoMapper;
using FluentValidation;
using Library_Management_System.DTOs.Auth;
using Library_Management_System.Models;
using Library_Management_System.Repositories.Interfaces;
using Library_Management_System.Services.Interfaces;

namespace Library_Management_System.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<User> _userRepo;
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;
        private readonly IValidator<LoginRequestDto> _validator;
        private readonly IPasswordHasher _passwordHasher;

        public AuthService(IRepository<User> userRepo, IMapper mapper, ITokenService tokenService, 
            IValidator<LoginRequestDto> validator, IPasswordHasher passwordHasher)
        {
            _userRepo = userRepo;
            _mapper = mapper;
            _tokenService = tokenService;
            _validator = validator;
            _passwordHasher = passwordHasher;
        }
        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
        {
            //Validate Input(Explicit)
            await _validator.ValidateAndThrowAsync(dto);

            //Fetch User
            var user = await _userRepo.FindAsync(u => u.UserName == dto.UserName && u.IsActive);

            if (user == null) 
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            //Password Verification
            if(!_passwordHasher.Verify(dto.Password, user.PasswordHash))         
                throw new UnauthorizedAccessException("Invalid credentials");
            

            //Generate Token
            var token = _tokenService.GenerateTokenAsync(user);

            //Map Response
            var response = _mapper.Map<LoginResponseDto>(user);
            response.AccessToken = await token;
            response.ExpiresAt = DateTime.UtcNow.AddMinutes(30);

            return response;

        }
    }
}
