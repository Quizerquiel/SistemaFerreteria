namespace FerreteriaApi.Modules.Asistencia;

public record AsistenciaDto(int AsistenciaId, int UsuarioId, string Usuario, DateTime FechaHora, string TipoRegistro);

public record AsistenciaCreateDto(int UsuarioId, string TipoRegistro);
