using Microsoft.EntityFrameworkCore;
using Api_Cine9.Data;
using Api_Cine9.Models;

namespace Api_Cine9.Repository;

public class TicketRepository(AppDbContext _contexto) : ITicketRepository
{

    public  async Task<List<Ticket>> ObtenerTodosAsync()
    {
        return await _contexto.Tickets.ToListAsync();
    }

    public async Task<Ticket?> ObtenerPorIdAsync(int id)
    {
        return await _contexto.Tickets.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<List<Ticket>> ObtenerPorClienteAsync(int clienteId)
    {
        return await _contexto.Tickets.Where(t => t.ClienteId == clienteId).ToListAsync();
    }

    // EL FILTRO SE TRADUCE A SQL ( SELECT EXISTS ) : NO TRAE TICKETS A MEMORIA
    public async Task<bool> ExisteAsientoOcupadoAsync(int peliculaId, DateTime fechaFuncion, string sala, string asiento, int idExcluir)
    {
        // SQLITE DISTINGUE MAYUSCULAS EN "==" : SE COMPARA CON ToUpper
        string salaNormalizada = sala.Trim().ToUpper();
        string asientoNormalizado = asiento.Trim().ToUpper();

        return await _contexto.Tickets.AnyAsync(t =>
            t.Id != idExcluir &&
            t.Estado == "Activo" &&
            t.PeliculaId == peliculaId &&
            t.FechaFuncion == fechaFuncion &&
            t.Sala.ToUpper() == salaNormalizada &&
            t.Asiento.ToUpper() == asientoNormalizado);
    }

    public async Task AgregarAsync(Ticket ticket)
    {
        _contexto.Tickets.Add(ticket);
        await _contexto.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Ticket ticket)
    {
        _contexto.Tickets.Update(ticket);
        await _contexto.SaveChangesAsync();
    }

    public async Task EliminarAsync(Ticket ticket)
    {
        _contexto.Tickets.Remove(ticket);
        await _contexto.SaveChangesAsync();
    }
}
