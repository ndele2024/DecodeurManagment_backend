using CabloBackEnd.Models;

namespace CabloBackEnd.DTO
{
    public class ClientDecodeurDTO
    {
        public string Id { get; set; }
        public string SerialNumber { get; set; }
        public string Password { get; set; }

        public Decoder ToDecoder()
        {
            return new Decoder(this.SerialNumber, this.Password);
        }
    }
    
    
}
