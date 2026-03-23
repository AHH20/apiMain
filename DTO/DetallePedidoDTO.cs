namespace AbarrotesRS.DTO
{
    public class DetallePedidoDTO
    {
      
        public decimal cantidad { get; set; }
        public string descripcion { get; set; }
        public string tipo_detalle { get; set; }
    }


    public class DetallePedidoCreateDTO
    {
        public string ClavePedido { get; set; }
        public string Claveproducto { get; set; }
        public decimal cantidad { get; set; }
        public string descripcion { get; set; }
        public string tipo_detalle { get; set; }
    }








}
