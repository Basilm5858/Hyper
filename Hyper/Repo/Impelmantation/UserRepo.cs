using Hyper.Models;
using Hyper.Repo.Interfaces;

namespace Hyper.Repo.Impelmantation
{
    public class UserRepo : IUser
    {
        private readonly My_AppContext _c;
        public UserRepo(My_AppContext c)
        {
            _c = c;
        }
        public List<User> GetUsers()
        {
            return _c.Users.ToList();
        }
        public User GetUserById(int id)
        {
            return _c.Users.Find(id);
        }
        public void AddUser(User user)
        {
            _c.Users.Add(user);
            _c.SaveChanges();
        }
        public void UpdateUser(User user)
        {
            _c.Users.Update(user);
            _c.SaveChanges();
        }
        public void DeleteUser(int id)
        {
            var user = _c.Users.Find(id);
            if (user != null)
            {
                _c.Users.Remove(user);
                _c.SaveChanges();
            }
        }
        public List<User> GetUserByName(string name)
        {
            return _c.Users
                .Where(u => u.Name.Contains(name))
                .ToList();
        }

    }
}
