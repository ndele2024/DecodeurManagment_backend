using CabloBackEnd.data;
using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public class AbonnementService
    {

        public IEnumerable<Abonnement> GetAbonnements() { 
            return DataSource.Abonnements;
        }

        public Abonnement? GetAbonnement(String type) {
            return DataSource.Abonnements.Find(a => a.Type == type);
        }

        public Abonnement? AddChaineToAbonnement(string type, int chaineNumero)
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



        public Abonnement? RemoveChaineFromAbonnement(string type, int chaineNumero)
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

    }
}
