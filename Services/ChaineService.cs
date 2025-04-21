using CabloBackEnd.data;
using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public class ChaineService : IChaineService
    {
        private static List<Chaine> chaines = DataSource.Chaines;
        const int MAX_CHAINE = 100;
        public Chaine AddChaine(Chaine chaine)
        {
            Chaine chaineToAdd = chaine;
            chaineToAdd.Numero = GenerateNumeroChaine();
            chaines.Add(chaineToAdd);
            return chaineToAdd;
        }

        public bool DeleteChaine(int numero)
        {
            var ind = FindChaine(numero);
            if (ind == -1)
            {
                return false;
            }
            else
            {
                chaines.RemoveAt(ind);

                return true;
            }
        }

        public Chaine? GetChaine(int numero)
        {
            return chaines.FirstOrDefault(c => c.Numero == numero);
        }

        public IEnumerable<Chaine> GetChaines()
        {
            List<Chaine> _chaines = chaines;
            _chaines.Sort((c1, c2) => c1.Numero.CompareTo(c2.Numero));
            return _chaines;
        }

        private int GenerateNumeroChaine()
        {
            Random rnd = new Random();
            int numero = 0;
            do
            {
                numero = rnd.Next(1, MAX_CHAINE+1); // Génère un nombre entre 1 et 100 inclus
            }
            while (isNumeroExist(numero)) ;
            return numero;
        }

        private bool isNumeroExist(int num)
        {
            bool isExist = false;
            chaines.ForEach(c =>
            {
                if (c.Numero == num)
                {
                    isExist = true;
                }
            });
            return isExist;
        }

        private int FindChaine(int numero)
        {
            int i = -1;
            for (int j = 0; j < chaines.Count; j++)
            {
                if (chaines[j].Numero == numero)
                {
                    i = j;
                }
            }
            return i;
        }
    }
}
