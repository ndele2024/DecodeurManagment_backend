using CabloBackEnd.DTO;
using CabloBackEnd.Models;
using System.Text;

namespace CabloBackEnd.Services
{
    public class AbonnementService : IAbonnementService
    {
        private static List<Abonnement> _abonnements = DataSource.GetAbonnements();
        private static List<Client> clients = DataSource.GetClients();
        public IEnumerable<Abonnement> Abonnements { get { return _abonnements; } }

        public bool AddAbonnement(Abonnement abonnement)
        {
            throw new NotImplementedException();
        }

        

        private int FindClient(string id)
        {
            int i = -1;
            for (int j = 0; j < clients.Count; j++)
            {
                if (clients[j].Id == id)
                {
                    i = j;
                }
            }
            return i;
        }


        public bool DeleteAbonnement(string number)
        {
            throw new NotImplementedException();
        }
    }
}
