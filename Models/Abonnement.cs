namespace CabloBackEnd.Models
{
    public class Abonnement
    {
        public string Type { get; set; }

        private List<Chaine> _chaines;

        public Abonnement(string type)
        {
            Type = type;
            _chaines = new List<Chaine>();
        }

        public IEnumerable<Chaine> Chaines
        {
            get { return _chaines; }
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
