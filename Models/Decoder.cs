namespace CabloBackEnd.Models
{
    public class Decoder
    {
        public string SerialNumber { get; set; }
        public string Password { get; set; }

        private List<Chaine> _chaines;

        public Decoder(string number, string password) {
            SerialNumber = number;
            Password = password;
            _chaines = new List<Chaine>();
        }

        public List<Chaine> Chaines { 
            get => _chaines;
            set => _chaines = value;
        }

        public void AddChaine(Chaine chaine)
        {
            _chaines.Add(chaine);
        }

        public bool DeleteChaine(int numeroChaine)
        {
            int indice = FindChaine(numeroChaine);
            if (indice == -1)
            {
                return false;
            }
            _chaines.RemoveAt(indice);
            return true;
        }

        private int FindChaine(int numero)
        {
            int indice = -1;
            for (int i = 0; i < _chaines.Count; i++)
            {
                if (_chaines[i].Numero == numero)
                {
                    indice = i;
                    break;
                }
            }
            return indice;
        }
    }

}
