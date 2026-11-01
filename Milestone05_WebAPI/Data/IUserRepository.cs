using Milestone05_WebAPI.Models;

namespace Milestone05_WebAPI.Data;

public interface IUserRepository
{
    List<User> GetAll();
    User? GetById(int id);
    User? GetByUsername(string username);
    void Add(User user);
}
