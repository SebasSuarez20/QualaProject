using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Quala.Domain.Dto;
using Quala.Domain.Interface;
using Quala.Domain.Interface.IRepository;
using Quala.Domain.Interface.UnitOfWork;
using Quala.Domain.Response;
using Quala.Shared.Utils;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Quala.Domain.Services
{
    public class DashboardInitialService : IDashboardInitial
    {
        private readonly IHttpContextAccessor _context;
        private readonly IDashboardInitialRepository _dbHandlerDash;
        private readonly IConfiguration _configuration;
        private string username = string.Empty;
        private string rollCode = string.Empty;
        private readonly IUnitOfWork _unitOfWork;

        public DashboardInitialService(IDashboardInitialRepository dbHandlerDash, IConfiguration configuration, IHttpContextAccessor context,
             IUnitOfWork unitOfWork)
        {

            _context = context;
            _dbHandlerDash = dbHandlerDash;
            _configuration = configuration;
            this.username = HandlerToken.GetUserName(_context);
            this.rollCode = HandlerToken.GetRollCode(_context);
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Obtiene la información inicial del dashboard, incluyendo sucursales
        /// y la TRM (Tasa Representativa del Mercado) del USD a COP.
        /// </summary>
        /// <returns>
        /// ApiResponse dinámico con:
        /// - result: información de las sucursales obtenida del procedimiento almacenado.
        /// - TRM: valor de la TRM actualizado. (Scraping)
        /// </returns>
        public async Task<ApiResponse<dynamic>> GetAllAsyncSucursal()
        {
            dynamic information = new ExpandoObject();
            var resp = await _dbHandlerDash.withNameSp("JS_SP_GetDashboardInitial").GetDashboardInitial(this.username);

            information.result = resp;
            information.TRM = await GetTRM();

            return await Task.FromResult(new ApiResponse<dynamic>
            {
                Data = information,
                StatusCode = System.Net.HttpStatusCode.OK,
                Message = "Sucess: se obtuvo la información correctamente."
            });
        }
        /// <summary>
        /// Obtiene la TRM (Tasa Representativa del Mercado) USD-COP desde Google Finance.
        /// </summary>
        /// <returns>Valor de la TRM como double.</returns>
        /// <exception cref="Exception">Si no se encuentra el dato en la página web.</exception>
        public async Task<double> GetTRM()
        {
            HttpClient httpclient = new HttpClient();

            HttpResponseMessage response = await httpclient.GetAsync("https://www.google.com/finance/quote/USD-COP");
            string responseBody = await response.Content.ReadAsStringAsync();

            string pattern = @"data-last-price=""([\d.eE+-]+)""";
            Match match = Regex.Match(responseBody, pattern);
            string lastPrice = match.Groups[1].Value;
            double? result = null;

            if (lastPrice == string.Empty) throw new Exception("Error no se encontro dato sobre la TRM.");

            result = double.Parse(lastPrice, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture);

            if (match.Success && result is not null) return (double)result;

            throw new Exception("Error no se encontro dato sobre la TRM.");
        }
    }
}
