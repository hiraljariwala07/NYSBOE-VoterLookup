using Google;
using Google.Cloud.BigQuery.V2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using VoterLookUpDAL.DataObjects;

namespace VoterLookUpDAL.Repository
{


    public class ErrorLogging
    {
        #region Error login for Service layer 

        public void CreateErrorLogging(string ExceptionMsg, string ExceptionURL, string ExceptionSource, string StackTrace)
        {
            string sql = $"CALL {BigQueryConnection.Proc("Create_Error_Log")}" +
                         "(@ExceptionMsg, @ExceptionURL, @ExceptionSource, @ExceptionStackTrace)";

            var parameters = new[]
            {
                new BigQueryParameter("ExceptionMsg",        BigQueryDbType.String, ExceptionMsg),
                new BigQueryParameter("ExceptionURL",        BigQueryDbType.String, ExceptionURL),
                new BigQueryParameter("ExceptionSource",     BigQueryDbType.String, ExceptionSource),
                new BigQueryParameter("ExceptionStackTrace", BigQueryDbType.String, StackTrace)
            };

            BigQueryConnection.Client.ExecuteQuery(sql, parameters);
        }
        //public void CreateErrorLogging(string ExceptionMsg, string ExceptionURL, string ExceptionSource, string StackTrace)
        //{
        //    using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //    {
        //        cnDB.Open();
        //        using (SqlCommand com = cnDB.CreateCommand())
        //        {
        //            com.CommandType = CommandType.StoredProcedure;
        //            com.CommandText = "Create_Error_Log";

        //            using (SqlDataAdapter da = new SqlDataAdapter())
        //            {
        //                da.SelectCommand = com;
        //                using (DataTable dt = new DataTable())
        //                {

        //                    com.Parameters.AddWithValue("@ExceptionMsg", ExceptionMsg);
        //                    com.Parameters.AddWithValue("@ExceptionURL", ExceptionURL);
        //                    com.Parameters.AddWithValue("@ExceptionSource", ExceptionSource);
        //                    com.Parameters.AddWithValue("@ExceptionStackTrace", StackTrace);
        //                    com.ExecuteNonQuery();
        //                }
        //            }
        //        }
        //    }
        //}
        //Created with New Columns in ErrorLog 05/21/2021

        public void CreateErrorLogging(string ExceptionMsg, string ExceptionURL, string ExceptionSource, string StackTrace,
                                 string ApplicationName, string UserData, string CompleteIPAddress, string ClientIPAddress)
        {
            try
            {
                var row = new BigQueryInsertRow
            {
                { "ExceptionMsg",        ExceptionMsg },
                { "ExceptionURL",        ExceptionURL },
                { "ExceptionSource",     ExceptionSource },
                { "ExceptionStackTrace", StackTrace },
                { "ApplicationName",     ApplicationName },
                { "ExceptionUserData",   UserData },
                { "CompleteIPAddress",   CompleteIPAddress },
                { "ClientIPAddress",     ClientIPAddress },
                { "Created_Date",        DateTime.UtcNow }   // plus anything else Create_ErrorLog fills in
            };

                BigQueryConnection.Client.InsertRow(BigQueryConnection.Dataset, "ErrorLog", row);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Error logging failed: {ex.Message} | Original: {ExceptionMsg}");
            }
        }

        //public void CreateErrorLogging(string ExceptionMsg, string ExceptionURL, string ExceptionSource, string StackTrace, string ApplicationName, string UserData, string CompleteIPAddress, string ClientIPAddress)
        //{
        //    using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //    {
        //        cnDB.Open();
        //        using (SqlCommand com = cnDB.CreateCommand())
        //        {
        //            com.CommandType = CommandType.StoredProcedure;
        //            com.CommandText = "Create_ErrorLog";

        //            using (SqlDataAdapter da = new SqlDataAdapter())
        //            {
        //                da.SelectCommand = com;
        //                using (DataTable dt = new DataTable())
        //                {

        //                    com.Parameters.AddWithValue("@ExceptionMsg", ExceptionMsg);
        //                    com.Parameters.AddWithValue("@ExceptionURL", ExceptionURL);
        //                    com.Parameters.AddWithValue("@ExceptionSource", ExceptionSource);
        //                    com.Parameters.AddWithValue("@ExceptionStackTrace", StackTrace);
        //                    com.Parameters.AddWithValue("@ApplicationName", ApplicationName);
        //                    com.Parameters.AddWithValue("@ExceptionUserData", UserData);
        //                    com.Parameters.AddWithValue("@CompleteIPAddress", CompleteIPAddress);
        //                    com.Parameters.AddWithValue("@ClientIPAddress", ClientIPAddress);
        //                    com.ExecuteNonQuery();
        //                }
        //            }
        //        }
        //    }
        //}

        #endregion

