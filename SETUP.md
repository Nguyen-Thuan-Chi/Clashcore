# Clashcore Setup Guide

Welcome to the Clashcore project! Since this is a **C# ASP.NET Core** project, we do not use a `requirements.txt` file (like in Python). Instead, all the dependencies and packages are defined directly inside `Clashcore.csproj` and managed via NuGet.

Follow these simple steps to set up the environment and run the project locally.

## Prerequisites

1. Install **[.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)** (or whichever version is specified for this project).
2. Install **Visual Studio 2022** (Windows) OR **Visual Studio Code** with the C# Dev Kit extension.
3. Install **SQL Server Express** (or LocalDB) as the database provider.

## 1. Install Dependencies (The "requirements.txt" Equivalent)

To install all required packages, navigate to the `Clashcore` directory via terminal/command prompt and run:

```bash
dotnet restore
```

*Note: If you are using Visual Studio, it will automatically "restore" these packages for you when you open the `.sln` or `.csproj` file.*

## 2. Configure the Database

1. Copy the `appsettings.Development.json.example` (if it exists) to a new file named `appsettings.Development.json`.
2. Open `appsettings.Development.json` and replace the placeholder database connection string with your local SQL Server connection string.

Example of a standard local connection string:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ClashcoreDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

## 3. Apply Migrations

To create the tables in your local database based on our existing models, run the following command in the terminal:

```bash
dotnet ef database update
```
*(You may need to run `dotnet tool install --global dotnet-ef` if you don't have the EF Core tools installed).*

## 4. Run the Application

You can now start the application!

**Using CLI:**
```bash
dotnet run
```

**Using Visual Studio:**
Press `F5` or click the green **"Start"** button at the top.

---

### Pushing to GitHub

- The `.gitignore` file has already been properly configured to ignore build artifacts (like the `bin/` and `obj/` folders), user-specific configuration, and sensitive secret files (like `appsettings.Development.json`).
- You can now safely stage all files, commit, and push layout changes to your GitHub repository:

```bash
git add .
git commit -m "Initial commit mapping setup"
git push origin main
```
