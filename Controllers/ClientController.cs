using CabloBackEnd.Services;
using CabloBackEnd.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Net;
using CabloBackEnd.DTO;
using System.Net.Http;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CabloBackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private IClientService clientService = new ClientService();
        private readonly HttpClient _httpClient;

        public ClientController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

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

        // GET api/Client/abonnements
        [HttpGet("abonnements")]
        public ActionResult<IEnumerable<Abonnement>> GetAbonnements()
        {
            var abonnements = clientService.GetAbonnements();
            return Ok(abonnements.Select(a => new
            {
                Type = a.Type,
                Chaines = a.Chaines.Select(c => new { c.Numero, c.Nom, c.Categorie })
            }));
        }

        // GET api/Client/chaines
        [HttpGet("chaines")]
        public ActionResult<IEnumerable<Chaine>> GetChaines()
        {
            var chaines = clientService.GetChaines();
            return Ok(chaines);
        }

        // PUT api/Client/abonnements/{type}/addChaine
        [HttpPut("abonnements/{type}/addChaine")]
        public IActionResult AddChaineToAbonnement(string type, [FromBody] ChaineDTO chaineDTO)
        {
            var result = clientService.AddChaineToAbonnement(type, chaineDTO.Numero);
            if (result == null)
            {
                return NotFound(new { message = "Abonnement ou chaîne non trouvé" });
            }
            return Ok(result);
        }

        // PUT api/Client/abonnements/{type}/removeChaine
        [HttpPut("abonnements/{type}/removeChaine")]
        public IActionResult RemoveChaineFromAbonnement(string type, [FromBody] ChaineDTO chaineDTO)
        {
            var result = clientService.RemoveChaineFromAbonnement(type, chaineDTO.Numero);
            if (result == null)
            {
                return NotFound(new { message = "Abonnement ou chaîne non trouvé" });
            }
            return Ok(result);
        }

        // POST api/<ClientController>
        [HttpPost]
        public IActionResult Post([FromBody] Client client)
        {
            Client c = clientService.AddClient(client);
         
            return Ok(c);
       
            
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

        // PUT api/<ClientController>/5
        [HttpPut("updateAbonnement/{id}")]
        public IActionResult UpdateAbonnement(string id, [FromBody] ClientAbonnementDTO clientAbonnementDTO)
        {
            if (id != clientAbonnementDTO.Id)
            {
                return BadRequest();
            }

            int result = clientService.UpdateClientAbonnement(id, clientAbonnementDTO);
            if (result == 0)
            {
                return NotFound();
            }
            else
            {
                return Ok();
            }

        }

        [HttpPut("updatePassword/{id}")]
        public IActionResult UpdatePassword(string id, [FromBody] UserDTO userDTO)
        {
            if (id != userDTO.Id)
            {
                return BadRequest("Incorrect client Id");
            }
            int result = clientService.UpdateClientPassword(id, userDTO);
            if (result == 0)
            {
                return NotFound();
            }
            else
            {
                return Ok();
            }
        }


        [HttpPut("updateInfoPerso/{id}")]
        public IActionResult UpdateInfoPerso(string id, [FromBody] ClientInfoDTO clientInfoDTO)
        {
            if (id != clientInfoDTO.Id)
            {
                return BadRequest("incorrect client Id");
            }
            int result = clientService.UpdateClientInfo(id, clientInfoDTO);
            if (result == 0)
            {
                return NotFound();
            }
            else
            {
                return Ok();
            }
        }

        [HttpPut("updateAdress/{id}")]
        public IActionResult UpdateAdress(string id, [FromBody] ClientAdressDTO clientAdressDTO)
        {
            if (id != clientAdressDTO.Id)
            {
                return BadRequest("incorrect client Id");
            }
            int result = clientService.UpdateClientAdress(id, clientAdressDTO);
            if (result == 0)
            {
                return NotFound();
            }
            else
            {
                return Ok();
            }
        }




        [HttpPut("addDecoder/{id}")]
        public async Task<IActionResult> AddDecoder(string id, [FromBody] ClientDecodeurDTO clientDecodeurDTO)
        {
            if (id != clientDecodeurDTO.Id)
            {
                return BadRequest("incorrect client Id");
            }

            //envoie de la requete post au controleur de decodeur pour ajout du decodeur
            var response = await _httpClient.PostAsJsonAsync(
                "http://localhost:5173/api/decoder", 
                clientDecodeurDTO
             );
            //Console.WriteLine(response.ToString());

            if (!response.IsSuccessStatusCode)
            {
                return BadRequest();
            }

            int result = clientService.AddDecoderClient(clientDecodeurDTO);
            if (result == 0)
            {
                return NotFound();
            }
            else
            {
                return Ok();
            }
           
        }

        [HttpPut("DeleteDecoder/{id}")]
        public async Task<IActionResult> DeleteDecoder(string id, [FromBody] ClientDecodeurDTO clientDecodeurDTO)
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
                //requete de suppression du decodeur de la liste des decodeurs attribués
                var response = await _httpClient.DeleteAsync(
                    $"http://localhost:5173/api/decoder/{clientDecodeurDTO.SerialNumber}"
                );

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
