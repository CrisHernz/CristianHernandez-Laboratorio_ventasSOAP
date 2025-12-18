using System.Runtime.Serialization;

namespace ventasSOAP.Models
{
    [DataContract]
    public class Detalle
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public int FacturaId { get; set; }

        [DataMember]
        public string? Descripcion { get; set; }

        [DataMember]
        public int Cantidad { get; set; }

        [DataMember]
        public decimal PrecioUnitario { get; set; }

        [DataMember]
        public decimal Subtotal { get; set; }

        public Detalle()
        {
        }

        public Detalle(string descripcion, int cantidad, decimal precioUnitario)
        {
            Descripcion = descripcion;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
            Subtotal = cantidad * precioUnitario;
        }
    }
}
