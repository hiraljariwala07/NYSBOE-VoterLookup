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
    public class SystemParameterRepository
    {
        public IEnumerable<System_Parameter_Result> getSystemParameterList()
        {
            string sql = $"CALL {BigQueryConnection.Proc("Get_System_Parameters_Value")}()";

            BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters: null);

            
            List<System_Parameter_Result> objResult = results
            .Select(row => new System_Parameter_Result()
            {
                Parameter_Id = Utility.ConvertFromDBVal<int>(Utility.Col(row, "Parameter_Id")),
                Parameter_Name = Utility.ConvertFromDBVal<string>(Utility.Col(row, "Parameter_Name")),
                Parameter_Value = Utility.ConvertFromDBVal<string>(Utility.Col(row, "Parameter_Value")),
                Is_deleted = Utility.ConvertFromDBVal<bool>(Utility.Col(row, "Is_deleted")),
            })
        .ToList();

            return objResult;
        }

        //List<System_Parameter_Result> objResult = results
        //    .Select(row => new System_Parameter_Result()
        //    {
        //        Parameter_Id = Utility.ConvertFromDBVal<int>(row["Parameter_Id"]),
        //        Parameter_Name = Utility.ConvertFromDBVal<string>(row["Parameter_Name"]),
        //        Parameter_Value = Utility.ConvertFromDBVal<string>(row["Parameter_Value"]),
        //        Is_deleted = Utility.ConvertFromDBVal<bool>(row["Is_deleted"]),
        //    })
        //    .ToList();

        //public IEnumerable<System_Parameter_Result> getSystemParameterList()
        //{
        //    IEnumerable<System_Parameter_Result> objResult;
        //    using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //    {
        //        cnDB.Open();
        //        using (SqlCommand cmd = cnDB.CreateCommand())
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.CommandText = "Get_System_Parameters_Value";

        //            using (SqlDataAdapter da = new SqlDataAdapter())
        //            {
        //                da.SelectCommand = cmd;
        //                using (DataSet ds = new DataSet())
        //                {
        //                    da.SelectCommand = cmd;

        //                    da.Fill(ds);
        //                    cnDB.Close();
        //                    objResult = ds.Tables[0].AsEnumerable().Select(data => new System_Parameter_Result()
        //                    {
        //                        Parameter_Id = (int)data["Parameter_Id"],
        //                        Parameter_Name = (string)data["Parameter_Name"],
        //                        Parameter_Value = (string)data["Parameter_Value"],
        //                        Is_deleted = (bool)data["Is_deleted"],
        //                    });
        //                }
        //            }
        //        }
        //    }
        //    return objResult;
        //}

    }
}
