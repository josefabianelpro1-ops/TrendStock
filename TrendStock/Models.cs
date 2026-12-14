using System;
using System.Collections.Generic;

namespace TrendStock
{
    public class Usuario
    {
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Cargo { get; set; } = "";
        public string Sucursal { get; set; } = "";
        public string Correo { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string NombreUsuario { get; set; } = "";
        public string Contrasena { get; set; } = "";
        public string Rol { get; set; } = "Empleado"; // "Admin" o "Empleado"
    }

    public class Producto
    {
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Tallas { get; set; } = "S, M, L, XL";
        public string Colores { get; set; } = "";
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }

    public class ItemCarrito
    {
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Talla { get; set; } = "M";
        public string Colores { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Subtotal => Precio * Cantidad;
    }

    public class TicketVenta
    {
        public string Ticket { get; set; } = "";
        public DateTime Fecha { get; set; }
        public string Empleado { get; set; } = "";
        public string MetodoPago { get; set; } = "";
        public decimal Total { get; set; }
        public List<ItemCarrito> Detalles { get; set; } = new List<ItemCarrito>();
    }

    public class Denominacion
    {
        public string Tipo { get; set; } = ""; // "Billete" o "Moneda"
        public decimal Valor { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal => Valor * Cantidad;
    }

    public class RegistroCorte
    {
        public string Tipo { get; set; } = "";
        public string Hora { get; set; } = "";
        public string Empleado { get; set; } = "";
        public decimal EfectivoEsperado { get; set; }
    }

    public static class DatosMemoria
    {
        public static Usuario? UsuarioActual { get; set; }
        public static bool TurnoCerradoZ { get; set; } = false;

        public static List<Usuario> Usuarios { get; } = new List<Usuario>
        {
            new Usuario { Id = "EMP-2026-001", Nombre = "Carmen Elizalde", Cargo = "Administrador", Sucursal = "Sucursal Centro #104", Correo = "celizalde1994@gmail.com", Telefono = "9099535903", NombreUsuario = "admin", Contrasena = "1234", Rol = "Admin" },
            new Usuario { Id = "EMP-2026-003", Nombre = "José Fabián Alvarado", Cargo = "Cajero", Sucursal = "Sucursal Centro #104", Correo = "fabian@trendstock.com", Telefono = "6731002030", NombreUsuario = "empleado", Contrasena = "1234", Rol = "Empleado" }
        };

        public static List<Producto> Productos { get; } = new List<Producto>
        {
            new Producto { Id = "001", Nombre = "Camisa de algodon premium", Tallas = "S, M, L, XL", Colores = "Negro, Rojo, Azul, Blanco", Precio = 499m, Stock = 20 },
            new Producto { Id = "002", Nombre = "Pantalon Jean Slim fit", Tallas = "S, M, L, XL", Colores = "Negro, Rojo, Azul, Blanco", Precio = 799m, Stock = 15 },
            new Producto { Id = "003", Nombre = "Blusa de seda", Tallas = "S, M, L, XL", Colores = "Negro, Rojo, Azul, Blanco", Precio = 699m, Stock = 18 },
            new Producto { Id = "004", Nombre = "Sueter de lana", Tallas = "S, M, L, XL", Colores = "Negro, Rojo, Azul, Blanco", Precio = 849m, Stock = 12 },
            new Producto { Id = "005", Nombre = "Falda Plisada Midi", Tallas = "S, M, L, XL", Colores = "Negro, Rojo, Azul, Blanco", Precio = 650m, Stock = 14 },
            new Producto { Id = "006", Nombre = "Vestido Maxi", Tallas = "S, M, L, XL", Colores = "Negro, Rojo, Azul, Blanco", Precio = 1200m, Stock = 10 },
            new Producto { Id = "007", Nombre = "Leggins con transparencia", Tallas = "S, M, L, XL", Colores = "Negro, Gris, Vino, Azul", Precio = 750m, Stock = 16 },
            new Producto { Id = "008", Nombre = "Camisa manga larga", Tallas = "S, M, L, XL", Colores = "Blanco, Azul, Verde, Caqui", Precio = 550m, Stock = 22 },
            new Producto { Id = "009", Nombre = "Jeans bootcut", Tallas = "S, M, L, XL", Colores = "Azul oscuro, Negro, Gris claro", Precio = 899m, Stock = 11 },
            new Producto { Id = "010", Nombre = "Crop Top Lentejuellas", Tallas = "S, M, L, XL", Colores = "Rosa, Plateado, Negro, Dorado", Precio = 1100m, Stock = 9 }
        };

