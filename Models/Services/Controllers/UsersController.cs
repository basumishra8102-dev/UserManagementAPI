
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;

    public UsersController(UserService userService)
    {
        _userService = userService;
    }

    // GET: api/users
    [HttpGet]
    public IActionResult GetAllUsers()
    {
        return Ok(_userService.GetAllUsers());
    }

    // GET: api/users/1
    [HttpGet("{id:int}")]
    public IActionResult GetUserById(int id)
    {
        var user = _userService.GetUserById(id);

        if (user == null)
            return NotFound(new { message = "User not found." });

        return Ok(user);
    }

    // POST: api/users
    [HttpPost]
    public IActionResult CreateUser([FromBody] User user)
    {
        var existingUsers = _userService.GetAllUsers();

        if (existingUsers.Any(u =>
            u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict(new { message = "Email already exists." });
        }

        var createdUser = _userService.AddUser(user);

        return CreatedAtAction(
            nameof(GetUserById),
            new { id = createdUser.Id },
            createdUser);
    }

    // PUT: api/users/1
    [HttpPut("{id:int}")]
    public IActionResult UpdateUser(int id, [FromBody] User user)
    {
        var existingUsers = _userService.GetAllUsers();

        if (existingUsers.Any(u =>
            u.Id != id &&
            u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict(new { message = "Email already exists." });
        }

        bool updated = _userService.UpdateUser(id, user);

        if (!updated)
            return NotFound(new { message = "User not found." });

        return Ok(new { message = "User updated successfully." });
    }

    // DELETE: api/users/1
    [HttpDelete("{id:int}")]
    public IActionResult DeleteUser(int id)
    {
        bool deleted = _userService.DeleteUser(id);

        if (!deleted)
            return NotFound(new { message = "User not found." });

        return Ok(new { message = "User deleted successfully." });
    }
}
