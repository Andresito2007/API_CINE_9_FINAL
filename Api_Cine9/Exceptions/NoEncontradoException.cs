namespace Api_Cine9.Exceptions;

// ERROR 404  ( NO ENCONTRADO )
public class NoEncontradoException : Exception
{
    public NoEncontradoException(string mensaje) : base(mensaje) { }
}
