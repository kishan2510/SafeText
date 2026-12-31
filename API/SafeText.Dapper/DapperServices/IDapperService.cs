using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace SafeText.Dapper
{
    public interface IDapperService
    {
        Task<List<T>> QueryListAsync<T>(string storedProcedure, object parameters = null);
        Task<T> QueryFirstOrDefaultAsync<T>(string storedProcedure, object parameters = null);
        Task<int> ExecuteAsync(string storedProcedure, object parameters = null);

    }
}
