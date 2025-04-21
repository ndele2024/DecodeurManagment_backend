using CabloBackEnd.data;
using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public class AbonnementService : IAbonnementService
    {
        private static List<Abonnement> abonnements = DataSource.Abonnements;
        public IEnumerable<Abonnement> GetAbonnements() { 
            return abonnements;
        }

        public Abonnement? GetAbonnement(String type) {
            return abonnements.Find(a => a.Type == type);
        }

        public Abonnement? AddChaineToAbonnement(string type, Chaine chaine)
        {
            var i = FindAbonnement(type);
            if (i == -1)
            {
                return null;
            }
            Abonnement abonnement = abonnements[i];

            // Vérifier si la chaîne est déjà dans l'abonnement
            if (!abonnement.Chaines.Any(c => c.Numero == chaine.Numero))
            {
                abonnement.AddChaine(chaine);
            }
            //save into list
            abonnements[i] = abonnement;

            return abonnement;
        }



        public Abonnement? RemoveChaineFromAbonnement(string type, int chaineNumero)
        {
            var i = FindAbonnement(type);
            if (i == -1)
            {
                return null;
            }

            Abonnement abonnement = abonnements[i];

            if(abonnement.DeleteChaine(chaineNumero))
            {
                abonnements[i] = abonnement;
            }

            return abonnement;
        }


        public void RemoveChaineFromAbonnements(int chaineNumero)
        {
            List<Abonnement> _abonnements = new List<Abonnement>();
            abonnements.ForEach(a =>
            {
                a.DeleteChaine(chaineNumero);
                _abonnements.Add(a);
            });
            abonnements = _abonnements;
        }

        private int FindAbonnement(string type)
        {
            int i = -1;
            for (int j = 0; j < abonnements.Count; j++)
            {
                if (abonnements[j].Type == type)
                {
                    i = j;
                    break;
                }
            }
            return i;
        }

    }
}
