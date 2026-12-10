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
    public class SampleBallotRepository
    {
        public Sample_Ballot_Result getSampleBallotByVoter(int internalid, string countycode, string RequestedLangCode)
        {
            try
            {
                Sample_Ballot_Result objSample = new Sample_Ballot_Result();

                string sql = $"CALL {BigQueryConnection.Proc("Get_Sample_Ballot")}" +
                             "(@p_int_Internal_ID, @p_str_CountyCode, @p_str_Requested_LangCode)";

                var parameters = new[]
                {
                    new BigQueryParameter("p_int_Internal_ID",        BigQueryDbType.Int64,  (long)internalid),
                    new BigQueryParameter("p_str_CountyCode",         BigQueryDbType.String, countycode),
                    new BigQueryParameter("p_str_Requested_LangCode", BigQueryDbType.String, RequestedLangCode)  // null = 'EN'
                };

                BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters);

                foreach (BigQueryRow row in results)
                {
                    objSample.Internal_Id = Convert.ToInt32(row["Internal_Id"]);
                    objSample.County_Code = Convert.ToString(row["County_Code"]);
                    objSample.SampleBTBanner = Convert.ToString(row["SampleBTBanner"]);
                    objSample.SampleBTMsg = Convert.ToString(row["SampleBTMsg"]);
                    objSample.SampleBTLinkName = Convert.ToString(row["SampleBTLinkName"]);
                    objSample.SampleBTLink = Convert.ToString(row["SampleBTLink"]);
                    objSample.SampleBTFooterMsg = Convert.ToString(row["SampleBTFooterMsg"]);
                }

                return objSample;
            }
            catch (Exception ex)
            {
                ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        //public Sample_Ballot_Result getSampleBallotByVoter(int internalid, string countycode, string RequestedLangCode)
        //{
        //    try
        //    {
        //        Sample_Ballot_Result objSample = new Sample_Ballot_Result();

        //        using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //        {

        //            cnDB.Open();
        //            using (SqlCommand com = cnDB.CreateCommand())
        //            {
        //                com.CommandType = CommandType.StoredProcedure;
        //                com.CommandText = "Get_Sample_Ballot";

        //                com.Parameters.AddWithValue("@p_int_Internal_ID", internalid);
        //                com.Parameters.AddWithValue("@p_str_CountyCode", countycode);
        //                com.Parameters.AddWithValue("@p_str_Requested_LangCode", RequestedLangCode);

        //                SqlDataReader rdr = com.ExecuteReader();

        //                while (rdr.Read())
        //                {
        //                    objSample.Internal_Id = Convert.ToInt32(rdr["Internal_Id"]);
        //                    objSample.County_Code = rdr["County_Code"].ToString();
        //                    objSample.SampleBTBanner = rdr["SampleBTBanner"].ToString();
        //                    objSample.SampleBTMsg = rdr["SampleBTMsg"].ToString();
        //                    objSample.SampleBTLinkName = rdr["SampleBTLinkName"].ToString();
        //                    objSample.SampleBTLink = rdr["SampleBTLink"].ToString();
        //                    objSample.SampleBTFooterMsg = rdr["SampleBTFooterMsg"].ToString();
        //                }
        //            }
        //            return objSample;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw ex;
        //    }

        //}
    }

}
