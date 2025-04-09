using CabloBackEnd.Models;
using System.Security.Cryptography;

namespace CabloBackEnd
{
    public class DataSource
    {
        public static List<User> Users { get; set; } = new List<User>
            {
               new Admin("user1", "admin1", "Maxi","0000", Role.Admin),
               new Client("user2", "client1", "9999", Role.Client,"Super C",null,null,"spc@email","819-905-6750", new Adress("1456 Bell street", "Beloeil", "C9X 7J8", "Canada"), TypeClient.Company),
               new Client("user3", "client2", "1234", Role.Client,"Metro",null,null,"met@email","438-100-2366", new Adress("555 8th street", "Laval", "H0C 3F2", "Canada"), TypeClient.Company ),
               new Client("user4", "client3", "1234", Role.Client,"Hotel Deluxe",null,null,"deluxe@email","541-100-2370", new Adress("111 rue toupin", "Shawi", "A5F 3J7", "Canada"), TypeClient.Company),
               new Client("user5", "client4", "4444", Role.Client,"BOB","JUDE","1990-01-01","judeb@email","819-200-6541", new Adress("103 rue fagot", "LACHINE", "F4D 8Y6", "Canada"), TypeClient.Individual),
            };

        public static IEnumerable<User> GetUsers()
        {
            return Users;
        }

        public static List<Abonnement> GetAbonnements() { 
            Abonnement a1 = new Abonnement("Gold");
            a1.AddChaine(new Chaine(42, "ICI Télé", "Culture"));
            a1.AddChaine(new Chaine(17, "TVA", "Information"));
            a1.AddChaine(new Chaine(89, "Télé Québec", "Éducation"));
            a1.AddChaine(new Chaine(5, "LCN", "Information"));
            a1.AddChaine(new Chaine(63, "RDS", "Sport"));
            a1.AddChaine(new Chaine(28, "Canal D", "Documentaire"));
            a1.AddChaine(new Chaine(95, "Z télé", "Comédie"));
            a1.AddChaine(new Chaine(71, "Historia", "Histoire"));
            a1.AddChaine(new Chaine(12, "Séries+", "Divertissement"));
            a1.AddChaine(new Chaine(36, "Télétoon", "Jeunesse"));

            Abonnement a2 = new Abonnement("Premium");
            a2.AddChaine(new Chaine(5, "LCN", "Information"));
            a2.AddChaine(new Chaine(63, "RDS", "Sport"));
            a2.AddChaine(new Chaine(28, "Canal D", "Documentaire"));
            a2.AddChaine(new Chaine(95, "Z télé", "Comédie"));
            a2.AddChaine(new Chaine(71, "Historia", "Histoire"));
            a2.AddChaine(new Chaine(12, "Séries+", "Divertissement"));
            a2.AddChaine(new Chaine(36, "Télétoon", "Jeunesse"));

            Abonnement a3 = new Abonnement("Classique");
            a3.AddChaine(new Chaine(95, "Z télé", "Comédie"));
            a3.AddChaine(new Chaine(17, "TVA", "Information"));
            a3.AddChaine(new Chaine(71, "Historia", "Histoire"));
            a3.AddChaine(new Chaine(12, "Séries+", "Divertissement"));
            a3.AddChaine(new Chaine(36, "Télétoon", "Jeunesse"));

            return new List<Abonnement> { a1, a2, a3 };
                
        }

        

        public static List<Client> GetClients() {
            Client c1 = new Client("user2", "client1", "9999", Role.Client, "Super C", null, null, "spc@email", "819-905-6750", new Adress("1456 Bell street", "Beloeil", "C9X 7J8", "Canada"), TypeClient.Company);
            c1.AddDecoder(new Decoder("127.0.10.1", "1234"));
            c1.AddDecoder(new Decoder("127.0.10.2", "1234"));
            c1.AddAbonnement(GetAbonnements().ElementAt(0));

            Client c2 = new Client("user3", "client2", "1234", Role.Client, "Metro", null, null, "met@email", "438-100-2366", new Adress("555 8th street", "Laval", "H0C 3F2", "Canada"), TypeClient.Company);
            c2.AddDecoder(new Decoder("127.0.10.3", "1234"));
            c2.AddDecoder(new Decoder("127.0.10.4", "1234"));
            c2.AddAbonnement(GetAbonnements().ElementAt(1));

            Client c3 = new Client("user4", "client3", "1234", Role.Client, "Hotel Deluxe", null, null, "deluxe@email", "541-100-2370", new Adress("111 rue toupin", "Shawi", "A5F 3J7", "Canada"), TypeClient.Company);
            c3.AddDecoder(new Decoder("127.0.10.5", "1234"));
            c3.AddDecoder(new Decoder("127.0.10.6", "1234"));
            c3.AddAbonnement(GetAbonnements().ElementAt(1));

            Client c4 = new Client("user5", "client4", "4444", Role.Client, "BOB", "JUDE", "1990-01-01", "judeb@email", "819-200-6541", new Adress("103 rue fagot", "LACHINE", "F4D 8Y6", "Canada"), TypeClient.Individual);
            c4.AddDecoder(new Decoder("127.0.10.7", "1234"));
            c4.AddDecoder(new Decoder("127.0.10.8", "1234"));
            c4.AddAbonnement(GetAbonnements().ElementAt(2));

            return new List<Client>
            {
               c1,
               c2,
               c3,
               c4
            };
        }

        public static List<Decoder> GetDecodeurs()
        {

            return new List<Decoder>
            {
                new Decoder("127.0.10.1", "1234"),
                new Decoder("127.0.10.2", "1234"),
                new Decoder("127.0.10.3", "1234"),
                new Decoder("127.0.10.4", "1234"),
                new Decoder("127.0.10.5", "1234"),
                new Decoder("127.0.10.6", "1234"),
                new Decoder("127.0.10.7", "1234"),
                new Decoder("127.0.10.8", "1234")
            };
        }

        public static List<Chaine> GetChaines()
        {
            return new List<Chaine>
            {
                new Chaine(42, "ICI Télé", "Culture"),
                new Chaine(17, "TVA", "Information"),
                new Chaine(89, "Télé Québec", "Éducation"),
                new Chaine(5, "LCN", "Information"),
                new Chaine(63, "RDS", "Sport"),
                new Chaine(28, "Canal D", "Documentaire"),
                new Chaine(95, "Z télé", "Comédie"),
                new Chaine(71, "Historia", "Histoire"),
                new Chaine(12, "Séries+", "Divertissement"),
                new Chaine(36, "Télétoon", "Jeunesse")

            };
        }

    }
}
