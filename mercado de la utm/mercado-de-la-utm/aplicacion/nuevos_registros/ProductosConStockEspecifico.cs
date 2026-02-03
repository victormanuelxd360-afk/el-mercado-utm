using System.Collections.Generic;
using mercado_de_la_utm.entitis;

namespace mercado_de_la_utm.aplicacion.nuevos_registros
{
    public static class ProductosConStockEspecifico
    {
        public static List<Articulo> ObtenerNuevosProductosConStockFijo()
        {
            return new List<Articulo>
            {
                new Articulo { Nombre = "Mochila", Descripcion = "Mochila escolar resistente", Marca = "JanSport", Modelo = "SuperBreak", Sku = "JS-SB-006", Precio = 45.00m, Stock = 30 },
                new Articulo { Nombre = "Audifonos", Descripcion = "Audifonos inalámbricos con cancelación de ruido", Marca = "Sony", Modelo = "WH-1000XM4", Sku = "SNY-1000XM4-007", Precio = 250.00m, Stock = 30 },
                new Articulo { Nombre = "Cargador Portátil", Descripcion = "Power bank de alta capacidad", Marca = "Anker", Modelo = "PowerCore 20000", Sku = "ANK-PC20K-008", Precio = 60.00m, Stock = 30 },
                new Articulo { Nombre = "Bocina Bluetooth", Descripcion = "Bocina portátil con sonido estéreo", Marca = "JBL", Modelo = "Flip 5", Sku = "JBL-FLIP5-009", Precio = 90.00m, Stock = 30 },
                new Articulo { Nombre = "Memoria USB", Descripcion = "Memoria USB 128GB 3.0", Marca = "SanDisk", Modelo = "Ultra Flair", Sku = "SD-UF128-010", Precio = 20.00m, Stock = 30 }
            };
        }
    }
}