        public static List<TicketVenta> Tickets { get; } = new List<TicketVenta>
        {
            new TicketVenta { Ticket = "Tkt-001", Fecha = new DateTime(2026, 6, 10, 10, 24, 0), Empleado = "Carmen E.", MetodoPago = "Efectivo", Total = 1599m, Detalles = new List<ItemCarrito>{ new ItemCarrito{ Id="001", Nombre="Camisa de algodon premium", Talla="M", Cantidad=1, Precio=499m }, new ItemCarrito{ Id="010", Nombre="Crop Top Lentejuellas", Talla="S", Cantidad=1, Precio=1100m } } },
            new TicketVenta { Ticket = "Tkt-002", Fecha = new DateTime(2026, 6, 10, 11, 02, 0), Empleado = "Carmen E.", MetodoPago = "Tarjeta", Total = 2200m, Detalles = new List<ItemCarrito>{ new ItemCarrito{ Id="010", Nombre="Crop Top Lentejuellas", Talla="M", Cantidad=2, Precio=1100m } } },
            new TicketVenta { Ticket = "Tkt-003", Fecha = new DateTime(2026, 6, 10, 11, 45, 0), Empleado = "Carmen E.", MetodoPago = "Efectivo", Total = 1050m, Detalles = new List<ItemCarrito>{ new ItemCarrito{ Id="008", Nombre="Camisa manga larga", Talla="L", Cantidad=1, Precio=550m }, new ItemCarrito{ Id="001", Nombre="Camisa de algodon premium", Talla="M", Cantidad=1, Precio=499m } } },
            new TicketVenta { Ticket = "Tkt-004", Fecha = new DateTime(2026, 6, 10, 12, 20, 0), Empleado = "Carmen E.", MetodoPago = "Tarjeta", Total = 3100m, Detalles = new List<ItemCarrito>{ new ItemCarrito{ Id="006", Nombre="Vestido Maxi", Talla="M", Cantidad=2, Precio=1200m }, new ItemCarrito{ Id="003", Nombre="Blusa de seda", Talla="S", Cantidad=1, Precio=699m } } },
            new TicketVenta { Ticket = "Tkt-005", Fecha = new DateTime(2026, 6, 10, 12, 58, 0), Empleado = "Carmen E.", MetodoPago = "Efectivo", Total = 2800m, Detalles = new List<ItemCarrito>{ new ItemCarrito{ Id="004", Nombre="Sueter de lana", Talla="L", Cantidad=2, Precio=849m }, new ItemCarrito{ Id="010", Nombre="Crop Top Lentejuellas", Talla="M", Cantidad=1, Precio=1100m } } },
            new TicketVenta { Ticket = "Tkt-006", Fecha = new DateTime(2026, 6, 10, 13, 30, 0), Empleado = "Fabian A.", MetodoPago = "Tarjeta", Total = 975m, Detalles = new List<ItemCarrito>{ new ItemCarrito{ Id="007", Nombre="Leggins con transparencia", Talla="M", Cantidad=1, Precio=750m } } },
            new TicketVenta { Ticket = "Tkt-007", Fecha = new DateTime(2026, 6, 10, 14, 05, 0), Empleado = "Fabian A.", MetodoPago = "Efectivo", Total = 1300m, Detalles = new List<ItemCarrito>{ new ItemCarrito{ Id="005", Nombre="Falda Plisada Midi", Talla="M", Cantidad=2, Precio=650m } } }
        };

        public static List<RegistroCorte> HistorialCortes { get; } = new List<RegistroCorte>
        {
            new RegistroCorte { Tipo = "Corte X", Hora = "14:00", Empleado = "Maria Lopez", EfectivoEsperado = 4450m }
        };

        public static List<Denominacion> CrearDenominacionesBase() => new List<Denominacion>
        {
            new Denominacion { Tipo = "Billete", Valor = 1000m, Cantidad = 4 },
            new Denominacion { Tipo = "Billete", Valor = 500m, Cantidad = 4 },
            new Denominacion { Tipo = "Billete", Valor = 200m, Cantidad = 5 },
            new Denominacion { Tipo = "Billete", Valor = 100m, Cantidad = 3 },
            new Denominacion { Tipo = "Billete", Valor = 50m, Cantidad = 2 },
            new Denominacion { Tipo = "Billete", Valor = 20m, Cantidad = 7 },
            new Denominacion { Tipo = "Moneda", Valor = 5m, Cantidad = 10 },
            new Denominacion { Tipo = "Moneda", Valor = 2m, Cantidad = 2 },
            new Denominacion { Tipo = "Moneda", Valor = 1m, Cantidad = 0 }
        };
    }
}