import { api } from './client'
import type {
  AlertaStock,
  AsistenciaRegistro,
  Categoria,
  CierreCaja,
  ClienteCreate,
  ClienteDetail,
  ClienteList,
  CompraDetail,
  CompraList,
  CompraPorProveedor,
  CotizacionCreate,
  CotizacionDetail,
  CotizacionList,
  CuentaPorCobrar,
  DetalleCompraItem,
  EstadoCotizacion,
  EstadoCuenta,
  Existencia,
  Marca,
  MovimientoInventario,
  ProductoBusqueda,
  ProductoCreate,
  ProductoDetail,
  ProductoList,
  ProductoMasVendido,
  ProductoStockBajo,
  Proveedor,
  Rol,
  Sucursal,
  UnidadMedida,
  UtilidadEstimada,
  VentaCreate,
  VentaDetail,
  VentaList,
  VentasPorRango,
} from './types'

export const catalogos = {
  categorias: () => api.get<Categoria[]>('/Categorias'),
  crearCategoria: (nombre: string, descripcion: string | null) =>
    api.post<Categoria>('/Categorias', { nombre, descripcion }),
  marcas: () => api.get<Marca[]>('/Marcas'),
  crearMarca: (nombre: string) => api.post<Marca>('/Marcas', { nombre }),
  roles: () => api.get<Rol[]>('/Roles'),
  sucursales: () => api.get<Sucursal[]>('/Sucursales'),
  unidadesMedida: () => api.get<UnidadMedida[]>('/UnidadesMedida'),
}

export const productos = {
  listar: () => api.get<ProductoList[]>('/Productos'),
  obtener: (id: number) => api.get<ProductoDetail>(`/Productos/${id}`),
  buscar: (texto: string, sucursalId: number) =>
    api.get<ProductoBusqueda[]>(`/Productos/buscar?texto=${encodeURIComponent(texto)}&sucursalId=${sucursalId}`),
  crear: (dto: ProductoCreate) => api.post<ProductoDetail>('/Productos', dto),
  actualizar: (id: number, dto: ProductoCreate & { activo: boolean }) => api.put<void>(`/Productos/${id}`, dto),
  desactivar: (id: number) => api.delete<void>(`/Productos/${id}`),
}

export const inventario = {
  existencias: (sucursalId?: number) =>
    api.get<Existencia[]>(`/Inventario/existencias${sucursalId ? `?sucursalId=${sucursalId}` : ''}`),
  alertas: (sucursalId?: number) =>
    api.get<AlertaStock[]>(`/Inventario/alertas${sucursalId ? `?sucursalId=${sucursalId}` : ''}`),
  kardex: (productoId: number) => api.get<MovimientoInventario[]>(`/Inventario/kardex/${productoId}`),
  ajustar: (dto: { productoId: number; sucursalId: number; cantidad: number; motivo: string }) =>
    api.post<void>('/Inventario/ajustes', dto),
  registrarMerma: (dto: { productoId: number; sucursalId: number; cantidad: number; motivo: string }) =>
    api.post<void>('/Inventario/mermas', dto),
  trasladar: (dto: { productoId: number; sucursalOrigenId: number; sucursalDestinoId: number; cantidad: number; motivo: string | null }) =>
    api.post<void>('/Inventario/traslados', dto),
}

export const proveedores = {
  listar: () => api.get<Proveedor[]>('/Proveedores'),
  obtener: (id: number) => api.get<Proveedor>(`/Proveedores/${id}`),
  crear: (dto: Omit<Proveedor, 'proveedorId' | 'activo'>) => api.post<Proveedor>('/Proveedores', dto),
  actualizar: (id: number, dto: Omit<Proveedor, 'proveedorId'>) => api.put<void>(`/Proveedores/${id}`, dto),
  desactivar: (id: number) => api.delete<void>(`/Proveedores/${id}`),
}

export const compras = {
  listar: () => api.get<CompraList[]>('/Compras'),
  obtener: (id: number) => api.get<CompraDetail>(`/Compras/${id}`),
  crear: (dto: { proveedorId: number; sucursalId: number; numeroFactura: string | null; detalle: DetalleCompraItem[] }) =>
    api.post<CompraDetail>('/Compras', dto),
}

