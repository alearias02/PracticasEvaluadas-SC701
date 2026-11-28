using Abstracciones.Interfaces.Reglas;
using Abstracciones.Interfaces.Servicios;

namespace Reglas
{
    public class RevisionReglas : IRevisionReglas
    {
        private IRevisionServicio _revisionServicio;
        private IConfiguracion _configuracion;

        public RevisionReglas(IRevisionServicio revisionServicio, IConfiguracion configuracion)
        {
            _revisionServicio = revisionServicio;
            _configuracion = configuracion;
        }

        public async Task<bool> RevisionEsValida(string placa)
        {
            var resultadoRevision = await _revisionServicio.Obtener(placa);
            if (resultadoRevision == null)
                return false;
            var estadoSatisfactorio = _configuracion.ObtenerValor("EstadoRevisionSatisfactorio");
            return resultadoRevision.Estado == estadoSatisfactorio && resultadoRevision.Periodo == DateTime.Now.Year.ToString();
        }
    }
}
