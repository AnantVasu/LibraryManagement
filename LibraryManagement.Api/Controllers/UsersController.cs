using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Repositories.Interfaces;
using LibraryManagement.Api.Enums;
using System.Linq;

namespace LibraryManagement.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _repo;

        public UsersController(IUserRepository repo)
        {
            _repo = repo;
        }

        /// <summary>
        /// Creates a User
        /// </summary>
        [HttpPost]
        public IActionResult CreateUser([FromBody] CreateUserDto dto)
        {
            _repo.CreateUser(dto.FullName, dto.Role);
            return Ok(new { Message = "User created successfully" });
        }

        /// <summary>
        /// Gets all Users
        /// </summary>
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _repo.GetAllUsers()
                .Select(u => new UserDto
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Role = u.Role
                });
            return Ok(users);
        }
    }
}
