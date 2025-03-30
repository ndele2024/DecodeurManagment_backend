namespace CabloBackEnd.Models
{
    public class Admin : User
    {
        public string IdAdmin { get; set; }
        public Admin(string id, string idAdmin, string username, string password, Role role) : base(id, username, password, role)
        {
            IdAdmin = idAdmin; 
        }
    }
}
