using Quala.Domain.Interface.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Interface.UnitOfWork
{
    public interface IUnitOfWork
    {
      public Task BeginTransactionAsync();
      public Task CommitAsync();
      public Task RollbackAsync();

      public IBranchRepository BranchRepository { get; }
      public  IUserRepository UserRepository { get; }
      public IDashboardInitialRepository DashboradInitial { get; }

        public IMoneyRepository MoneyRepository { get; }
    }
}
