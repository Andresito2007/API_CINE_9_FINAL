using Api_Cine9.Models;

namespace Api_Cine9.Repository;

public interface IPeliculaRepository
{
    Task<List<Pelicula>> ObtenerTodosAsync();
    Task<Pelicula?> ObtenerPorIdAsync(int id);

    // PARA USO FUTURO
    Task AgregarAsync(Pelicula pelicula);

    Task ActualizarAsync(Pelicula pelicula);

    Task EliminarAsync(Pelicula pelicula);
}
