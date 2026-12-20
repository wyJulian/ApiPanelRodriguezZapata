# Panel Rodríguez Zapata — API

API REST de un sistema de gestión para una empresa de transporte con volquetas. Reemplaza el control en hojas de cálculo: registra los viajes, los cobra por obra, lleva la cartera y los gastos, y calcula los resultados.

El front está en [FrontPanelRodriguezZapata](https://github.com/wyJulian/FrontPanelRodriguezZapata).

## Qué hace

- **Operación:** viajes por camión y obra, con cálculo del valor por material, por kilómetros o por viaje; clientes, obras, materiales y camiones.
- **Cobro:** relaciones de cobro por obra, facturas y cartera con abonos y estados de cuenta.
- **Gastos:** cuentas por pagar y sus pagos, gastos, mantenimientos y llantas.
- **Control de flota:** mantenimientos programados, vencimiento de documentos e incidentes, con alertas.
- **Análisis:** resultados mensuales, panel de inicio, calendario y exportación a Excel.
- **Seguridad:** inicio de sesión con JWT guardado en cookie, confirmación de correo, recuperación de clave, roles con permisos por página y límite de peticiones.

## Tecnologías

.NET 10 · ASP.NET Core · Entity Framework Core · SQL Server · MediatR · FluentValidation · ClosedXML · xUnit

## Arquitectura

```
ApiPanelRodriguezZapata/   Controllers, configuración y arranque
Application/               Casos de uso: un comando o consulta, su handler y su validador
DAL/                       DbContext, configuraciones de EF y repositorios
Domain/                    Entidades
Application.Tests/         Pruebas unitarias
```

Cada operación vive en su carpeta (`Application/Trips/Create`, `Application/Invoices/Delete`, ...) con tres piezas: el comando o consulta, el handler y el validador con las reglas del negocio. Los controllers solo envían a MediatR.

## Cómo correrlo

Requisitos: .NET 10 SDK y SQL Server (LocalDB o Express).

1. Guarde la configuración sensible en user-secrets desde la carpeta `ApiPanelRodriguezZapata`:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:SqlConnection" "<cadena de conexión>"
   dotnet user-secrets set "Jwt:Key" "<texto aleatorio de 32 caracteres o más>"
   dotnet user-secrets set "Email:User" "<correo>"
   dotnet user-secrets set "Email:Password" "<clave de aplicación>"
   ```

2. Cree una base de datos vacía y el esquema de tablas. **El script del esquema no está en este repositorio.**

3. Cree el primer usuario y arranque la API:

   ```powershell
   dotnet run --project ApiPanelRodriguezZapata -- --create-user <correo> "<nombres>" "<apellidos>"
   dotnet run --project ApiPanelRodriguezZapata
   ```

La API queda en `http://localhost:5137`, con Swagger en `/swagger` y un chequeo de estado en `/health`. En desarrollo los PDF se guardan en `App_Data/pdfs`.

## Pruebas

```powershell
dotnet test Application.Tests
```

Cubren el cálculo del valor de los viajes: precio por material, conversión de toneladas a metros cúbicos, tarifa por kilómetro, valor fijo por viaje y los casos de error.

## Estado

Está en uso en producción para una empresa real, sobre IIS y SQL Server. Los datos y la configuración del cliente no forman parte del repositorio.
