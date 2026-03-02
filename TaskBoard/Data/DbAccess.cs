using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace TaskBoard.Data
{
    public class DbAccess
    {
        private readonly string _connectionString;
        public DbAccess(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IEnumerable<T> GetResultList<T>(string commandText, params object[] parameters)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    DynamicParameters dparam = new DynamicParameters();
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        dparam.Add($"@param{i}", parameters[i]);
                    }
                    return connection.Query<T>(commandText, dparam, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public T? GetResultSingle<T>(string commandText, params object[] parameters)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    DynamicParameters dparam = new DynamicParameters();
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        dparam.Add($"@param{i}", parameters[i]);
                    }
                    return connection.QuerySingleOrDefault<T>(commandText, dparam, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IEnumerable<dynamic> GetResultSet(string commandText, params object[] parameters)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    DynamicParameters dparam = new DynamicParameters();
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        dparam.Add($"@param{i}", parameters[i]);
                    }
                    return connection.Query(commandText, dparam, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IEnumerable<IEnumerable<dynamic>> GetResultSetMultiple(string commandText, params object[] parameters)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    DynamicParameters dparam = new DynamicParameters();
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        dparam.Add($"@param{i}", parameters[i]);
                    }

                    using (var multi = connection.QueryMultiple(commandText, dparam, commandType: CommandType.StoredProcedure))
                    {
                        List<IEnumerable<dynamic>> results = new List<IEnumerable<dynamic>>();
                        while (!multi.IsConsumed)
                        {
                            var result = multi.Read<dynamic>().ToList();
                            results.Add(result);
                        }
                        return results;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool ExecuteCommand(string commandText, params object[] parameters)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    DynamicParameters dparam = new DynamicParameters();
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        dparam.Add($"@param{i}", parameters[i]);
                    }
                    int result = connection.Execute(commandText, dparam, commandType: CommandType.StoredProcedure);
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
