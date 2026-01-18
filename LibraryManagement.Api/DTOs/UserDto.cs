using LibraryManagement.Api.Enums;

namespace LibraryManagement.Api.DTOs;

public class UserDto
{
    public int UserId { get; set; }
    public string FullName { get; set; }
    public UserRole Role { get; set; }
}