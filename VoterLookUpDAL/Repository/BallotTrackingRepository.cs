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
    public class BallotTrackingRepository
    {
        public BallotTrackingViewResult getBTByVoter(int Internal_Id, string County_Code, string RequestedLangCode)
        {
            BallotTrackingViewResult objBTnull = null;
            try
            {
                BallotTrackingViewResult objBT = new BallotTrackingViewResult();

                //objBT.BTInfoList = getBTDetails(Internal_Id, County_Code) == null ? null : getBTDetails(Internal_Id, County_Code).ToList();
                //objBT.AppInfoList = getApplicationDetails(Internal_Id, County_Code) == null ? null : getApplicationDetails(Internal_Id, County_Code).ToList();
                objBT.BTInfoList = getBTDetails(Internal_Id, County_Code, RequestedLangCode).ToList();
                objBT.AppInfoList = getApplicationDetails(Internal_Id, County_Code, RequestedLangCode).ToList();


                return objBT;
            }
            catch (Exception ex)
            {
                ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                //throw ex;
            }
            return objBTnull;
        }


        public IEnumerable<Application_Results> getApplicationDetails(int Internal_Id, string County_Code, string RequestedLangCode)
        {
            List<Application_Results> objBTnull = null;
            try
            {
                string sql = $"CALL {BigQueryConnection.Proc("Get_Ballot_Tracking_Details_By_Voter")}" +
                             "(@p_int_Voter_Internal_Id, @p_str_County_Code, @p_str_Requested_LangCode)";

                var parameters = new[]
                {
            new BigQueryParameter("p_int_Voter_Internal_Id",  BigQueryDbType.Int64,  (long)Internal_Id),
            new BigQueryParameter("p_str_County_Code",        BigQueryDbType.String, County_Code),
            new BigQueryParameter("p_str_Requested_LangCode", BigQueryDbType.String, RequestedLangCode)
        };

                // For a CALL, BigQuery returns the rows from the last SELECT the procedure ran.
                BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters);

                List<Application_Results> objBT = results
                    .Select(row => new Application_Results()
                    {
                        County_Code = Convert.ToString(row["County_Code"]),
                        Application_Msg = Convert.ToString(row["Application_Msg"]),
                        No_Ballot_Msg = Convert.ToString(row["No_Ballot_Msg"]),
                    })
                    .ToList();

                return objBT;
            }
            catch (Exception ex)
            {
                ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                //throw ex;
            }
            return objBTnull;
        }

        public IEnumerable<BT_Results> getBTDetails(int Internal_Id, string County_Code, string RequestedLangCode)
        {
            List<BT_Results> objBTnull = null;
            try
            {
                string sql = $"CALL {BigQueryConnection.Proc("Get_Ballot_Tracking_Details_By_Voter")}" +
                             "(@p_int_Voter_Internal_Id, @p_str_County_Code, @p_str_Requested_LangCode)";

                var parameters = new[]
                {
            new BigQueryParameter("p_int_Voter_Internal_Id",  BigQueryDbType.Int64,  (long)Internal_Id),
            new BigQueryParameter("p_str_County_Code",        BigQueryDbType.String, County_Code),
            new BigQueryParameter("p_str_Requested_LangCode", BigQueryDbType.String, RequestedLangCode)
        };

                BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters);

                List<BT_Results> objBT = results
                    .Select(row => new BT_Results()
                    {
                        County_Code = Convert.ToString(row["County_Code"]),
                        //Voter_Internal_Id   = Convert.ToInt16(row["Voter_Internal_Id"]),
                        Election_Code = Convert.ToString(row["Election_Code"]),
                        Election_Date = Convert.ToString(row["Election_Date"]),
                        Election_Name = Convert.ToString(row["Election_Name"]),
                        Election_Display_Name = Convert.ToString(row["Election_Display_Name"]),
                        //Application_Msg     = Convert.ToString(row["Application_Msg"]),
                        //No_Ballot_Msg       = Convert.ToString(row["No_Ballot_Msg"]),
                        Ballot_Msg = Convert.ToString(row["Ballot_Msg"]),
                        Is_Collapsible = Convert.ToString(row["Is_Collapsible"]),
                    })
                    .ToList();

                return objBT;
            }
            catch (Exception ex)
            {
                ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                //throw ex;
            }
            return objBTnull;
        }


        //public IEnumerable<Application_Results> getApplicationDetails(int Internal_Id, string County_Code, string RequestedLangCode)
        //    {
        //        List<Application_Results> objBTnull = null;
        //        try
        //        {
        //            List<Application_Results> objBT = new List<Application_Results>();
        //            using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //            {
        //                cnDB.Open();
        //                using (SqlCommand cmd = cnDB.CreateCommand())
        //                {
        //                    cmd.CommandType = CommandType.StoredProcedure;
        //                    cmd.CommandText = "Get_Ballot_Tracking_Details_By_Voter";

        //                    using (SqlDataAdapter da = new SqlDataAdapter())
        //                    {
        //                        using (DataTable dt = new DataTable())
        //                        {
        //                            da.SelectCommand = cmd;
        //                            cmd.Parameters.AddWithValue("@p_int_Voter_Internal_Id", Internal_Id);
        //                            cmd.Parameters.AddWithValue("@p_str_County_Code", County_Code);
        //                            cmd.Parameters.AddWithValue("@p_str_Requested_LangCode", RequestedLangCode);

        //                            da.Fill(dt);
        //                            cnDB.Close();

        //                            objBT = (from DataRow dr in dt.Rows
        //                                     select new Application_Results()
        //                                     {
        //                                         County_Code = Convert.ToString(dr["County_Code"]),                                            
        //                                         Application_Msg = Convert.ToString(dr["Application_Msg"]),
        //                                         No_Ballot_Msg = Convert.ToString(dr["No_Ballot_Msg"]),

        //                                     }).ToList();
        //                        }
        //                    }
        //                }
        //            }
        //            return objBT;
        //        }
        //        catch (Exception ex)
        //        {
        //            ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //            //throw ex;
        //        }
        //        return objBTnull;
        //    }
        //public IEnumerable<BT_Results> getBTDetails(int Internal_Id, string County_Code, string RequestedLangCode)
        //{
        //    List<BT_Results> objBTnull = null;
        //    try
        //    {
        //        List<BT_Results> objBT;
        //        using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //        {
        //            cnDB.Open();
        //            using (SqlCommand cmd = cnDB.CreateCommand())
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.CommandText = "Get_Ballot_Tracking_Details_By_Voter";

        //                using (SqlDataAdapter da = new SqlDataAdapter())
        //                {
        //                    using (DataTable dt = new DataTable())
        //                    {
        //                        da.SelectCommand = cmd;
        //                        cmd.Parameters.AddWithValue("@p_int_Voter_Internal_Id", Internal_Id);
        //                        cmd.Parameters.AddWithValue("@p_str_County_Code", County_Code);
        //                        cmd.Parameters.AddWithValue("@p_str_Requested_LangCode", RequestedLangCode);
        //                        da.Fill(dt);
        //                        cnDB.Close();

        //                        objBT = (from DataRow dr in dt.Rows
        //                                 select new BT_Results()
        //                                 {
        //                                     County_Code = Convert.ToString(dr["County_Code"]),
        //                                     //Voter_Internal_Id = Convert.ToInt16(dr["Voter_Internal_Id"]),
        //                                     Election_Code = Convert.ToString(dr["Election_Code"]),
        //                                     Election_Date = Convert.ToString(dr["Election_Date"]),
        //                                     Election_Name = Convert.ToString(dr["Election_Name"]),
        //                                     Election_Display_Name = Convert.ToString(dr["Election_Display_Name"]),
        //                                     //Application_Msg = Convert.ToString(dr["Application_Msg"]),
        //                                     //No_Ballot_Msg = Convert.ToString(dr["No_Ballot_000Msg"]),
        //                                     Ballot_Msg = Convert.ToString(dr["Ballot_Msg"]),
        //                                     Is_Collapsible = Convert.ToString(dr["Is_Collapsible"]),
        //                                 }).ToList();
        //                    }
        //                }
        //            }
        //        }
        //        return objBT;
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        //throw ex;

        //    }
        //    return objBTnull;
        //}
    }
}



