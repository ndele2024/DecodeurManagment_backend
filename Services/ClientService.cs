using CabloBackEnd.DTO;
using CabloBackEnd.Models;
using Microsoft.AspNetCore.Http;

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
        public Client AddClient(Client client) 
        {
            Client clientToAdd = client;
            clientToAdd.Id = GenerateUserId();
            clients.Add(clientToAdd);
            DataSource.Users.Add(clientToAdd);
            return clientToAdd;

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
        public int UpdateClientAbonnement(string id, ClientAbonnementDTO clientAbonnementDTO)
        {
            int i = FindClient(clientAbonnementDTO.Id);
            if (i == -1)
            {
                return 0;
            }
            else
            {
                clients[i].abonnement = new Abonnement(clientAbonnementDTO.Type);
                return 1;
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
                clients[i].AddDecoder(clientDecodeurDTO.ToDecoder());
                return 1;  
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

        private string GenerateUserId()
        {
            int indiceUser = DataSource.Users.Count + 1;
            string userId=$"user{indiceUser}";
            while (isUserIdExist(userId))
            {
                userId = $"user{indiceUser++}";
            }

            return userId;
        }

        private bool isUserIdExist(string id)
        {
            bool isExist = false;
            DataSource.Users.ForEach(u =>
            {
                if (u.Id == id)
                {
                    isExist = true;
                }
            });
            return isExist;
        }

    }
}
