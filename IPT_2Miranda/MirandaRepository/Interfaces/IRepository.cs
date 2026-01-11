using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using System.Net.Http.Headers;

namespace MirandaRepository.Interfaces
{
    public interface IRepository<N>
    {
         Task<IEnumerable<N>> FetchAllAsync(
             string connectionString,
             string storedProc,
             DynamicParameters parameters = null
            );

        Task<N> FetchAsync(
            string connectionString,
             string storedProc,
             DynamicParameters parameters = null
            );

        Task<bool> InsertAsync(
            string connectionString,
             string storedProc,
             DynamicParameters parameters = null
            );

        Task<bool> ModifyAsync(
            string connectionString,
             string storedProc,
             DynamicParameters parameters = null
            );

        Task<bool> RemoveAsync(
            string connectionString,
             string storedProc,
             DynamicParameters parameters = null
            );



    }
}
