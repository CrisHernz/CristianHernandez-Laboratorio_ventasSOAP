using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ventasSOAP.Models
{
    [DataContract]
    public class Factura
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string? NumeroFactura { get; set; }

        [DataMember]
        public DateTime FechaEmision { get; set; }

        [DataMember]
        public string? ClienteNombre { get; set; }

        [DataMember]
        public string? ClienteRFC { get; set; }

        [DataMember]
        public decimal MontoTotal { get; set; }

        [DataMember]
        public List<Detalle> Detalles { get; set; }

        [DataMember]
        public string? Estado { get; set; }

        public Factura()
        {
            Detalles = new List<Detalle>();
            FechaEmision = DateTime.Now;
            Estado = "Pendiente";
        }
    }
}
