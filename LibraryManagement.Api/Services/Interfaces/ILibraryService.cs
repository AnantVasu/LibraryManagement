using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Models;

namespace LibraryManagement.Api.Services.Interfaces;

public interface ILibraryService
{
    void AddBook(int userId, string title, string author, int copies);
    void RemoveBook(int userId, int bookId);
    Guid BorrowBook(int clientId, int bookId);
    void ReturnBook(Guid borrowId);
    IEnumerable<Book> GetAllBooks();
    IEnumerable<BorrowedBookDto> GetBorrowingDetails(int clientId);
}