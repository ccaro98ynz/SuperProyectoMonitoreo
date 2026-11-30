
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using MonitoreoREST.Models;
using MonitoreoREST.Models.Dtos.Inventory;

namespace MonitoreoREST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class inventoryController : ControllerBase
    {
        private readonly BdMonitoreoContext _context;

        public inventoryController(BdMonitoreoContext context)
        {
            _context = context;
        }

        [HttpPost("validar/{id:int}")]
        public async Task<IActionResult> ValidateInventory(int id, [FromBody] CantidadesReales cantidades)
        {
            if (cantidades.Componentes is null || cantidades.Componentes.Count == 0)
                return BadRequest("No se recibieron componentes.");

            if (cantidades.Componentes.Any(c =>
                c.CantidadRecibida <= 0 ||
                c.CantidadMerma < 0 ||
                c.CantidadRechazada < 0 ||
                c.CantidadMerma + c.CantidadRechazada > c.CantidadRecibida))
                return BadRequest("Las cantidades son inválidas.");

            if (cantidades.Componentes.GroupBy(c => c.IdDetalleOrden).Any(g => g.Count() > 1))
                return BadRequest("Hay detalles repetidos.");

            await using var transaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            var orden = await _context.OrdenesCompras
                .FirstOrDefaultAsync(o => o.IdOrdenCompra == id);

            if (orden is null) return NotFound("La orden no existe.");
            if (orden.Estado != "Pendiente") return Conflict("La orden no está pendiente.");

            var detallesOrden = await _context.OrdenesCompraDetalles
                .Where(d => d.IdOrdenCompra == id)
                .ToListAsync();

            var ids = detallesOrden.Select(d => d.IdDetalle).ToList();

            var cantidadesAnteriores = await _context.Set<RecepcionDetalle>()
                .Where(r => ids.Contains(r.IdDetalleOrden))
                .GroupBy(r => r.IdDetalleOrden)
                .Select(g => new
                {
                    IdDetalleOrden = g.Key,
                    TotalRecibido = g.Sum(r => r.CantidadRecibida)
                })
                .ToDictionaryAsync(x => x.IdDetalleOrden, x => x.TotalRecibido);

            foreach (var item in cantidades.Componentes)
            {
                var detalle = detallesOrden.FirstOrDefault(d => d.IdDetalle == item.IdDetalleOrden);
                if (detalle is null) return BadRequest("El detalle no pertenece a la orden.");

                var anterior = cantidadesAnteriores.GetValueOrDefault(item.IdDetalleOrden);

                if (anterior + item.CantidadRecibida > detalle.CantidadOrdenada)
                    return BadRequest($"Se supera la cantidad ordenada del componente {detalle.IdComponente}.");
            }

            var recepcion = new Recepcione
            {
                IdOrdenCompra = id,
                FechaRecepcion = DateTime.UtcNow,
                Estado = "Confirmada",
                Observaciones = cantidades.Observaciones
            };

            _context.Recepciones.Add(recepcion);
            await _context.SaveChangesAsync();

            foreach (var item in cantidades.Componentes)
            {
                var detalle = detallesOrden.First(d => d.IdDetalle == item.IdDetalleOrden);
                var aceptada = item.CantidadRecibida - item.CantidadMerma - item.CantidadRechazada;

                _context.RecepcionDetalles.Add(new RecepcionDetalle
                {
                    IdRecepcion = recepcion.IdRecepcion,
                    IdDetalleOrden = detalle.IdDetalle,
                    CantidadRecibida = item.CantidadRecibida,
                    CantidadMerma = item.CantidadMerma,
                    CantidadRechazada = item.CantidadRechazada,
                    NumeroBatch = item.NumeroBatch,
                    EstadoQa = "Revisado",
                    Observaciones = item.Observaciones
                });

                var inventario = await _context.Inventarios
                    .FirstOrDefaultAsync(i => i.IdComponente == detalle.IdComponente);

                if (inventario is null)
                {
                    _context.Set<Inventario>().Add(new Inventario
                    {
                        IdComponente = detalle.IdComponente,
                        CantidadDisponible = aceptada,
                        FechaActualizacion = DateTime.UtcNow
                    });
                }
                else
                {
                    inventario.CantidadDisponible += aceptada;
                    inventario.FechaActualizacion = DateTime.UtcNow;
                }
            }

            bool completa = detallesOrden.All(d =>
                cantidadesAnteriores.GetValueOrDefault(d.IdDetalle) +
                cantidades.Componentes
                    .Where(c => c.IdDetalleOrden == d.IdDetalle)
                    .Sum(c => c.CantidadRecibida) == d.CantidadOrdenada);

            if (completa)
            {
                orden.Estado = "Recibido";
                orden.FechaRecibo = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                recepcion.IdRecepcion,
                Mensaje = "Recepción registrada correctamente."
            });
        }
        [HttpGet("existencias")]
        public async Task<IActionResult> GetExistencias()
        {
            var existencias = await _context.Inventarios
                .AsNoTracking()
                .Select(i => new
                {
                    i.IdComponente,
                    Codigo = i.IdComponenteNavigation.Codigo,
                    Componente = i.IdComponenteNavigation.Nombre,
                    i.CantidadDisponible,
                    i.FechaActualizacion
                })
                .OrderBy(i => i.Componente)
                .ToListAsync();

            return Ok(existencias);
        }
    }
}
