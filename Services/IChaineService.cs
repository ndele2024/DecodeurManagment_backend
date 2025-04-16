using CabloBackEnd.Models;

namespace CabloBackEnd.Services
{
    public interface IChaineService
    {
        public IEnumerable<Chaine> GetChaines();
        public Chaine? GetChaine(int numero);
        public Chaine AddChaine (Chaine chaine);
        public bool DeleteChaine(int numero);

    }
}
