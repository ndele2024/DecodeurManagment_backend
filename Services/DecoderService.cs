using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public class DecoderService : IDecoderService
    {
        private static List<Decoder> _decoders = DataSource.GetDecodeurs();

        public IEnumerable<Decoder> Decoders { get { return _decoders; } }
        public bool AddDecoder(Decoder decoder)
        {
            if (!IsAvailable(decoder.SerialNumber))
            {
                return false;
            }

            int oldLenght = _decoders.Count;
            _decoders.Add(decoder);

            return (_decoders.Count == oldLenght + 1);
        }

        public bool DeleteDecoder(string number) 
        {
            int indice = FindDecoder(number);
            if (indice == -1) {
                return false;
            }
            _decoders.RemoveAt(indice);
            return true;
        }

        private int FindDecoder(string number)
        {
            int i = -1;
            for (int j = 0; j < _decoders.Count; j++)
            {
                if (_decoders[j].SerialNumber == number)
                {
                    i = j;
                }
            }
            return i;
        }

        private bool IsAvailable(string number)
        {
            bool result = true;

            foreach (var d in _decoders)
            {
                if (d.SerialNumber == number)
                {
                    result = false;
                    break;
                }
            }

            return result;
        }
    }
}
