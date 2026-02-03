using System;
using mercado_de_la_utm.aplicacion;
using System.Collections.Generic;
using mercado_de_la_utm.entitis;
using mercado_de_la_utm.aplicacion.nuevos_registros;

var registrarProductos = new RegistrarProductos();
var nuevosArticulos = ProductosConStockEspecifico.ObtenerNuevosProductosConStockFijo();
registrarProductos.RegistrarNuevosProductos(nuevosArticulos);

var consultarProductos = new ConsultarProductos(registrarProductos.ObtenerProductos());
var articulos = consultarProductos.Ejecutar();

Console.WriteLine("Lista de Productos Registrados:");
foreach (var articulo in articulos)
{
    Console.WriteLine($"  Nombre: {articulo.Nombre}");
    Console.WriteLine($"  Descripción: {articulo.Descripcion}");
    Console.WriteLine($"  Marca: {articulo.Marca}");
    Console.WriteLine($"  Modelo: {articulo.Modelo}");
    Console.WriteLine($"  SKU: {articulo.Sku}");
    Console.WriteLine($"  Precio: {articulo.Precio:C}");
    Console.WriteLine($"  Stock: {articulo.Stock}");
    Console.WriteLine();
}
