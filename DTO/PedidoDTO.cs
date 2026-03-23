namespace AbarrotesRS.DTO
{
    public class PedidoDTO
    {
       public DateTime fecha_pedido { get; set; }
         public string estado { get; set; }
        public string observaciones { get; set; }
        public string ClaveEmpleado { get; set; }
        public string tipo_pedido { get; set; }
        public string ClaveProveedor { get; set; }
        public decimal total { get; set; }
    }
}
