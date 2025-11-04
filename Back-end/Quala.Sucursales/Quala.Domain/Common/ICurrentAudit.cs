using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Common
{
    public interface ICurrentAudit
    {
        string? IpAddress { get; set; }

        string? Observation { get; set; }

        string? Username { get; set; }
    }
}
