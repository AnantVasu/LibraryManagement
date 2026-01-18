using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Models;
using LibraryManagement.Api.Services.Interfaces;
using System.Linq;
using Newtonsoft.Json;

namespace LibraryManagement.Api.Controllers
{
    [ApiController]
    [Route("api/library")]
    public class LibraryController : ControllerBase
    {
        private readonly ILibraryService _libraryService;

        public LibraryController(ILibraryService service)
        {
            _libraryService = service;
        }

        /// <summary>
        /// Adds a book to the library
        /// </summary>
        [HttpPost("addBook")]
        public IActionResult AddBook([FromQuery] int userId, [FromBody] BookCreateDto dto)
        {
            try {
                _libraryService.AddBook(userId, dto.Title, dto.Author, dto.Copies);
                return Ok(new { Message = "Book added successfully" });
            } 
            catch(UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = "You are not authorized to perform this action!" });
            }
        }

        /// <summary>
        /// Removes book based on bookId
        /// </summary>
        [HttpDelete("removeBook/{bookId}")]
        public IActionResult RemoveBook(int bookId, [FromQuery] int userId)
        {
            try
            {
                _libraryService.RemoveBook(userId, bookId);
                return Ok(new { Message = "Book removed successfully" });
            } 
            catch(UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = "You are not authorized to perform this action!" });
            }
        }

        /// <summary>
        /// Gets all books available in the library
        /// </summary>
        /// <returns>List of all books available in the library</returns>
        [HttpGet("getAllBooks")]
        public IActionResult GetAllBooks()
        {
            var books = _libraryService.GetAllBooks()
                .Select(b => new Book
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    Author = b.Author,
                    AvailableCopies = b.AvailableCopies
                });
            return Ok(books);
        }

        /// <summary>
        /// Borrows a book for a client
        /// </summary>
        [HttpPost("borrowBook")]
        public IActionResult BorrowBook([FromBody] BorrowBookDto dto)
        {
            var borrowId = _libraryService.BorrowBook(dto.ClientId, dto.BookId);
            return Ok(new { BorrowId = borrowId, Message = "Book borrowed successfully" });
        }

        /// <summary>
        /// Returns a book to the library
        /// </summary>
        [HttpPost("returnBook/{borrowId}")]
        public IActionResult ReturnBook(Guid borrowId)
        {
            _libraryService.ReturnBook(borrowId);
            return Ok(new { Message = "Book returned successfully" });
        }

        /// <summary>
        /// Gets all books borrowing history for a client
        /// </summary>
        [HttpGet("getBorrowingHistory")]
        public IActionResult GetBorrowingDetails(int ClientId)
        {
            return Ok(_libraryService.GetBorrowingDetails(ClientId));
        }
    }
}
