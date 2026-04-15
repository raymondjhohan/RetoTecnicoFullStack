
using Domain.Entities;
namespace Application.Interfaces;
public interface IPedidoRepository
{
    Task<List<Pedido>> GetAll();
    Task<Pedido?> GetById(int id);
    Task Add(Pedido pedido);
}
