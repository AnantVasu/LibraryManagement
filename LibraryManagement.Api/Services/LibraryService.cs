using System;
using System.Collections.Generic;
using LibraryManagement.Api.Models;
using LibraryManagement.Api.Repositories.Interfaces;
using LibraryManagement.Api.Services.Interfaces;
using LibraryManagement.Api.Enums;
using LibraryManagement.Api.DTOs;

namespace LibraryManagement.Api.Services
{
    public class LibraryService : ILibraryService
    {
        private readonly IBookRepository _bookRepo;
        private readonly IBorrowRepository _borrowRepo;
        private readonly IUserRepository _userRepo;

        public LibraryService(IBookRepository bookRepo,
                              IBorrowRepository borrowRepo,
                              IUserRepository userRepo)
        {
            _bookRepo = bookRepo;
            _borrowRepo = borrowRepo;
            _userRepo = userRepo;
        }

        public void AddBook(int userId, string title, string author, int copies)
        {
            EnsureLibrarian(userId);
            _bookRepo.AddBook(title, author, copies);
        }

        public void RemoveBook(int userId, int bookId)
        {
            EnsureLibrarian(userId);
            _bookRepo.RemoveBook(bookId);
        }

        public IEnumerable<Book> GetAllBooks()
        {
            return _bookRepo.GetAllBooks();
        }

        public Guid BorrowBook(int clientId, int bookId)
        {
            var dueDate = DateTime.UtcNow.AddDays(14);
            return _borrowRepo.BorrowBook(clientId, bookId, dueDate);
        }

        public void ReturnBook(Guid borrowId)
        {
            _borrowRepo.ReturnBook(borrowId);
        }

        public IEnumerable<BorrowedBookDto> GetBorrowingDetails(int clientId)
        {
            return _borrowRepo.GetBorrowingDetails(clientId);
        }

        // Authorization check for librarian-only operations
        private void EnsureLibrarian(int userId)
        {
            var role = _userRepo.GetUserRole(userId);
            if (role != UserRole.Librarian)
                throw new UnauthorizedAccessException("Only librarians can perform this action");
        }
    }
}
