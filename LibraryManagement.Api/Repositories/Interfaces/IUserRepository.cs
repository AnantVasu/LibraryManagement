using LibraryManagement.Api.Enums;
using LibraryManagement.Api.Models;

namespace LibraryManagement.Api.Repositories.Interfaces;

public interface IUserRepository
{
    void CreateUser(string fullName, UserRole role);
    IEnumerable<User> GetAllUsers();
    UserRole GetUserRole(int userId);
}