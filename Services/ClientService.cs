using CabloBackEnd.DTO;
using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public class ClientService : IClientService
    {
        private static List<Client> clients = DataSource.GetClients();

        /* public ClientService() {
             clients =  DataSource.GetClients();
         }*/

        //retourne la liste des clients
        public IEnumerable<Client> GetClients() 
        { 
            return clients; 
        }

        //retourne un client : id passé en paramètre
        public Client? GetClient(string id)
        {
            return clients.FirstOrDefault(c => c.Id == id);
        }

        //ajoute un client
        public bool AddClient(Client client) 
        {
            int oldTaille = clients.Count;
            clients.Add(client);
            if (clients.Count == oldTaille + 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool RemoveClient(string id) 
        {
            var ind = FindClient(id);
            if (ind == -1)
            {
                return false;
            }
            else
            {
                clients.RemoveAt(ind); 
                clients.ForEach(c => Console.WriteLine(c.Id));
                return true;
            }
        }

        public bool UpdateClient(Client newClient)
        {
            int i = FindClient(newClient.Id);
            if (i == -1) //client not found
            {
                return false;
            }
            else
            {
               //update client
               clients[i] = newClient;
                return true;
            }
        }

        public int AddDecoderClient(ClientDecodeurDTO clientDecodeurDTO)
        {
            int i = FindClient(clientDecodeurDTO.Id);
            if (i == -1)
            {
                return 0;
            }
            else
            {
                if (!IsAvailable(clientDecodeurDTO.SerialNumber))
                {
                    return 1;             
                }
                else
                {
                    clients[i].AddDecoder(new Decoder(clientDecodeurDTO.SerialNumber, clientDecodeurDTO.Password, clientDecodeurDTO.State));
                    return 2;
                }
            }
        }

        public int DeleteDecoderClient(ClientDecodeurDTO clientDecodeurDTO)
        {
            int i = FindClient(clientDecodeurDTO.Id);
            if (i == -1)
            {
                return 0;
            }
            else
            {
               if(clients[i].DeleteDecoder(clientDecodeurDTO.SerialNumber))
                {
                    return 2;
                }
                else
                {
                    return 1;
                }
                
            }

        }

        private int FindClient(string id)
        {
            int i = -1;
            for(int j=0; j < clients.Count; j++)
            {
                if (clients[j].Id == id)
                {
                    i = j;
                }
            }
            return i;
        }

        private bool IsAvailable(string number)
        {
            bool result = true;
            foreach(var c in clients) {
                foreach (var item in c.Decoders)
                {
                    if (item.SerialNumber == number)
                    {
                        result = false;
                        break;
                    }
                }
            }
            return result;
        }
    }
}
