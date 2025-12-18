using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using ventasSOAP.Contracts;
using ventasSOAP.Services;

// Configurar servicios
var builder = WebApplication.CreateBuilder(args);

// Agregar servicios CoreWCF
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();
builder.Services.AddSingleton<FacturaAgregarService>();
builder.Services.AddSingleton<FacturaListarService>();
    
var app = builder.Build();

// Configurar los servicios SOAP
app.UseServiceModel(serviceBuilder =>
{
    // Servicio para Agregar Facturas
    serviceBuilder
        .AddService<FacturaAgregarService>()
        .AddServiceEndpoint<FacturaAgregarService, IFacturaAgregarService>(
            new BasicHttpBinding(), 
            "/FacturaAgregar");
    
    // Servicio para Listar Facturas
    serviceBuilder
        .AddService<FacturaListarService>()
        .AddServiceEndpoint<FacturaListarService, IFacturaListarService>(
            new BasicHttpBinding(), 
            "/FacturaListar");
});

// Habilitar metadatos WSDL
var serviceMetadataBehavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
serviceMetadataBehavior.HttpGetEnabled = true;
serviceMetadataBehavior.HttpGetUrl = new Uri("/FacturaService?wsdl", UriKind.Relative);

app.Run();

