using System.Data.Common;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;
using Microsoft.Extensions.Configuration;

namespace RentRetailManagement.DAL
{
    public class DataAccessManager
    {

        private IConfiguration Configuration;
        //private const string ConnString = "User Id=HRIS;Password=HRISW19PRG;Data Source=172.17.2.134:1521/PRAN";
        //private const string ConnString1 = "User Id=HRIS;Password=HRISW19PRG;Data Source=172.17.2.134:1521/PRAN";
        public DataAccessManager(IConfiguration _configuration)
        {
            Configuration = _configuration;
        }

        public DbConnection GetConnection()
        {
            return new OracleConnection(Configuration.GetConnectionString("OracleDb"));
        }
        public DbConnection GetConnection(string constr)
        {
            if (constr == "ConnStr")
            {
                return new OracleConnection("User Id=PAYSPACE;Password=payspace;Data Source=172.17.2.134:1521/PRAN");
            }
            else if (constr == "ConnStr1")
            {
                return new OracleConnection("User Id=HRIS;Password=HRISW19PRG;Data Source=172.17.2.134:1521/PRAN");
            }
            else
            {
                return new OracleConnection(Configuration.GetConnectionString("OracleDb"));
            }
        }

        public DbCommand GetDBCommand(bool beginTransaction, IsolationLevel isolationLevel)
        {
            var connection = GetConnection();
            connection.Open();

            var command = connection.CreateCommand();
            if (beginTransaction)
            {
                var transaction = connection.BeginTransaction(isolationLevel);
                command.Transaction = transaction;
            }
            return command;
        }
        public DbCommand GetDBCommand(bool beginTransaction, IsolationLevel isolationLevel, string constr)
        {
            var connection = GetConnection(constr);
            connection.Open();

            var command = connection.CreateCommand();
            if (beginTransaction)
            {
                var transaction = connection.BeginTransaction(isolationLevel);
                command.Transaction = transaction;
            }
            return command;
        }

        public void ExecuteNonQuery(DbCommand command, string procedureName, CommandType commandType, List<OracleParameter> parameters)
        {
            command.CommandText = procedureName;
            command.CommandType = commandType;

            foreach (var param in parameters)
            {
                command.Parameters.Add(param);
            }

            command.ExecuteNonQuery();
        }
        public DbDataReader ExecuteReader(DbCommand command, string procedureName, CommandType commandType, List<OracleParameter> parameters)
        {
            command.CommandText = procedureName;
            command.CommandType = commandType;

            foreach (var param in parameters)
            {
                command.Parameters.Add(param);
            }

            return command.ExecuteReader(CommandBehavior.CloseConnection);
        }

        public void Terminate(DbCommand command)
        {
            try
            {
                command?.Connection?.Close();
                command?.Dispose();
            }
            catch (Exception ex)
            {
                // Optionally log exception
            }
        }
    }
}
