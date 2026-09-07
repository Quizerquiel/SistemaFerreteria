namespace FerreteriaApi.Modules.Usuarios;

public record UsuarioDto(
    int UsuarioId,
    string NombreCompleto,
    string NombreUsuario,
    int RolId,
    string Rol,
    int? SucursalId,
    string? Sucursal,
    bool Activo
);

public record UsuarioCreateDto(string NombreCompleto, string NombreUsuario, int RolId, int? SucursalId);

public record UsuarioUpdateDto(string NombreCompleto, int RolId, int? SucursalId, bool Activo);
