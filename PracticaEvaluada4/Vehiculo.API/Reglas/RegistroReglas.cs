using Abstracciones.Interfaces.Reglas;
using Abstracciones.Interfaces.Servicios;

namespace Reglas
{
    public class RegistroReglas : IRegistroReglas
    {
        private IRegistroServicio _registroServicio;

        public RegistroReglas(IRegistroServicio registroServicio)
        {
            _registroServicio = registroServicio;
        }

        public async Task<bool> VehiculoEstaRegistrado(string placa, string correo)
        {
            var resultadoRegistro = await _registroServicio.Obtener(placa);
            if (resultadoRegistro == null)
                return false;
            return string.Equals(resultadoRegistro.Email, correo, StringComparison.OrdinalIgnoreCase);
        }
    }
}
