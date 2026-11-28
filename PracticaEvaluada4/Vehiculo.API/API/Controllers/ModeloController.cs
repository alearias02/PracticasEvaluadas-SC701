using Abstracciones.Interfaces.API;
using Abstracciones.Interfaces.Flujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ModeloController : ControllerBase, IModeloController
    {
        private IModeloFlujo _modeloFlujo;

        public ModeloController(IModeloFlujo modeloFlujo)
        {
            _modeloFlujo = modeloFlujo;
        }

        [HttpGet("{IdMarca}")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Obtener([FromRoute] Guid IdMarca)
        {
            var resultado = await _modeloFlujo.Obtener(IdMarca);
            if (!resultado.Any())
                return NoContent();
            return Ok(resultado);
        }
    }
}
