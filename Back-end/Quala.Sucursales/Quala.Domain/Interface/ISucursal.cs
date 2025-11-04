using Quala.Domain.Dto;
using Quala.Domain.Entities;
using Quala.Domain.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Interface
{
    public interface IBranch 
    {

        public Task<ApiResponse<IEnumerable<BranchDto>>> GetAllAsyncSucursal();
        public Task<ApiResponse<IEnumerable<BranchDto>>> GetAllAsyncSucursalForId(int id);
        public Task<ApiResponse<int>> DeleteAsyncSucursalForId(int id);
        public Task<ApiResponse<int>> InsertAsyncBranch(BranchModel model);
        public Task<ApiResponse<int>> UpdateAsyncSucursal(BranchModel model);
    }
}
