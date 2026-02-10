using Microsoft.AspNetCore.Mvc;
using RestASPNETcarleyson.Data.DTO.V2;
using RestASPNETcarleyson.Services.Implement;

namespace RestASPNETcarleyson.Controllers.V2
{
    [Route("api/[controller]/v2")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private PersonServicesImplentV2 _personService;
        private readonly ILogger<PersonController> _logger;

        public PersonController(PersonServicesImplentV2 personService, ILogger<PersonController> logger)
        {
            _personService = personService;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult Post([FromBody] PersonDTO person)
        {
            _logger.LogInformation("Create new person: {firstName}", person.FirstName);
            var createdPerson = _personService.Create(person);
            if (createdPerson == null)
            {
                _logger.LogError("Failed to create person with name {firstName}", person.FirstName);
                return NotFound();
            }
            return Ok(createdPerson);
        }
    }
}
