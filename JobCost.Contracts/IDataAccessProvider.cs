using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;


namespace JobCost.Contracts
{
    public interface IDataAccessProvider
    {
        IEnumerable<T> GetItems<T>(string query, object parameters, bool isStoredProcedure = false) where T : class;
        public int UpdateItem(string query, object item, bool isStoredProcedure);
        public T GetItem<T>(string query, object item, bool isStoredProcedure);
        public int AddItem(string query, object item);
        public int Execute(string dbObject, object item, bool isStoredProcedure = false);
        public IEnumerable<T> GetDataItems<T>(string query, object parameters, bool isStoredProcedure = false) where T : class;
        public List<object> QueryMultiples(string queries, object parameters = null, bool isStoredProcedure = false, params Func<SqlMapper.GridReader, object>[] readerFuncs);
        public T ExecuteScalar<T>(string query, object item, bool isStoredProcedure = false);

    }
}
