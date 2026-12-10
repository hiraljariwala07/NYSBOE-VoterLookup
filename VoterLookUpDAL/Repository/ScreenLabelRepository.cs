using Google.Cloud.BigQuery.V2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoterLookUpDAL.DataObjects;

namespace VoterLookUpDAL.Repository
{
    public  class ScreenLabelRepository
    {
        public IEnumerable<Screen_Label_Result> GetScreenLabelTextList()
        {
            try
            {
                string sql = $"CALL {BigQueryConnection.Proc("Get_Screen_Label_List")}(@p_str_Application_Name)";

                var parameters = new[]
                        {
                    new BigQueryParameter("p_str_Application_Name", BigQueryDbType.String, "VTRLookup")  // only Voterlookup label text
                };

                BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters);

                List<Screen_Label_Result> objScreenLabelTextList = results
                    .Select(row => new Screen_Label_Result()
                    {
                        Screen_Name = Utility.ConvertFromDBVal<string>(row["Screen_Name"]),
                        Field_Name = Utility.ConvertFromDBVal<string>(row["Field_Name"]),
                        Language_Code = Utility.ConvertFromDBVal<string>(row["Language_Code"]),
                        Label_Text = Utility.ConvertFromDBVal<string>(row["Label_Text"])
                    })
                    .ToList();   // read all rows inside the try

                return objScreenLabelTextList;
            }
            catch (Exception ex)
            {
                ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        //public IEnumerable<Screen_Label_Result> GetScreenLabelTextList()
        //{

        //    IEnumerable<Screen_Label_Result> objScreenLabelTextList;
        //    try
        //    {
        //        using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //        {
        //            cnDB.Open();

        //            using (SqlCommand cmd = cnDB.CreateCommand())
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.CommandText = "Get_Screen_Label_List";
        //                cmd.Parameters.Add(new SqlParameter("@p_str_Application_Name", "VTRLookup")); // only take Voterlookup application label text

        //                using (SqlDataReader dr = cmd.ExecuteReader())
        //                {
        //                    using (DataTable dt = new DataTable())
        //                    {
        //                        dt.Load(dr);

        //                        objScreenLabelTextList = dt.AsEnumerable().Select(data => new Screen_Label_Result()
        //                        {
        //                            Screen_Name = Utility.ConvertFromDBVal<string>(data["Screen_Name"]),
        //                            Field_Name = Utility.ConvertFromDBVal<string>(data["Field_Name"]),
        //                            Language_Code = Utility.ConvertFromDBVal<string>(data["Language_Code"]),
        //                            Label_Text = Utility.ConvertFromDBVal<string>(data["Label_Text"])
        //                        });
        //                    }
        //                }
        //            }
        //        }
        //        return objScreenLabelTextList;
        //    }
        //    catch (Exception ex)
        //    {

        //        ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw ex;
        //    }

        //}
    }

    public static class Utility
    {
 
        public static T ConvertFromDBVal<T>(object obj)
            {
                if (obj == null || obj == DBNull.Value)
                    return default(T);

                if (obj is T value)                      // types already match
                    return value;

                // BigQuery NUMERIC / BIGNUMERIC come back as their own types; turn them into decimal first.
                if (obj is BigQueryNumeric num)
                    obj = num.ToDecimal(LossOfPrecisionHandling.Truncate);
                else if (obj is BigQueryBigNumeric bigNum)
                    obj = bigNum.ToDecimal(LossOfPrecisionHandling.Truncate);

                // Handles long -> int, decimal -> double, number -> string, and nullable types like int?
                Type target = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
                return (T)Convert.ChangeType(obj, target, CultureInfo.InvariantCulture);
            }


        public static object Col(BigQueryRow row, string name)
        {
            var fields = row.Schema.Fields;
            for (int i = 0; i < fields.Count; i++)
            {
                if (string.Equals(fields[i].Name, name, StringComparison.OrdinalIgnoreCase))
                    return row[i];
            }

            throw new KeyNotFoundException(
                $"Column '{name}' not found. Returned columns: {string.Join(", ", fields.Select(f => f.Name))}");
        }

    //public static T ConvertFromDBVal<T>(object obj)
    //{
    //    if (obj == null || obj == DBNull.Value)
    //    {
    //        return default(T); // returns the default value for the type
    //    }
    //    else
    //    {
    //        return (T)obj;
    //    }
    //}

    //public static object ToDBNull(object value)
    //{
    //    if (null != value)
    //        return value;
    //    return DBNull.Value;
    //}

}
}

