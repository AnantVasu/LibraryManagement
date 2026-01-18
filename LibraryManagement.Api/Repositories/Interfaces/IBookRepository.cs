using LibraryManagement.Api.Models;

namespace LibraryManagement.Api.Repositories.Interfaces;

public interface IBookRepository
{
    void AddBook(string title, string author, int copies);
    void RemoveBook(int bookId);
    IEnumerable<Book> GetAllBooks();
}