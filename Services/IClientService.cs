using CabloBackEnd.DTO;
using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public interface IClientService
    {
        public IEnumerable<Client> GetClients();
        public bool UpdateClient(Client client);
        public int UpdateClientAbonnement(string id, ClientAbonnementDTO clientAbonnementDTO);
        public Client AddClient(Client client);
        public Client? GetClient(string id);
        public bool RemoveClient(string id);
        public int AddDecoderClient(ClientDecodeurDTO clientDecodeurDTO);
        public int DeleteDecoderClient(ClientDecodeurDTO clientDecodeurDTO);
    }
}
