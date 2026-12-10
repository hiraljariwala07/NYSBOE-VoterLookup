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
    public class CandidateRepository
    {

        public IEnumerable<Candidate_Info_Result> getCandidateInfoList(int internalid, string countycode)
        {
            try
            {
                string sql = $"CALL {BigQueryConnection.Proc("Get_Candidate_List")}" +
                             "(@p_int_Voter_Internal_Id, @p_str_County_Code)";

                var parameters = new[]
                {
                    new BigQueryParameter("p_int_Voter_Internal_Id", BigQueryDbType.Int64,  (long)internalid),
                    new BigQueryParameter("p_str_County_Code",       BigQueryDbType.String, countycode)
                };

                BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters);

                List<Candidate_Info_Result> objCandidateInfoResult = results
                    .Select(data => new Candidate_Info_Result()
                    {
                        Internal_Id = Utility.ConvertFromDBVal<int>(data["Internal_Id"]),
                        Election_Name = Utility.ConvertFromDBVal<string>(data["Election_Name"]),
                        Election_Id = Utility.ConvertFromDBVal<int>(data["Election_Id"]),
                        Election_Header = Utility.ConvertFromDBVal<string>(data["Election_Header"]),
                        Office = Utility.ConvertFromDBVal<string>(data["Office"]),
                        Office_Header = Utility.ConvertFromDBVal<string>(data["Office_Header"]),
                        //Candidate_Name        = Utility.ConvertFromDBVal<string>(data["Candidate_Name"]),
                        //Candidate_Party       = Utility.ConvertFromDBVal<string>(data["Candidate_Party"]),
                        Display_Candidate_Name = Utility.ConvertFromDBVal<string>(data["Display_Candidate_Name"]),
                        Display_Candidate_Party = Utility.ConvertFromDBVal<string>(data["Display_Candidate_Party"]),
                        Ballot_Prop_Type_Desc = Utility.ConvertFromDBVal<string>(data["Ballot_Prop_Type_Desc"]) ?? string.Empty,
                        Ballot_Prop_Desc = Utility.ConvertFromDBVal<string>(data["Ballot_Prop_Desc"]) ?? string.Empty,
                        Candidate_Display_Info = Utility.ConvertFromDBVal<string>(data["Candidate_Display_Info"]),
                        County_Manual_Msg = Utility.ConvertFromDBVal<string>(data["County_Manual_Msg"]),
                        Candidate_Width = Utility.ConvertFromDBVal<int>(data["Candidate_Width"]),
                        Dash_Width = Utility.ConvertFromDBVal<int>(data["Dash_Width"]),
                        Party_Width = Utility.ConvertFromDBVal<int>(data["Party_Width"]),
                    })
                    .ToList();

                return objCandidateInfoResult;
            }
            catch (Exception ex)
            {
                ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        // To get Candidate Info
        //public IEnumerable<Candidate_Info_Result> getCandidateInfoList(int internalid, string countycode)
        //{
        //    try
        //    {
        //        IEnumerable<Candidate_Info_Result> objCandidateInfoResult;
        //        using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //        {
        //            cnDB.Open();
        //            using (SqlCommand cmd = cnDB.CreateCommand())
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.CommandText = "Get_Candidate_List";

        //                using (SqlDataAdapter da = new SqlDataAdapter())
        //                {
        //                    da.SelectCommand = cmd;
        //                    using (DataSet ds = new DataSet())
        //                    {
        //                        da.SelectCommand = cmd;
        //                        cmd.Parameters.AddWithValue("@p_int_Voter_Internal_Id", internalid);
        //                        cmd.Parameters.AddWithValue("@p_str_County_Code", countycode);

        //                        da.Fill(ds);
        //                        cnDB.Close();
        //                        objCandidateInfoResult = ds.Tables[0].AsEnumerable().Select(data => new Candidate_Info_Result()
        //                        {
        //                            Internal_Id = (int)data["Internal_Id"],
        //                            Election_Name = (string)data["Election_Name"],
        //                            Election_Id = (int)data["Election_Id"],
        //                            Election_Header = (string)data["Election_Header"],
        //                            Office = (string)data["Office"],
        //                            Office_Header = (string)data["Office_Header"],
        //                            //Candidate_Name = (string)data["Candidate_Name"],
        //                            //Candidate_Party = (string)data["Candidate_Party"],
        //                            Display_Candidate_Name = (string)data["Display_Candidate_Name"],
        //                            Display_Candidate_Party = (string)data["Display_Candidate_Party"],
        //                            Ballot_Prop_Type_Desc = data["Ballot_Prop_Type_Desc"] == null ? string.Empty : (string)data["Ballot_Prop_Type_Desc"],
        //                            Ballot_Prop_Desc =  data["Ballot_Prop_Desc"] == null ? string.Empty :(string)data["Ballot_Prop_Desc"],                                  
        //                            Candidate_Display_Info = (string)data["Candidate_Display_Info"],
        //                            County_Manual_Msg = (string)data["County_Manual_Msg"],
        //                            Candidate_Width = (int)data["Candidate_Width"],
        //                            Dash_Width = (int)data["Dash_Width"],
        //                            Party_Width = (int)data["Party_Width"],
        //                        });
        //                    }
        //                }
        //            }
        //        }
        //        return objCandidateInfoResult;
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw ex;
        //    }

        //}

    }
}
