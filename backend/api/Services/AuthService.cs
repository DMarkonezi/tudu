namespace api.Services
{
    using System;
    using System.Threading.Tasks;
    using api.DTOs.Auth;
    using api.Exceptions;
    using api.Models;
    using api.Repositories;

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            // Validacija
            if (string.IsNullOrWhiteSpace(request.Username))
                throw new BadRequestException("Username is required");

            if (string.IsNullOrWhiteSpace(request.Email))
                throw new BadRequestException("Email is required");

            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
                throw new BadRequestException("Password must be at least 6 characters");

            var existingUser = await _userRepository.GetByUsernameAsync(request.Username);
            if (existingUser != null)
                throw new BadRequestException("Username already exists");

            var existingEmail = await _userRepository.GetByEmailAsync(request.Email);
            if (existingEmail != null)
                throw new BadRequestException("Email already exists");

            // Kreiraj novog korisnika
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Username = request.Username,
                Password = request.Password
            };

            await _userRepository.AddAsync(user);

            return new AuthResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Username = user.Username,
                Token = GenerateToken(user)
            };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
                throw new BadRequestException("Username is required");

            if (string.IsNullOrWhiteSpace(request.Password))
                throw new BadRequestException("Password is required");

            // Pronađi korisnika
            var user = await _userRepository.GetByUsernameAsync(request.Username);
            if (user == null)
                throw new UnauthorizedException("Invalid credentials");

            // Proveri lozinku (TODO: Hash password!)
            if (user.Password != request.Password)
                throw new UnauthorizedException("Invalid credentials");

            return new AuthResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Username = user.Username,
                Token = GenerateToken(user)
            };
        }

        private string GenerateToken(User user)
        {
            return $"token-{user.Id}-{Guid.NewGuid()}";
        }
    }
}
