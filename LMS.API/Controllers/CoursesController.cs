using LMS.Application.DTOs.Common;
using LMS.Application.DTOs.Course;
using LMS.Application.Interfaces;
using LMS.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;
    private readonly IMemoryCache _cache;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;

    private const string AllCoursesCacheKey = "all_courses";

    public CoursesController(
        ICourseService courseService,
        IMemoryCache cache,
        IEmailService emailService,
        IUnitOfWork unitOfWork)
    {
        _courseService = courseService;
        _cache = cache;
        _emailService = emailService;
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationDto pagination)
    {
        var cacheKey = $"{AllCoursesCacheKey}_{pagination.PageNumber}_{pagination.PageSize}";

        if (!_cache.TryGetValue(cacheKey, out var cachedResult))
        {
            var result = await _courseService.GetAllCoursesAsync(pagination);
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(5))
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(30));
            _cache.Set(cacheKey, result, cacheOptions);
            return Ok(result);
        }

        return Ok(cachedResult);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cacheKey = $"course_{id}";

        if (!_cache.TryGetValue(cacheKey, out var cachedResult))
        {
            var result = await _courseService.GetCourseByIdAsync(id);
            if (result is null) return NotFound();
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(5))
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(30));
            _cache.Set(cacheKey, result, cacheOptions);
            return Ok(result);
        }

        return Ok(cachedResult);
    }

    [HttpPost]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> Create(
        [FromQuery] int instructorId,
        [FromBody] CreateCourseDto dto)
    {
        var result = await _courseService.CreateCourseAsync(instructorId, dto);
        _cache.Remove(AllCoursesCacheKey);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCourseDto dto)
    {
        var result = await _courseService.UpdateCourseAsync(id, dto);
        _cache.Remove(AllCoursesCacheKey);
        _cache.Remove($"course_{id}");
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> Delete(int id)
    {
        await _courseService.DeleteCourseAsync(id);
        _cache.Remove(AllCoursesCacheKey);
        _cache.Remove($"course_{id}");
        return NoContent();
    }

    [HttpPatch("{id}/publish")]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> Publish(int id)
    {
        await _courseService.PublishCourseAsync(id);
        _cache.Remove(AllCoursesCacheKey);
        _cache.Remove($"course_{id}");

        try
        {
            var course = await _courseService.GetCourseByIdAsync(id);
            if (course is not null)
            {
                var instructor = await _unitOfWork.Instructors.GetByIdAsync(id);
                if (instructor is not null)
                {
                    await _emailService.SendCoursePublishedEmailAsync(
                        instructor.Email,
                        $"{instructor.FirstName} {instructor.LastName}",
                        course.Title);
                }
            }
        }
        catch { }

        return Ok(new { message = "Course published successfully" });
    }
}