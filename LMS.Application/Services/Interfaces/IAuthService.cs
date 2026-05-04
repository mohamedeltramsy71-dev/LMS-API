using LMS.Application.DTOs.Auth;

namespace LMS.Application.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterStudentAsync(RegisterDto dto);
    Task<AuthResponseDto> RegisterInstructorAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginStudentAsync(LoginDto dto);
    Task<AuthResponseDto> LoginInstructorAsync(LoginDto dto);
}