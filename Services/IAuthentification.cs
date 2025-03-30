using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public interface IAuthentification
    {
        public User? findUser(string username, string password);
        public IEnumerable<User> getUsers();
        public User? getUserById(string id);
        //void Logout(string token);
    }
}
