using Microsoft.AspNetCore.Mvc;

namespace PrimeiraApi.Controllers
{
    [Route("api/todo")]
    public class PrimeiroController : ControllerBase
    {
        public IActionResult GetTodos()
        {
            return Ok("Primeira API funcionando! Deu certo!");
        }
    }
}
