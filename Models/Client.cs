using CabloBackEnd.DTO;

namespace CabloBackEnd.Models
{
    public class Client : User
    {
        public string LastName { get; set; }
        public string? FirstName { get; set; }
        public string? DateOfBirth { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Adress Adress { get; set; }
        public TypeClient Type { get; set; }
        public Abonnement Abonnement { get; set; }

        private List<Decoder> _decoders;


        public Client(string id, string username, string password, Role role, string lastName, string? firstName,
                      string? dateOfBirth, string email, string phone, Adress adress, TypeClient type, Abonnement abonnement) : base(id, username, password, role)
        {
            
            LastName = lastName;
            FirstName = firstName;
            DateOfBirth = dateOfBirth;
            Email = email;
            Phone = phone;
            Adress = adress;
            Type = type;
            _decoders = new List<Decoder>();
            Abonnement = abonnement;
        }

        public void AddAbonnement(Abonnement abo)
        {
            Abonnement = abo;
        }

        public IEnumerable<Decoder> Decoders
        {
            get => _decoders;
        }

        public void AddDecoder(Decoder decoder)
        {
            _decoders.Add(decoder);
        }

        public Decoder? GetDecoder(string number)
        {
            return _decoders.Find(d => d.SerialNumber == number);
        }

        public bool DeleteDecoder(string number)
        {
            int indice = FindDecoder(number);
            if (indice == -1)
            {
                return false;
            }
            _decoders.RemoveAt(indice);
            return true;
        }

        public bool UpdateDecoder(Decoder dec)
        {
            int indice = FindDecoder(dec.SerialNumber);
            if (indice == -1)
            {
                return false;
            }
            _decoders[indice] = dec;
            return true;
        }

        private int FindDecoder(string number)
        {
            
            for (int i = 0; i < _decoders.Count; i++)
            {
                if (_decoders[i].SerialNumber == number)
                {
                    return i;
                }  
            }
            return -1;
        }


    }
}
