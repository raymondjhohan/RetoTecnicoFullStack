
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;
public class PedidoRepository : IPedidoRepository
{
    private readonly AppDbContext _context;
    public PedidoRepository(AppDbContext context) => _context = context;

    public async Task<List<Pedido>> GetAll() =>
        await _context.Pedidos.ToListAsync();

    public async Task<Pedido?> GetById(int id) =>
        await _context.Pedidos.FindAsync(id);

    public async Task Add(Pedido pedido)
    {
        if (pedido.Total <= 0)
            throw new Exception("Total inválido");

        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();
    }
}
