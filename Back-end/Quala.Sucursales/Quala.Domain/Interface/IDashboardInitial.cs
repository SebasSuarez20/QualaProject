using Quala.Domain.Dto;
using Quala.Domain.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Interface
{
    public interface IDashboardInitial
    {
        public Task<double> GetTRM();

        public Task<ApiResponse<dynamic>> GetAllAsyncSucursal();
    }
}
