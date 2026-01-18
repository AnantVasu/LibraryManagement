using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Enums;
using LibraryManagement.Api.Models;
using LibraryManagement.Api.Repositories.Interfaces;
using System;
using System.Data.SqlClient;

namespace LibraryManagement.Api.Repositories.Implementations
{
    public class BorrowRepository : IBorrowRepository
    {
        private readonly string _connectionString;
        public BorrowRepository(IConfiguration configuration) => _connectionString = configuration.GetConnectionString("DefaultConnection");

        public Guid BorrowBook(int clientId, int bookId, DateTime dueDate)
        {
            Guid borrowId = Guid.NewGuid();
            using (var conn = new SqlConnection(_connectionString)) { 
                using var cmd = new SqlCommand("sp_BorrowBook", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BorrowId", borrowId);
                cmd.Parameters.AddWithValue("@ClientId", clientId);
                cmd.Parameters.AddWithValue("@BookId", bookId);
                cmd.Parameters.AddWithValue("@DueDate", dueDate);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return borrowId;
        }

        public void ReturnBook(Guid borrowId)
        {
            using (var conn = new SqlConnection(_connectionString)) { 
                using var cmd = new SqlCommand("sp_ReturnBook", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BorrowId", borrowId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public IEnumerable<BorrowedBookDto> GetBorrowingDetails(int clientId)
        {
            var borrowedBooks = new List<BorrowedBookDto>();
            using (var conn = new SqlConnection(_connectionString)) { 
                using var cmd = new SqlCommand("SELECT * FROM BorrowedBooks WHERE ClientId = @ClientId", conn);
                cmd.Parameters.AddWithValue("@ClientId", clientId);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    borrowedBooks.Add(new BorrowedBookDto
                    {
                        BookId = reader.GetInt32(1),
                        //BookTitle = reader.GetString(1),
                        BorrowDate = reader.GetDateTime(2),
                        DueDate = reader.GetDateTime(3),
                        ReturnDate = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                        Status = (BorrowStatus)Convert.ToInt32(reader.GetString(5)),
                        BorrowId = reader.GetGuid(6),
                    });
                }
            }
            return borrowedBooks;
        }
    }
}
