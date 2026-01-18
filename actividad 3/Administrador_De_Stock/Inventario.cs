using Administrador_De_Stock;
using System.Collections.Generic;

public class Inventario
{
    private List<Producto> productos;

    public Inventario()
    {
        productos = new List<Producto>();
    }

    public void AgregarProducto(string id, string nombre, int cantidad, decimal precio, string fechaVenc)
    {
        var producto = new Producto
        {
            Id = id,
            Nombre = nombre,
            Cantidad = cantidad,
            PrecioUnitario = precio,
            FechaVencimiento = fechaVenc,
            Total = cantidad * precio
        };
        productos.Add(producto);
    }

    public Producto ObtenerProducto(int index)
    {
        if (index >= 0 && index < productos.Count)
        {
            return productos[index];
        }
        return null;
    }

    public void ModificarProducto(int index, string id, string nombre, int cantidad, decimal precio, string fechaVenc)
    {
        if (index >= 0 && index < productos.Count)
        {
            var producto = productos[index];
            producto.Id = id;
            producto.Nombre = nombre;
            producto.Cantidad = cantidad;
            producto.PrecioUnitario = precio;
            producto.FechaVencimiento = fechaVenc;
            producto.Total = cantidad * precio;
        }
    }

    public void EliminarProducto(int index)
    {
        if (index >= 0 && index < productos.Count)
        {
            productos.RemoveAt(index);
        }
    }

    public List<Producto> ObtenerProductos()
    {
        return productos;
    }

    public decimal ObtenerValorTotal()
    {
        decimal total = 0;
        foreach (var producto in productos)
        {
            total += producto.Total;
        }
        return total;
    }
}
