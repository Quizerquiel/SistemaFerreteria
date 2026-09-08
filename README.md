# Sistema Ferretería — Demo

Sistema de gestión para una ferretería: base de datos SQL Server, backend en
ASP.NET Core (.NET 10) y frontend en React, empaquetable como app de
escritorio con Tauri. Es una demo de portafolio, sin autenticación: todo el
sistema lo controla un único administrador.

## Requisitos

- SQL Server 2019+ (o SQL Server Express) corriendo en `localhost`
- .NET SDK 10
- Node.js 20+ y npm
- Para compilar el instalador de escritorio: Rust (`rustup`) y la CLI de Tauri
  (`@tauri-apps/cli`, ya está como dependencia de desarrollo del frontend)

## 1. Base de datos

```powershell
sqlcmd -S localhost -E -i database\01_FerreteriaDB.sql
```

Esto crea la base `FerreteriaDB`, el esquema completo, los triggers de
negocio y datos demo: 1 sucursal, 4 usuarios, 7 categorías, 6 marcas, 30
productos con existencias ya cargadas (3 de ellos por debajo del stock
mínimo a propósito), proveedores, clientes, compras y ventas históricas.

> El sistema no tiene login. La tabla `Usuarios` existe para trazabilidad
> (quién hizo cada movimiento) pero todas las operaciones del API se
> atribuyen al usuario Administrador sembrado por el script.

## 2. Backend (FerreteriaApi)

```powershell
cd FerreteriaApi
dotnet run
```

Por defecto levanta en `http://localhost:5017`. Swagger queda disponible en
`http://localhost:5017/swagger` en modo Development.

La cadena de conexión está en `appsettings.json`
(`Server=localhost;Database=FerreteriaDB;Trusted_Connection=True;...`).
Ajústala si tu instancia de SQL Server usa otro nombre o autenticación SQL.

## 3. Frontend (FerreteriaApp)

```powershell
cd FerreteriaApp
npm install
npm run dev
```

Levanta en `http://localhost:5173` y consume la API en
`http://localhost:5017/api` (configurable en `.env`, ver `.env.example`).

### Empaquetar como app de escritorio (Tauri)

```powershell
cd FerreteriaApp
npm run tauri build
```

Genera un instalador nativo de Windows (`.msi` y/o `.exe` NSIS) en
`src-tauri/target/release/bundle/`. La app empaquetada sigue necesitando que
el backend (`FerreteriaApi`) y SQL Server estén corriendo en la misma
máquina — no es una app standalone con datos embebidos.

## Guion de demo (5 minutos)

1. **Dashboard** — muestra ventas del día, alertas de stock bajo y cuentas
   por cobrar ya cargadas.
2. **Punto de venta** — busca "martillo", agrégalo al carrito, confirma la
   venta al contado. El stock baja en tiempo real (lo puedes verificar en
   Inventario).
3. **Inventario** — señala los 3 productos con stock bajo mínimo (alerta
   ámbar) y abre el Kardex de alguno para ver el historial de movimientos.
4. **Cotizaciones** — abre la cotización vigente, conviértela en venta a
   crédito, y muestra cómo aparece el saldo pendiente en el cliente.
5. **Clientes** — abre el estado de cuenta de "Construcciones Hernández SA"
   (tiene una venta a crédito con abono parcial) para mostrar el saldo.
6. **Reportes** — filtra por rango de fechas y muestra productos más
   vendidos, compras por proveedor y utilidad estimada.

## Usuarios demo

No hay login, pero estos son los usuarios sembrados en la base de datos
(usados internamente para trazabilidad de movimientos):

| Usuario      | Rol           |
|--------------|---------------|
| admin        | Administrador |
| cajero1      | Cajero        |
| bodega1      | Bodeguero     |
| vendedor1    | Vendedor      |

## Fuera de alcance

Facturación electrónica / DTE, impresora fiscal, app móvil, multi-empresa,
despliegue en la nube, pasarelas de pago reales y empaquetado para Android.
