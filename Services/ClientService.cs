using CabloBackEnd.data;
using CabloBackEnd.DTO;
using CabloBackEnd.Models;
using Microsoft.AspNetCore.Http;

namespace CabloBackEnd.Services
{
    public class ClientService : IClientService
    {
        //private static List<Client> clients = DataSource.Clients;

        /* public ClientService() {
             clients =  DataSource.GetClients();
         }*/

        //retourne la liste des clients
        public IEnumerable<Client> GetClients() 
        {
            return DataSource.Clients;
        }

        //retourne un client : id passé en paramètre
        public Client? GetClient(string id)
        {
            return DataSource.Clients.FirstOrDefault(c => c.Id == id);
        }

        public IEnumerable<Abonnement> GetAbonnements()
        {
            return DataSource.Abonnements;
        }

        public IEnumerable<Chaine> GetChaines()
        {
            return DataSource.Chaines;
        }

        public Abonnement AddChaineToAbonnement(string type, int chaineNumero)
        {
            var abonnement = DataSource.Abonnements.FirstOrDefault(a => a.Type == type);
            if (abonnement == null)
            {
                return null;
            }

            var chaine = DataSource.Chaines.FirstOrDefault(c => c.Numero == chaineNumero);
            if (chaine == null)
            {
                return null;
            }

            // Vérifier si la chaîne est déjà dans l'abonnement
            if (!abonnement.Chaines.Any(c => c.Numero == chaineNumero))
            {
                abonnement.AddChaine(chaine);
            }

            return abonnement;
        }

        public Abonnement RemoveChaineFromAbonnement(string type, int chaineNumero)
        {
            var abonnement = DataSource.Abonnements.FirstOrDefault(a => a.Type == type);
            if (abonnement == null)
            {
                return null;
            }

            var chaine = abonnement.Chaines.FirstOrDefault(c => c.Numero == chaineNumero);
            if (chaine == null)
            {
                return null;
            }

            abonnement.DeleteChaine(chaine);
            return abonnement;
        }

        //ajoute un client
        public Client AddClient(Client client) 
        {
            Client clientToAdd = client;
            clientToAdd.Id = GenerateUserId();
            DataSource.Clients.Add(clientToAdd);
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
                DataSource.Clients.RemoveAt(ind);
                //DataSource.Clients.ForEach(c => Console.WriteLine(c.Id));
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
                DataSource.Clients[i] = newClient;
                return true;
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
                DataSource.Clients[i].Password = userDTO.Password;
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
                DataSource.Clients[i].LastName = clientInfoDTO.LastName;
                DataSource.Clients[i].FirstName = clientInfoDTO.FirstName;
                DataSource.Clients[i].DateOfBirth = clientInfoDTO.DateOfBirth;
                DataSource.Clients[i].Phone = clientInfoDTO.Phone;
                DataSource.Clients[i].Email = clientInfoDTO.Email;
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
                DataSource.Clients[i].Adress = new Adress(clientAdressDTO.Street, clientAdressDTO.City, clientAdressDTO.ZipCode, clientAdressDTO.Country);
                return 1;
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
                DataSource.Clients[i].Abonnement = new Abonnement(clientAbonnementDTO.Type);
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
                DataSource.Clients[i].AddDecoder(clientDecodeurDTO.ToDecoder());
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
               if(DataSource.Clients[i].DeleteDecoder(clientDecodeurDTO.SerialNumber))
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
                if (DataSource.Clients[j].Id == id)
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
