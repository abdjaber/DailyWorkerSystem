# Daily Worker System

An older **personal project** by **Abdullah Jaber** (not part of the course).

It is a small management system for a contractor who sends daily workers to workshops.
It tracks workers, their daily work records, what each workshop owes, the payments
received from companies, the payments made for workshops, and the resulting profit.

> This is separate from my course final project,
> [SkyBook Flight Booking System](https://github.com/abdjaber/SkyBook-Flight-Booking-System).

## Tech stack

- ASP.NET Core MVC (.NET 10), Razor views
- Entity Framework Core 10 (Code First + migrations)
- SQL Server (SQLEXPRESS)
- Bootstrap, jQuery validation

## Features

- **Workshops**: create/edit/delete workshops; each one shows its workers, company total,
  amount paid, remaining balance, worker costs, workshop payments and profit.
- **Workers**: workers linked to a workshop, with work type and notes, and a details page
  with all of the worker's records.
- **Work records**: a daily record per worker with the company price (paid / increase /
  decrease) and the worker's pay (paid / increase / decrease).
- **Company payments**: payments received from the company for a workshop.
- **Workshop payments**: other expenses paid for a workshop.
- **Home page** with an overview of the system.

## Data model

```
Workshop 1 ─── * Worker 1 ─── * WorkRecord
Workshop 1 ─── * WorkRecord
Workshop 1 ─── * CompanyPayment
Workshop 1 ─── * WorkshopPayment
```

Totals such as `CompanyTotal`, `CompanyRemaining`, `WorkerTotal` and `Profit` are
calculated in the `Workshop` model with LINQ (`[NotMapped]` properties).

## How to run

Requirements: .NET 10 SDK and SQL Server Express (`.\SQLEXPRESS`).

1. Check the connection string in `DailyWorkerSystem/appsettings.json`
   (`DefaultConnection`, by default `Server=localhost\SQLEXPRESS;Database=DailyWorkerSystem`).
2. Create the database from the migrations:
   ```
   cd DailyWorkerSystem
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```
3. Run the app:
   ```
   dotnet run
   ```
   Then open `http://localhost:5135` (or open `DailyWorkerSystem.slnx` in Visual Studio and press F5).
