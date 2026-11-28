using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos;
using Microsoft.Extensions.Configuration;

namespace Reglas
{
    public class Configuracion : IConfiguracion
    {
        private IConfiguration _configuracion;

        public Configuracion(IConfiguration configuracion)
        {
            _configuracion = configuracion;
        }

        public string ObtenerMetodo(string seccion, string nombre)
        {
            var apiEndPoint = _configuracion.GetSection(seccion).Get<APIEndPoint>();
            var metodo = apiEndPoint.Metodos.Where(m => m.Nombre == nombre).FirstOrDefault();
            return $"{apiEndPoint.UrlBase}{metodo.Valor}";
        }

        public string ObtenerValor(string llave)
        {
            return _configuracion.GetSection(llave).Value;
        }
    }
}
