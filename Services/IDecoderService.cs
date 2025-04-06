using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public interface IDecoderService
    {
        public IEnumerable<Decoder> Decoders { get; }
        public bool AddDecoder(Decoder decoder);
        public bool DeleteDecoder(string number);
        Decoder FindFreeDeoder();
    }
}
