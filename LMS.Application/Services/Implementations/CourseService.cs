using LMS.Application.DTOs.Common;
using LMS.Application.DTOs.Course;
using LMS.Application.Interfaces;
using LMS.Application.Services.Interfaces;
using LMS.Domain.Entities;

namespace LMS.Application.Services.Implementations;

public class CourseService : ICourseService
{
    private readonly IUnitOfWork _unitOfWork;

    public CourseService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<CourseDto>> GetAllCoursesAsync(PaginationDto pagination)
    {
        var courses = await _unitOfWork.Courses.GetPublishedCoursesAsync();
        var total = courses.Count();
        var paged = courses
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(c => new CourseDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                ThumbnailUrl = c.ThumbnailUrl,
                Price = c.Price,
                IsFree = c.IsFree,
                IsPublished = c.IsPublished,
                InstructorName = $"{c.Instructor.FirstName} {c.Instructor.LastName}",
                LessonsCount = c.Lessons.Count
            });

        return new PagedResult<CourseDto>
        {
            Data = paged,
            TotalCount = total,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        };
    }

    public async Task<CourseDto?> GetCourseByIdAsync(int id)
    {
        var course = await _unitOfWork.Courses.GetCourseWithLessonsAsync(id);
        if (course is null) return null;

        return new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            ThumbnailUrl = course.ThumbnailUrl,
            Price = course.Price,
            IsFree = course.IsFree,
            IsPublished = course.IsPublished,
            InstructorName = $"{course.Instructor.FirstName} {course.Instructor.LastName}",
            LessonsCount = course.Lessons.Count
        };
    }

    public async Task<CourseDto> CreateCourseAsync(int instructorId, CreateCourseDto dto)
    {
        var course = new Course
        {
            InstructorId = instructorId,
            Title = dto.Title,
            Description = dto.Description,
            ThumbnailUrl = dto.ThumbnailUrl,
            Price = dto.Price,
            IsFree = dto.IsFree,
            IsPublished = false
        };

        await _unitOfWork.Courses.AddAsync(course);
        await _unitOfWork.SaveChangesAsync();

        return new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            Price = course.Price,
            IsFree = course.IsFree,
            IsPublished = course.IsPublished
        };
    }

    public async Task<CourseDto> UpdateCourseAsync(int courseId, UpdateCourseDto dto)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(courseId)
            ?? throw new Exception("Course not found");

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.ThumbnailUrl = dto.ThumbnailUrl;
        course.Price = dto.Price;
        course.IsFree = dto.IsFree;
        course.IsPublished = dto.IsPublished;
        course.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Courses.Update(course);
        await _unitOfWork.SaveChangesAsync();

        return new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            Price = course.Price,
            IsFree = course.IsFree,
            IsPublished = course.IsPublished
        };
    }

    public async Task DeleteCourseAsync(int courseId)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(courseId)
            ?? throw new Exception("Course not found");

        _unitOfWork.Courses.Delete(course);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task PublishCourseAsync(int courseId)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(courseId)
            ?? throw new Exception("Course not found");

        course.IsPublished = true;
        course.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Courses.Update(course);
        await _unitOfWork.SaveChangesAsync();
    }
}