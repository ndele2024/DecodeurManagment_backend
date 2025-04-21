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
        private IAbonnementService abonnementService;

        public AbonnementController(IAbonnementService abonnementService)
        {
            this.abonnementService = abonnementService;
        }

    

        // GET api/abonnements
        [HttpGet]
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

        // PUT api/abonnement/{type}/addChaine
        [HttpPut("{type}/addChaine")]
        public IActionResult AddChaineToAbonnement(string type, [FromBody] Chaine chaine)
        {
            var result = abonnementService.AddChaineToAbonnement(type, chaine);
            if (result == null)
            {
                return NotFound(new { message = "Abonnement ou chaîne non trouvé" });
            }
            return Ok(result);
        }

        // PUT api/abonnement/{type}/removeChaine
        [HttpPut("{type}/removeChaine")]
        public IActionResult RemoveChaineFromAbonnement(string type, [FromBody] ChaineDto chaineDTO)
        {
            var result = abonnementService.RemoveChaineFromAbonnement(type, chaineDTO.Numero);
            if (result == null)
            {
                return NotFound(new { message = "Abonnement ou chaîne non trouvé" });
            }
            return Ok(result);
        }

        [HttpPut("removeChaine")]
        public IActionResult RemoveChaineFromAllAbonnement([FromBody] ChaineDto chaineDTO)
        {
            abonnementService.RemoveChaineFromAbonnements(chaineDTO.Numero);
            
            return Ok();
        }

    }
}
