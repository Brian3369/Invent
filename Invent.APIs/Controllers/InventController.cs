using Invent.Persistence.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Invent.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventController : ControllerBase
    {
        private readonly IInventRepositorie _inventRepositorie;
        public InventController(IInventRepositorie inventRepositorie)
        {
            _inventRepositorie = inventRepositorie;
        }

        [HttpGet("GetInvent")]
        public async Task<ActionResult> Get()
        {
            var result = await _inventRepositorie.GetAll();
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetInventById")]
        public async Task<ActionResult> Get(int id)
        {
            var result = await _inventRepositorie.GetById(id);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("SaveInvent")]
        public async Task<IActionResult> Post([FromBody] Domain.Entities.Invent invent)
        {
            var result = await _inventRepositorie.Create(invent);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("UpdateInvent")]
        public async Task<IActionResult> Put([FromBody] Domain.Entities.Invent invent)
        {
            var result = await _inventRepositorie.Update(invent);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("DeleteInventById")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _inventRepositorie.Delete(id);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
