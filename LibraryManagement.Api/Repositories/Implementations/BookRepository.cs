using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryManagement.Api.Models;
using LibraryManagement.Api.Repositories.Interfaces;

namespace LibraryManagement.Api.Repositories.Implementations
{
    public class BookRepository : IBookRepository
    {
        private readonly string _connectionString;
        public BookRepository(IConfiguration configuration) => _connectionString = configuration.GetConnectionString("DefaultConnection");

        public void AddBook(string title, string author, int copies)
        {
            using (var conn = new SqlConnection(_connectionString)) { 
                using var cmd = new SqlCommand("sp_AddBook", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Author", author);
                cmd.Parameters.AddWithValue("@Copies", copies);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void RemoveBook(int bookId)
        {
            using (var conn = new SqlConnection(_connectionString)) { 
                using var cmd = new SqlCommand("sp_RemoveBook", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BookId", bookId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public IEnumerable<Book> GetAllBooks()
        {
            var books = new List<Book>();
            using (var conn = new SqlConnection(_connectionString)) { 
                using var cmd = new SqlCommand("SELECT BookId, Title, Author, AvailableCopies FROM Books", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    books.Add(new Book
                    {
                        BookId = reader.GetInt32(0),
                        Title = reader.GetString(1),
                        Author = reader.GetString(2),
                        AvailableCopies = reader.GetInt32(3)
                    });
                }
            }

            return books;
        }
    }
}
