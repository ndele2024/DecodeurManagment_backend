using CabloBackEnd.Models;

namespace CabloBackEnd.DTO
{
    public class ClientAbonnementDTO
    {
        public string Id { get; set; }
        public string Type { get; set; }

        public Abonnement ToAbonnement()
        {
            return new Abonnement(this.Type);
        }
    }
}
