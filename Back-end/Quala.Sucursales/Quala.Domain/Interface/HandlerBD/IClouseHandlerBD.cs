using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Interface.HandlerBD
{
    public interface IClouseHandlerBD<T>
    {
        public T Audit(string ip);
        public T withNameSp(string name);
        protected bool ValidatorNameSp();
    }
}
