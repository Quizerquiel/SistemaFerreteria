using FerreteriaApi.Common;
using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Caja;

public interface ICierreCajaService
{
    Task<List<CierreCajaDto>> GetAllAsync();
    Task<CierreCajaDto?> GetAbiertoAsync(int sucursalId);
    Task<CierreCajaDto> AbrirTurnoAsync(AperturaCajaCreateDto dto);
    Task<CierreCajaDto?> CerrarTurnoAsync(int id, CierreCajaCreateDto dto);
}

public class CierreCajaService(AppDbContext db) : ICierreCajaService
{
    public async Task<List<CierreCajaDto>> GetAllAsync()
        => await db.CierresCajas
            .OrderByDescending(c => c.FechaApertura)
            .Select(c => new CierreCajaDto(c.CierreCajaId, c.SucursalId, c.Sucursal.Nombre, c.FechaApertura, c.FechaCierre, c.MontoInicial, c.MontoFinalSistema, c.MontoFinalContado, c.Diferencia, c.Observaciones))
            .ToListAsync();

    public async Task<CierreCajaDto?> GetAbiertoAsync(int sucursalId)
        => await db.CierresCajas
            .Where(c => c.SucursalId == sucursalId && c.FechaCierre == null)
            .Select(c => new CierreCajaDto(c.CierreCajaId, c.SucursalId, c.Sucursal.Nombre, c.FechaApertura, c.FechaCierre, c.MontoInicial, c.MontoFinalSistema, c.MontoFinalContado, c.Diferencia, c.Observaciones))
            .FirstOrDefaultAsync();

    public async Task<CierreCajaDto> AbrirTurnoAsync(AperturaCajaCreateDto dto)
    {
        var cierre = new CierresCaja
        {
            SucursalId = dto.SucursalId,
            UsuarioId = AppConstants.AdminUsuarioId,
            FechaApertura = DateTime.UtcNow,
            MontoInicial = dto.MontoInicial
        };
        db.CierresCajas.Add(cierre);
        await db.SaveChangesAsync();

        return (await GetAllAsync()).First(c => c.CierreCajaId == cierre.CierreCajaId);
    }

    public async Task<CierreCajaDto?> CerrarTurnoAsync(int id, CierreCajaCreateDto dto)
    {
        var cierre = await db.CierresCajas.FirstOrDefaultAsync(c => c.CierreCajaId == id);
        if (cierre is null || cierre.FechaCierre is not null) return null;

        var ahora = DateTime.UtcNow;

        var totalContado = await db.Ventas
            .Where(v => v.SucursalId == cierre.SucursalId && v.TipoPago == "Contado" && v.Estado == "Completada"
                     && v.FechaVenta >= cierre.FechaApertura && v.FechaVenta <= ahora)
            .SumAsync(v => (decimal?)v.Total) ?? 0;

        var totalAbonosEfectivo = await db.PagosVenta
            .Where(p => p.FormaPago == "Efectivo" && p.FechaPago >= cierre.FechaApertura && p.FechaPago <= ahora
                     && p.Venta.SucursalId == cierre.SucursalId)
            .SumAsync(p => (decimal?)p.Monto) ?? 0;

        cierre.FechaCierre = ahora;
        cierre.MontoFinalSistema = cierre.MontoInicial + totalContado + totalAbonosEfectivo;
        cierre.MontoFinalContado = dto.MontoFinalContado;
        cierre.Observaciones = dto.Observaciones;

        await db.SaveChangesAsync();

        return (await GetAllAsync()).First(c => c.CierreCajaId == cierre.CierreCajaId);
    }
}
