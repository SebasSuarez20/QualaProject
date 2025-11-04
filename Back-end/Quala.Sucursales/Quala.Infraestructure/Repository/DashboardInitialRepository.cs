using Dapper;
using Microsoft.Extensions.Logging;
using Quala.Domain.Dto;
using Quala.Domain.Entities;
using Quala.Domain.Interface;
using Quala.Domain.Interface.IRepository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace Quala.Infraestructure.Repository
{

    /// <summary>
    /// Repositorio encargado de la obtención de información inicial para el dashboard.
    /// Implementa IDashboardInitialRepository usando Dapper y procedimientos almacenados.
    /// </summary>
    public class DashboardInitialRepository : IDashboardInitialRepository
    {


        private readonly IDbConnection _connection;
        private IDbTransaction? _transaction;
        private string nameSp;

        public DashboardInitialRepository(IDbConnection connection)
        {
            nameSp = "";
            _connection = connection;
        }

        /// <summary>
        /// Ejecuta el stored procedure configurado con withNameSp para obtener
        /// la información inicial del dashboard del usuario.
        /// </summary>
        /// <param name="user">Nombre de usuario logueado.</param>
        /// <returns>Lista de resultados dinámicos por cada conjunto de resultados del SP.</returns>
        public async Task<List<IEnumerable<dynamic>>> GetDashboardInitial(string user)
        {
           
            try
            {
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp} @User";

                using (var multi = await _connection.QueryMultipleAsync(sql, new UserModel { User = user })) {


                    var results = new List<IEnumerable<dynamic>>();

                    while (!multi.IsConsumed)
                    {
                        var result = await multi.ReadAsync<dynamic>();
                        results.Add(result);
                    }


                    return results;
                }

               
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public async Task<IEnumerable<DashboardInititalModel>> GetAllAsync()
        {
            return null;
        }

        public Task<DashboardInititalModel> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

     

        public Task<int> InsertAsync(DashboardInititalModel sucursal)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAsync(DashboardInititalModel sucursal)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public IDashboardInitialRepository withNameSp(string name)
        {
            this.nameSp = name;
            return this;
        }

        public bool ValidatorNameSp() => string.IsNullOrEmpty(this.nameSp) ? throw new Exception("Error: no se puede acceder a un SP sin previo nombre.") : true;

        public IDashboardInitialRepository Audit(string ip)
        {
            throw new NotImplementedException();
        }
    }
}
