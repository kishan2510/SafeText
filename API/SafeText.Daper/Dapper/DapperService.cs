using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace SafeText.Dapper.Dapper
{
    public class DapperService : IDapperService
    {
        private readonly DbHelper _dbHelper;

        public DapperService(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }


        public async Task<List<T>> QueryListAsync<T>(string storedProcedure, object parameters = null)
        {
            using (var connection = _dbHelper.GetConnection())
            {
                var result = await connection.QueryAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public async Task<T> QueryFirstOrDefaultAsync<T>(string storedProcedure, object parameters = null)
        {
            using (var connection = _dbHelper.GetConnection()) // Use DbHelper to get the connection
            {
                return await connection.QueryFirstOrDefaultAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> ExecuteAsync(string storedProcedure, object parameters = null)
        {
            using (var connection = _dbHelper.GetConnection()) // Use DbHelper to get the connection
            {
                return await connection.ExecuteAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