export const clientes = {
  listar: () => api.get<ClienteList[]>('/Clientes'),
  obtener: (id: number) => api.get<ClienteDetail>(`/Clientes/${id}`),
  estadoCuenta: (id: number) => api.get<EstadoCuenta>(`/Clientes/${id}/estado-cuenta`),
  crear: (dto: ClienteCreate) => api.post<ClienteDetail>('/Clientes', dto),
  actualizar: (id: number, dto: ClienteCreate) => api.put<void>(`/Clientes/${id}`, dto),
}

export const cotizaciones = {
  listar: () => api.get<CotizacionList[]>('/Cotizaciones'),
  obtener: (id: number) => api.get<CotizacionDetail>(`/Cotizaciones/${id}`),
  crear: (dto: CotizacionCreate) => api.post<CotizacionDetail>('/Cotizaciones', dto),
  actualizarEstado: (id: number, estado: EstadoCotizacion) => api.put<void>(`/Cotizaciones/${id}/estado`, { estado }),
  convertirEnVenta: (id: number, tipoPago: 'Contado' | 'Credito', numeroComprobante: string | null) =>
    api.post<VentaDetail>(`/Cotizaciones/${id}/convertir-en-venta`, { tipoPago, numeroComprobante }),
}

export const ventas = {
  listar: (desde?: string, hasta?: string) => {
    const params = new URLSearchParams()
    if (desde) params.set('desde', desde)
    if (hasta) params.set('hasta', hasta)
    const qs = params.toString()
    return api.get<VentaList[]>(`/Ventas${qs ? `?${qs}` : ''}`)
  },
  obtener: (id: number) => api.get<VentaDetail>(`/Ventas/${id}`),
  crear: (dto: VentaCreate) => api.post<VentaDetail>('/Ventas', dto),
  anular: (id: number) => api.post<void>(`/Ventas/${id}/anular`),
  registrarPago: (id: number, monto: number, formaPago: 'Efectivo' | 'Tarjeta' | 'Transferencia') =>
    api.post<void>(`/Ventas/${id}/pagos`, { monto, formaPago }),
  registrarDevolucion: (id: number, motivo: string | null, detalle: { detalleVentaId: number; cantidad: number }[]) =>
    api.post<void>(`/Ventas/${id}/devoluciones`, { motivo, detalle }),
}

export const caja = {
  listar: () => api.get<CierreCaja[]>('/CierresCaja'),
  abierto: (sucursalId: number) => api.get<CierreCaja>(`/CierresCaja/abierto?sucursalId=${sucursalId}`),
  abrir: (sucursalId: number, montoInicial: number) => api.post<CierreCaja>('/CierresCaja/apertura', { sucursalId, montoInicial }),
  cerrar: (id: number, montoFinalContado: number, observaciones: string | null) =>
    api.post<CierreCaja>(`/CierresCaja/${id}/cierre`, { montoFinalContado, observaciones }),
}

export const asistencia = {
  listar: (desde?: string, hasta?: string) => {
    const params = new URLSearchParams()
    if (desde) params.set('desde', desde)
    if (hasta) params.set('hasta', hasta)
    const qs = params.toString()
    return api.get<AsistenciaRegistro[]>(`/Asistencia${qs ? `?${qs}` : ''}`)
  },
  registrar: (usuarioId: number, tipoRegistro: 'Entrada' | 'Salida') =>
    api.post<AsistenciaRegistro>('/Asistencia', { usuarioId, tipoRegistro }),
}

export const reportes = {
  ventas: (desde: string, hasta: string) => api.get<VentasPorRango>(`/Reportes/ventas?desde=${desde}&hasta=${hasta}`),
  productosMasVendidos: (desde: string, hasta: string, top = 10) =>
    api.get<ProductoMasVendido[]>(`/Reportes/productos-mas-vendidos?desde=${desde}&hasta=${hasta}&top=${top}`),
  stockBajo: () => api.get<ProductoStockBajo[]>('/Reportes/stock-bajo'),
  cuentasPorCobrar: () => api.get<CuentaPorCobrar[]>('/Reportes/cuentas-por-cobrar'),
  comprasPorProveedor: (desde: string, hasta: string) =>
    api.get<CompraPorProveedor[]>(`/Reportes/compras-por-proveedor?desde=${desde}&hasta=${hasta}`),
  utilidad: (desde: string, hasta: string) => api.get<UtilidadEstimada>(`/Reportes/utilidad?desde=${desde}&hasta=${hasta}`),
}
