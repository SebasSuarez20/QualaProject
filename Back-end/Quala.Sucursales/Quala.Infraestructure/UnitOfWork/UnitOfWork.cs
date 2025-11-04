using Microsoft.Extensions.Logging;
using Quala.Domain.Common;
using Quala.Domain.Interface.IRepository;
using Quala.Domain.Interface.UnitOfWork;
using Quala.Infraestructure.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Infraestructure.UnitOfWork
{
    /*================================================================================
DESCRIPCIÓN GENERAL:
UnitOfWork implementa el patrón de Unidad de Trabajo para centralizar la gestión de 
transacciones y repositorios en la base de datos. 

Características principales:
- Administra una única conexión a la base de datos y un IDbTransaction compartido.
- Proporciona acceso a los repositorios principales: BranchRepository, UserRepository, 
  DashboardInitialRepository y MoneyRepository.
- Permite iniciar, confirmar o revertir transacciones de forma atómica mediante 
  BeginTransactionAsync, CommitAsync y RollbackAsync.
- Garantiza la liberación de recursos correctamente implementando IDisposable.

Propósito:
Facilitar la coordinación de múltiples operaciones de base de datos de manera segura, 
asegurando consistencia de datos y simplificando el manejo de transacciones en los 
servicios de la aplicación.
================================================================================*/

    public class UnitOfWork : IUnitOfWork
    {

        private readonly IDbConnection _connection;
        private IDbTransaction _transaction;

        public IBranchRepository BranchRepository { get; private set; }
        public IUserRepository UserRepository { get; private set; }
        public IDashboardInitialRepository DashboradInitial { get; private set; }
        public IMoneyRepository MoneyRepository { get; private set; }


        public UnitOfWork(string connectionstring) {

            _connection = new SqlConnection(connectionstring);
            _connection.Open();

            BranchRepository = new SucursalRepository(_connection);
            UserRepository = new UserRepository(_connection);
            DashboradInitial = new DashboardInitialRepository(_connection);
            MoneyRepository = new MoneyRepository(_connection);
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = _connection.BeginTransaction();
            BranchRepository.SetTransaction(_transaction);
            await Task.CompletedTask;
        }

        public async Task CommitAsync()
        {
            _transaction?.Commit();
            await Task.CompletedTask;
        }

        public async Task RollbackAsync()
        {
            _transaction?.Rollback();
            await Task.CompletedTask;
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _connection?.Dispose();
        }
    }
}
