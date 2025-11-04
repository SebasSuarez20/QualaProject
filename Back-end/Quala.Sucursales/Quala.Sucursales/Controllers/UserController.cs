using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quala.Domain.Entities;
using Quala.Domain.Interface;
using System.ComponentModel.DataAnnotations;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Quala.Sucursales.Controllers
{
    [Authorize(Roles ="Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUser _service;

        public UserController(IUser service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtiene la información de todos los usuarios habilitados en el sistema.
        /// Solo accesible por usuarios con rol "Admin".
        /// </summary>
        /// <returns>Lista de usuarios con datos como nombre, apellido, rol y fecha de nacimiento.</returns>

        [HttpGet("information-user")]
        public async Task<IActionResult> GetInformationUser()
        {
            try
            {
                return Ok(await _service.GetUserForAll());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        /// <summary>
        /// Inserta un nuevo usuario en el sistema.
        /// Solo accesible por usuarios con rol "Admin".
        /// </summary>
        /// <param name="model">Objeto UserModel con los datos del usuario a crear.</param>
        /// <returns>Resultado de la operación de inserción.</returns>
        [HttpPost("insert-user")]
        public async Task<IActionResult> InsertInformationUser([FromForm] UserModel model)
        {
            try
            {
                return Ok(await _service.InsertAsyncUser(model));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

                    /// <summary>
            /// Actualiza la información de un usuario existente.
            /// Solo accesible por usuarios con rol "Admin".
            /// </summary>
            /// <param name="model">Objeto UserModel con los datos actualizados del usuario.</param>
            /// <returns>Resultado de la operación de actualización.</returns>

        [HttpPost("update-user")]
        public async Task<IActionResult> UpdateInformationUser([FromForm] UserModel model)
        {
            try
            {
                return Ok(await _service.UpdateAsyncUser(model));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Elimina un usuario del sistema mediante su Id.
        /// Solo accesible por usuarios con rol "Admin".
        /// </summary>
        /// <param name="id">Identificador del usuario a eliminar.</param>
        /// <returns>Resultado de la operación de eliminación.</returns>

        [HttpDelete("delete-user")]
        public async Task<IActionResult> DeleteInformationUser([Required] int id)
        {
            try
            {
                return Ok(await _service.DeleteAsyncUser(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
