# Prompt: Sistema Demo de Ferretería

> Copia todo lo que sigue y pégalo como primer mensaje en una sesión nueva de Claude Code
> abierta en `C:\Users\padil\Documents\FerreteriaDemo`.

---

## Rol y objetivo

Actúa como desarrollador full-stack senior. Vas a construir desde cero un **sistema demo de gestión
para una ferretería**, funcional de punta a punta: base de datos, backend (API REST) y frontend web.

El sistema es una **demo de portafolio / demostración a cliente**: debe poder levantarse en local,
loguearse y ejecutar el flujo completo de venta, compra e inventario con datos ya cargados.
No es un producto para producción, pero el código debe ser limpio, coherente y defendible.

## Stack obligatorio

| Capa | Tecnología |
|---|---|
| Base de datos | SQL Server 2019+ (script T-SQL, sin migraciones EF) |
| Backend | ASP.NET Core Web API — .NET 10, C#, controladores |
| ORM | Entity Framework Core 10 (`Microsoft.EntityFrameworkCore.SqlServer`), **database-first** |
| Auth | JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`) + BCrypt.Net-Next |
| Docs | Swashbuckle / Swagger con botón *Authorize* para el token |
| Frontend | React 18 + Vite + TypeScript + Tailwind CSS, consumiendo la API |

## Estructura de carpetas esperada

```
FerreteriaDemo/
├─ database/
│  └─ 01_FerreteriaDB.sql        # script único: crea BD, tablas, índices, triggers y datos demo
├─ FerreteriaApi/                # proyecto ASP.NET Core Web API
│  ├─ Program.cs
│  ├─ appsettings.json
│  ├─ Common/Security/           # JwtTokenService.cs, PasswordHasher.cs
│  ├─ Data/
│  │  ├─ AppDbContext.cs
│  │  └─ Entities/               # una clase por tabla
│  └─ Modules/                   # un folder por módulo de negocio
│     └─ <Modulo>/               # <Modulo>Controller.cs, <Modulo>Dtos.cs, <Modulo>Service.cs
└─ FerreteriaApp/                # frontend React + Vite + TS
```

## Modelo de datos requerido

Diseña el script T-SQL con estas tablas (agrega las que falten si el flujo lo exige, pero no quites ninguna):

**Catálogos base**
- `Sucursales`, `Roles`, `Usuarios` (con `PasswordHash`, `RolId`, `SucursalId`, `Activo`)
- `UnidadesMedida` (unidad, metro, libra, galón, quintal, caja, bolsa, yarda)
- `Categorias` (herramientas, fontanería, eléctrico, pinturas, tornillería, construcción, ferretería general)
- `Marcas`

**Productos e inventario** — *ojo: una ferretería no maneja lotes ni vencimiento; el stock es directo por producto y sucursal*
- `Productos`: `Sku`, `CodigoBarras` (nullable, único), `Nombre`, `Descripcion`, `CategoriaId`, `MarcaId`,
  `UnidadMedidaId`, `PrecioCompra`, `PrecioVenta`, `PrecioMayoreo`, `CantidadMayoreo`, `StockMinimo`, `Activo`
- `Existencias`: stock por (`ProductoId`, `SucursalId`) con `CantidadActual` y `Ubicacion` (pasillo/estante)
- `MovimientosInventario`: bitácora con `TipoMovimiento IN ('Compra','Venta','Ajuste','Merma','Devolucion','Traslado')`,
  `Cantidad`, `Motivo`, `ReferenciaTipo`, `ReferenciaId`, `UsuarioId`, `FechaMovimiento`

**Compras**
- `Proveedores`
- `Compras` (`ProveedorId`, `SucursalId`, `UsuarioId`, `NumeroFactura`, `FechaCompra`, `Total`, `Estado`)
- `DetalleCompra` (`Cantidad`, `CostoUnitario`, `Subtotal` computado PERSISTED)

**Clientes, cotizaciones y ventas**
- `Clientes`: `Nombre`, `Documento` (DUI/NIT), `Telefono`, `Direccion`, `TipoCliente IN ('Consumidor','Mayorista')`,
  `LimiteCredito`, `SaldoPendiente`
- `Cotizaciones` + `DetalleCotizacion`, con `Estado IN ('Vigente','Aprobada','Rechazada','Vencida')` y `FechaVencimiento`
- `Ventas`: `SucursalId`, `ClienteId` (nullable = consumidor final), `UsuarioId`, `CotizacionId` (nullable),
  `TipoPago IN ('Contado','Credito')`, `NumeroComprobante`, `FechaVenta`, `Subtotal`, `Descuento`, `Total`,
  `Estado IN ('Completada','Anulada')`
- `DetalleVenta` (`ProductoId`, `Cantidad`, `PrecioUnitario`, `Subtotal` computado PERSISTED)
- `PagosVenta`: abonos de ventas al crédito, con `FormaPago IN ('Efectivo','Tarjeta','Transferencia')`
- `DevolucionesVenta` + detalle: regresa producto al stock y registra el motivo

**Caja y personal**
- `CierresCaja`: `FechaApertura`, `FechaCierre`, `MontoInicial`, `MontoFinalSistema`, `MontoFinalContado`,
  `Diferencia` computada PERSISTED, `Observaciones`
- `Asistencia`: `UsuarioId`, `FechaHora`, `TipoRegistro IN ('Entrada','Salida')`

Agrega índices de apoyo sobre `Ventas(FechaVenta)`, `Compras(FechaCompra)`, `Productos(Sku)`,
`Productos(CodigoBarras)`, `Existencias(ProductoId, SucursalId)` y los FK de detalle.

## Reglas de negocio (implementar en triggers T-SQL)

1. `trg_DetalleVenta_AfterInsert`: valida que haya existencia suficiente en la sucursal de la venta;
   si no, `RAISERROR` + `ROLLBACK`. Si sí: descuenta `Existencias.CantidadActual`, inserta el
   movimiento `'Venta'` y recalcula `Ventas.Total`.
2. `trg_DetalleCompra_AfterInsert`: suma a `Existencias` (crea la fila si no existe), inserta el
   movimiento `'Compra'`, actualiza `PrecioCompra` del producto y recalcula `Compras.Total`.
3. Venta al crédito: al insertarse, incrementa `Clientes.SaldoPendiente`; cada `PagosVenta` lo reduce.
4. Devolución: repone existencia y registra movimiento `'Devolucion'`.
5. `CHECK` de coherencia: cantidades > 0, precios >= 0, `CantidadActual >= 0`.

Documenta al inicio del script, en un bloque de comentario, las decisiones de diseño que tomaste
(por qué no hay lotes, cómo resolviste mayoreo vs. detalle, cómo manejaste el crédito, etc.).

## Alcance funcional del backend

Un módulo por área, todos con CRUD y las operaciones de negocio:

- **Auth** — `POST /api/auth/login` devuelve JWT + nombre + rol.
- **Usuarios / Roles / Sucursales / Categorias / Marcas / UnidadesMedida** — catálogos.
- **Productos** — CRUD, búsqueda por nombre/SKU/código de barras, baja lógica (`Activo = 0`),
  el DTO de lista debe traer el stock total consolidado.
- **Inventario** — consulta de existencias por sucursal, ajustes manuales, mermas, traslados
  entre sucursales, kardex (historial de movimientos por producto) y alerta de stock bajo mínimo.
- **Proveedores** y **Compras** — registrar compra con detalle en una sola transacción.
- **Clientes** — CRUD, estado de cuenta y saldo de crédito.
- **Cotizaciones** — crear, listar, y convertir una cotización aprobada en venta.
- **Ventas** — registrar venta con detalle (contado o crédito), anular venta (reponiendo stock),
  registrar devolución, y registrar abonos a ventas al crédito.
- **Caja** — apertura de turno, cierre con conteo y cálculo de diferencia.
- **Asistencia** — marcaje de entrada/salida.
- **Reportes** — ventas por rango de fechas, productos más vendidos, productos bajo stock mínimo,
  cuentas por cobrar, compras por proveedor y utilidad estimada (venta − costo).

## Convenciones de código del backend (respétalas estrictamente)

- Un folder por módulo en `Modules/`, con exactamente tres archivos: `XController.cs`, `XDtos.cs`, `XService.cs`.
- Servicios con **interfaz + implementación en el mismo archivo** (`public interface IProductoService` +
  `public class ProductoService(AppDbContext db) : IProductoService`), registrados como `Scoped` en `Program.cs`.
- **Primary constructors** de C# 12 en controladores y servicios; nada de campos `_service` con constructor manual.
- DTOs como `record` posicionales, con juegos separados por caso: `XListDto`, `XDetailDto`, `XCreateDto`, `XUpdateDto`.
  Nunca expongas entidades EF directamente en los endpoints.
- Controladores delgados: `[ApiController]`, `[Route("api/[controller]")]`, solo mapean resultado a
  `Ok` / `NotFound` / `CreatedAtAction` / `NoContent`. Toda la lógica vive en el servicio.
- Consultas EF con proyección `.Select(...)` directa al DTO; `async/await` en todo acceso a datos.
- Entidades en `Data/Entities/` como `public partial class`, con propiedades de navegación `virtual`,
  tal como las genera el scaffolding database-first.
- Nombres de dominio en español (Producto, Venta, Proveedor); palabras clave y tipos de framework en inglés.
- Comentarios solo donde la regla de negocio no sea obvia. Nada de comentarios decorativos.

## Configuración

`appsettings.json` con `ConnectionStrings:Default` apuntando a
`Server=localhost;Database=FerreteriaDB;Trusted_Connection=True;TrustServerCertificate=True;`
y sección `Jwt` (`Key`, `Issuer`, `Audience`, `ExpiresMinutes: 480`).
CORS abierto para el demo local, con comentario indicando que debe restringirse antes de producción.
Swagger habilitado solo en Development, con `AddSecurityDefinition` para pegar el Bearer token.

## Datos demo obligatorios

El script debe dejar la BD lista para usarse sin cargar nada a mano:

- 1 sucursal ("Ferretería El Martillo" o similar) y 4 roles: Administrador, Cajero, Bodeguero, Vendedor.
- 4 usuarios demo (`admin`, `cajero1`, `bodega1`, `vendedor1`) con hash BCrypt real de la contraseña
  `Demo123*` (no dejes `'CAMBIAR_HASH'` como placeholder).
- 7 categorías, 6 marcas reales del rubro (Truper, Stanley, Bosch, Sherwin Williams, Pretul, Urrea).
- **Mínimo 30 productos realistas de ferretería** con SKU, precios y stock ya cargado en `Existencias`
  (martillos, desarmadores, tornillos por unidad, cemento por bolsa, tubo PVC por metro, cable eléctrico
  por yarda, pintura por galón, brochas, alicates, discos de corte, focos LED, candados, etc.).
  Al menos 3 de ellos por debajo del stock mínimo, para que la alerta se vea en la demo.
- 3 proveedores, 5 clientes (2 mayoristas con crédito), 2 compras y 3 ventas históricas ya registradas
  (una de ellas al crédito con un abono parcial), para que los reportes no salgan vacíos.

## Frontend

App React + Vite + TypeScript con Tailwind, layout de dashboard con sidebar, login que guarda el JWT
y lo adjunta en cada request. Pantallas mínimas:

- Login
- Dashboard con tarjetas de KPI (ventas del día, total productos, alertas de stock bajo, cuentas por cobrar)
- Productos (tabla con búsqueda, alta/edición en modal)
- **Punto de venta**: búsqueda de producto por nombre/SKU, carrito, selección de cliente,
  contado o crédito, total en vivo y confirmación de venta
- Inventario (existencias + ajustes + kardex)
- Compras, Clientes, Proveedores, Cotizaciones
- Reportes con filtro por rango de fechas

Menú filtrado por rol. Estética limpia y profesional; sin librerías de UI pesadas más allá de Tailwind.

## Orden de trabajo

1. `database/01_FerreteriaDB.sql` completo (esquema + índices + triggers + datos demo) y ejecutado.
2. Proyecto `FerreteriaApi`: scaffolding database-first de entidades y `AppDbContext`, seguridad JWT, módulos.
3. Verifica que el proyecto compile (`dotnet build`) y que Swagger levante con todos los endpoints.
4. `FerreteriaApp` conectado a la API.
5. `README.md` en la raíz con: requisitos, cómo ejecutar el script, cómo correr API y frontend,
   usuarios de prueba y un guion corto de demo ("qué mostrarle al cliente en 5 minutos").

Trabaja fase por fase y avísame al terminar cada una. Si una decisión de diseño tiene dos caminos
razonables, elige el más simple, documéntalo y sigue adelante; no te detengas a preguntar salvo que
algo sea irreversible.

## Fuera de alcance

Facturación electrónica / DTE, integración con impresora fiscal, app móvil, multi-empresa,
despliegue en la nube y pasarelas de pago reales.
