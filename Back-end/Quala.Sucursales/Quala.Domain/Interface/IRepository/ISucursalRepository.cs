using Quala.Domain.Dto;
using Quala.Domain.Entities;
using Quala.Domain.Interface.HandlerBD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Interface.IRepository
{
    public interface IBranchRepository : ICrud<BranchModel>,IClouseHandlerBD<IBranchRepository>
    {
        public Task<IEnumerable<BranchDto>> GetBranchForUser(string user);
        void SetTransaction(IDbTransaction transaction);
    }
}
