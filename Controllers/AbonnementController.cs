using CabloBackEnd.DTO;
using CabloBackEnd.Models;
using CabloBackEnd.Services;
using Microsoft.AspNetCore.Mvc;


namespace CabloBackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AbonnementController : ControllerBase
    {
        private AbonnementService abonnementService = new AbonnementService();

        // GET api/abonnements
        [HttpGet("abonnements")]
        public ActionResult<IEnumerable<Abonnement>> GetAbonnements()
        {
            var abonnements = abonnementService.GetAbonnements();
            return Ok(abonnements);
        }


        // GET api/<AbonnementController>/5
        [HttpGet("{type}")]
        public ActionResult<Abonnement> Get(String type)
        {
            Abonnement? a = abonnementService.GetAbonnement(type);
            if (a == null)
            {
                return NotFound();
            }
            return Ok(a);

        }

        // PUT api/abonnements/{type}/addChaine
        [HttpPut("abonnements/{type}/addChaine")]
        public IActionResult AddChaineToAbonnement(string type, [FromBody] ChaineDto chaineDTO)
        {
            var result = abonnementService.AddChaineToAbonnement(type, chaineDTO.Numero);
            if (result == null)
            {
                return NotFound(new { message = "Abonnement ou chaîne non trouvé" });
            }
            return Ok(result);
        }

        // PUT api/abonnements/{type}/removeChaine
        [HttpPut("abonnements/{type}/removeChaine")]
        public IActionResult RemoveChaineFromAbonnement(string type, [FromBody] ChaineDto chaineDTO)
        {
            var result = abonnementService.RemoveChaineFromAbonnement(type, chaineDTO.Numero);
            if (result == null)
            {
                return NotFound(new { message = "Abonnement ou chaîne non trouvé" });
            }
            return Ok(result);
        }

    }
}
