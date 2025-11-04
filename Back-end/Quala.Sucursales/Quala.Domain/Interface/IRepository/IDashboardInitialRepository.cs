using Quala.Domain.Dto;
using Quala.Domain.Entities;
using Quala.Domain.Interface.HandlerBD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Interface.IRepository
{
    public interface IDashboardInitialRepository : ICrud<DashboardInititalModel>, IClouseHandlerBD<IDashboardInitialRepository>
    {
        public Task<List<IEnumerable<dynamic>>> GetDashboardInitial(string user);
    }
}
