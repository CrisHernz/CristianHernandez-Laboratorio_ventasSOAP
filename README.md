# Servicio SOAP de Facturación - ventasSOAP

## 📋 Descripción General

Proyecto SOAP de facturación construido con **.NET 10.0** y **CoreWCF** que implementa una arquitectura moderna de servicios web SOAP con soporte completo para:

- ✅ Definición de contratos SOAP (WSDL)
- ✅ HTTP Binding (BasicHttpBinding)
- ✅ Metadata/Service Discovery
- ✅ Gestión de facturas y detalles
- ✅ Almacenamiento en memoria (persistencia en lista)

---

## 🏗️ Estructura del Proyecto

```
ventasSOAP/
├── Models/
│   ├── Factura.cs           # Modelo de Factura con DataContract
│   └── Detalle.cs           # Modelo de Detalle de factura
├── Contracts/
│   └── IFacturaService.cs   # Interfaz del servicio SOAP
├── Services/
│   └── FacturaService.cs    # Implementación del servicio
├── Program.cs               # Configuración de CoreWCF y arranque
└── ventasSOAP.csproj        # Proyecto .NET 10.0
```

---

## 🔧 Requisitos

- .NET SDK 10.0 o superior
- Windows/Linux/macOS con soporte para .NET

---

## 📦 Dependencias Principales

```xml
<ItemGroup>
    <PackageReference Include="CoreWCF.Http" Version="1.8.0" />
    <PackageReference Include="CoreWCF.WebHttp" Version="1.8.0" />
    <PackageReference Include="CoreWCF.Primitives" Version="1.8.0" />
    <PackageReference Include="CoreWCF.ConfigurationManager" Version="1.8.0" />
    <PackageReference Include="System.ServiceModel.Primitives" Version="10.0.652802" />
    <PackageReference Include="System.ServiceModel.Http" Version="10.0.652802" />
</ItemGroup>
```

---

## 🚀 Instalación y Ejecución

### 1. Clonar/Acceder al Proyecto
```bash
cd c:\ventasSOAP\ventasSOAP
```

### 2. Restaurar Dependencias
```bash
dotnet restore
```

### 3. Compilar el Proyecto
```bash
dotnet build
```

### 4. Ejecutar el Servicio
```bash
dotnet run
```

**Salida esperada:**
```
═════════════════════════════════════════
  Servicio SOAP de Facturación
═════════════════════════════════════════
✓ Servicio CoreWCF iniciado
✓ URL del servicio: http://localhost:8080/FacturaService
✓ WSDL: http://localhost:8080/FacturaService?wsdl
═════════════════════════════════════════
```

---

## 📚 Modelos de Datos

### Factura
```csharp
[DataContract]
public class Factura
{
    [DataMember] public int Id { get; set; }
    [DataMember] public string? NumeroFactura { get; set; }
    [DataMember] public DateTime FechaEmision { get; set; }
    [DataMember] public string? ClienteNombre { get; set; }
    [DataMember] public string? ClienteRFC { get; set; }
    [DataMember] public decimal MontoTotal { get; set; }
    [DataMember] public List<Detalle> Detalles { get; set; }
    [DataMember] public string? Estado { get; set; }
}
```

### Detalle
```csharp
[DataContract]
public class Detalle
{
    [DataMember] public int Id { get; set; }
    [DataMember] public int FacturaId { get; set; }
    [DataMember] public string? Descripcion { get; set; }
    [DataMember] public int Cantidad { get; set; }
    [DataMember] public decimal PrecioUnitario { get; set; }
    [DataMember] public decimal Subtotal { get; set; }
}
```

---

## 🔗 Contrato SOAP - Operaciones

### IFacturaService

```csharp
[ServiceContract(Namespace = "http://ventasSOAP.com/facturacion")]
public interface IFacturaService
{
    [OperationContract]
    int AgregarFactura(Factura factura);

    [OperationContract]
    Factura ObtenerFactura(int id);

    [OperationContract]
    List<Factura> ObtenerTodasFacturas();

    [OperationContract]
    bool ActualizarFactura(Factura factura);

    [OperationContract]
    bool EliminarFactura(int id);

    [OperationContract]
    decimal ObtenerMontoTotal(int facturaId);
}
```

### Operaciones Disponibles

| Operación | Descripción | Parámetros |
|-----------|-------------|-----------|
| `AgregarFactura` | Crea una nueva factura | `Factura` |
| `ObtenerFactura` | Obtiene una factura por ID | `int id` |
| `ObtenerTodasFacturas` | Retorna todas las facturas | - |
| `ActualizarFactura` | Actualiza una factura existente | `Factura` |
| `EliminarFactura` | Elimina una factura por ID | `int id` |
| `ObtenerMontoTotal` | Obtiene el monto total de una factura | `int facturaId` |

