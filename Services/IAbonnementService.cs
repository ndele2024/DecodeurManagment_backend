using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public interface IAbonnementService
    {
        public IEnumerable<Abonnement> GetAbonnements();
        public Abonnement? GetAbonnement(String type);
        public Abonnement? AddChaineToAbonnement(string type, Chaine chaine);
        public Abonnement? RemoveChaineFromAbonnement(string type, int chaineNumero);
        public void RemoveChaineFromAbonnements(int chaineNumero);
    }
}
