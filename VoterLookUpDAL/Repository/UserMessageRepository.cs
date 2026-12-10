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
    public class UserMessageRepository
    {
        public IEnumerable<User_Message_Result> getUserMessageList()
        {
            string sql = $"CALL {BigQueryConnection.Proc("Get_User_Message_List")}(@p_str_Application_Name)";

            var parameters = new[]
                    {
                new BigQueryParameter("p_str_Application_Name", BigQueryDbType.String, "VTRLookup")  // only Voterlookup messages
            };

            BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters);

            List<User_Message_Result> objResult = results
                .Select(row => new User_Message_Result()
                {
                    User_Message_Code = Utility.ConvertFromDBVal<string>(row["User_Message_Code"]),
                    User_Message_Value = Utility.ConvertFromDBVal<string>(row["User_Message_Value"]),
                    Language_Code = Utility.ConvertFromDBVal<string>(row["Language_Code"])
                })
                .ToList();

            return objResult;
        }
        //public IEnumerable<User_Message_Result> getUserMessageList()
        //{
        //    IEnumerable<User_Message_Result> objResult;
        //    using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //    {
        //        cnDB.Open();
        //        using (SqlCommand cmd = cnDB.CreateCommand())
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.CommandText = "Get_User_Message_List";
        //            cmd.Parameters.Add(new SqlParameter("@p_str_Application_Name", "VTRLookup")); // only take Voterlookup application label text

        //            using (SqlDataAdapter da = new SqlDataAdapter())
        //            {
        //                da.SelectCommand = cmd;
        //                using (DataSet ds = new DataSet())
        //                {
        //                    da.SelectCommand = cmd;

        //                    da.Fill(ds);
        //                    cnDB.Close();
        //                    objResult = ds.Tables[0].AsEnumerable().Select(data => new User_Message_Result()
        //                    {
        //                        User_Message_Code = (string)data["User_Message_Code"],
        //                        User_Message_Value = (string)data["User_Message_Value"],
        //                        Language_Code = (string)data["Language_Code"]
        //                    });
        //                }
        //            }
        //        }
        //    }
        //    return objResult;
   // }

    }
}
