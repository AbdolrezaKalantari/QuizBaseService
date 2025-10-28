using FluentValidation;
using Quiz.Application.Features.Quizzes.Commands;

namespace Quiz.Application.Validators
{
    public class CreateQuizCommandValidator : AbstractValidator<CreateQuizCommand>
    {
        public CreateQuizCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.DurationMinutes).GreaterThan(0);
            RuleFor(x => x.MaxAttempts).GreaterThan(0);
            RuleFor(x => x.PassingScore).InclusiveBetween(0, 100);
        }
    }
}
