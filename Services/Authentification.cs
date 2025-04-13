using CabloBackEnd.data;
using CabloBackEnd.Models;

namespace CabloBackEnd.Services

{
    public class Authentification : IAuthentification
    {
        private IEnumerable<User> users = DataSource.Users;
        
        public User? findUser(string username, string password)
        {
            return users.FirstOrDefault(u => u.UserName == username && u.Password == password);
        }

        public IEnumerable<User> getUsers()
        {
            return users;
        }

        public User? getUserById(string id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }
    }
}
