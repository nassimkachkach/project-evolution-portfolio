using FinalProject.Data;
using FinalProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Repositories;

// Same idea as IUserRepository in Milestones 03-05,
// but the implementation uses EF Core (LINQ) instead of JSON files or Dapper + SQL.
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByUsernameAsync(string username);
    Task<bool> UsernameExistsAsync(string username);
    Task AddAsync(User user);
}

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<User?> GetByIdAsync(int id)
    {
        return _db.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    public Task<User?> GetByUsernameAsync(string username)
    {
        return _db.Users.FirstOrDefaultAsync(u => u.Username == username);
    }

    public Task<bool> UsernameExistsAsync(string username)
    {
        return _db.Users.AnyAsync(u => u.Username == username);
    }

    public async Task AddAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();    // INSERT; EF Core then fills user.Id
    }
}
