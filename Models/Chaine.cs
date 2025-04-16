namespace CabloBackEnd.Models
{
    public class Chaine
    {
        public int Numero { get; set; }
        public string Nom { get; set; }
        public string Categorie { get; set; }

        public Chaine(string nom, string categorie)
        {
            Nom = nom;
            Categorie = categorie;
        }
        public Chaine(int numero, string nom, string categorie)
        {
            Nom = nom;
            Categorie = categorie;
        }
    }
}
