# Library Management System – Backend API

A fully runnable backend API for a Library Management System built with ASP.NET Core, C#, SQL Server, ADO.NET, Unity Dependency Injection, and Swagger.

## Features
- Manage books/Library Inventory (Add, Remove, Get All Books)
- Manage users (Clients and Librarians)
- Role-based authorization (Librarian-only actions)
- Borrow and return books
- Default due date of 14 days from issue date
- SQL Server with stored procedures & transactions
- Business logic isolated in services
- Dependency Injection using Unity Container
- Interactive API testing using Swagger UI

## Architecture
Controllers → Services → Repositories → SQL Server

## Tech Stack
ASP.NET Core | .NET 8 | SQL Server | ADO.NET | Unity | Swagger

## Project Structure
See solution folders for Controllers, Services, Repositories, DTOs, SQLScripts.

## Database Setup
1. Create database `LibraryDB`
2. Run SQLScripts/CreateTables.sql
3. Run SQLScripts/StoredProcedures.sql

## Running the Project
1. Open LibraryManagement.sln in Visual Studio
2. Update connection string in appsettings.json
3. Run database scripts
4. Press F5

## 📘 Swagger
Available at https://localhost:{port}/

## APIs
1. [POST] /api/library/addBook -> Adds a book to the library
2. [DELETE] /api/library/removeBook/{bookId} -> Removes book based on bookId
3. [GET] /api/library/getAllBooks -> Gets all books available in the library
4. [POST] /api/library/borrowBook -> Borrows a book for a client
5. [POST] /api/library/returnBook/{borrowId} -> Returns a book to the library
6. [GET] /api/library/getBorrowingHistory -> Gets all books borrowing history for a client
7. [POST] /api/users -> Creates a User
8. [GET] /api/users -> Gets all Users
