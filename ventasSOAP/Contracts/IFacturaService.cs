using CoreWCF;
using ventasSOAP.Models;

namespace ventasSOAP.Contracts
{
    [ServiceContract]
    public interface IFacturaAgregarService
    {
        [OperationContract]
        int AgregarFactura(Factura factura);
    }

    [ServiceContract]
    public interface IFacturaListarService
    {
        [OperationContract]
        List<Factura> ObtenerTodasFacturas();

        [OperationContract]
        Factura ObtenerFactura(int id);
    }
}
