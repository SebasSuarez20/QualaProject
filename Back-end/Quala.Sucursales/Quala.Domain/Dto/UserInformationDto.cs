using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Quala.Domain.Dto
{
    public class UserInformationDto
    {
         public int? Id { get; set; }
         public string? FirstName { get; set; }
         public string? LastName { get; set; }
         public string? Role { get; set; }
         public string? RoutePhoto { get; set; }
         public  DateTime? BirthDay { get; set; }
    }
}
