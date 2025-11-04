using Quala.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Entities
{
    public class BranchModel : BaseEntity
    {
        public string? Codigo { get; set; }
        [Required]
        public string Descripcion { get; set; } = string.Empty;
        [Required]
        public string Direccion { get; set; } = string.Empty;
        [Required]
        public string Identificacion { get; set; } = string.Empty;
        [Required]
        public DateTime FechaCreacion { get; set; }

        [ForeignKey("MonedaId")]
        public int? MonedaId { get; set; }
        [ForeignKey("UserId")]
        public int? UserId { get; set; }
    }
}
