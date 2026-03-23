namespace AbarrotesRS.DTO
{
    public class DetalleEntregaCreateDTO
    {
        public string claveEntrega { get; set; } = null!;
        public string claveProveedor { get; set; } = null!;
        public string claveProducto { get; set; } = null!;
        public string claveCompra { get; set; } = null!;
        public string claveUnidadCompra { get; set; } = null!;
        public decimal cantidad { get; set; }
        public decimal precioUnitario { get; set; }
        public decimal subtotal { get; set; }
        public string? observaciones { get; set; }
        public string tipo_detalle { get; set; } = "Pedido";
        public bool extra { get; set; } = false;
    }

    public class DetalleEntregaUpdateDTO
    {
        public decimal cantidad { get; set; }
        public decimal precioUnitario { get; set; }
        public decimal subtotal { get; set; } // Opcional, el Service puede calcularlo: cantidad * precio
        public string? observaciones { get; set; }
        public string? claveUnidadCompra { get; set; } // Por si se equivocaron de unidad (Caja vs Pieza)
    }
}
