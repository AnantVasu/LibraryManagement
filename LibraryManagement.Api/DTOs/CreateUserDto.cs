using LibraryManagement.Api.Enums;

namespace LibraryManagement.Api.DTOs;

public class CreateUserDto
{
    public string FullName { get; set; }
    public UserRole Role { get; set; }
}