        #region Error login for DAL layer 
        // Insert Data in Table  Commented on 05/24/21
        public static void DALCreateErrorLogging(string ExceptionMsg, string ExceptionURL, string ExceptionSource, string StackTrace)
        {
            try
            {
                string sql = $"CALL {BigQueryConnection.Proc("Create_ErrorLog")}" +
                             "(@ExceptionMsg, @ExceptionURL, @ExceptionSource, @ExceptionStackTrace," +
                             " @ApplicationName, @ExceptionUserData, @CompleteIPAddress, @ClientIPAddress)";

                var parameters = new[]
                {
            new BigQueryParameter("ExceptionMsg",        BigQueryDbType.String, ExceptionMsg),
            new BigQueryParameter("ExceptionURL",        BigQueryDbType.String, ExceptionURL),
            new BigQueryParameter("ExceptionSource",     BigQueryDbType.String, ExceptionSource),
            new BigQueryParameter("ExceptionStackTrace", BigQueryDbType.String, StackTrace),
            new BigQueryParameter("ApplicationName",     BigQueryDbType.String, "Voterlookup"),
            new BigQueryParameter("ExceptionUserData",   BigQueryDbType.String, null),
            new BigQueryParameter("CompleteIPAddress",   BigQueryDbType.String, null),
            new BigQueryParameter("ClientIPAddress",     BigQueryDbType.String, null)
        };

                BigQueryConnection.Client.ExecuteQuery(sql, parameters);
            }
            catch (Exception ex)
            {
                // This runs inside other methods' catch blocks, so it must never throw.
                System.Diagnostics.Trace.TraceError($"DAL error logging failed: {ex.Message} | Original: {ExceptionMsg}");
            }
        }

        //public static void DALCreateErrorLogging(string ExceptionMsg, string ExceptionURL, string ExceptionSource, string StackTrace)
        //{
        //    using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //    {
        //        cnDB.Open();
        //        using (SqlCommand com = cnDB.CreateCommand())
        //        {
        //            com.CommandType = CommandType.StoredProcedure;
        //            com.CommandText = "Create_ErrorLog";

        //            using (SqlDataAdapter da = new SqlDataAdapter())
        //            {
        //                da.SelectCommand = com;
        //                using (DataTable dt = new DataTable())
        //                {

        //                    com.Parameters.AddWithValue("@ExceptionMsg", ExceptionMsg);
        //                    com.Parameters.AddWithValue("@ExceptionURL", ExceptionURL);
        //                    com.Parameters.AddWithValue("@ExceptionSource", ExceptionSource);
        //                    com.Parameters.AddWithValue("@ExceptionStackTrace", StackTrace);
        //                    com.Parameters.AddWithValue("@ApplicationName", "Voterlookup");
        //                    com.Parameters.AddWithValue("@ExceptionUserData", null);
        //                    com.Parameters.AddWithValue("@CompleteIPAddress", null);
        //                    com.Parameters.AddWithValue("@ClientIPAddress", null);
        //                    com.ExecuteNonQuery();
        //                }
        //            }
        //        }
        //    }
        //}
        // Create DAL Exception
        public static void DALExceptionLogging(Exception ex, string MethodName)
        {
            if (IsDatabaseError(ex))
            {
                string hostname;
                try { hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName; }
                catch { hostname = Environment.MachineName; }

                ErrorLogging.DALCreateErrorLogging(ex.Message, "DAL Layer", hostname + " DAL Method :- " + MethodName, ex.StackTrace);
            }
        }
        private static bool IsDatabaseError(Exception ex)
        {
            return ex is GoogleApiException                                         // BigQuery errors (bad query, permissions, quota)
                || ex is System.Net.Http.HttpRequestException                       // network failures reaching BigQuery
                || ex is TaskCanceledException                                      // BigQuery request timed out
                || (ex.Source != null && ex.Source.Contains("Sql"))                 // SQL Server, while both are in use
                || (ex.Source != null && ex.Source.StartsWith("Google"));           // anything else from the Google libraries
        }

        //public static void DALExceptionLogging(Exception ex, string MethodName)
        //{
        //    if (ex.Source.Contains("Sql")) // SQL Error 
        //    {
        //        string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;
        //        //SqlException SqlException = ex as SqlException;
        //        ErrorLogging.DALCreateErrorLogging(ex.Message, "DAL Layer", hostname + " DAL Method :- " + MethodName, ex.StackTrace);
        //    }

        //}
        #endregion

        #region Error Config 
        public IEnumerable<Error_Config_Result> getErrorConfigList()
        {
            try
            {
                string sql = $"CALL {BigQueryConnection.Proc("Get_Error_Config_List")}()";

                BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters: null);

                List<Error_Config_Result> objResult = results
                    .Select(row => new Error_Config_Result()
                    {
                        Error_Config_Code = (string)row["Error_Config_Code"],
                        Error_Config_Value = (string)row["Error_Config_Value"],
                    })
                    .ToList();   // read all rows here, inside the try

                return objResult;
            }
            catch (Exception ex)
            {
                ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        ////public IEnumerable<Error_Config_Result> getErrorConfigList()
        ////{
        ////    try
        ////    {
        ////        IEnumerable<Error_Config_Result> objResult;
        ////        using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        ////        {
        ////            cnDB.Open();
        ////            using (SqlCommand cmd = cnDB.CreateCommand())
        ////            {
        ////                cmd.CommandType = CommandType.StoredProcedure;
        ////                cmd.CommandText = "Get_Error_Config_List";

        ////                using (SqlDataAdapter da = new SqlDataAdapter())
        ////                {
        ////                    da.SelectCommand = cmd;
        ////                    using (DataSet ds = new DataSet())
        ////                    {
        ////                        da.SelectCommand = cmd;

        ////                        da.Fill(ds);
        ////                        cnDB.Close();
        ////                        objResult = ds.Tables[0].AsEnumerable().Select(data => new Error_Config_Result()
        ////                        {
        ////                            Error_Config_Code = (string)data["Error_Config_Code"],
        ////                            Error_Config_Value = (string)data["Error_Config_Value"],

        ////                        });
        ////                    }
        ////                }
        ////            }
        ////        }
        ////        return objResult;
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        ////        throw ex;
        ////    }

        ////}
        #endregion

    }
}
