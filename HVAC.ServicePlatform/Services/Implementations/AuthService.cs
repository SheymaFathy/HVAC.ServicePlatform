using HVAC.ServicePlatform.Entities;
using HVAC.ServicePlatform.Enums;
using HVAC.ServicePlatform.Repositories.Interfaces;
using HVAC.ServicePlatform.Services.Interfaces;

namespace HVAC.ServicePlatform.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IGenericRepository<User> _userRepo;
        private readonly IPasswordService _passwordService;
        private readonly IJwtService _jwtService;

        public AuthService(
            IGenericRepository<User> userRepo,
            IPasswordService passwordService,
            IJwtService jwtService)
        {
            _userRepo = userRepo;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        public async Task<string> LoginAsync(string email, string password)
        {
            var user = (await _userRepo.FindAsync(u => u.Email == email))
                .FirstOrDefault();

            if (user == null)
                throw new Exception("Invalid email or password");

            if (!_passwordService.VerifyPassword(password, user.PasswordHash))
                throw new Exception("Invalid email or password");

            // 🔑 هنا المهم
            return _jwtService.GenerateToken(user);
        }

        public async Task<User> RegisterCustomerAsync(
            string name,
            string email,
            string phone,
            string password)
        {
            var existingUser = (await _userRepo.FindAsync(u => u.Email == email))
                .FirstOrDefault();

            if (existingUser != null)
                throw new Exception("Email already exists");

            var user = new User
            {
                Name = name,
                Email = email,
                Phone = phone,
                PasswordHash = _passwordService.HashPassword(password),
                Role = UserRole.Customer
            };

            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();

            return user;
        }
    }
}
