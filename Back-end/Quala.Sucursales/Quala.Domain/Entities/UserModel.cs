using Microsoft.AspNetCore.Http;
using Quala.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Entities
{
    public class UserModel : BaseEntity
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; }  = string.Empty;
        public string? RoutePhoto { get; set; }
        public string? User { get; set; }
        public string? Password { get; set; } = string.Empty;
        [Required]
        public DateTime BirthDay { get; set; }
        public string Role { get; set; }

        public IFormFile? File { get; set; }

    }
}
