# StaffDirectory.API (Backend)

## Overview
- ASP.NET Core (.NET 7) Web API
- EF Core (SQL Server LocalDB)
- JWT Authentication (register + login)
- Repository + Service pattern
- Swagger UI included (open in development)

## Setup
1. Open the solution `StaffDirectory.sln` in Visual Studio or use CLI.
2. Update connection string in `StaffDirectory.API/appsettings.json` if needed.
3. Restore & add migrations:
   ```
   dotnet restore
   dotnet ef migrations add InitialCreate --project StaffDirectory.API
   dotnet ef database update --project StaffDirectory.API
   ```
4. Run the API:
   ```
   dotnet run --project StaffDirectory.API
   ```
5. Use Swagger (development) or Postman to test endpoints.

## Notes
- Default JWT key is in `appsettings.json` — change for production.
- Seed data includes 2 sample staff records.
