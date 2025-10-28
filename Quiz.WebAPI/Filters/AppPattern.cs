namespace Quiz.WebAPI.Filters
{
    public class AppPattern
    {
        /*
 * QuizService.sln
 ├── QuizService.Domain
 │    ├── Entities
 │    │    ├── User.cs
 │    │    ├── Quiz.cs
 │    │    ├── Question.cs
 │    │    ├── Choice.cs
 │    │    ├── QuizAttempt.cs
 │    │    └── AttemptAnswer.cs
 │    ├── Enums
 │    │    └── QuestionType.cs
 │    ├── ValueObjects
 │    │    └── Email.cs
 │    └── Interfaces
 │         └── IAggregateRoot.cs
 │
 ├── QuizService.Application
 │    ├── Interfaces
 │    │    ├── IQuizRepository.cs
 │    │    ├── IUnitOfWork.cs
 │    │    └── ICurrentUserService.cs
 │    ├── Features
 │    │    ├── Quizzes
 │    │    │    ├── Commands
 │    │    │    │    └── CreateQuizCommand.cs
 │    │    │    ├── Queries
 │    │    │    │    └── GetQuizByIdQuery.cs
 │    │    │    └── Handlers
 │    │    │         ├── CreateQuizHandler.cs
 │    │    │         └── GetQuizByIdHandler.cs
 │    │    └── Attempts
 │    │         ├── StartAttemptCommand.cs
 │    │         └── SubmitAttemptCommand.cs
 │    ├── DTOs
 │    │    ├── QuizDto.cs
 │    │    └── QuestionDto.cs
 │    └── Common
 │         └── Result.cs
 │
 ├── QuizService.Infrastructure
 │    ├── Persistence
 │    │    ├── QuizDbContext.cs
 │    │    ├── Configurations
 │    │    │    ├── QuizConfiguration.cs
 │    │    │    ├── QuestionConfiguration.cs
 │    │    │    └── UserConfiguration.cs
 │    │    └── Migrations
 │    ├── Identity
 │    │    ├── JwtTokenService.cs
 │    │    └── PasswordHasher.cs
 │    └── Repositories
 │         ├── QuizRepository.cs
 │         └── AttemptRepository.cs
 │
 └── QuizService.WebAPI
      ├── Controllers
      │    ├── AuthController.cs
      │    ├── QuizzesController.cs
      │    ├── AttemptsController.cs
      │    └── AdminController.cs
      ├── Program.cs
      ├── appsettings.json
      └── Filters
           └── ApiExceptionFilter.cs
*/
    }
}