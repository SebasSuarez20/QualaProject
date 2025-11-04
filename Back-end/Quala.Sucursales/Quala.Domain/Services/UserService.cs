using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Quala.Domain.Common;
using Quala.Domain.Dto;
using Quala.Domain.Entities;
using Quala.Domain.Interface;
using Quala.Domain.Interface.IRepository;
using Quala.Domain.Interface.UnitOfWork;
using Quala.Domain.Response;
using Quala.Shared.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Quala.Domain.Services
{
    /// <summary>
    /// Servicio encargado de la lógica de negocio para la gestión de usuarios.
    /// Maneja login, inserción, actualización, eliminación y obtención de usuarios.
    /// Utiliza UserModel para entrada y UserLoginDto/UserInformationDto para salida.
    /// </summary>
    public class UserService : IUser
    {

        private readonly IHttpContextAccessor _context;
        private readonly IUserRepository _dbUser;
        private readonly IConfiguration _configuration;
        private string username = string.Empty;
        private string rollCode = string.Empty;
        private readonly IMapper _mapper;
        HandlerFilesDirectory files = new();
        private readonly IUnitOfWork _unitOfWork;
        private string IpAddress;
   

        public UserService(IUserRepository dbUser, IConfiguration configuration, IHttpContextAccessor context,
            IMapper mapper, IUnitOfWork unitOfWork)
        {

            _context = context;
            _dbUser = dbUser;
            _configuration = configuration;
            this.username = HandlerToken.GetUserName(_context);
            this.rollCode = HandlerToken.GetRollCode(_context);
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            IpAddress = _context.HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();

        }
        /// <summary>
        /// Valida el login de un usuario y genera el token JWT.
        /// </summary>
        /// <param name="data">Datos del usuario encriptados (UserModel).</param>
        /// <returns>ApiResponse con UserLoginDto incluyendo token.</returns>
        public async Task<ApiResponse<UserLoginDto>> GetLoginForUser(string data)
        {

            Shared.Utils.HandlerEncrypt.KEY_AES = _configuration["AES:Key"] ?? string.Empty;
            Shared.Utils.HandlerEncrypt.KEY_IV = _configuration["AES:IV"] ?? string.Empty;

            var model = JsonSerializer.Deserialize<UserModel>(Shared.Utils.HandlerEncrypt.Decrypt(data));

            model!.Password = Shared.Utils.HandlerEncrypt.ConvertToSha256(model.Password);

            HandlerToken.KEY_JWT = _configuration["JWT:Key"] ?? "";

            var resp = await _dbUser.withNameSp("JS_SP_ValidatorLogin").Audit(IpAddress).
                GetAsyncForLogin(model.User, model.Password);
                string rol = resp.Role ?? string.Empty;

                if (string.IsNullOrEmpty(rol)) throw new Exception("Error: no se obtuvo la información.");

                resp.Token = Shared.Utils.HandlerToken.GenerateToken(model.User, rol);

                return await Task.FromResult(new ApiResponse<UserLoginDto>
                {
                    Data = resp,
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = "El usuario ha ingresado correctamente."
                });
        }
        /// <summary>
        /// Obtiene todos los usuarios habilitados del sistema.
        /// </summary>
        /// <returns>ApiResponse con lista de UserInformationDto.</returns>
        public async Task<ApiResponse<IEnumerable<UserInformationDto>>> GetUserForAll()
        {

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var resp = await _dbUser.withNameSp("JS_SP_GetAllUser").GetAllAsync();
                await _unitOfWork.CommitAsync();

                    return await Task.FromResult(new ApiResponse<IEnumerable<UserInformationDto>>
                    {
                        Data = _mapper.Map<IEnumerable<UserInformationDto>>(resp),
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Message = "Sucess: se obtuvo la información correctamente."
                    });
               
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

           
        }
        /// <summary>
        /// Inserta un nuevo usuario en el sistema, incluyendo carga de foto si aplica.
        /// </summary>
        /// <param name="model">Objeto UserModel con los datos del usuario.</param>
        /// <returns>ApiResponse con resultado de la operación.</returns>
        public async Task<ApiResponse<int>> InsertAsyncUser(UserModel model)
        {

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                if (model.File != null)
                {
                    var folderPath = @"C:\wwwroot\uploads";

                    var nameFile = await files.
                          GetFolderPath(folderPath).
                          GetPath(Guid.NewGuid().ToString()).
                          GetIFormFile(model.File).
                          GetExtension().
                          CreateDirectoryAndFileAsync();

                    model.RoutePhoto = nameFile;
                }

                model.File = null;
                model.Password = Shared.Utils.HandlerEncrypt.ConvertToSha256(model.Password);

             
                var resp = await _dbUser.withNameSp("JS_SP_InsertUser").InsertAsync(model);

                await _unitOfWork.CommitAsync();

                return await Task.FromResult(new ApiResponse<int>
                {
                    Data = 1,
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = "Sucess: se inserto la información correctamente."
                });
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

          
        }
        /// <summary>
        /// Actualiza la información de un usuario existente, incluyendo foto si aplica.
        /// </summary>
        /// <param name="model">Objeto UserModel con los datos actualizados.</param>
        /// <returns>ApiResponse con resultado de la operación.</returns>
        public async Task<ApiResponse<int>> UpdateAsyncUser(UserModel model)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                if (model.File != null)
                {
                    var folderPath = @"C:\wwwroot\uploads";

                    var nameFile = await files.
                          DeleteAfterFile(model.RoutePhoto != null ? $"{folderPath}\\{model.RoutePhoto!.Split("/")[4].ToString()}" : null).
                          GetFolderPath(folderPath).
                          GetPath(Guid.NewGuid().ToString()).
                          GetIFormFile(model.File).
                          GetExtension().
                          CreateDirectoryAndFileAsync();

                    model.RoutePhoto = nameFile;
                }
                else
                {
                    model.RoutePhoto = model.RoutePhoto is null ?  null : model.RoutePhoto!.Split("/")[4].ToString();
                }

                model.File = null;

                var resp = await _dbUser.withNameSp("JS_SP_UpdateUser").UpdateAsync(model);
                await _unitOfWork.CommitAsync();
                return await Task.FromResult(new ApiResponse<int>
                {
                    Data = 1,
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = "Sucess: se actualizo la información correctamente."
                });
            }
            catch
            {
               await _unitOfWork.RollbackAsync();
                throw;
            }

        }
        /// <summary>
        /// Elimina un usuario por Id. No permite eliminar el usuario actualmente logueado.
        /// </summary>
        /// <param name="id">Identificador del usuario a eliminar.</param>
        /// <returns>ApiResponse con resultado de la operación.</returns>
        public async Task<ApiResponse<int>> DeleteAsyncUser(int id)
        {

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var informationUser = (await _dbUser.withNameSp("JS_SP_GetAllUser").GetAllAsync()).Where(s => s.Id == id)!.FirstOrDefault();

                if (informationUser != null)
                {
                    if (informationUser.User == this.username && informationUser.Role == this.rollCode) throw new Exception("Error: no puede eliminar el mismo usuario en la cual esta logueado en el sistema.");
                }

                var resp = await _dbUser.withNameSp("JS_SP_DeleteUser").DeleteAsync(id);
                await _unitOfWork.CommitAsync();
                return await Task.FromResult(new ApiResponse<int>
                {
                    Data = 1,
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Message = "Sucess: se elimino la información correctamente."
                });
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }
}
