using AbarrotesRS.Models;
using System.Text.Json.Serialization; // Necesario para [JsonIgnore]

namespace AbarrotesRS.BasedeDatos.Models
{
    public class ProductoEntity

    {
        public string claveProducto { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public decimal precio { get; set; }
        public decimal margen_ganancia { get; set; } = 1.30m;
        public decimal precio_venta { get; set; }
        public string codigo_barras { get; set; }
        public string tipo_producto { get; set; }
        public decimal cantidad { get; set; }
        public bool caducidad { get; set; }
        public bool estado { get; set; } = true;

        public string Imagen { get; set; }

        // --- LLAVES FORÁNEAS (FK) ---
        // Nos quedamos solo con una versión para evitar el "Collied" (Choque)
        public string claveCategoria { get; set; }
        public string claveUnidadMedida { get; set; }
        public string claveUnidadVenta { get; set; }
        public string claveProveedor { get; set; }


        [JsonIgnore]
        public virtual CategoriaEntity? Categoria { get; set; }

        [JsonIgnore]
        public virtual UnidadMedidaEntity? UnidadMedida { get; set; }

        [JsonIgnore]
        public virtual UnidadVentaEntity? UnidadVenta { get; set; }

        [JsonIgnore]
        public virtual ProveedorEntity? Proveedor { get; set; }

        public virtual ICollection<ProductoProveedorEntity> ProductoProveedor { get; set; } = new List<ProductoProveedorEntity>();

        public ICollection<DetallePedidoEntity> Detalles { get; set; }

        public virtual ICollection<EquivalenciaUnidadEntity> Equivalencias { get; set; } = new List<EquivalenciaUnidadEntity>();
    }

}
