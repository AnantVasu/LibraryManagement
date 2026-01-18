namespace LibraryManagement.Api.DTOs;

public class BookCreateDto
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Copies { get; set; }
}