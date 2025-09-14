

using FacturacionApp.Data.Implementations;
using FacturacionApp.Data.Utils;
using FacturacionApp.Domain;
using FacturacionApp.Services;

var repo = new ArticuloRepository();
var repo2 = new FacturaRepository();

var managerA = new ArticuloManager(repo);
var managerFF = new FacturaManager(repo2);



/*var articulo = manager.GetAll();
foreach (var item in articulo)
{
    Console.WriteLine(item);
}



var articulo2 = manager.GetArticulo(2);
Console.WriteLine(articulo2);



var articulo3 = new Articulo()
{
    Nombre = "Alfajor tatin",
    Precio_unitario = 1200,

};
var resultado = manager.Create(articulo3);
if (resultado)
{
    Console.WriteLine("se creo correctamente");
}
else
{
    Console.WriteLine("no se creo");
}


var resultado2 = manager.Delete(1);
if (resultado2)
{
    Console.WriteLine("se borro correctamente");
}
else
{
    Console.WriteLine("no se borro");
}


var articulo4 = new Articulo()
{
    Nombre = "Coca",
    Precio_unitario = 2300,

};
var resultado = manager.Create(articulo4);

var articulo5 = new Articulo()
{
    Id = 4,
    Nombre = "Pepsi",
    Precio_unitario = 2000,

};

var resultado = manager.Update(articulo5);




var repo2 = new FacturaRepository();


var facturas = managerF.GetAll();
foreach (var item in facturas)
{
    Console.WriteLine(item);
}
*/



/*
var factura = managerF.GetFactura(2);
Console.WriteLine(factura);

*/

/*

var articulo4 = new Articulo()
{
    Id = 1, // este ID tiene que existir en la tabla Articulos
    Nombre = "Tira de Pan",
    Precio_unitario = 1000
};


var detalle1 = new DetalleFactura()
{
    idDetalle = 1,
    Articulo = articulo4,
    Cantidad = 3,
    Precio = 34
};

var fp = new FormaPago()
{
    Id = 1,
};

var factura1 = new Factura()
{
    Cliente = "Fabio",
    FormaPago = fp
};

factura1.AddDetalle(detalle1);


var resu =  managerF.Create(factura1);
if (resu)
{
    Console.WriteLine("se inserto cor");
}
else
{
    Console.WriteLine("no se inserto");
}
uOW.SaveChanges();
*/


var f = managerFF.GetFactura(8);
    Console.WriteLine(f);
    foreach (var detail in f.Detalles)
    {
        Console.WriteLine(detail);
    }



