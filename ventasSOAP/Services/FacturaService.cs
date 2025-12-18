using ventasSOAP.Contracts;
using ventasSOAP.Models;

namespace ventasSOAP.Services
{
    // Almacenamiento compartido de facturas
    public static class FacturaRepositorio
    {
        public static List<Factura> facturas = new List<Factura>();
        public static int contadorId = 1;
    }

    public class FacturaAgregarService : IFacturaAgregarService
    {
        public FacturaAgregarService()
        {
            InicializarDatos();
        }

        private void InicializarDatos()
        {
            if (FacturaRepositorio.facturas.Count == 0)
            {
                var factura1 = new Factura
                {
                    Id = FacturaRepositorio.contadorId++,
                    NumeroFactura = "FAC001",
                    ClienteNombre = "Juan Pérez",
                    ClienteRFC = "JPE123456789",
                    MontoTotal = 0,
                    Estado = "Pagada"
                };

                var detalle1 = new Detalle("Producto A", 5, 100);
                var detalle2 = new Detalle("Producto B", 3, 50);
                factura1.Detalles.Add(detalle1);
                factura1.Detalles.Add(detalle2);
                factura1.MontoTotal = factura1.Detalles.Sum(d => d.Subtotal);

                FacturaRepositorio.facturas.Add(factura1);
            }
        }

        public int AgregarFactura(Factura factura)
        {
            if (factura == null)
                throw new ArgumentNullException(nameof(factura));

            factura.Id = FacturaRepositorio.contadorId++;
            factura.FechaEmision = DateTime.Now;

            if (factura.Detalles != null && factura.Detalles.Count > 0)
            {
                factura.MontoTotal = factura.Detalles.Sum(d => d.Subtotal);
                foreach (var detalle in factura.Detalles)
                {
                    detalle.FacturaId = factura.Id;
                }
            }

            FacturaRepositorio.facturas.Add(factura);
            return factura.Id;
        }
    }

    public class FacturaListarService : IFacturaListarService
    {
        public FacturaListarService()
        {
            InicializarDatos();
        }

        private void InicializarDatos()
        {
            if (FacturaRepositorio.facturas.Count == 0)
            {
                var factura1 = new Factura
                {
                    Id = FacturaRepositorio.contadorId++,
                    NumeroFactura = "FAC001",
                    ClienteNombre = "Juan Pérez",
                    ClienteRFC = "JPE123456789",
                    MontoTotal = 0,
                    Estado = "Pagada"
                };

                var detalle1 = new Detalle("Producto A", 5, 100);
                var detalle2 = new Detalle("Producto B", 3, 50);
                factura1.Detalles.Add(detalle1);
                factura1.Detalles.Add(detalle2);
                factura1.MontoTotal = factura1.Detalles.Sum(d => d.Subtotal);

                FacturaRepositorio.facturas.Add(factura1);
            }
        }

        public List<Factura> ObtenerTodasFacturas()
        {
            return new List<Factura>(FacturaRepositorio.facturas);
        }

        public Factura ObtenerFactura(int id)
        {
            var factura = FacturaRepositorio.facturas.FirstOrDefault(f => f.Id == id);
            if (factura == null)
                throw new Exception($"La factura con ID {id} no fue encontrada.");
            return factura;
        }
    }
}
