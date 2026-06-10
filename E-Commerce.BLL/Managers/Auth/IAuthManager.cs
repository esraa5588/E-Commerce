using E_Commerce.Common;

namespace E_Commerce.BLL
{
    public interface IAuthManager
    {
        Task<GeneralResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto registerRequestDto);
        Task<GeneralResult<AuthResponseDto>> LoginAsync(LoginRequestDto loginRequestDto);
    }
}
