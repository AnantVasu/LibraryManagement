using LibraryManagement.Api.Enums;

namespace LibraryManagement.Api.Models;

public class User
{
    public int UserId { get; set; }
    public string FullName { get; set; }
    public UserRole Role { get; set; }
}