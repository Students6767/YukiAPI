# YukiAPI

1. Установите .NET SDK и PostgreSQL.

2. Из папки проекта задайте свои секреты:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=code_reviewer;Username=postgres;Password=СВОЙ_ПАРОЛЬ"
   dotnet user-secrets set "Gemini:ApiKey" "СВОЙ_GEMINI_API_KEY"

 3.  Примените миграции и запустите приложение:
    ```powershell
        dotnet ef database update
        dotnet run

 4.  Откройте "/" для домашней страницы или "/swagger" для Swagger.