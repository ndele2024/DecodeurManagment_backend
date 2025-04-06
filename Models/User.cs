using CabloBackEnd.DTO;
using System.Text.Json.Serialization;

namespace CabloBackEnd.Models
{
    public abstract class User
    {
        public string? Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }
        //private List<Operation> _operations  = new List<Operation>();

        public User(string id, string username, string password, Role role)
        {
            Id = id;
            UserName = username;
            Password = password;
            Role = role;
        }

        /*public IEnumerable<Operation> Operations { get { return _operations; } }
        public void AddOperation(Operation operation) 
        { 
            _operations.Add(operation);
        }
        */

       /* public UserDTO ToUserDTO()
        {
            return new UserDTO
            {
                Id = Id,
                UserName = UserName,
                Password = Password
            };
        }*/
    }

}
