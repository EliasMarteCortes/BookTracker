# Book Tracker

A web app for keeping track of books you want to read, are reading, and have finished. Search for books using the Open Library API, add them to your list with one click, and track your progress with dates, ratings, and notes.

## Features

- **My Books**: your books grouped into Currently Reading, Want to Read, and Finished, with covers, start and finish dates, and ratings
- **Book search**: search the Open Library catalog by title or author, with cover images, authors, publish year, and page count
- **Add to My Books**: save a search result to your list in one click (duplicates are prevented)
- **Manage books and reading entries**: create, view, edit, and delete books and reading entries
- **Validation**:
  - Rating must be between 1 and 5
  - Finish date can't be before start date
  - "Want to Read" books can't have dates
  - Only finished books can have a finish date

## Built With

- ASP.NET Core Razor Pages
- Entity Framework Core with SQL Server Express LocalDB
- Open Library API for book search and covers
- Bootstrap for styling

## Getting Started

### Requirements

- Visual Studio 2026 with the **ASP.NET and web development** workload
- .NET 10 SDK (included with the workload)
- SQL Server Express LocalDB (included with the workload)

### Run it locally

1. Clone the repository:
   ```
   git clone https://github.com/EliasMarteCortes/BookTracker.git
   ```
2. Open the solution file in Visual Studio.
3. Create the database: go to **Tools > NuGet Package Manager > Package Manager Console** and run:
   ```
   Update-Database
   ```
4. Press **F5** to run the app.
