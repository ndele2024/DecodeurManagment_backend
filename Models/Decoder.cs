namespace CabloBackEnd.Models
{
    public class Decoder
    {
        public string SerialNumber { get; set; }
        public string Password { get; set; }

        public Decoder(string number, string password) {
            SerialNumber = number;
            Password = password;

        }
    }

}
