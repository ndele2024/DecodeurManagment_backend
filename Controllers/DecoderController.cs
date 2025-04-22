using CabloBackEnd.Services;
using Microsoft.AspNetCore.Mvc;
using CabloBackEnd.Models;
using CabloBackEnd.DTO;
using System.Threading.Channels;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CabloBackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DecoderController : ControllerBase
    {
        private IDecoderService decoderService;

        public DecoderController(IDecoderService decoderService)
        {
            this.decoderService = decoderService;
        }


        // GET: api/<DecoderController>
        [HttpGet]
        public IEnumerable<Decoder> Get()
        {
            return decoderService.Decoders;
        }

        // GET api/<DecoderController>/5
        [HttpGet("free")]
        public IActionResult GetFreeDecoder()
        {
            //trouver un decodeur pas encore attribuer
            Decoder decoder = decoderService.FindFreeDeoder();
            if (decoder == null) {
                return NotFound("aucun decodeur disponible");
            }

            return Ok(decoder);
        }
        

        // POST api/<DecoderController>
        [HttpPost]
        public IActionResult Post([FromBody] ClientDecodeurDTO clientDecodeurDTO)
        {
            if (decoderService.AddDecoder(clientDecodeurDTO.ToDecoder()))
            {
                return Ok();
            }
            return BadRequest();
        }

        [HttpPut("{id}/add-chaine")]
        public ActionResult<Decoder> AddChaine(string id, [FromBody] Chaine chaine)
        {
            Decoder? dec = decoderService.AddChaine(id, chaine);
            if (dec != null)
            {
                return Ok(dec);
            }
            return NotFound();
        }

        [HttpPut("{id}/add-chaines")]
        public ActionResult<Decoder> AddChaines(string id, [FromBody] List<Chaine> chaines)
        {
            Decoder? dec = decoderService.AddChaines(id, chaines);
            if (dec != null)
            {
                return Ok(dec);
            }
            return NotFound();
        }

        [HttpPut("{id}/delete-chaine")]
        public ActionResult<Decoder> DeleteChaine(string id, [FromBody] Chaine chaine)
        {
            Decoder? dec = decoderService.DeleteChaine(id, chaine);
            if (dec != null)
            {
                return Ok(dec);
            }
            return NotFound();
        }

        // DELETE api/<DecoderController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            if (decoderService.DeleteDecoder(id))
            {
                return Ok();
            }
            return NotFound();
        }
    }
}
