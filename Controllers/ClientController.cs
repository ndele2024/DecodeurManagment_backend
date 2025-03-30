using CabloBackEnd.Services;
using CabloBackEnd.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Net;
using CabloBackEnd.DTO;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CabloBackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private IClientService clientService = new ClientService();

        // GET: api/<ClientController>
        [HttpGet]
        public IEnumerable<Client> Get()
        {
            return clientService.GetClients();
        }

        // GET api/<ClientController>/5
        [HttpGet("{id}")]
        public ActionResult<Client> Get(string id)
        {
            Client? client =  clientService.GetClient(id);
            if (client == null)
            {
                return NotFound();
            }
            else
            {
                return client;
            }
        }

        // POST api/<ClientController>
        [HttpPost]
        public IActionResult Post([FromBody] Client client)
        {
            if (clientService.AddClient(client))
            {
                return Ok();
            }
            return BadRequest();
        }

        // PUT api/<ClientController>/5
        [HttpPut("updateAll/{id}")]
        public IActionResult UpdateAll(string id, [FromBody] Client newClient)
        {
            if (id != newClient.Id)
            {
                return BadRequest();
            }
            
            if (clientService.UpdateClient(newClient))
            {
                return(Ok());
            }
            else
            {
                return NotFound();
            }
            
        }

        [HttpPut("addDecoder/{id}")]
        public IActionResult AddDecoder(string id, [FromBody] ClientDecodeurDTO clientDecodeurDTO)
        {
            if (id != clientDecodeurDTO.Id)
            {
                return BadRequest("incorrect client Id");
            }

            int result = clientService.AddDecoderClient(clientDecodeurDTO);
            if (result == 0)
            {
                return NotFound();
            }
            else if (result == 1)
            {
                return BadRequest("Decoder is not availlable "+clientDecodeurDTO.SerialNumber);
            }
            else
            {
                return Ok();
            }
           
        }

        [HttpPut("DeleteDecoder/{id}")]
        public IActionResult DeleteDecoder(string id, [FromBody] ClientDecodeurDTO clientDecodeurDTO)
        {
            if (id != clientDecodeurDTO.Id)
            {
                return BadRequest("incorrect client Id");
            }

            int result = clientService.DeleteDecoderClient(clientDecodeurDTO);
            if (result == 0)
            {
                return NotFound();
            }
            else if (result == 1)
            {
                return BadRequest("Decoder is not for this client " + clientDecodeurDTO.SerialNumber);
            }
            else
            {
                return Ok();
            }

        }

        // DELETE api/<ClientController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            if (clientService.RemoveClient(id))
            {
                return Ok();
            } 
            else
            {
                return NotFound();
            }
        }
    }
}
