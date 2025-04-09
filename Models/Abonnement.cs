namespace CabloBackEnd.Models
{
    public class Abonnement
    {
        public string Type { get; set; }

        public List<Chaine> _chaines;

        public Abonnement(string type)
        {
            Type = type;
            _chaines = new List<Chaine>();
        }

        public void AddChaine(Chaine chaine)
        {
            _chaines.Add(chaine);
        }

        public void DeleteChaine(Chaine chaine)
        {
            _chaines.Remove(chaine);
        }

    }
}
