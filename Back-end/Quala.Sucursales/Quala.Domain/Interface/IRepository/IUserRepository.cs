using Quala.Domain.Common;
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
    public interface IUserRepository : ICrud<UserModel>, IClouseHandlerBD<IUserRepository>{

        public Task<UserLoginDto> GetAsyncForLogin(string username, string password);

        void SetTransaction(IDbTransaction transaction);
    }
}
