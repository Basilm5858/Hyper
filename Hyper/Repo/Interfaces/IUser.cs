using Hyper.Models;

namespace Hyper.Repo.Interfaces
{
    public interface IUser
    {
        public List<User> GetUsers();
        public User GetUserById(int id);
        public void AddUser(User user);
        public void UpdateUser(User user);
        public void DeleteUser(int id);
        public List<User> GetUserByName(string name);

    }
}
