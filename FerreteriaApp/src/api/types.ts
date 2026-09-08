// Tipos espejo de los DTOs del backend (FerreteriaApi). Se mantienen a mano porque el
// backend no publica un esquema OpenAPI consumido automaticamente en este demo.

export interface Categoria {
  categoriaId: number
  nombre: string
  descripcion: string | null
}

export interface Marca {
  marcaId: number
  nombre: string
}

export interface Rol {
  rolId: number
  nombre: string
}

export interface Sucursal {
  sucursalId: number
  nombre: string
  direccion: string | null
  telefono: string | null
  activo: boolean
}

export interface UnidadMedida {
  unidadMedidaId: number
  nombre: string
  abreviatura: string
}

export interface Usuario {
  usuarioId: number
  nombreCompleto: string
  nombreUsuario: string
  rolId: number
  rol: string
  sucursalId: number | null
  sucursal: string | null
  activo: boolean
}

export interface ProductoList {
  productoId: number
  sku: string
  codigoBarras: string | null
  nombre: string
  categoria: string
  marca: string | null
  unidadMedida: string
  precioVenta: number
  stockActual: number
  stockMinimo: number
  activo: boolean
}

export interface ProductoDetail {
  productoId: number
  sku: string
  codigoBarras: string | null
  nombre: string
  descripcion: string | null
  categoriaId: number
  categoria: string
  marcaId: number | null
  marca: string | null
  unidadMedidaId: number
  unidadMedida: string
  precioCompra: number
  precioVenta: number
  precioMayoreo: number | null
  cantidadMayoreo: number | null
  stockMinimo: number
  stockActual: number
  activo: boolean
}

export interface ProductoCreate {
  sku: string
  codigoBarras: string | null
  nombre: string
  descripcion: string | null
  categoriaId: number
  marcaId: number | null
  unidadMedidaId: number
  precioCompra: number
  precioVenta: number
  precioMayoreo: number | null
  cantidadMayoreo: number | null
  stockMinimo: number
}

export type ProductoUpdate = ProductoCreate & { activo: boolean }

export interface ProductoBusqueda {
  productoId: number
  sku: string
  codigoBarras: string | null
  nombre: string
  precioVenta: number
  precioMayoreo: number | null
  cantidadMayoreo: number | null
  stockActual: number
}

export interface Existencia {
  productoId: number
  sku: string
  nombre: string
  sucursalId: number
  sucursal: string
  cantidadActual: number
  stockMinimo: number
  ubicacion: string | null
}

export interface AlertaStock {
  productoId: number
  sku: string
  nombre: string
  stockActual: number
  stockMinimo: number
}

export interface MovimientoInventario {
  movimientoId: number
  productoId: number
  tipoMovimiento: string
  cantidad: number
  motivo: string | null
  referenciaTipo: string | null
  referenciaId: number | null
  usuario: string
  fechaMovimiento: string
}

export interface Proveedor {
  proveedorId: number
  nombre: string
  contacto: string | null
  telefono: string | null
  email: string | null
  productosQueSuministra: string | null
  activo: boolean
}

export interface DetalleCompraItem {
  productoId: number
  cantidad: number
  costoUnitario: number
}

export interface DetalleCompra {
  productoId: number
  producto: string
  cantidad: number
  costoUnitario: number
  subtotal: number
}

export interface CompraList {
  compraId: number
  proveedor: string
  sucursal: string
  numeroFactura: string | null
  fechaCompra: string
  total: number
  estado: string
}

export interface CompraDetail {
  compraId: number
  proveedorId: number
  proveedor: string
  sucursalId: number
  sucursal: string
  numeroFactura: string | null
  fechaCompra: string
  total: number
  estado: string
  detalle: DetalleCompra[]
}

export interface ClienteList {
  clienteId: number
  nombre: string
  documento: string | null
  telefono: string | null
  tipoCliente: 'Consumidor' | 'Mayorista'
  limiteCredito: number
  saldoPendiente: number
}

export interface ClienteDetail {
  clienteId: number
  nombre: string
  documento: string | null
  telefono: string | null
  direccion: string | null
  tipoCliente: 'Consumidor' | 'Mayorista'
  limiteCredito: number
  saldoPendiente: number
  fechaRegistro: string
}

