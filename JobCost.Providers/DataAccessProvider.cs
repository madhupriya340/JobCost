using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using JobCost.Concerns.Constants;
using JobCost.Contracts;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;
using Constants = JobCost.Concerns.Constants.Constants;

namespace JobCost.Providers
{
    public class DataAccessProvider : IDataAccessProvider
    {
        private string _connectionString;
        private IConfiguration _configuration;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataAccessProvider"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        public DataAccessProvider(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString(Constants.ConnectionStrings.SqlConnectionStringKey);
        }


        /// <summary>
        /// Gets the items.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns>IEnumerable&lt;T&gt;.</returns>
        public IEnumerable<T> GetItems<T>(string query, object parameters, bool isStoredProcedure = false) where T : class
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    var items = connection.Query<T>(query, parameters, commandType: isStoredProcedure ? CommandType.StoredProcedure : CommandType.Text, commandTimeout: Constants.ConnectionTimeout);
                    return items;
                }
            }
            catch (Exception ex)
            {
                //return Enumerable.Empty<T>();
                throw;
            }
        }

        /// <summary>
        /// Gets the item.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="obj">The object.</param>
        /// <param name="isStoredProcedure">if set to <c>true</c> [is stored procedure].</param>
        /// <returns>T.</returns>
        //public T GetItem<T>(string query, object obj, bool isStoredProcedure = false)
        //{
        //    T item = default(T);
        //    try
        //    {
        //        using (IDbConnection connection = new SqlConnection(_connectionString))
        //        {
        //            var items = connection.Query<T>(query, obj, commandType: isStoredProcedure ? CommandType.StoredProcedure : CommandType.Text);
        //            item = items != null ? items.FirstOrDefault() : default(T);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _Logger.LogError(1, ex, ex.Message);
        //        throw;
        //    }
        //}

        /// <summary>
        /// Gets the item.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="obj">The object.</param>
        /// <param name="isStoredProcedure">if set to <c>true</c> [is stored procedure].</param>
        /// <returns>T.</returns>
        public T GetItem<T>(string query, object obj, bool isStoredProcedure = false)
        {
            T item = default(T);
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    var items = connection.Query<T>(query, obj, commandType: isStoredProcedure ? CommandType.StoredProcedure : CommandType.Text);
                    item = items != null ? items.FirstOrDefault() : default(T);
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return item;
        }

        /// <summary>
        /// Adds the item.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="item">The item.</param>
        /// <returns>System.Int32.</returns>
        public int AddItem(string query, object item)
        {
            //Do not include try catch, as the actual exception is used to show in the UI.
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                string sql = string.Concat("DECLARE @ID int; ", query, "; SET @ID = SCOPE_IDENTITY(); SELECT @ID");
                var response = connection.Query<int>(sql, item);
                return response != null ? response.Single() : 0;
            }
        }

        #region Update Method

        /// <summary>
        /// Updates the item.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="item">The item.</param>
        /// <param name="isStoredProcedure">if set to <c>true</c> [is stored procedure].</param>
        /// <returns>System.Int32.</returns>
        public int UpdateItem(string query, object item, bool isStoredProcedure = false)
        {
            //Do not include try catch, as the actual exception is used to show in the UI.
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var response = connection.Query(query, item, commandType: isStoredProcedure ? CommandType.StoredProcedure : CommandType.Text);
                return response != null && response.Count() > 0 ? response.Single() : 0;
            }
        }

        #endregion

        #region Execute Method

        /// <summary>
        /// Executes the specified database object.
        /// </summary>
        /// <param name="dbObject">The database object.</param>
        /// <param name="item">The item.</param>
        /// <param name="isStoredProcedure">if set to <c>true</c> [is stored procedure].</param>
        /// <returns>System.Int32.</returns>
        public int Execute(string dbObject, object item, bool isStoredProcedure = false)
        {
            //Do not include try catch, as the actual exception is used to show in the UI.
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var res = connection.Query(dbObject, item, commandType: isStoredProcedure ? CommandType.StoredProcedure : CommandType.Text, commandTimeout: Constants.ConnectionTimeout);
                return res != null && res.Count() > 0 ? res.SingleOrDefault() : 0;
            }
        }

        public IEnumerable<T> GetDataItems<T>(string query, object parameters, bool isStoredProcedure = false) where T : class
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    var items = connection.Query<T>(query, parameters, commandType: isStoredProcedure ? CommandType.StoredProcedure : CommandType.Text, commandTimeout: Constants.ConnectionTimeout);
                    return items;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public T GetDataItem<T>(string query, object obj, bool isStoredProcedure = false)
        {
            T item = default(T);
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    var items = connection.Query<T>(query, obj, commandType: isStoredProcedure ? CommandType.StoredProcedure : CommandType.Text);
                    item = items != null ? items.FirstOrDefault() : default(T);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return item;
        }


        #endregion

        #region QueryMultiples Method
        /// <summary>
        /// Queries the multiples.
        /// </summary>
        /// <param name="queries">The queries.</param>
        /// <param name="parameters">The parameters.</param>
        /// <param name="isStoredProcedure">if set to <c>true</c> [is stored procedure].</param>
        /// <param name="readerFuncs">The reader funcs.</param>
        /// <returns>List&lt;System.Object&gt;.</returns>
        public List<object> QueryMultiples(string queries, object parameters = null, bool isStoredProcedure = false, params Func<SqlMapper.GridReader, object>[] readerFuncs)
        {
            var results = new List<object>();
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    var resultSets = connection.QueryMultiple(queries, parameters, commandType: isStoredProcedure ? CommandType.StoredProcedure : CommandType.Text);

                    foreach (var readerFunc in readerFuncs)
                    {
                        var res = readerFunc(resultSets);
                        results.Add(res);
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return results;
        }

        #endregion

        #region QueryMultiples Method
        /// <summary>
        /// Executes the scalar.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query">The query.</param>
        /// <param name="item">The item.</param>
        /// <param name="isStoredProcedure">if set to <c>true</c> [is stored procedure].</param>
        /// <returns>T.</returns>
        public T ExecuteScalar<T>(string query, object item, bool isStoredProcedure = false)
        {
            //Do not include try catch, as the actual exception is used to show in the UI.
            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                return connection.ExecuteScalar<T>(query, item, commandType: isStoredProcedure ? CommandType.StoredProcedure : CommandType.Text, commandTimeout: Constants.ConnectionTimeout);
            }
        }

        #endregion

    }

}
