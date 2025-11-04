using Microsoft.AspNetCore.Mvc;
using Quala.Domain.Interface;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Quala.Sucursales.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoneyController : ControllerBase
    {
        private readonly IMoney _service;

        public MoneyController(IMoney service)
        {
            _service = service;
        }
        /// <summary>
        /// Obtiene la información de todas las monedas habilitadas en el sistema.
        /// </summary>
        /// <returns>Lista de monedas con nombre, símbolo y estado.</returns>
        [HttpGet("information-money")]
        public async Task<IActionResult> GetInformationUser()
        {
            try
            {
                return Ok(await _service.GetAllAsyncMoney());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
