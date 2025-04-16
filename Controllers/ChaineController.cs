using CabloBackEnd.Models;
using CabloBackEnd.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CabloBackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChaineController : ControllerBase
    {
        private IChaineService chaineService = new ChaineService();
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
        [HttpDelete("{numero}")]
        public IActionResult Delete(int numero)
        {
            if(chaineService.DeleteChaine(numero))
            {
                return Ok();
            }
            return NotFound();
        }
    }
}
