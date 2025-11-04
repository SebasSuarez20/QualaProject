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
    public class MoneyService : IMoney
    {

        private readonly IHttpContextAccessor _context;
        private readonly IMoneyRepository _dbHandler;
        private readonly IConfiguration _configuration;
        private string username = string.Empty;
        private string rollCode = string.Empty;
        private readonly IUnitOfWork _unitOfWork;

        public MoneyService(IMoneyRepository dbHandler, IConfiguration configuration, IHttpContextAccessor context,
             IUnitOfWork unitOfWork)
        {

            _context = context;
            _dbHandler = dbHandler;
            _configuration = configuration;
            this.username = HandlerToken.GetUserName(_context); // Obtiene el usuario logueado desde el HttpContext
            this.rollCode = HandlerToken.GetRollCode(_context); // Obtiene el rol del usuario desde el HttpContext
            _unitOfWork = unitOfWork;
        }
        /// <summary>
        /// Obtiene todas las monedas habilitadas en el sistema.
        /// </summary>
        /// <returns>
        /// ApiResponse con una lista de objetos MoneyModel, código HTTP y mensaje de operación.
        /// </returns>
        public async Task<ApiResponse<IEnumerable<MoneyModel>>> GetAllAsyncMoney()
        {
            var resp = await _dbHandler.withNameSp("JS_SP_GetAllMoney").GetAllAsync();
            return await Task.FromResult(new ApiResponse<IEnumerable<MoneyModel>>
            {
                Data = resp,
                StatusCode = System.Net.HttpStatusCode.OK,
                Message = "El usuario ha ingresado correctamente."
            });
        }
    }
}
