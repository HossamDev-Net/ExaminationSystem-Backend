using ExaminationSystem.Abstractions;
using ExaminationSystem.Domain.DTOs.QuizResponse;
using ExaminationSystem.Domain.Entities;
using ExaminationSystem.Domain.Enums;
using ExaminationSystem.Domain.Interfaces.Repositories;
using ExaminationSystem.Infrastructure.Persistence;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Features.Quizzes.Commands.CreateQuiz
{

    public class CreateQuizCommandHandler : IRequestHandler<CreateQuizCommand, Result<QuizResponse>>
    {
        private readonly IGenericRepository<Quiz> _quizRepository;

        public CreateQuizCommandHandler(IGenericRepository<Quiz> quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public async Task<Result<QuizResponse>> Handle(CreateQuizCommand request, CancellationToken cancellationToken)
        {
            var quiz = new Quiz
            {
                Id = Guid.NewGuid(),
                DiplomaId = request.DiplomaId,
                Title = request.Title,
                Instructions = request.Instructions,
                DurationMinutes = request.DurationMinutes,
                PassScore = request.PassScore,
                MaxAttempts = request.MaxAttempts,
                Status = DiplomaStatus.Draft,  
                CreatedAt = DateTime.UtcNow
            };

           
            await _quizRepository.AddAsync(quiz, cancellationToken);
            var result = await _quizRepository.SaveChangesAsync(cancellationToken);

            if (result <= 0)
                return (Result<QuizResponse>)Result<QuizResponse>.Failure(new Error("Quiz.SaveError", "Failed to save quiz."  ,null));

            var response = new QuizResponse
            {
                QuizId = quiz.Id,
                DiplomaId = quiz.DiplomaId,
                Title = quiz.Title,
                DurationMinutes = quiz.DurationMinutes,
                PassScore = quiz.PassScore,
                MaxAttempts = quiz.MaxAttempts,
                Status = quiz.Status.ToString(),
                QuestionCount = 0,
                CreatedAt = quiz.CreatedAt
            };

            return Result<QuizResponse>.Success(response);
        }
    }
}
