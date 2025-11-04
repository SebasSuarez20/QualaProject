using Microsoft.AspNetCore.Mvc;
using Quala.Domain.Interface;
using System.ComponentModel.DataAnnotations;

namespace Quala.Sucursales.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IUser _service;

        public LoginController(IUser service)
        {
            _service = service;
        }

        /// <summary>
        /// Permite autenticar a un usuario en el sistema mediante sus credenciales.
        /// </summary>
        /// <param name="data">Se cifra con AES para la descrifrarlo y buscar la info del usuaio que quiere ingresar al sistema.</param>
        /// <remarks>
        /// Este endpoint valida las credenciales del usuario y devuelve la información de autenticación correspondiente.  
        /// </remarks>
        /// <returns>
        /// Retorna un objeto con la información del usuario autenticado si las credenciales son correctas,  
        /// o un mensaje de error en caso contrario.
        /// </returns>

        [HttpGet("authorize")]
        public async Task<IActionResult> LoginUser([FromQuery][Required] string data)
        {
            try
            {
                return Ok(await _service.GetLoginForUser(data));
            }catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
