using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Dto
{
    public class UserLoginDto
    {

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? RoutePhoto { get; set; }
        public string? BirthDay { get; set; }
        public string? Role { get; set; }
        public string? Token { get; set; }
    }
}
