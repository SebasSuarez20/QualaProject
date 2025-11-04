using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Quala.Domain.Dto;
using Quala.Domain.Entities;
using Quala.Domain.Interface;
using Quala.Domain.Interface.IRepository;
using Quala.Domain.Interface.UnitOfWork;
using Quala.Domain.Response;
using Quala.Shared.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Services
{
    /// <summary>
    /// Servicio encargado de la lógica de negocio para la gestión de sucursales.
    /// Utiliza BranchDto para exponer datos al cliente de manera segura y estructurada,
    /// y BranchModel para recibir información desde la capa de presentación.
    /// </summary>

    public class SucursalService : IBranch
    {
        private readonly IHttpContextAccessor _context;
        private readonly IBranchRepository _dbHandlerSucursal;
        private readonly IConfiguration _configuration;
        private string username = string.Empty;
        private string rollCode = string.Empty;
        private readonly IUnitOfWork _unitOfWork;

        public SucursalService(IBranchRepository dbHandlerSucursal,IConfiguration configuration,IHttpContextAccessor context,
             IUnitOfWork unitOfWork) {

            _context = context;
            _dbHandlerSucursal = dbHandlerSucursal;
            _configuration = configuration;
            this.username = HandlerToken.GetUserName(_context);
            this.rollCode = HandlerToken.GetRollCode(_context);
            _unitOfWork = unitOfWork;
        }
        /// <summary>
        /// Obtiene todas las sucursales accesibles para el usuario logueado.
        /// </summary>
        /// <returns>ApiResponse con lista de BranchDto.</returns>
        public async Task<ApiResponse<IEnumerable<BranchDto>>> GetAllAsyncSucursal()
        {
            var resp = await _dbHandlerSucursal.withNameSp("JS_SP_GetAllBranch").GetBranchForUser(this.username);

            if (!resp.Any()) throw new KeyNotFoundException("No se encontro información relacionada.");

            return await Task.FromResult(new ApiResponse<IEnumerable<BranchDto>>
            {
                Data = resp,
                StatusCode= System.Net.HttpStatusCode.OK,
                Message = "Se obtuvo la información correctamente."
            });
        }
        /// <summary>
        /// Inserta una nueva sucursal en el sistema.
        /// </summary>
        /// <param name="model">Objeto BranchModel con los datos de la sucursal a crear.</param>
        /// <returns>ApiResponse con resultado de la operación.</returns>
        public async Task<ApiResponse<int>> InsertAsyncBranch(BranchModel model)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                model.Codigo = Guid.NewGuid().ToString();
                var resp = await _dbHandlerSucursal.withNameSp("JS_SP_InsertBranch").InsertAsync(model);

                await _unitOfWork.CommitAsync();
                return await Task.FromResult(new ApiResponse<int>
                {
                    Data = 1,
                    Message = "Se inserto correctamente la información",
                    StatusCode = System.Net.HttpStatusCode.OK
                });
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        /// <summary>
        /// Actualiza la información de una sucursal existente.
        /// </summary>
        /// <param name="model">Objeto BranchModel con los datos actualizados.</param>
        /// <returns>ApiResponse con resultado de la operación.</returns>
        public async Task<ApiResponse<int>> UpdateAsyncSucursal(BranchModel model)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var resp = await _dbHandlerSucursal.withNameSp("JS_SP_UpdateBranch").UpdateAsync(model);
                await _unitOfWork.CommitAsync();
                return await Task.FromResult(new ApiResponse<int>
                {
                    Data = 1,
                    Message = "Se actualizo correctamente la información",
                    StatusCode = System.Net.HttpStatusCode.OK
                });
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        /// <summary>
        /// Elimina una sucursal por su Id.
        /// </summary>
        /// <param name="id">Identificador de la sucursal a eliminar.</param>
        /// <returns>ApiResponse con resultado de la operación.</returns>
        public async Task<ApiResponse<int>> DeleteAsyncSucursalForId(int id)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var resp = await _dbHandlerSucursal.withNameSp("JS_SP_DeleteBranch").DeleteAsync(id);
                return await Task.FromResult(new ApiResponse<int>
                {
                    Data = 1,
                    Message = "Se elimino correctamente la información",
                    StatusCode = System.Net.HttpStatusCode.OK
                });
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        /// <summary>
        /// Obtiene la información de una sucursal específica por Id.
        /// </summary>
        /// <param name="id">Identificador de la sucursal.</param>
        /// <returns>ApiResponse con lista de BranchDto filtrada por Id.</returns>
        public async Task<ApiResponse<IEnumerable<BranchDto>>> GetAllAsyncSucursalForId(int id)
        {
            var resp = await _dbHandlerSucursal.withNameSp("JS_SP_GetAllBranch").GetBranchForUser(this.username);

            if (!resp.Any()) throw new KeyNotFoundException("No se encontro información relacionada.");

            return await Task.FromResult(new ApiResponse<IEnumerable<BranchDto>>
            {
                Data = resp.Where(s=>s.Id == id).ToList(),
                StatusCode = System.Net.HttpStatusCode.OK,
                Message = "Se obtuvo la información correctamente."
            });
        }

    }
}
