using mercado_de_la_utm.entitis;
using System.Collections.Generic;

namespace mercado_de_la_utm.aplicacion
{
    public class RegistrarProductos : IRegistrarProductos
    {
        private List<Articulo> _articulos;

        public RegistrarProductos()
        {
            _articulos = new List<Articulo>();
        }

        public void RegistrarNuevosProductos(List<Articulo> nuevosArticulos)
        {
            _articulos.AddRange(nuevosArticulos);
        }

        public List<Articulo> ObtenerProductos()
        {
            return _articulos;
        }

        public static List<Articulo> ObtenerProductosDeMuestra()
        {
            return new List<Articulo>
            {
                new Articulo { Nombre = "Laptop", Descripcion = "Laptop de última generación", Marca = "Dell", Modelo = "XPS 15", Sku = "D-XPS15-001", Precio = 1500.00m, Stock = 10 },
                new Articulo { Nombre = "Mouse", Descripcion = "Mouse inalámbrico ergonómico", Marca = "Logitech", Modelo = "MX Master 3", Sku = "L-MXM3-002", Precio = 99.99m, Stock = 50 },
                new Articulo { Nombre = "Teclado", Descripcion = "Teclado mecánico retroiluminado", Marca = "Corsair", Modelo = "K95 RGB Platinum", Sku = "C-K95P-003", Precio = 199.99m, Stock = 30 },
                new Articulo { Nombre = "Monitor", Descripcion = "Monitor 4K de 27 pulgadas", Marca = "LG", Modelo = "27UK850-W", Sku = "LG-27UK850-004", Precio = 450.00m, Stock = 20 },
                new Articulo { Nombre = "Webcam", Descripcion = "Webcam HD 1080p", Marca = "Microsoft", Modelo = "LifeCam Studio", Sku = "M-LCS-005", Precio = 70.00m, Stock = 40 }
            };
        }
    }
}
