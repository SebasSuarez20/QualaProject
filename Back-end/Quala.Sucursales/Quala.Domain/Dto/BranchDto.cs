using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Dto
{
    public class BranchDto
    {
        public int? Id { get; set; }
        public string Descripcion { get; set; }
        public string Direccion { get; set; }
        public long? Identificacion { get; set; }
        public string? NameMoney { get; set; }

        public string? NameUser { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public string? Username { get; set; }

        [ForeignKey("MoneyId")]
        public int? IdMoney { get; set; }
        [ForeignKey("UserId")]
        public int? IdUser { get; set; }
    }
}
