using System.Net;
using JobNest.Application.Common;
using JobNest.Application.DTOs.Requests;
using JobNest.Application.DTOs.Responses;
using JobNest.Application.Interfaces;
using JobNest.Domain.Entities;
using JobNest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobNest.Infrastructure.Services;

public sealed class AptitudeService(JobNestDbContext dbContext) : IAptitudeService
{
    public async Task<List<AptitudeTestResponse>> GetActiveTestsAsync(CancellationToken cancellationToken = default)
    {
        var tests = await dbContext.AptitudeTests
            .AsNoTracking()
            .Where(x => x.IsActive)
            .Include(x => x.Questions)
            .ThenInclude(x => x.Options)
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);

        return tests.Select(MapTest).ToList();
    }

    public async Task<AptitudeTestResponse> GetTestAsync(long testId, CancellationToken cancellationToken = default)
    {
        var test = await dbContext.AptitudeTests
            .AsNoTracking()
            .Include(x => x.Questions)
            .ThenInclude(x => x.Options)
            .FirstOrDefaultAsync(x => x.Id == testId && x.IsActive, cancellationToken)
            ?? throw new AppException(HttpStatusCode.NotFound, "Aptitude test not found");

        return MapTest(test);
    }

    public async Task<TestAttemptResponse> StartAttemptAsync(long testId, long userId, CancellationToken cancellationToken = default)
    {
        var test = await dbContext.AptitudeTests
            .Include(x => x.Questions)
            .FirstOrDefaultAsync(x => x.Id == testId && x.IsActive, cancellationToken)
            ?? throw new AppException(HttpStatusCode.NotFound, "Aptitude test not found");

        var attempt = new TestAttempt
        {
            TestId = testId,
            UserId = userId,
            StartedAt = DateTime.UtcNow,
            MaxScore = test.Questions.Sum(x => x.Points),
            Status = "IN_PROGRESS"
        };

        dbContext.TestAttempts.Add(attempt);
        await dbContext.SaveChangesAsync(cancellationToken);

        return MapAttempt(attempt);
    }

    public async Task<TestAttemptResponse> SubmitAttemptAsync(long attemptId, long userId, SubmitAttemptRequest request, CancellationToken cancellationToken = default)
    {
        var attempt = await dbContext.TestAttempts
            .Include(x => x.Test)
            .FirstOrDefaultAsync(x => x.Id == attemptId && x.UserId == userId, cancellationToken)
            ?? throw new AppException(HttpStatusCode.NotFound, "Attempt not found");

        if (attempt.Status == "SUBMITTED")
        {
            throw new AppException(HttpStatusCode.BadRequest, "Attempt already submitted");
        }

        var testQuestions = await dbContext.AptitudeQuestions
            .Where(x => x.TestId == attempt.TestId)
            .Include(x => x.Options)
            .ToListAsync(cancellationToken);

        dbContext.AttemptAnswers.RemoveRange(dbContext.AttemptAnswers.Where(x => x.AttemptId == attempt.Id));

        var answersByQuestion = request.Answers.ToDictionary(x => x.QuestionId, x => x.SelectedOptionId);
        var totalScore = 0;

        foreach (var question in testQuestions)
        {
            answersByQuestion.TryGetValue(question.Id, out var selectedOptionId);
            var isCorrect = selectedOptionId.HasValue && question.Options.Any(x => x.Id == selectedOptionId.Value && x.IsCorrect);
            var score = isCorrect ? question.Points : 0;
            totalScore += score;

            dbContext.AttemptAnswers.Add(new AttemptAnswer
            {
                AttemptId = attempt.Id,
                QuestionId = question.Id,
                SelectedOptionId = selectedOptionId,
                IsCorrect = isCorrect,
                ScoreAwarded = score
            });
        }

        attempt.SubmittedAt = DateTime.UtcNow;
        attempt.TotalScore = totalScore;
        attempt.Status = "SUBMITTED";

        await dbContext.SaveChangesAsync(cancellationToken);
        return MapAttempt(attempt);
    }

    private static AptitudeTestResponse MapTest(AptitudeTest test)
    {
        return new AptitudeTestResponse
        {
            Id = test.Id,
            Title = test.Title,
            Description = test.Description,
            DurationMinutes = test.DurationMinutes,
            IsActive = test.IsActive,
            Questions = test.Questions.OrderBy(x => x.Id).Select(question => new AptitudeQuestionResponse
            {
                Id = question.Id,
                Section = question.Section,
                Text = question.Text,
                Points = question.Points,
                Options = question.Options.OrderBy(x => x.Id).Select(option => new AptitudeOptionResponse
                {
                    Id = option.Id,
                    Text = option.Text
                }).ToList()
            }).ToList()
        };
    }

    private static TestAttemptResponse MapAttempt(TestAttempt attempt)
    {
        return new TestAttemptResponse
        {
            AttemptId = attempt.Id,
            TestId = attempt.TestId,
            UserId = attempt.UserId,
            StartedAt = attempt.StartedAt,
            SubmittedAt = attempt.SubmittedAt,
            TotalScore = attempt.TotalScore,
            MaxScore = attempt.MaxScore,
            Status = attempt.Status
        };
    }
}
