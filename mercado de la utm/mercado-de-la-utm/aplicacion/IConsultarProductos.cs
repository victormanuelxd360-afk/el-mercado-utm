using System.Collections.Generic;
using mercado_de_la_utm.entitis;

namespace mercado_de_la_utm.aplicacion
{
    public interface IConsultarProductos
    {
        List<Articulo> Ejecutar();
    }
}
