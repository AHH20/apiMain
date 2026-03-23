namespace AbarrotesRS.DTO
{
    public class CompraCreateDTO
    {
        // --- Campos de la tabla PADRE (Compras) ---
        // ClaveCompra no se incluye porque se genera con DEFAULT generar_clave_compra()
        public string tipo_compra { get; set; } = string.Empty; // 'Pedido' o 'Directa'
        public decimal total { get; set; }
        public string? forma_pago { get; set; }
        public string? ClaveEmpleado { get; set; }

        // --- Campos de la subentidad COMPRAPEDIDO ---
        public string? folio { get; set; }
        public string? factura_proveedor { get; set; }
        public string? claveEntrega { get; set; } // Requerido si es 'Pedido'
        public string? estado_cumplimiento { get; set; } // 'Completo', 'Incompleto'
        public string? estado_operativo { get; set; } // 'Abierta', 'Cerrada'

        // --- Campos de la subentidad COMPRADIRECTA ---
        public string? referencia_pago { get; set; }
        public string? documento_referencia { get; set; }
        public string? origen { get; set; } // 'Mercado', 'Centro Comercial'
        public string? estado_directa { get; set; } // 'Abierta', 'Cerrada'
    }
}