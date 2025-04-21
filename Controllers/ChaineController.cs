using CabloBackEnd.DTO;
using CabloBackEnd.Models;
using CabloBackEnd.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CabloBackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChaineController : ControllerBase
    {
        private IChaineService chaineService;
        private readonly HttpClient _httpClient;
        public ChaineController(IChaineService chaineService, HttpClient httpClient)
        {
            this.chaineService = chaineService;
            _httpClient = httpClient;
        }

        // GET: api/<ChaineController>
        [HttpGet]
        public IEnumerable<Chaine> Get()
        {
            return chaineService.GetChaines();
        }

        // GET api/<ChaineController>/5
        [HttpGet("{id}")]
        public ActionResult<Chaine> Get(int id)
        {
            Chaine? c = chaineService.GetChaine(id);
            if (c == null) { 
                return NotFound();
            }
            return Ok(c);
        }

        // POST api/<ChaineController>
        [HttpPost]
        public ActionResult<Chaine> Post([FromBody] Chaine chaine)
        {
            Chaine c = chaineService.AddChaine(chaine);
            return Ok(c);
        }

        // PUT api/<ChaineController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Chaine chaine)
        {
        }

        // DELETE api/<ChaineController>/5
        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] ChaineDto chaineDto)
        {
            if(chaineService.DeleteChaine(chaineDto.Numero))
            {
                //envoie de la requete post au controleur de decodeur pour ajout du decodeur
                var response = await _httpClient.PutAsJsonAsync(
                    "http://localhost:5173/api/Abonnement/removeChaine",
                    chaineDto
                 );
                return Ok();
            }
            return NotFound();
        }
    }
}
