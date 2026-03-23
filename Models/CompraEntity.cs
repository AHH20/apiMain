using AbarrotesRS.Models;

namespace AbarrotesRS.BasedeDatos.Models
{
    // Entidad Padre (General)
    public class CompraEntity
    {
        public string ClaveCompra { get; set; } = string.Empty;
        public DateTime fecha_compra { get; set; } = DateTime.Now;
        public string tipo_compra { get; set; } = string.Empty;
        public decimal total { get; set; }
        public string? forma_pago { get; set; }
        public string? ClaveEmpleado { get; set; }
        public virtual CompraPedidoEntity? CompraPedido { get; set; }
        public virtual CompraDirectaEntity? CompraDirecta { get; set; }

        public virtual EmpleadoEntity? Empleado { get; set; }
    }

    // Subentidad: Comprapedido (Especialización)
    public class CompraPedidoEntity
    {
        public string claveCompra { get; set; } = string.Empty; // PK y FK
        public string? folio { get; set; }
        public string? factura_proveedor { get; set; }
        public string claveEntrega { get; set; } = string.Empty;
        public string estado_cumplimiento { get; set; } = "Incompleto";
        public string estado_operativo { get; set; } = "Abierta";

        // Mismo estilo que Proveedor: La subentidad referencia al padre
        public virtual CompraEntity? Compra { get; set; }
        public virtual EntregaEntity? Entrega { get; set; }
    }

    // Subentidad: Compradirecta (Especialización)
    public class CompraDirectaEntity
    {
        public string claveCompra { get; set; } = string.Empty; // PK y FK
        public string? referencia_pago { get; set; }
        public string? documento_referencia { get; set; }
        public string origen { get; set; } = string.Empty;
        public string estado { get; set; } = "Abierta";

        // Mismo estilo que Proveedor: La subentidad referencia al padre
        public virtual CompraEntity? Compra { get; set; }
    }
}