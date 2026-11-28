using Abstracciones.Interfaces.API;
using Abstracciones.Interfaces.Flujo;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModeloController : ControllerBase, IModeloController
    {
        private IModeloFlujo _modeloFlujo;

        public ModeloController(IModeloFlujo modeloFlujo)
        {
            _modeloFlujo = modeloFlujo;
        }

        [HttpGet("{IdMarca}")]
        public async Task<IActionResult> Obtener([FromRoute] Guid IdMarca)
        {
            var resultado = await _modeloFlujo.Obtener(IdMarca);
            if (!resultado.Any())
                return NoContent();
            return Ok(resultado);
        }
    }
}
