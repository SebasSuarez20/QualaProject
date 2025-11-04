using Dapper;
using Microsoft.Extensions.Logging;
using Quala.Domain.Common;
using Quala.Domain.Dto;
using Quala.Domain.Entities;
using Quala.Domain.Entities.Audit;
using Quala.Domain.Interface.IRepository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Infraestructure.Repository
{

    /*================================================================================
DESCRIPCIÓN GENERAL:
UserRepository es el repositorio encargado de la gestión de usuarios en la base de datos 
Js_TestDB. Utiliza Dapper para ejecutar procedimientos almacenados (Stored Procedures) 
y permite realizar operaciones CRUD sobre la entidad UserModel. 

Características principales:
- Implementa auditoría mediante la clase AuditModel, registrando IP, usuario y observaciones
  cada vez que un usuario intenta iniciar sesión.
- Permite asignar dinámicamente el nombre del Stored Procedure a ejecutar mediante el patrón 
  Builder (withNameSp).
- Soporta transacciones mediante SetTransaction para integrarse con UnitOfWork.
- Maneja errores de SQL y generales, lanzando excepciones descriptivas.
- Garantiza la trazabilidad de accesos y cambios a los usuarios en el sistema.

Propósito:
Centralizar la lógica de acceso a datos de usuarios y mantener registro de auditoría 
para acciones críticas de seguridad y administración.
================================================================================*/


    public class UserRepository : AuditModel,IUserRepository 
    {
        private readonly IDbConnection _connection;
        private IDbTransaction? _transaction;
        private string nameSp;

        public UserRepository(IDbConnection connection)
        {
            nameSp = "";
            _connection = connection;
        }


        public async Task<IEnumerable<UserModel>> GetAllAsync()
        {
            try
            {
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp}";
                return await _connection.QueryAsync<UserModel>(sql);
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

        public async Task<UserLoginDto> GetAsyncForLogin(string username, string password)
        {
            try
            {
                Username = username;
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp} @User,@Password";
                var execute = await _connection.QueryFirstAsync<UserLoginDto>(sql, new { User = username, Password = password });
                Observation = "El usuario tuvo acceso completo al sistema.";
                
                return execute;
            } catch (SqlException ex)
            {
                Observation = "El usuario no tuvo acceso completo al sistema.";
                throw new Exception(ex.Message);

            } catch (Exception ex)
            {
                Observation = "El usuario no tuvo acceso completo al sistema.";
                throw new Exception(ex.Message);
            }
            finally
            {
                var auditExecute = "EXEC JS_SP_Audit @Ip,@Observation,@Username";
                var result = await _connection.ExecuteAsync(auditExecute, new { Ip = Ip,Observation = Observation,Username = Username } );
            }

        }

        public Task<UserModel> GetByIdAsync(int id)
        {
            this.ValidatorNameSp();
            throw new NotImplementedException();
        }

        public async Task<int> InsertAsync(UserModel model)
        {

            try
            {
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp} @FirstName, @LastName, @RoutePhoto, @User, @Password, @BirthDay, @Role";
                return await _connection.ExecuteAsync(sql, model);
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

        public async Task<int> UpdateAsync(UserModel model)
        {
            try
            {
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp} @Id,@FirstName, @LastName, @RoutePhoto,@BirthDay,@Role";
                return await _connection.ExecuteAsync(sql, model);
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
            this.ValidatorNameSp();
            try
            {
                this.ValidatorNameSp();
                var sql = $"EXEC {nameSp} @Id";
                return await _connection.ExecuteAsync(sql, new UserModel { Id = id });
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

        public IUserRepository withNameSp(string name)
        {
            this.nameSp = name;
            return this;
        }

        public bool ValidatorNameSp() => string.IsNullOrEmpty(this.nameSp) ? throw new Exception("Error: no se puede acceder a un SP sin previo nombre.") : true;

        public void SetTransaction(IDbTransaction transaction)
        {
            _transaction = transaction;
        }

        public IUserRepository Audit(string ip)
        {
            this.Ip = ip;
            return this;
        }
    }
}
