
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Application.Interfaces;
using Domain.Entities;

namespace API.Controllers;

[ApiController]
[Route("api/pedidos")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly IPedidoRepository _repo;
    public PedidosController(IPedidoRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _repo.GetAll());

    [HttpPost]
    public async Task<IActionResult> Post(Pedido pedido)
    {
        await _repo.Add(pedido);
        return Ok(pedido);
    }
}
