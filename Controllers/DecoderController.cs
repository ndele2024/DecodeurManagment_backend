using CabloBackEnd.Services;
using Microsoft.AspNetCore.Mvc;
using CabloBackEnd.Models;
using CabloBackEnd.DTO;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CabloBackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DecoderController : ControllerBase
    {
        private IDecoderService decoderService = new DecoderService();
        // GET: api/<DecoderController>
        [HttpGet]
        public IEnumerable<Decoder> Get()
        {
            return decoderService.Decoders;
        }

        // GET api/<DecoderController>/5
        [HttpGet("free")]
        public IActionResult GetFreeDecocer()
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
