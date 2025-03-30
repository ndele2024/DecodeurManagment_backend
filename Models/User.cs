namespace CabloBackEnd.Models
{
    public abstract class User
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }

        public User(string id, string username, string password, Role role)
        {
            Id = id;
            UserName = username;
            Password = password;
            Role = role;
        }
    }

}
