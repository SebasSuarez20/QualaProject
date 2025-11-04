using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quala.Domain.Entities;
using Quala.Domain.Interface;
using System.ComponentModel.DataAnnotations;


namespace Quala.Sucursales.Controllers
{
    [Authorize(Roles ="User,Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {

        private readonly IBranch _service;

        public BranchController(IBranch service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtiene toda la información de las sucursales registradas en el sistema.
        /// </summary>
        /// <remarks>
        /// Este endpoint permite a los usuarios con los roles <b>Admin</b> y <b>User</b> acceder a la información completa de las sucursales.  
        /// Devuelve una lista con los datos disponibles de cada sucursal almacenada en la base de datos.
        /// </remarks>
        /// <returns>
        /// Retorna un listado con toda la información de las sucursales.  
        /// En caso de error, devuelve un mensaje descriptivo con el tipo de excepción correspondiente.
        /// </returns>

        [HttpGet("information-loading-Branch")]
        public async Task<IActionResult> GetAllInformationBranch()
        {
            try
            {
                return Ok(await _service.GetAllAsyncSucursal());
            }
            catch (Exception ex) {

                return BadRequest(ex.Message);
            }
        }

        [HttpGet("information-loading-for-id-Branch")]
        public async Task<IActionResult> GetAllInformationBranchForId([FromQuery][Required] int id)
        {
            try
            {
                return Ok(await _service.GetAllAsyncSucursalForId(id));
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Inserta una nueva sucursal en el sistema.
        /// </summary>
        /// <param name="model">
        /// Objeto <see cref="BranchModel"/> que contiene la información de la sucursal a registrar,
        /// incluyendo nombre, dirección, usuario asociado y demás datos requeridos.
        /// </param>
        /// <remarks>
        /// Este endpoint permite registrar una nueva sucursal en la base de datos.  
        /// Solo los usuarios con roles <b>Admin</b> y <b>User</b> tienen acceso a este recurso.  
        /// En caso de error, se devuelve una respuesta con el mensaje descriptivo de la excepción.
        /// </remarks>
        /// <returns>
        /// Retorna un objeto con la información de la sucursal registrada exitosamente,  
        /// o un mensaje de error si la operación falla.
        /// </returns>

        [HttpPost("insert-information-branch")]

        public async Task<IActionResult> InsertInformationBranch([FromBody] BranchModel model)
        {
            try
            {
                return Ok(await _service.InsertAsyncBranch(model));
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Actualiza la información de una sucursal existente en el sistema.
        /// </summary>
        /// <param name="model">
        /// Objeto <see cref="BranchModel"/> que contiene los datos actualizados de la sucursal,  
        /// incluyendo su identificador y los nuevos valores de los campos a modificar.
        /// </param>
        /// <remarks>
        /// Este endpoint permite a los usuarios con roles <b>Admin</b> y <b>User</b> actualizar la información  
        /// de una sucursal previamente registrada en la base de datos.  
        /// En caso de que la sucursal no exista, se devuelve un mensaje de tipo <b>NotFound</b>.
        /// </remarks>
        /// <returns>
        /// Retorna la información de la sucursal actualizada exitosamente,  
        /// o un mensaje de error si ocurre una excepción durante el proceso.
        /// </returns>

        [HttpPut("update-information-branch")]

        public async Task<IActionResult> UpdateInformationBranch([FromBody] BranchModel model)
        {
            try
            {
                return Ok(await _service.UpdateAsyncSucursal(model));
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Elimina una sucursal del sistema según su identificador único.
        /// </summary>
        /// <param name="id">
        /// Identificador único (<see cref="int"/>) de la sucursal que se desea eliminar.
        /// </param>
        /// <remarks>
        /// Este endpoint permite a los usuarios con roles <b>Admin</b> y <b>User</b> eliminar una sucursal existente  
        /// en la base de datos. Si el identificador proporcionado no corresponde a ninguna sucursal registrada,  
        /// se devolverá una respuesta <b>NotFound</b>.
        /// </remarks>
        /// <returns>
        /// Retorna una confirmación de eliminación exitosa si la operación se realiza correctamente,  
        /// o un mensaje descriptivo de error en caso contrario.
        /// </returns>

        [HttpDelete("delete-information-branch")]

        public async Task<IActionResult> DeleteInformationBranch([FromQuery] int id)
        {
            try
            {
                return Ok(await _service.DeleteAsyncSucursalForId(id));
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

    }
}
