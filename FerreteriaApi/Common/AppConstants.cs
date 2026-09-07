namespace FerreteriaApi.Common;

public static class AppConstants
{
    // Sistema sin login: todas las operaciones se atribuyen al usuario Administrador
    // sembrado por el script de base de datos (UsuarioId = 1).
    public const int AdminUsuarioId = 1;

    // Unica sucursal que trae el script de datos demo.
    public const int SucursalPorDefectoId = 1;
}
