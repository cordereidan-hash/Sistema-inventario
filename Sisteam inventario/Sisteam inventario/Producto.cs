using System;
using System.Collections.Generic;
using System.Text;

namespace Sisteam_inventario
{
    public class Producto
    {
        public int ID { get; set; }
        public string Descripcion { get; set; }
        public string Provedor { get; set; }
        public int cantidad { get; set; }
        public string Clasificacion { get; set; }
        public double Precio_compra { get; set; }
        public double Precio_venta { get; set; }

        public static List<Producto> Inventario = new List<Producto>();
        public Producto(int ID, string Descripcion, string Provedor, int cantidad, string Clasificacion, double Precio_compra, double Precion_venta)
        {
            this.ID = ID;
            this.Descripcion = Descripcion;
            this.Provedor = Provedor;
            this.cantidad = cantidad;
            this.Clasificacion = Clasificacion;
            this.Precio_compra = Precio_compra;
            this.Precio_venta = Precion_venta;
            Inventario.Add(this);
        }
}
    
}
