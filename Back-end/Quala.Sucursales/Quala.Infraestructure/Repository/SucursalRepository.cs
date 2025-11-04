using Dapper;
using Microsoft.Extensions.Logging;
using Quala.Domain.Dto;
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

    /// <summary>
    /// Repositorio encargado de la gestión de sucursales (Branch) usando Dapper.
    /// Permite operaciones CRUD y obtención de sucursales filtradas por usuario.
    /// Implementa patrón Builder para asignar dinámicamente el Stored Procedure.
    /// </summary>
    public class SucursalRepository : IBranchRepository
    {

        private readonly IDbConnection _connection;
        private IDbTransaction? _transaction;
        private string nameSp;
   
        public SucursalRepository(IDbConnection connection)
        {
            nameSp = "";
            _connection = connection;
        }

        public async Task<IEnumerable<BranchDto>> GetBranchForUser(string user)
        {
            try
            {
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp} @Username";
                return await _connection.QueryAsync<BranchDto>(sql, new BranchDto { Username = user});
            }
            catch(SqlException ex)
            {
               
                throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
               
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<BranchModel>> GetAllAsync()
        {
            try
            {
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp}";
                return await _connection.QueryAsync<BranchModel>(sql);
            }catch(Exception ex)
            {
                
                throw new Exception(ex.Message);
            }

        }

        public async Task<BranchModel> GetByIdAsync(int id)
        {
            try
            {
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp} @Id";
                return await _connection.QueryFirstOrDefaultAsync<BranchModel>(sql, new BranchModel { Id = id }) ?? new BranchModel();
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

        public async Task<int> InsertAsync(BranchModel sucursal)
        {

            try
            {
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp} @Codigo, @Descripcion, @Direccion, @Identificacion, @FechaCreacion, @MonedaId, @UserId";
                return await _connection.ExecuteAsync(sql, sucursal);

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

        public async Task<int> UpdateAsync(BranchModel sucursal)
        {
            try
            {
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp} @Id, @Descripcion, @Direccion, @Identificacion, @FechaCreacion, @MonedaId, @UserId";
                return await _connection.ExecuteAsync(sql, sucursal);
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

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp} @Id";
                return await _connection.ExecuteAsync(sql, new BranchModel { Id = id });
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

        

        /// <summary>
        /// Implementa el encadenamiento del patrón Builder para asignar dinámicamente
        /// el nombre del procedimiento almacenado (Stored Procedure) que se ejecutará 
        /// en las operaciones del repositorio. 
        /// Permite configurar el nombre del SP de forma fluida y reutilizable sin 
        /// romper la inyección de dependencias.
        /// </summary>
        public IBranchRepository withNameSp(string name)
        {
            this.nameSp = name;
            return this;
        }

        public bool ValidatorNameSp() => string.IsNullOrEmpty(this.nameSp) ? throw new Exception("Error: no se puede acceder a un SP sin previo nombre.") : true;

        public void SetTransaction(IDbTransaction transaction)
        {
            _transaction = transaction;
        }

        public IBranchRepository Audit(string ip)
        {
            throw new NotImplementedException();
        }
    }
}
