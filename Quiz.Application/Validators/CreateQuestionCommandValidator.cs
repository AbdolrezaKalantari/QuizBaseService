using FluentValidation;
using Quiz.Application.Features.Questions.Commands;
using QuizService.Domain.Enums;

namespace Quiz.Application.Validators
{
    public class CreateQuestionCommandValidator : AbstractValidator<CreateQuestionCommand>
    {
        public CreateQuestionCommandValidator()
        {
            RuleFor(x => x.QuizId).NotEmpty();
            RuleFor(x => x.Text).NotEmpty().MaximumLength(1000);
            RuleFor(x => x.Score).GreaterThan(0);
            RuleFor(x => x.Order).GreaterThanOrEqualTo(0);

            When(x => x.Type == QuestionType.MultipleChoice, () =>
            {
                RuleFor(x => x.Choices).NotNull().NotEmpty().WithMessage("Choices are required for multiple choice questions.");
                RuleFor(x => x.Choices!.Count(c => c.IsCorrect)).Equal(1).WithMessage("Exactly one correct choice is required.");
            });
        }
    }
}
