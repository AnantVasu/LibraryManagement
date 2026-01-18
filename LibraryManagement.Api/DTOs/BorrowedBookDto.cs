using LibraryManagement.Api.Enums;

namespace LibraryManagement.Api.DTOs;

public class BorrowedBookDto
{
    public Guid BorrowId { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public BorrowStatus Status { get; set; }
}