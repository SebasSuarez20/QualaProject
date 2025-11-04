using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Shared.Utils
{

    /*================================================================================
DESCRIPCIÓN GENERAL:
HandlerToken es una clase estática utilitaria para la generación y manejo de 
tokens JWT en la aplicación, así como para la recuperación de información de 
usuario y rol desde el contexto HTTP.

Características principales:
- Genera tokens JWT firmados con HMAC SHA256, con expiración configurable.
- Permite recuperar el nombre de usuario y el rol directamente del HttpContext.
- Centraliza la lógica de autenticación y autorización basada en tokens.
- Facilita la integración de seguridad y control de acceso en los servicios y 
  controladores de la aplicación.

Propósito:
Proporcionar un mecanismo seguro y centralizado para manejar la autenticación, 
autorizar acciones según roles y acceder de manera confiable a los datos del usuario 
en toda la aplicación.
================================================================================*/

    public static class HandlerToken
    {

        public static string KEY_JWT = "";
        public static string KEY_AES = "";
        public static string KEY_IV = "";

        public static string GenerateToken(string username,string rollCode)
        {

            string typeName = !string.IsNullOrEmpty(username) ? ClaimTypes.NameIdentifier : "";
            string typeRol = !string.IsNullOrEmpty(rollCode) ? ClaimTypes.Role : "";

            var claims = new[]
            {
                new Claim(typeName,username ?? ""),
                new Claim(typeRol,rollCode ?? "")
            };



            var strlKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KEY_JWT));
            var strlPswd = new SigningCredentials(strlKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(60),
                    signingCredentials: strlPswd
            );

            string rstToken = new JwtSecurityTokenHandler().WriteToken(token);
            return rstToken;
        }

        public static string GetUserName(IHttpContextAccessor _context)
        {
            var getUser = _context.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier);
            return getUser?.Value ?? "";
        }

        public static string GetRollCode(IHttpContextAccessor _context)
        {
            var getUser = _context.HttpContext?.User.FindFirst(ClaimTypes.Role);
            return getUser?.Value ?? "";
        }

    }
}
