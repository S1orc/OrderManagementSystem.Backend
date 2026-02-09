using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OrderManagementSystem.Business.Dtos;
using OrderManagementSystem.Data.Entities;
using OrderManagementSystem.Data.Enums;
using OrderManagementSystem.Data.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OrderManagementSystem.Business.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<UserDto> RegisterAsync(CreateUserDto createUserDto);
        Task<UserDto> GetCurrentUserAsync(Guid userId);
    }

    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public AuthService(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {

            var user = await _unitOfWork.Users.GetByEmailAsync(loginDto.Email);
            if (user == null)
                throw new UnauthorizedAccessException("Неверный email или пароль");


            if (user.PasswordHash != HashPassword(loginDto.Password))
                throw new UnauthorizedAccessException("Неверный email или пароль");

            var token = GenerateJwtToken(user);
            var userDto = _mapper.Map<UserDto>(user);

            return new AuthResponseDto { Token = token, User = userDto };
        }

        public async Task<UserDto> RegisterAsync(CreateUserDto createUserDto)
        {

            var existingUser = await _unitOfWork.Users.GetByEmailAsync(createUserDto.Email);
            if (existingUser != null)
                throw new InvalidOperationException("Пользователь с таким email уже существует");


            if (!Enum.IsDefined(typeof(UserRole), createUserDto.Role))
                throw new ArgumentException("Недопустимая роль пользователя");


            if (createUserDto.Role == UserRole.Customer && !createUserDto.CustomerId.HasValue)
                throw new ArgumentException(
                    "Заказчик должен быть привязан к пользователю с ролью 'Customer'");

            if (createUserDto.Role == UserRole.Manager && createUserDto.CustomerId.HasValue)
                throw new ArgumentException(
                    "Менеджер не должен быть привязан к заказчику");

            var user = _mapper.Map<AppUser>(createUserDto);
            user.PasswordHash = HashPassword(createUserDto.Password);

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> GetCurrentUserAsync(Guid userId)
        {

            var user = await _unitOfWork.Users.GetUserWithCustomerAsync(userId);
            return _mapper.Map<UserDto>(user);
        }

        private string HashPassword(string password)
        {

            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private string GenerateJwtToken(AppUser user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Secret"]);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            if (user.CustomerId.HasValue)
            {
                claims.Add(new Claim("CustomerId", user.CustomerId.Value.ToString()));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpiryMinutes"] ?? "60")),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            Console.WriteLine("JWT SECRET USED:");
            Console.WriteLine(jwtSettings["Secret"]);

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}