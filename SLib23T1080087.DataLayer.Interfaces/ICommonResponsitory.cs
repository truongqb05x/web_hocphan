using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLib23T1080087.DataLayer.Interfaces
{
        public interface ICommonResponsitory<T, TKey>
       where T : class
        {
            Task<IEnumerable<T>> ListAsync();

            Task<bool> AddAsync(T entity);

            Task<T?> GetAsync(TKey id);

            Task<bool> UpdateAsync(T entity);

            Task<bool> DeleteAsync(TKey id);

            Task<bool> InUseAsync(TKey id);
        }
    
}
