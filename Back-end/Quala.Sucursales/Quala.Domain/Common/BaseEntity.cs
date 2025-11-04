using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Common
{
    public abstract class BaseEntity
    {
        [Key]
        public int? Id { get; set; } = -1;

        public bool? Enabled ;
        public DateTime? AuditDate { get; set; }
    }
}
