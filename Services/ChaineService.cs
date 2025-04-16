using CabloBackEnd.data;
using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public class ChaineService : IChaineService
    {
        public Chaine AddChaine(Chaine chaine)
        {
            Chaine chaineToAdd = chaine;
            chaineToAdd.Numero = GenerateNumeroChaine();
            DataSource.Chaines.Add(chaineToAdd);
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
                DataSource.Chaines.RemoveAt(ind);
                return true;
            }
        }

        public Chaine? GetChaine(int numero)
        {
            return DataSource.Chaines.FirstOrDefault(c => c.Numero == numero);
        }

        public IEnumerable<Chaine> GetChaines()
        {
            return DataSource.Chaines;
        }

        private int GenerateNumeroChaine()
        {
            int numero = DataSource.Chaines.Count + 1;
            while (isNumeroExist(numero))
            {
                numero++;
            }

            return numero;
        }

        private bool isNumeroExist(int num)
        {
            bool isExist = false;
            DataSource.Chaines.ForEach(c =>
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
            for (int j = 0; j < DataSource.Chaines.Count; j++)
            {
                if (DataSource.Chaines[j].Numero == numero)
                {
                    i = j;
                }
            }
            return i;
        }
    }
}
