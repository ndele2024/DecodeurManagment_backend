namespace CabloBackEnd.Models
{
    public class Decoder
    {
        public string SerialNumber { get; set; }
        public string Password { get; set; }
        public int State { get; set; }

        public Decoder(string number, string password, int state) {
            SerialNumber = number;
            Password = password;
            State = state;
        }
    }

}
