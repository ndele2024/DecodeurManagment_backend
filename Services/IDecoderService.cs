using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public interface IDecoderService
    {
        public IEnumerable<Decoder> Decoders { get; }
        public bool AddDecoder(Decoder decoder);
        public bool DeleteDecoder(string number);
        public bool AddChaine(string serialNumber, Chaine chaine);
        public bool AddChaines(string serialNumber, List<Chaine> chaines);
        public bool DeleteChaine(string serialNumber, Chaine chaine);
        Decoder? FindFreeDeoder();
    }
}
