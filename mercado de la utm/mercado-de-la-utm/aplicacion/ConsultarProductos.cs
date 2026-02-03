using System.Collections.Generic;
using mercado_de_la_utm.entitis;

namespace mercado_de_la_utm.aplicacion
{
    public class ConsultarProductos : IConsultarProductos
    {
        private readonly List<Articulo> _articulos;

        public ConsultarProductos(List<Articulo> articulos)
        {
            _articulos = articulos;
        }

        public List<Articulo> Ejecutar()
        {
            return _articulos;
        }
    }
}
