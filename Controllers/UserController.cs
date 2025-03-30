using CabloBackEnd.DTO;
using CabloBackEnd.Models;
using CabloBackEnd.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CabloBackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UserController : ControllerBase
    {
        private IAuthentification authentification = new Authentification();

        // GET: api/<UserController>
        [HttpGet]
        public IEnumerable<User> Get()
        {
            return authentification.getUsers();
        }

        // GET api/<UserController>/5
        [HttpGet("{id}")]
        public IActionResult Get(string id)
        {
            var user = authentification.getUserById(id) ;
            if (user == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(user);
            }
        }

        // POST api/<UserController>
        [HttpPost]
        public IActionResult Post([FromBody] UserDTO user)
        {
            var userResult =  authentification.findUser(user.UserName, user.Password);
            if (userResult == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(userResult);
            }
        }


    }
}
