namespace FerreteriaApi.Common;

// Se lanza cuando una regla de negocio implementada como trigger de SQL Server (RAISERROR)
// rechaza la operacion, para poder devolver un 400 con un mensaje legible en vez de un 500
// con el stack trace crudo de SqlException.
public class NegocioException(string message) : Exception(message);
