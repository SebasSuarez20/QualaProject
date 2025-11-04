using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quala.Domain.Interface;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Quala.Sucursales.Controllers
{
    [Authorize(Roles ="Admin,User")]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardInitialController : ControllerBase
    {

        private readonly IDashboardInitial _service;

        public DashboardInitialController(IDashboardInitial service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtiene la información inicial del dashboard, incluyendo sucursales y datos relevantes.
        /// Accesible para usuarios con rol "Admin" o "User".
        /// </summary>
        /// <returns>Lista de sucursales y datos iniciales para el dashboard.</returns>
        [HttpGet("get-dashboard-initial")]

        public async Task<IActionResult> GetDashboardInitial()
        {
            try
            {
                return Ok(await _service.GetAllAsyncSucursal());
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }

        }

    }
}
