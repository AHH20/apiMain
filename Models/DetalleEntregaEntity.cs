using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AbarrotesRS.Models;

namespace AbarrotesRS.BasedeDatos.Models
{
    [Table("DetalleEntrega")]
    public class DetalleEntregaEntity
    {
        // --- Campos de la Llave Primaria Compuesta ---
        public string claveEntrega { get; set; } = null!;
        public string claveProveedor { get; set; } = null!;
        public string claveProducto { get; set; } = null!;
        public string tipo_detalle { get; set; } = null!; // Pedido, PromocionPagada, PromocionRegalada
        public bool extra { get; set; }

        // --- Otros Campos ---
        public string claveCompra { get; set; } = null!;
        public string claveUnidadCompra { get; set; } = null!;
        public decimal cantidad { get; set; }
        public decimal precioUnitario { get; set; }
        public decimal subtotal { get; set; }
        public string? observaciones { get; set; }

        // --- Propiedades de Navegación (Relaciones) ---

        [ForeignKey("claveEntrega")]
        public virtual EntregaEntity? Entrega { get; set; }

        [ForeignKey("claveCompra")]
        public virtual CompraEntity? Compra { get; set; }

        // Relación con ProductoProveedor (FK Compuesta)
        public virtual ProductoProveedorEntity? ProductoProveedor { get; set; }

        // Relación con EquivalenciasUnidad (FK Compuesta)
        public virtual EquivalenciaUnidadEntity? EquivalenciaUnidad { get; set; }
    }
}