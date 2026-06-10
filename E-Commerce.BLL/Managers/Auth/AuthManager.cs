using FluentValidation;
using Microsoft.AspNetCore.Identity;
using E_Commerce.Common;
using E_Commerce.DAL;

namespace E_Commerce.BLL
{
    public class AuthManager : IAuthManager
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly JwtHelper _jwtHelper;

        private readonly IValidator<RegisterRequestDto> _registerValidator;
        private readonly IValidator<LoginRequestDto> _loginValidator;

        public AuthManager(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            JwtHelper jwtHelper,
            IValidator<RegisterRequestDto> registerValidator,
            IValidator<LoginRequestDto> loginValidator)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtHelper = jwtHelper;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
        }

        public async Task<GeneralResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto registerRequestDto)
        {
            var validationResult = await _registerValidator
                    .ValidateAsync(registerRequestDto);

            if (!validationResult.IsValid)
            {
                return GeneralResult<AuthResponseDto>.Fail(validationResult.errors());
            }

            var existingUser = await _userManager.FindByEmailAsync(registerRequestDto.Email);

            if (existingUser != null)
            {
                return GeneralResult<AuthResponseDto>.Fail("Email already exists");
            }

            var user = new ApplicationUser
            {
                UserName = registerRequestDto.Email,
                Email = registerRequestDto.Email,

                FirstName = registerRequestDto.FirstName,
                LastName = registerRequestDto.LastName
            };

            var createResult = await _userManager.CreateAsync(user, registerRequestDto.Password);

            if (!createResult.Succeeded)
            {
                var errors = createResult.Errors
                    .GroupBy(e => e.Code)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => new Errors
                        {
                            Code = x.Code,
                            Description = x.Description
                        }).ToList()
                    );

                return GeneralResult<AuthResponseDto>.Fail(errors);
            }

            await _userManager.AddToRoleAsync(user, "User");

            var roles = await _userManager.GetRolesAsync(user);

            var authResponse = _jwtHelper.GenerateToken(user, roles);

            return GeneralResult<AuthResponseDto>.SuccessResult(authResponse, "Registration successful.");
        
        }


        public async Task<GeneralResult<AuthResponseDto>> LoginAsync(LoginRequestDto loginRequestDto)
        {
            var validationResult = await _loginValidator.ValidateAsync(loginRequestDto);

            if (!validationResult.IsValid)
            {
                return GeneralResult<AuthResponseDto>.Fail(validationResult.errors());
            }

            var user = await _userManager.FindByEmailAsync(loginRequestDto.Email);

            if (user == null)
            {
                return GeneralResult<AuthResponseDto>.Fail("Invalid Email or Password");
            }

            var isValidPassword = await _userManager.CheckPasswordAsync(user, loginRequestDto.Password);

            if (!isValidPassword)
            {
                return GeneralResult<AuthResponseDto>
                    .Fail("Invalid Email or Password");
            }

            var roles = await _userManager.GetRolesAsync(user);

            var authResponse = _jwtHelper.GenerateToken(user, roles);

            return GeneralResult<AuthResponseDto>
                .SuccessResult(authResponse, "Login successful.");

        }

    }
}