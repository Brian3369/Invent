using Invent.Domain.Response;
using Invent.Persistence.Context;
using Invent.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Invent.Persistence.Repositorie
{
    public class InventRepositorie : IInventRepositorie
    {
        private readonly DBContext _context;
        private readonly ILogger _logger;
        public InventRepositorie(ILogger<InventRepositorie> logger, DBContext dBContext) 
        {
            _context = dBContext;
            _logger = logger;
        }
        public async Task<ActionResult> Create(Domain.Entities.Invent invent)
        {
            ActionResult result = new ActionResult();
            try
            {
                _context.Invent.Add(invent);
                await _context.SaveChangesAsync();

                result.Data = invent;
                result.Message = "Producto creado";
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = "Error al crear el producto";
                _logger.LogError($"Error al crear el producto{ex}");
            }
            return result;
        }

        public async Task<ActionResult> Delete(int id)
        {
            ActionResult result = new ActionResult();
            try
            {
                var data = await GetById(id);

                if (!data.IsSuccess)
                {
                    result.IsSuccess = data.IsSuccess;
                    result.Message = data.Message;
                    return result;
                }

                _context.Invent.Remove(data.Data);
                await _context.SaveChangesAsync();

                result.Data = data.Data;
                result.Message = "Producto Eliminado";
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = "Error al eliminar el producto";
                _logger.LogError($"Error al eliminar el producto{ex}");
            }
            return result;
        }

        public async Task<ActionResult> GetAll()
        {
            ActionResult result = new ActionResult();
            try
            {
                var data = await (from Invents in _context.Invent
                                     select new Domain.Entities.Invent()
                                     {
                                         Id = Invents.Id,
                                         Descripcion = Invents.Descripcion,
                                         Cantidad = Invents.Cantidad,
                                     }).AsNoTracking()
                                    .ToListAsync();

                if (data == null)
                {
                    result.Message = "No se encontraron productos";
                    result.IsSuccess = false;
                    return result;
                }

                result.Data = data;
                result.Message = "Productos encontrados";
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = "Error al buscar los producto";
                _logger.LogError($"Error al buscar los producto{ex}");
                return result;
            }
            return result;
        }

        public async Task<ActionResult> GetById(int id)
        {
            ActionResult result = new ActionResult();
            try
            {
                var data = await(from Invents in _context.Invent
                                    where Invents.Id == id
                                    select new Domain.Entities.Invent()
                                    {
                                        Id = Invents.Id,
                                        Descripcion = Invents.Descripcion,
                                        Cantidad = Invents.Cantidad,
                                    }).AsNoTracking()
                                    .FirstOrDefaultAsync();
                if (data == null)
                {
                    result.Message = "No se encontro el producto";
                    result.IsSuccess = false;
                    return result;
                }

                result.Data = data;
                result.Message = "Producto encontrado";
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = "Error al buscar el producto";
                _logger.LogError($"Error al buscar el producto{ex}");
            }
            return result;
        }

        public async Task<ActionResult> Update(Domain.Entities.Invent invent)
        {
            ActionResult result = new ActionResult();
            try
            {
                _context.Invent.Update(invent);
                await _context.SaveChangesAsync();

                result.Data = invent;
                result.Message = "Producto actualizado";
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = "Error al actualizar el producto";
                _logger.LogError($"Error al actualizar el producto{ex}");
            }
            return result;
        }
    }
}
