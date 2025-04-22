using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public interface IDecoderService
    {
        public IEnumerable<Decoder> Decoders { get; }
        public bool AddDecoder(Decoder decoder);
        public bool DeleteDecoder(string number);
        public Decoder? AddChaine(string serialNumber, Chaine chaine);
        public Decoder? AddChaines(string serialNumber, List<Chaine> chaines);
        public Decoder? DeleteChaine(string serialNumber, Chaine chaine);
        Decoder? FindFreeDeoder();
    }
}
