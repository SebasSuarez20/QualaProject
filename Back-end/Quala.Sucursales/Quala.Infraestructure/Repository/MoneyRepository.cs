using Dapper;
using Microsoft.Extensions.Logging;
using Quala.Domain.Entities;
using Quala.Domain.Interface.IRepository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Infraestructure.Repository
{
    public class MoneyRepository : IMoneyRepository
    {

        private readonly IDbConnection _connection;
        private IDbTransaction? _transaction;
        private string nameSp;

        public MoneyRepository(IDbConnection connection)
        {
            nameSp = "";
            _connection = connection;
        }
        /// <summary>
        /// Obtiene todos los registros de monedas desde la base de datos
        /// usando el stored procedure previamente configurado con `withNameSp`.
        /// </summary>
        /// <returns>Lista de MoneyModel con todas las monedas habilitadas.</returns>
        /// <exception cref="Exception">Lanza excepción si el SP no está definido o ocurre un error en la consulta.</exception>
        public async Task<IEnumerable<MoneyModel>> GetAllAsync()
        {
            try
            {
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp}";
                return await _connection.QueryAsync<MoneyModel>(sql);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public Task<MoneyModel> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<int> InsertAsync(MoneyModel sucursal)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAsync(MoneyModel sucursal)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public bool ValidatorNameSp() => string.IsNullOrEmpty(this.nameSp) ? throw new Exception("Error: no se puede acceder a un SP sin previo nombre.") : true;

        public IMoneyRepository withNameSp(string name)
        {
            this.nameSp = name;
            return this;
        }

        public IMoneyRepository Audit(string ip)
        {
            throw new NotImplementedException();
        }
    }
}