export interface ClienteCreate {
  nombre: string
  documento: string | null
  telefono: string | null
  direccion: string | null
  tipoCliente: 'Consumidor' | 'Mayorista'
  limiteCredito: number
}

export interface VentaCreditoResumen {
  ventaId: number
  numeroComprobante: string | null
  fechaVenta: string
  total: number
  saldoVenta: number
}

export interface EstadoCuenta {
  clienteId: number
  nombre: string
  limiteCredito: number
  saldoPendiente: number
  ventasConSaldo: VentaCreditoResumen[]
}

export interface DetalleCotizacionItem {
  productoId: number
  cantidad: number
  precioUnitario: number
}

export interface DetalleCotizacion {
  productoId: number
  producto: string
  cantidad: number
  precioUnitario: number
  subtotal: number
}

export type EstadoCotizacion = 'Vigente' | 'Aprobada' | 'Rechazada' | 'Vencida'

export interface CotizacionList {
  cotizacionId: number
  cliente: string
  fechaCotizacion: string
  fechaVencimiento: string | null
  estado: EstadoCotizacion
  total: number
}

export interface CotizacionDetail {
  cotizacionId: number
  clienteId: number | null
  cliente: string
  sucursalId: number
  nombreContacto: string | null
  fechaCotizacion: string
  fechaVencimiento: string | null
  estado: EstadoCotizacion
  total: number
  detalle: DetalleCotizacion[]
}

export interface CotizacionCreate {
  clienteId: number | null
  sucursalId: number
  nombreContacto: string | null
  fechaVencimiento: string | null
  detalle: DetalleCotizacionItem[]
}

export interface DetalleVentaItem {
  productoId: number
  cantidad: number
  precioUnitario: number
}

export interface DetalleVenta {
  detalleVentaId: number
  productoId: number
  producto: string
  cantidad: number
  precioUnitario: number
  subtotal: number
  cantidadDevuelta: number
}

export interface PagoVenta {
  pagoVentaId: number
  monto: number
  formaPago: 'Efectivo' | 'Tarjeta' | 'Transferencia'
  fechaPago: string
}

export type TipoPago = 'Contado' | 'Credito'

export interface VentaList {
  ventaId: number
  cliente: string | null
  sucursal: string
  tipoPago: TipoPago
  numeroComprobante: string | null
  fechaVenta: string
  total: number
  estado: 'Completada' | 'Anulada'
}

export interface VentaDetail {
  ventaId: number
  clienteId: number | null
  cliente: string | null
  sucursalId: number
  sucursal: string
  tipoPago: TipoPago
  numeroComprobante: string | null
  fechaVenta: string
  subtotal: number
  descuento: number
  total: number
  estado: 'Completada' | 'Anulada'
  detalle: DetalleVenta[]
  pagos: PagoVenta[]
}

export interface VentaCreate {
  sucursalId: number
  clienteId: number | null
  cotizacionId: number | null
  tipoPago: TipoPago
  numeroComprobante: string | null
  descuento: number
  detalle: DetalleVentaItem[]
}

export interface CierreCaja {
  cierreCajaId: number
  sucursalId: number
  sucursal: string
  fechaApertura: string
  fechaCierre: string | null
  montoInicial: number
  montoFinalSistema: number | null
  montoFinalContado: number | null
  diferencia: number | null
  observaciones: string | null
}

export interface AsistenciaRegistro {
  asistenciaId: number
  usuarioId: number
  usuario: string
  fechaHora: string
  tipoRegistro: 'Entrada' | 'Salida'
}

export interface VentasPorDia {
  fecha: string
  cantidadVentas: number
  total: number
}

export interface VentasPorRango {
  totalVentas: number
  cantidadVentas: number
  ticketPromedio: number
  porDia: VentasPorDia[]
}

export interface ProductoMasVendido {
  productoId: number
  sku: string
  nombre: string
  cantidadVendida: number
  totalVendido: number
}

export interface ProductoStockBajo {
  productoId: number
  sku: string
  nombre: string
  stockActual: number
  stockMinimo: number
}

export interface CuentaPorCobrar {
  clienteId: number
  cliente: string
  limiteCredito: number
  saldoPendiente: number
}

export interface CompraPorProveedor {
  proveedorId: number
  proveedor: string
  cantidadCompras: number
  totalComprado: number
}

export interface UtilidadEstimada {
  totalVentas: number
  costoEstimado: number
  utilidadEstimada: number
}
