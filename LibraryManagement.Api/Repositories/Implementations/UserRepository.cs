using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryManagement.Api.Enums;
using LibraryManagement.Api.Models;
using LibraryManagement.Api.Repositories.Interfaces;

namespace LibraryManagement.Api.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        public UserRepository(IConfiguration configuration) => _connectionString = configuration.GetConnectionString("DefaultConnection");

        public void CreateUser(string fullName, UserRole role)
        {
            using (var conn = new SqlConnection(_connectionString)) { 
                using var cmd = new SqlCommand("INSERT INTO Clients (FullName, RoleId) VALUES (@Name, @Role)", conn);
                cmd.Parameters.AddWithValue("@Name", fullName);
                cmd.Parameters.AddWithValue("@Role", (int)role);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public IEnumerable<User> GetAllUsers()
        {
            var users = new List<User>();
            using (var conn = new SqlConnection(_connectionString)) { 
                using var cmd = new SqlCommand("SELECT ClientId, FullName, RoleId FROM Clients", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    users.Add(new User
                    {
                        UserId = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Role = (UserRole)reader.GetInt32(2)
                    });
                }
            }
            return users;
        }

        public UserRole GetUserRole(int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT RoleId FROM Clients WHERE ClientId=@UserId", conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
            conn.Open();
            var roleId = (int?)cmd.ExecuteScalar();
            if (!roleId.HasValue)
                throw new KeyNotFoundException("User not found");
            return (UserRole)roleId.Value;
        }
    }
}
