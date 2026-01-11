using Dapper;
using MirandaRepository.Interfaces;
using Microsoft.Data.SqlClient; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MirandaRepository
{
    public class Repository<N>:IRepository<N>
    {
        public static SqlConnection CreateConnection(string connectionString)
            => new SqlConnection(connectionString);

        public async Task<IEnumerable<N>> FetchAllAsync
            (string connectionString, 
            string storedProc, 
            DynamicParameters parameters = null)
        {
            using var connection = CreateConnection(connectionString);

            return await connection.QueryAsync<N>(
                storedProc,
                parameters,
                commandType: System.Data.CommandType.StoredProcedure
                );
        }

        public async Task<N> FetchAsync(
            string connectionString,
            string storedProc,
            DynamicParameters parameters = null
            )
        {
            using var connection = CreateConnection(connectionString);

            return await connection.QueryFirstOrDefault
                (
                storedProc,
                parameters,
                commandType: System.Data.CommandType.StoredProcedure
                );
        }
        public async Task<bool> InsertAsync(
           string connectionString,
           string storedProc,
           DynamicParameters parameters = null
           )
        {
            using var connection = CreateConnection(connectionString);
            return await connection.QueryFirstOrDefault
                (
                storedProc,
                parameters,
                commandType: System.Data.CommandType.StoredProcedure
                );
        }

        public async Task<bool> ModifyAsync(
          string connectionString,
          string storedProc,
          DynamicParameters parameters = null
          )
        {
            using var connection = CreateConnection(connectionString);
            return await connection.QueryFirstOrDefault
                (
                storedProc,
                parameters,
                commandType: System.Data.CommandType.StoredProcedure
                );
        }

        public async Task<bool> RemoveAsync(
          string connectionString,
          string storedProc,
          DynamicParameters parameters = null
          )
        {
            using var connection = CreateConnection(connectionString);
            return await connection.QueryFirstOrDefault
                (
                storedProc,
                parameters,
                commandType: System.Data.CommandType.StoredProcedure
                );
        }
    }
}
