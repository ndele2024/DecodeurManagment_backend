using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public interface IAbonnementService
    {
        public IEnumerable<Abonnement> Abonnements { get; }
        public bool AddAbonnement(Abonnement abonnement);
        public bool UpdateAbonnement(Abonnement abonnement);

        public bool DeleteAbonnement(string number);
        
    }
}
