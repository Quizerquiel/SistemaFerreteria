namespace FerreteriaApi.Modules.Proveedores;

public record ProveedorDto(
    int ProveedorId,
    string Nombre,
    string? Contacto,
    string? Telefono,
    string? Email,
    string? ProductosQueSuministra,
    bool Activo
);

public record ProveedorCreateDto(string Nombre, string? Contacto, string? Telefono, string? Email, string? ProductosQueSuministra);

public record ProveedorUpdateDto(string Nombre, string? Contacto, string? Telefono, string? Email, string? ProductosQueSuministra, bool Activo);
