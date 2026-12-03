
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public class UserService
{
    private readonly List<User> users = new();
    private int nextId = 1;

    // Get all users
    public List<User> GetAllUsers()
    {
        return users.ToList();
    }

    // Get user by ID
    public User? GetUserById(int id)
    {
        return users.FirstOrDefault(u => u.Id == id);
    }

    // Add new user
    public User AddUser(User user)
    {
        user.Id = nextId++;
        users.Add(user);

        return user;
    }

    // Update existing user
    public bool UpdateUser(int id, User updatedUser)
    {
        var existingUser = GetUserById(id);

        if (existingUser == null)
            return false;

        existingUser.Name = updatedUser.Name;
        existingUser.Email = updatedUser.Email;
        existingUser.Age = updatedUser.Age;

        return true;
    }

    // Delete user
    public bool DeleteUser(int id)
    {
        var user = GetUserById(id);

        if (user == null)
            return false;

        users.Remove(user);
        return true;
    }
}
