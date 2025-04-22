using CabloBackEnd.DTO;
using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public interface IClientService
    {
        public IEnumerable<Client> GetClients();
        public bool UpdateClient(Client client);
        public int UpdateClientPassword(string id, UserDTO userDTO);
        public int UpdateClientInfo(string id, ClientInfoDTO clientInfoDTO);
        public int UpdateClientAdress(string id, ClientAdressDTO clientAdressDTO);
        public bool updateDecoderClient(string id, Decoder decoder);
        public int UpdateClientAbonnement(string id, ClientAbonnementDTO clientAbonnementDTO);
        public Client AddClient(Client client);
        public Client? GetClient(string id);
        public IEnumerable<Decoder>? GetDecoderClient(string id);
        public Client? RemoveClient(string id);
        public int AddDecoderClient(ClientDecodeurDTO clientDecodeurDTO);
        public int DeleteDecoderClient(ClientDecodeurDTO clientDecodeurDTO);
    }
}
