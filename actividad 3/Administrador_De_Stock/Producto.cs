using System;
using System;

namespace Administrador_De_Stock
{
    public class Producto
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public string FechaVencimiento { get; set; }

        // Total calculado
        public decimal Total { get; set; }

        public void RecalcularTotal()
        {
            Total = Cantidad * PrecioUnitario;
        }
    }
}
