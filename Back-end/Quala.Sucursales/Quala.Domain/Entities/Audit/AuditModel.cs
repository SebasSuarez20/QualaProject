using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Entities.Audit
{
    public abstract class AuditModel
    {
        public string Ip { get; set; }
        public string? Observation { get; set; }

        public string? Username { get; set; }
    }
}
