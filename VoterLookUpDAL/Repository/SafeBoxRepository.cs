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
    public class SafeBoxRepository
    {

        public string getSafeBoxList(string Passphrase) // Cant use this method in Bigquery 
        {
            // Passphrase now holds the AEAD keyset as a Base64 string (from config or Secret Manager).
            //byte[] keyset = Convert.FromBase64String(Passphrase);

            string sql = $"CALL {BigQueryConnection.Proc("Get_Safe_Box")}(@p_str_Passphrase)";

            var parameters = new[]
            {
                new BigQueryParameter("p_str_Passphrase", BigQueryDbType.String, Passphrase)
            };

            BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters);

            string obj = results.FirstOrDefault()?[0] as string;   // same as ExecuteScalar
            return obj;
        }

        //public string getSafeBoxList(string Passphrase)
        //{
        //    string obj = "";
        //    using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //    {
        //        cnDB.Open();
        //        using (SqlCommand cmd = cnDB.CreateCommand())
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.CommandText = "Get_Safe_Box"; //                 

        //            cmd.Parameters.AddWithValue("@p_str_Passphrase", Passphrase);
                    
        //            obj = (string)cmd.ExecuteScalar();
        //        }
        //    }
        //    return obj;            
        //}

    }
}
