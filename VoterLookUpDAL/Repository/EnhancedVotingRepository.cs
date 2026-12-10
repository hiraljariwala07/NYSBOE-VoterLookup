using Google.Cloud.BigQuery.V2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoterLookUpDAL.DataObjects;

namespace VoterLookUpDAL.Repository
{
    public class EnhancedVotingRepository    {


        public void createEVToken(string EVToken, int URLExpirationIn)
        {
            string sql = $"CALL {BigQueryConnection.Proc("Create_Enhanced_Voting_Token")}" +
                         "(@p_str_EVToken, @p_dt_EVURL_ExpirationIn)";

            var parameters = new[]
            {
                new BigQueryParameter("p_str_EVToken",           BigQueryDbType.String, EVToken),
                new BigQueryParameter("p_dt_EVURL_ExpirationIn", BigQueryDbType.Int64,  (long)URLExpirationIn)
        };

            // Same as ExecuteNonQuery: run the procedure and wait for it to finish.
            // If the procedure fails, this throws a GoogleApiException.
            BigQueryConnection.Client.ExecuteQuery(sql, parameters);
        }

        public string getEnhancedVotingToken()
        {
            string sql = $"CALL {BigQueryConnection.Proc("Get_Enhanced_Voting_Token")}()";

            BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters: null);

            // Like ExecuteScalar: first column of the first row, or null if there are no rows.
            string obj = results.FirstOrDefault()?[0] as string;
            return obj;
        }

        //public void createEVToken(string EVToken, int URLExpirationIn)
        //{
        //    using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //    {
        //        cnDB.Open();
        //        using (SqlCommand com = cnDB.CreateCommand())
        //        {
        //            com.CommandType = CommandType.StoredProcedure;
        //            com.CommandText = "Create_Enhanced_Voting_Token";

        //            using (SqlDataAdapter da = new SqlDataAdapter())
        //            {
        //                da.SelectCommand = com;
        //                using (DataTable dt = new DataTable())
        //                {

        //                    com.Parameters.AddWithValue("@p_str_EVToken", EVToken);
        //                    com.Parameters.AddWithValue("@p_dt_EVURL_ExpirationIn", URLExpirationIn);                             
        //                    com.ExecuteNonQuery();
        //                }
        //            }
        //        }
        //    }
        //}
        //public string getEnhancedVotingToken()
        //{
        //    string obj = "";
        //    using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //    {
        //        cnDB.Open();
        //        using (SqlCommand cmd = cnDB.CreateCommand())
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.CommandText = "Get_Enhanced_Voting_Token";  
        //            obj = (string)cmd.ExecuteScalar();
        //        }
        //    }
        //    return obj;
        //}

    }
}
