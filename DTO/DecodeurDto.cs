using CabloBackEnd.Models;

namespace CabloBackEnd.DTO
{
    public class DecodeurDto
    {
        public string SerialNumber { get; set; }
        public string Password { get; set; }

        public List<Chaine> Chaines { get; set; }

        public Decoder ToDecoder()
        {
            Decoder dec =  new Decoder(this.SerialNumber, this.Password);
            dec.Chaines = Chaines;
            return dec;
        }
    }
}
