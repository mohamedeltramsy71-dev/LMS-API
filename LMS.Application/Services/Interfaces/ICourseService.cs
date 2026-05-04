using LMS.Application.DTOs.Common;
using LMS.Application.DTOs.Course;

namespace LMS.Application.Services.Interfaces;

public interface ICourseService
{
    Task<PagedResult<CourseDto>> GetAllCoursesAsync(PaginationDto pagination);
    Task<CourseDto?> GetCourseByIdAsync(int id);
    Task<CourseDto> CreateCourseAsync(int instructorId, CreateCourseDto dto);
    Task<CourseDto> UpdateCourseAsync(int courseId, UpdateCourseDto dto);
    Task DeleteCourseAsync(int courseId);
    Task PublishCourseAsync(int courseId);
}