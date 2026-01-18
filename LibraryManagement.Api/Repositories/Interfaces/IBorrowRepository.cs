using LibraryManagement.Api.DTOs;

namespace LibraryManagement.Api.Repositories.Interfaces;

public interface IBorrowRepository
{
    Guid BorrowBook(int clientId, int bookId, DateTime dueDate);
    void ReturnBook(Guid borrowId);
    IEnumerable<BorrowedBookDto> GetBorrowingDetails(int clientId);
}