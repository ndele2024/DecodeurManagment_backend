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
    public class OperationController : ControllerBase
    {
        //private readonly HttpClient _httpClient;
        private IOperationService operationService;

        public OperationController(IOperationService operationService)
        {
            this.operationService = operationService;
        }

        // POST api/<OperationController>
        [HttpPost("basic")]
        public async Task<IActionResult> BasicOperation([FromBody] OperationDTO operation)
        {
            ////envoie de la requete post à l'AP des decodeurs pour les operations info, shutdown et reinit
            //var response = await _httpClient.PostAsJsonAsync(
            //    "https://wflageol-uqtr.net/decoder",
            //    operation
            // ); 
            var response = await operationService.ExecuteOperation(operation);

            if (response.IsSuccessStatusCode)
            {
                var stringData = response.Content.ReadAsStringAsync().Result;
                Console.WriteLine(stringData);
                return Ok(response.Content.ReadAsStringAsync().Result);
            }
            else
            {
                Console.WriteLine($"{(int)response.StatusCode} {response.ReasonPhrase}");
                return BadRequest(response.ReasonPhrase);
            }
        }

        // POST api/<OperationController>
        [HttpPost("restart")]  
        public async Task<IActionResult> RestartOperation([FromBody] OperationDTO operation)
        {
            //envoie de la requete post à l'API des decodeurs pour l'operations restart
            //var response = await _httpClient.PostAsJsonAsync(
            //    "https://wflageol-uqtr.net/decoder",
            //    operation
            // );
            var response = await operationService.ExecuteOperation(operation);

            if (!response.IsSuccessStatusCode) 
            {
                Console.WriteLine("requete restart error ", response.ReasonPhrase);
                return BadRequest(response.ReasonPhrase);
            }

            //test du redemarage complet
            var reponse = await operationService.GetInfoAsync(operation.Address);
            if (reponse != null && reponse.Contains("OK"))
            {
                return Ok(reponse);
            }
            else
            {
                return BadRequest(reponse);
            }

            //notification du client
            //return Ok(operation);
        }


    }
}
