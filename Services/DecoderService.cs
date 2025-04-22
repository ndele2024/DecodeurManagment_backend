using CabloBackEnd.data;
using CabloBackEnd.Models;
using System.Threading.Channels;

namespace CabloBackEnd.Services
{
    public class DecoderService : IDecoderService
    {
        private static List<Decoder> _decoders = DataSource.GetDecodeurs();
        private readonly int maxDecoderLength = 12;

        public IEnumerable<Decoder> Decoders { get { return _decoders; } }

        public Decoder? AddChaine(string serialNumber, Chaine chaine)
        {
            int indice = FindDecoder(serialNumber);
            if (indice == -1)
            {
                return null;
            }
            Decoder dec = _decoders[indice];
            dec.AddChaine(chaine);

            //save
            _decoders[indice] = dec;
            return dec;
        }

        public Decoder? AddChaines(string serialNumber, List<Chaine> chaines)
        {
            int indice = FindDecoder(serialNumber);
            if (indice == -1)
            {
                return null;
            }
            Decoder dec = _decoders[indice];

            chaines.ForEach(chaine => dec.AddChaine(chaine));

            //save
            _decoders[indice] = dec;
            return dec;
        }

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

        public Decoder? DeleteChaine(string serialNumber, Chaine chaine)
        {
            int indice = FindDecoder(serialNumber);
            if (indice == -1)
            {
                return null;
            }
            Decoder dec = _decoders[indice];
            dec.DeleteChaine(chaine.Numero);

            //save
            _decoders[indice] = dec;
            return dec;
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

        public Decoder? FindFreeDeoder()
        {
            if (_decoders.Count >= maxDecoderLength) {
                return null;
            }
            int index = 1;
            string number = $"127.0.10.{index}";
            while (!IsAvailable(number))
            {
                number = $"127.0.10.{++index}";
            }

            return new Decoder(number, "1234");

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
