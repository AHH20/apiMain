using AbarrotesRS.BasedeDatos.Models;

namespace AbarrotesRS.Models
{
    public class ProductoProveedorEntity
    {
        public string claveProducto { get; set; }
        public string claveProveedor { get; set; }
        public string presentacion { get; set; }

        // Propiedades de navegación
        public ProductoEntity Producto { get; set; }
        public ProveedorEntity Proveedor { get; set; }
    }
}