using LMS.Application.DTOs.Auth;
using LMS.Application.Interfaces;
using LMS.Application.Services.Interfaces;
using LMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace LMS.Application.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<Student> _studentHasher;
    private readonly IPasswordHasher<Instructor> _instructorHasher;

    public AuthService(
        IUnitOfWork unitOfWork,
        ITokenService tokenService,
        IPasswordHasher<Student> studentHasher,
        IPasswordHasher<Instructor> instructorHasher)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _studentHasher = studentHasher;
        _instructorHasher = instructorHasher;
    }

    public async Task<AuthResponseDto> RegisterStudentAsync(RegisterDto dto)
    {
        var existing = await _unitOfWork.Students.GetByEmailAsync(dto.Email);
        if (existing is not null)
            throw new InvalidOperationException("Email already registered");

        var student = new Student
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
        };
        student.PasswordHash = _studentHasher.HashPassword(student, dto.Password);

        await _unitOfWork.Students.AddAsync(student);
        await _unitOfWork.SaveChangesAsync();

        var token = _tokenService.GenerateToken(student.Id, student.Email,
            $"{student.FirstName} {student.LastName}", "Student");
        var refreshToken = _tokenService.GenerateRefreshToken();

        await _unitOfWork.SaveChangesAsync();

        return new AuthResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            Email = student.Email,
            FullName = $"{student.FirstName} {student.LastName}",
            Role = "Student",
            Expiry = DateTime.UtcNow.AddMinutes(15)
        };
    }

    public async Task<AuthResponseDto> RegisterInstructorAsync(RegisterDto dto)
    {
        var existing = await _unitOfWork.Instructors.GetByEmailAsync(dto.Email);
        if (existing is not null)
            throw new InvalidOperationException("Email already registered");

        var instructor = new Instructor
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
        };
        instructor.PasswordHash = _instructorHasher.HashPassword(instructor, dto.Password);

        await _unitOfWork.Instructors.AddAsync(instructor);
        await _unitOfWork.SaveChangesAsync();

        var token = _tokenService.GenerateToken(instructor.Id, instructor.Email,
            $"{instructor.FirstName} {instructor.LastName}", "Instructor");
        var refreshToken = _tokenService.GenerateRefreshToken();

        return new AuthResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            Email = instructor.Email,
            FullName = $"{instructor.FirstName} {instructor.LastName}",
            Role = "Instructor",
            Expiry = DateTime.UtcNow.AddMinutes(15)
        };
    }

    public async Task<AuthResponseDto> LoginStudentAsync(LoginDto dto)
    {
        var student = await _unitOfWork.Students.GetByEmailAsync(dto.Email)
            ?? throw new KeyNotFoundException("Invalid email or password");

        var result = _studentHasher.VerifyHashedPassword(
            student, student.PasswordHash, dto.Password);

        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Invalid email or password");

        var token = _tokenService.GenerateToken(student.Id, student.Email,
            $"{student.FirstName} {student.LastName}", "Student");
        var refreshToken = _tokenService.GenerateRefreshToken();

        return new AuthResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            Email = student.Email,
            FullName = $"{student.FirstName} {student.LastName}",
            Role = "Student",
            Expiry = DateTime.UtcNow.AddMinutes(15)
        };
    }

    public async Task<AuthResponseDto> LoginInstructorAsync(LoginDto dto)
    {
        var instructor = await _unitOfWork.Instructors.GetByEmailAsync(dto.Email)
            ?? throw new KeyNotFoundException("Invalid email or password");

        var result = _instructorHasher.VerifyHashedPassword(
            instructor, instructor.PasswordHash, dto.Password);

        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Invalid email or password");

        var token = _tokenService.GenerateToken(instructor.Id, instructor.Email,
            $"{instructor.FirstName} {instructor.LastName}", "Instructor");
        var refreshToken = _tokenService.GenerateRefreshToken();

        return new AuthResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            Email = instructor.Email,
            FullName = $"{instructor.FirstName} {instructor.LastName}",
            Role = "Instructor",
            Expiry = DateTime.UtcNow.AddMinutes(15)
        };
    }
}