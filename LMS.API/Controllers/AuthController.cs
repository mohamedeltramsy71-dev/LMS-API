using LMS.Application.DTOs.Auth;
using LMS.Application.Interfaces;
using LMS.Application.Services.Interfaces;
using LMS.Domain.Entities;
using LMS.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ITokenService _tokenService;
    private readonly LmsDbContext _context;

    public AuthController(
        IAuthService authService,
        ITokenService tokenService,
        LmsDbContext context)
    {
        _authService = authService;
        _tokenService = tokenService;
        _context = context;
    }

    [HttpPost("register/student")]
    public async Task<IActionResult> RegisterStudent([FromBody] RegisterDto dto)
    {
        var result = await _authService.RegisterStudentAsync(dto);
        await SaveRefreshToken(result.RefreshToken,
            await GetStudentId(dto.Email), "Student");
        return Ok(result);
    }

    [HttpPost("register/instructor")]
    public async Task<IActionResult> RegisterInstructor([FromBody] RegisterDto dto)
    {
        var result = await _authService.RegisterInstructorAsync(dto);
        await SaveRefreshToken(result.RefreshToken,
            await GetInstructorId(dto.Email), "Instructor");
        return Ok(result);
    }

    [HttpPost("register/admin")]
    public async Task<IActionResult> RegisterAdmin([FromBody] RegisterDto dto)
    {
        var existing = await _context.Admins
            .FirstOrDefaultAsync(a => a.Email == dto.Email);

        if (existing is not null)
            return BadRequest(new { message = "Email already registered" });

        var admin = new Admin
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
        };

        var hasher = new PasswordHasher<Admin>();
        admin.PasswordHash = hasher.HashPassword(admin, dto.Password);

        await _context.Admins.AddAsync(admin);
        await _context.SaveChangesAsync();

        var token = _tokenService.GenerateToken(
            admin.Id, admin.Email,
            $"{admin.FirstName} {admin.LastName}", "Admin");
        var refreshToken = _tokenService.GenerateRefreshToken();

        await SaveRefreshToken(refreshToken, admin.Id, "Admin");

        return Ok(new AuthResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            Email = admin.Email,
            FullName = $"{admin.FirstName} {admin.LastName}",
            Role = "Admin",
            Expiry = DateTime.UtcNow.AddMinutes(15)
        });
    }

    [HttpPost("login/student")]
    public async Task<IActionResult> LoginStudent([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginStudentAsync(dto);
        await SaveRefreshToken(result.RefreshToken,
            await GetStudentId(dto.Email), "Student");
        return Ok(result);
    }

    [HttpPost("login/instructor")]
    public async Task<IActionResult> LoginInstructor([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginInstructorAsync(dto);
        await SaveRefreshToken(result.RefreshToken,
            await GetInstructorId(dto.Email), "Instructor");
        return Ok(result);
    }

    [HttpPost("login/admin")]
    public async Task<IActionResult> LoginAdmin([FromBody] LoginDto dto)
    {
        var admin = await _context.Admins
            .FirstOrDefaultAsync(a => a.Email == dto.Email);

        if (admin is null)
            return Unauthorized(new { message = "Invalid email or password" });

        var hasher = new PasswordHasher<Admin>();
        var result = hasher.VerifyHashedPassword(admin, admin.PasswordHash, dto.Password);

        if (result == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Invalid email or password" });

        var token = _tokenService.GenerateToken(
            admin.Id, admin.Email,
            $"{admin.FirstName} {admin.LastName}", "Admin");
        var refreshToken = _tokenService.GenerateRefreshToken();

        await SaveRefreshToken(refreshToken, admin.Id, "Admin");

        return Ok(new AuthResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            Email = admin.Email,
            FullName = $"{admin.FirstName} {admin.LastName}",
            Role = "Admin",
            Expiry = DateTime.UtcNow.AddMinutes(15)
        });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
    {
        var refreshToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(r => r.Token == dto.RefreshToken
                                   && !r.IsRevoked
                                   && !r.IsUsed
                                   && r.ExpiresAt > DateTime.UtcNow);

        if (refreshToken is null)
            return Unauthorized(new { message = "Invalid or expired refresh token" });

        refreshToken.IsUsed = true;
        _context.RefreshTokens.Update(refreshToken);

        string token;
        string newRefreshToken = _tokenService.GenerateRefreshToken();

        if (refreshToken.UserType == "Student")
        {
            var student = await _context.Students.FindAsync(refreshToken.UserId)
                ?? throw new KeyNotFoundException("User not found");

            token = _tokenService.GenerateToken(
                student.Id, student.Email,
                $"{student.FirstName} {student.LastName}", "Student");

            await SaveRefreshToken(newRefreshToken, student.Id, "Student");
            await _context.SaveChangesAsync();

            return Ok(new AuthResponseDto
            {
                Token = token,
                RefreshToken = newRefreshToken,
                Email = student.Email,
                FullName = $"{student.FirstName} {student.LastName}",
                Role = "Student",
                Expiry = DateTime.UtcNow.AddMinutes(15)
            });
        }
        else if (refreshToken.UserType == "Admin")
        {
            var admin = await _context.Admins.FindAsync(refreshToken.UserId)
                ?? throw new KeyNotFoundException("User not found");

            token = _tokenService.GenerateToken(
                admin.Id, admin.Email,
                $"{admin.FirstName} {admin.LastName}", "Admin");

            await SaveRefreshToken(newRefreshToken, admin.Id, "Admin");
            await _context.SaveChangesAsync();

            return Ok(new AuthResponseDto
            {
                Token = token,
                RefreshToken = newRefreshToken,
                Email = admin.Email,
                FullName = $"{admin.FirstName} {admin.LastName}",
                Role = "Admin",
                Expiry = DateTime.UtcNow.AddMinutes(15)
            });
        }
        else
        {
            var instructor = await _context.Instructors.FindAsync(refreshToken.UserId)
                ?? throw new KeyNotFoundException("User not found");

            token = _tokenService.GenerateToken(
                instructor.Id, instructor.Email,
                $"{instructor.FirstName} {instructor.LastName}", "Instructor");

            await SaveRefreshToken(newRefreshToken, instructor.Id, "Instructor");
            await _context.SaveChangesAsync();

            return Ok(new AuthResponseDto
            {
                Token = token,
                RefreshToken = newRefreshToken,
                Email = instructor.Email,
                FullName = $"{instructor.FirstName} {instructor.LastName}",
                Role = "Instructor",
                Expiry = DateTime.UtcNow.AddMinutes(15)
            });
        }
    }

    // ── Helpers ───────────────────────────────────────────
    private async Task SaveRefreshToken(string token, int userId, string userType)
    {
        var refreshToken = new RefreshToken
        {
            Token = token,
            UserId = userId,
            UserType = userType,
            IsRevoked = false,
            IsUsed = false,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };
        await _context.RefreshTokens.AddAsync(refreshToken);
        await _context.SaveChangesAsync();
    }

    private async Task<int> GetStudentId(string email)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.Email == email);
        return student?.Id ?? 0;
    }

    private async Task<int> GetInstructorId(string email)
    {
        var instructor = await _context.Instructors
            .FirstOrDefaultAsync(i => i.Email == email);
        return instructor?.Id ?? 0;
    }
}