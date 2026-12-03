namespace Api_Cine9.Exceptions;

// ERROR 401 
public class CredencialesInvalidasException : Exception
{
    public CredencialesInvalidasException() : base("CORREO O CLAVE INCORRECTOS") { }
}
