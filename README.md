# 🎓 QuizService API

A backend service for managing online quizzes, built with Clean Architecture and modern .NET technologies.  
The project covers the full flow: administrators create quizzes and add questions, while users can take quizzes, submit answers, and view results.

---

## ✨ Features

- 🔐 **Authentication & Roles** with JWT (Admin & User)
- 🏗️ **Clean Architecture** with Domain, Application, Infrastructure, WebAPI layers
- 📚 **CQRS + MediatR** for clear separation of Commands/Queries
- ✅ **FluentValidation** for input validation
- 🗄️ **EF Core + SQL Server** for persistence
- 📊 **Swagger UI** for API testing and documentation
- 📝 Supports **Multiple Choice** and **Essay** questions
- 🧮 Automatic scoring for multiple choice questions, manual grading for essays

---

## 🛠️ Tech Stack

- [.NET 8](https://dotnet.microsoft.com/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [MediatR](https://github.com/jbogard/MediatR)
- [FluentValidation](https://fluentvalidation.net/)
- [Swagger / Swashbuckle](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)
- [JWT Authentication](https://jwt.io/)

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (or LocalDB)

### Run the project
```bash
# Clone the repo
git clone https://github.com/YourUsername/QuizService.git
cd QuizService

# Apply migrations and create the database
dotnet ef database update --project QuizService.Infrastructure --startup-project QuizService.WebAPI

# Run the API
dotnet run --project QuizService.WebAPI
```
## 📸 Example Output
```json
{
  "attemptId": "ecaf92fa-c505-48b9-a3bc-7bd2a8966019",
  "quizTitle": "General Knowledge Quiz",
  "totalScore": 5,
  "timeSpentSeconds":120,
  "status": "Submitted",
  "answers": [
    {
      "questionText": "What is the capital of France?",
      "selectedChoiceText": "Paris",
      "textAnswer": "string",
      "awardedScore": 5,
      "isGraded": true
    },
    {
      "questionText": "Explain the theory of relativity in simple terms.",
      "selectedChoiceText": null,
      "textAnswer": "It is about how space and time are connected.",
      "awardedScore": null,
      "isGraded": false
    }
  ]
}
```
