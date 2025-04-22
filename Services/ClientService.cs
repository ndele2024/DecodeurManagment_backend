using CabloBackEnd.data;
using CabloBackEnd.DTO;
using CabloBackEnd.Models;
using Microsoft.AspNetCore.Http;

namespace CabloBackEnd.Services
{
    public class ClientService : IClientService
    {
        private static List<Client> _clients = DataSource.Clients;

        /* public ClientService() {
             clients =  DataSource.GetClients();
         }*/

        //retourne la liste des clients
        public IEnumerable<Client> GetClients() 
        { 
            return _clients; 
        }

        //retourne un client : id passé en paramètre
        public Client? GetClient(string id)
        {
            return _clients.FirstOrDefault(c => c.Id == id);
        }

        public IEnumerable<Decoder>? GetDecoderClient(string id)
        {
            Client? client = GetClient(id);
            if (client == null)
            {
                return null;
            }
            return client.Decoders;
        }

        //ajoute un client
        public Client AddClient(Client client) 
        {
            Client clientToAdd = client;
            clientToAdd.Id = GenerateUserId();
            _clients.Add(clientToAdd);
            DataSource.Users.Add(clientToAdd);
            return clientToAdd;

        }

        public Client? RemoveClient(string id) 
        {
            var ind = FindClient(id);
            if (ind == -1)
            {
                return null;
            }
            else
            {
                Client c = _clients[ind];
                _clients.RemoveAt(ind);
                //DataSource.Clients.ForEach(c => Console.WriteLine(c.Id));
                return c;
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
                _clients[i] = newClient;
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
                _clients[i].Abonnement = new Abonnement(clientAbonnementDTO.Type);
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
                _clients[i].AddDecoder(clientDecodeurDTO.ToDecoder());
                return 1;  
            }
        }
        public int UpdateClientPassword(string id, UserDTO userDTO)
        {
            int i = FindClient(id);
            if (i == -1) //client not found
            {
                return 0;
            }
            else
            {
                _clients[i].Password = userDTO.Password;
                return 1;
            }
        }


        public int UpdateClientInfo(string id, ClientInfoDTO clientInfoDTO)
        {
            int i = FindClient(clientInfoDTO.Id);
            if (i == -1)
            {
                return 0;
            }
            else
            {
                _clients[i].LastName = clientInfoDTO.LastName;
                _clients[i].FirstName = clientInfoDTO.FirstName;
                _clients[i].DateOfBirth = clientInfoDTO.DateOfBirth;
                _clients[i].Phone = clientInfoDTO.Phone;
                _clients[i].Email = clientInfoDTO.Email;
                return 1;
            }
        }


        public int UpdateClientAdress(string id, ClientAdressDTO clientAdressDTO)
        {
            int i = FindClient(clientAdressDTO.Id);
            if (i == -1)
            {
                return 0;
            }
            else
            {
                _clients[i].Adress = new Adress(clientAdressDTO.Street, clientAdressDTO.City, clientAdressDTO.ZipCode, clientAdressDTO.Country);
                return 1;
            }
        }

        public bool updateDecoderClient(string id, Decoder decoder)
        {
            int i = FindClient(id);
            if (i == -1)
            {
                return false;
            }
            return _clients[i].UpdateDecoder(decoder);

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
               if(_clients[i].DeleteDecoder(clientDecodeurDTO.SerialNumber))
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
            for(int j=0; j < DataSource.Clients.Count; j++)
            {
                if (_clients[j].Id == id)
                {
                    i = j;
                    break;
                }
            }
            return i;
        }

        private string GenerateUserId()
        {
            int indiceUser = _clients.Count + 1;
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
            _clients.ForEach(u =>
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
