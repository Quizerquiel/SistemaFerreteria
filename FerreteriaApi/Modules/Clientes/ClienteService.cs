using FerreteriaApi.Data;
using FerreteriaApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FerreteriaApi.Modules.Clientes;

public interface IClienteService
{
    Task<List<ClienteListDto>> GetAllAsync();
    Task<ClienteDetailDto?> GetByIdAsync(int id);
    Task<EstadoCuentaDto?> GetEstadoCuentaAsync(int id);
    Task<ClienteDetailDto> CreateAsync(ClienteCreateDto dto);
    Task<bool> UpdateAsync(int id, ClienteUpdateDto dto);
}

public class ClienteService(AppDbContext db) : IClienteService
{
    public async Task<List<ClienteListDto>> GetAllAsync()
        => await db.Clientes
            .OrderBy(c => c.Nombre)
            .Select(c => new ClienteListDto(c.ClienteId, c.Nombre, c.Documento, c.Telefono, c.TipoCliente, c.LimiteCredito, c.SaldoPendiente))
            .ToListAsync();

    public async Task<ClienteDetailDto?> GetByIdAsync(int id)
        => await db.Clientes
            .Where(c => c.ClienteId == id)
            .Select(c => new ClienteDetailDto(c.ClienteId, c.Nombre, c.Documento, c.Telefono, c.Direccion, c.TipoCliente, c.LimiteCredito, c.SaldoPendiente, c.FechaRegistro))
            .FirstOrDefaultAsync();

    public async Task<EstadoCuentaDto?> GetEstadoCuentaAsync(int id)
    {
        var cliente = await db.Clientes.FirstOrDefaultAsync(c => c.ClienteId == id);
        if (cliente is null) return null;

        var ventasConSaldo = await db.Ventas
            .Where(v => v.ClienteId == id && v.TipoPago == "Credito" && v.Estado == "Completada")
            .Select(v => new
            {
                v.VentaId,
                v.NumeroComprobante,
                v.FechaVenta,
                Total = v.Total ?? 0,
                Pagado = v.PagosVenta.Sum(p => (decimal?)p.Monto) ?? 0
            })
            .ToListAsync();

        var pendientes = ventasConSaldo
            .Select(v => new VentaCreditoResumenDto(v.VentaId, v.NumeroComprobante, v.FechaVenta, v.Total, v.Total - v.Pagado))
            .Where(v => v.SaldoVenta > 0)
            .OrderBy(v => v.FechaVenta)
            .ToList();

        return new EstadoCuentaDto(cliente.ClienteId, cliente.Nombre, cliente.LimiteCredito, cliente.SaldoPendiente, pendientes);
    }

    public async Task<ClienteDetailDto> CreateAsync(ClienteCreateDto dto)
    {
        var cliente = new Cliente
        {
            Nombre = dto.Nombre,
            Documento = dto.Documento,
            Telefono = dto.Telefono,
            Direccion = dto.Direccion,
            TipoCliente = dto.TipoCliente,
            LimiteCredito = dto.LimiteCredito
        };
        db.Clientes.Add(cliente);
        await db.SaveChangesAsync();
        return (await GetByIdAsync(cliente.ClienteId))!;
    }

    public async Task<bool> UpdateAsync(int id, ClienteUpdateDto dto)
    {
        var cliente = await db.Clientes.FindAsync(id);
        if (cliente is null) return false;

        cliente.Nombre = dto.Nombre;
        cliente.Documento = dto.Documento;
        cliente.Telefono = dto.Telefono;
        cliente.Direccion = dto.Direccion;
        cliente.TipoCliente = dto.TipoCliente;
        cliente.LimiteCredito = dto.LimiteCredito;

        await db.SaveChangesAsync();
        return true;
    }
}