---

## 🌐 Endpoints SOAP

- **URL del Servicio:** `http://localhost:8080/FacturaService`
- **WSDL:** `http://localhost:8080/FacturaService?wsdl`
- **Binding:** BasicHttpBinding (compatible con clientes SOAP tradicionales)
- **Namespace:** `http://ventasSOAP.com/facturacion`

---

## 📝 Ejemplo de Uso (Cliente SOAP)

### Con SoapUI o similar:

**Crear una factura:**
```xml
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/" xmlns:ven="http://ventasSOAP.com/facturacion">
   <soap:Body>
      <ven:AgregarFactura>
         <factura>
            <ven:NumeroFactura>FAC002</ven:NumeroFactura>
            <ven:ClienteNombre>María García</ven:ClienteNombre>
            <ven:ClienteRFC>MGA987654321</ven:ClienteRFC>
            <ven:Detalles>
               <ven:Detalle>
                  <ven:Descripcion>Producto X</ven:Descripcion>
                  <ven:Cantidad>2</ven:Cantidad>
                  <ven:PrecioUnitario>150</ven:PrecioUnitario>
               </ven:Detalle>
            </ven:Detalles>
            <ven:Estado>Pendiente</ven:Estado>
         </factura>
      </ven:AgregarFactura>
   </soap:Body>
</soap:Envelope>
```

**Obtener todas las facturas:**
```xml
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/" xmlns:ven="http://ventasSOAP.com/facturacion">
   <soap:Body>
      <ven:ObtenerTodasFacturas/>
   </soap:Body>
</soap:Envelope>
```

---

## 🔐 Seguridad

- Validación de parámetros nulos
- Manejo de excepciones estructurado
- Tipos nullable para parámetros opcionales
- DataContracts configurados para serialización segura

---

## 📊 Persistencia de Datos

Actualmente, el servicio utiliza una **lista estática en memoria** para almacenar las facturas. Esto significa:

- ✅ Los datos persisten durante la ejecución del servicio
- ⚠️ Los datos se pierden cuando se reinicia la aplicación
- 💾 Para producción, integrar con una base de datos (SQL Server, PostgreSQL, etc.)

---

## 🛠️ Configuración de CoreWCF (Program.cs)

```csharp
var builder = WebApplication.CreateBuilder();

builder.Services
    .AddServiceModelServices()
    .AddServiceModelMetadata();

var app = builder.Build();

app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder
        .AddService<FacturaService>()
        .AddServiceEndpoint<FacturaService, IFacturaService>(
            new CoreWCF.BasicHttpBinding(), 
            "/FacturaService"
        );
});

app.Run("http://0.0.0.0:8080");
```

---

## 🧪 Pruebas

### Con curl (HTTP POST SOAP):
```bash
curl -X POST http://localhost:8080/FacturaService \
  -H "Content-Type: text/xml; charset=utf-8" \
  -d @solicitud.xml
```

### Con Visual Studio:
1. Agregar referencia de servicio web
2. URL: `http://localhost:8080/FacturaService?wsdl`

### Con herramientas SOAP:
- **SoapUI:** Importar WSDL desde `http://localhost:8080/FacturaService?wsdl`
- **Postman:** POST a `http://localhost:8080/FacturaService` con payload SOAP

---

## 📝 Extensiones Futuras

- [ ] Integración con base de datos
- [ ] Autenticación y autorización
- [ ] Encriptación HTTPS
- [ ] Logging y monitoreo
- [ ] Caché distribuido
- [ ] Validación de negocio avanzada
- [ ] API REST alternativa
- [ ] Docker containerización

---

## ⚠️ Notas Importantes

1. **Puerto:** El servicio escucha en el puerto 8080. Cambiar en `app.Run("http://0.0.0.0:8080")`
2. **Namespace:** Configurado como `http://ventasSOAP.com/facturacion`
3. **WSDL Auto-generado:** Disponible en el endpoint `?wsdl`
4. **Datos de Ejemplo:** El servicio se inicializa con una factura de ejemplo

---

## 📄 Licencia

Proyecto educativo - Libre para uso y modificación.

---

## 👥 Autor

Desarrollado con .NET 10.0 y CoreWCF

**Fecha de Creación:** 18 de diciembre de 2025

---

## 📞 Soporte

Para reportar problemas o sugerencias, contactar al equipo de desarrollo.
