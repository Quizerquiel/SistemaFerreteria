# Sistema Ferretería — API (Backend)

Backend del sistema de gestión para una ferretería: base de datos SQL Server
y API REST en ASP.NET Core (.NET 10). Es una demo de portafolio, sin
autenticación: todo el sistema lo controla un único administrador.

El frontend (React + Tauri) vive en un repositorio aparte:
**https://github.com/Quizerquiel/FerreteriaApp**

## Requisitos

- SQL Server 2019+ (o SQL Server Express) corriendo en `localhost`
- .NET SDK 10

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

## 3. Frontend

El frontend (React + Vite + Tailwind, empaquetable como app de escritorio con
Tauri) está en su propio repositorio:
**https://github.com/Quizerquiel/FerreteriaApp**

Necesita esta API corriendo en `http://localhost:5017` (o la URL que le
configures en su `.env`) para funcionar.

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
