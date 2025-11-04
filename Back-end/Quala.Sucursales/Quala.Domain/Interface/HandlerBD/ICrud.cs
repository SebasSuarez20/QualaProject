using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Interface.HandlerBD
{
    /// <summary>
    /// Define las operaciones genéricas de un CRUD (Create, Read, Update, Delete)
    /// aplicando el principio SOLID Open/Closed y el patrón de diseño Strategy.
    /// </summary>
    /// <typeparam name="T">Tipo de entidad sobre la cual se ejecutan las operaciones CRUD.</typeparam>
    public interface ICrud<T>
    {
        public Task<IEnumerable<T>> GetAllAsync();
        public Task<T> GetByIdAsync(int id);
        public Task<int> InsertAsync(T sucursal);
        public Task<int> UpdateAsync(T sucursal);
        public Task<int> DeleteAsync(int id);


    }
}
