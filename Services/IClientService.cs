using CabloBackEnd.DTO;
using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public interface IClientService
    {
        public IEnumerable<Client> GetClients();
        public bool UpdateClient(Client client);
        public int UpdateClientAbonnement(string id, ClientAbonnementDTO clientAbonnementDTO);
        public int UpdateClientPassword(string id, UserDTO userDTO);
        public int UpdateClientInfo(string id, ClientInfoDTO clientInfoDTO);
        public int UpdateClientAdress(string id, ClientAdressDTO clientAdressDTO);
        public IEnumerable<Abonnement> GetAbonnements();
        public IEnumerable<Chaine> GetChaines();
        public Abonnement AddChaineToAbonnement(string type, int chaineNumero);
        public Abonnement RemoveChaineFromAbonnement(string type, int chaineNumero);

        public Client AddClient(Client client);
        public Client? GetClient(string id);
        public bool RemoveClient(string id);
        public int AddDecoderClient(ClientDecodeurDTO clientDecodeurDTO);
        public int DeleteDecoderClient(ClientDecodeurDTO clientDecodeurDTO);
    }
}
