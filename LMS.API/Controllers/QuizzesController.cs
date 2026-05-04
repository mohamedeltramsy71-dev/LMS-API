using LMS.Application.DTOs.Quiz;
using LMS.Application.Interfaces;
using LMS.Application.Services.Interfaces;
using LMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QuizzesController : ControllerBase
{
    private readonly IQuizService _quizService;
    private readonly LmsDbContext _context;
    private readonly IUnitOfWork _unitOfWork;

    public QuizzesController(
        IQuizService quizService,
        LmsDbContext context,
        IUnitOfWork unitOfWork)
    {
        _quizService = quizService;
        _context = context;
        _unitOfWork = unitOfWork;
    }

    // ── GET Quiz ──────────────────────────────────────────
    [HttpGet("{quizId}")]
    public async Task<IActionResult> GetQuiz(int quizId)
    {
        var result = await _quizService.GetQuizAsync(quizId);
        if (result is null) return NotFound();
        return Ok(result);
    }

    // ── CREATE Quiz ───────────────────────────────────────
    [HttpPost]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> CreateQuiz([FromBody] CreateQuizDto dto)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(dto.CourseId);
        if (course is null) return NotFound(new { message = "Course not found" });

        var quiz = new LMS.Domain.Entities.Quiz
        {
            CourseId = dto.CourseId,
            LessonId = dto.LessonId,
            Title = dto.Title,
            PassingScore = dto.PassingScore,
            IsActive = true
        };

        await _context.Quizzes.AddAsync(quiz);
        await _context.SaveChangesAsync();

        return Ok(new { id = quiz.Id, title = quiz.Title, message = "Quiz created successfully" });
    }

    // ── ADD Question ──────────────────────────────────────
    [HttpPost("{quizId}/questions")]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> AddQuestion(int quizId, [FromBody] CreateQuestionDto dto)
    {
        var quiz = await _context.Quizzes.FindAsync(quizId);
        if (quiz is null) return NotFound(new { message = "Quiz not found" });

        var question = new LMS.Domain.Entities.Question
        {
            QuizId = quizId,
            QuestionText = dto.QuestionText,
            QuestionType = dto.QuestionType,
            OrderIndex = dto.OrderIndex
        };

        await _context.Questions.AddAsync(question);
        await _context.SaveChangesAsync();

        // Add Answers
        foreach (var answer in dto.Answers)
        {
            await _context.Answers.AddAsync(new LMS.Domain.Entities.Answer
            {
                QuestionId = question.Id,
                AnswerText = answer.AnswerText,
                IsCorrect = answer.IsCorrect
            });
        }

        await _context.SaveChangesAsync();

        return Ok(new { message = "Question added successfully", questionId = question.Id });
    }

    // ── SUBMIT Quiz ───────────────────────────────────────
    [HttpPost("submit")]
    public async Task<IActionResult> Submit([FromBody] SubmitQuizDto dto)
    {
        var result = await _quizService.SubmitQuizAsync(dto);
        return Ok(result);
    }

    // ── GET Attempts ──────────────────────────────────────
    [HttpGet("{quizId}/attempts/{studentId}")]
    public async Task<IActionResult> GetAttempts(int quizId, int studentId)
    {
        var attempts = await _context.QuizAttempts
            .Where(a => a.QuizId == quizId && a.StudentId == studentId)
            .Select(a => new QuizAttemptDto
            {
                Id = a.Id,
                Score = a.Score,
                IsPassed = a.IsPassed,
                AttemptedAt = a.AttemptedAt
            })
            .ToListAsync();

        return Ok(attempts);
    }
}