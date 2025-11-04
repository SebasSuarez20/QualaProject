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
    public interface IUser
    {

        public Task<ApiResponse <UserLoginDto>> GetLoginForUser(string data);

        public Task<ApiResponse<IEnumerable<UserInformationDto>>> GetUserForAll();

        public Task<ApiResponse<int>> InsertAsyncUser(UserModel model);

        public Task<ApiResponse<int>> UpdateAsyncUser(UserModel model);

        public Task<ApiResponse<int>> DeleteAsyncUser(int id);

    }
}
