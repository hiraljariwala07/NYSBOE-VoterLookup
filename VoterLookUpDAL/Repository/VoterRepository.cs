using Google.Cloud.BigQuery.V2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using VoterLookUpDAL.DataObjects;

namespace VoterLookUpDAL.Repository
{
    public class VoterRepository
    {

        //public static string PassphraseKey = "YphJ@LvM8509ShSv#W[]";
        //public static string GoogleAPIKeyToken = getSafeBoxList(PassphraseKey).ToString();
        public string getSafeBoxList(string Passphrase)
        {
            // Passphrase now holds the AEAD keyset as a Base64 string, not the old passphrase.
            byte[] keyset = Convert.FromBase64String(Passphrase);

            string sql = $"CALL {BigQueryConnection.Proc("Get_Safe_Box")}(@p_keyset)";  // "Validate_User_Test"

            var parameters = new[]
            {
        new BigQueryParameter("p_keyset", BigQueryDbType.Bytes, keyset)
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
        //            cmd.CommandText = "Get_Safe_Box"; //"Validate_User_Test"                

        //            cmd.Parameters.AddWithValue("@p_str_Passphrase", Passphrase);

        //            obj = (string)cmd.ExecuteScalar();
        //        }
        //    }
        //    return obj;
        //}
        //get alll the County Information
        public List<County_Code_Result> getCountyCodes()
        {
            try
            {
                string sql = $"CALL {BigQueryConnection.Proc("Get_County_Codes")}()";

                BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters: null);

                List<County_Code_Result> objCounty = results
                    .Select(row => new County_Code_Result()
                    {
                        County_Code = Convert.ToString(row["CountyCode"]),
                        County_Name = Convert.ToString(row["CountyName"]),
                    })
                    .ToList();

                return objCounty;
            }
            catch (Exception ex)
            {
                ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        //public List<County_Code_Result> getCountyCodes()
        //{
        //    List<County_Code_Result> objCounty;
        //    try
        //    {
        //        using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //        {
        //            cnDB.Open();
        //            using (SqlCommand cmd = cnDB.CreateCommand())
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.CommandText = "Get_County_Codes";

        //                using (SqlDataAdapter da = new SqlDataAdapter())
        //                {
        //                    da.SelectCommand = cmd;

        //                    using (DataTable dt = new DataTable())
        //                    {
        //                        da.Fill(dt);
        //                        cnDB.Close();
        //                        objCounty = (from DataRow dr in dt.Rows
        //                                     select new County_Code_Result()
        //                                     {
        //                                         County_Code = Convert.ToString(dr["CountyCode"]),
        //                                         County_Name = Convert.ToString(dr["CountyName"]),
        //                                     }).ToList();

        //                    }
        //                }
        //            }
        //        }
        //        return objCounty;
        //    }
        //    catch (Exception ex)
        //    {

        //        ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw ex;                
        //    }     

        //}  
        public List<VoterSearch_Result> getVoterDetails(int? internalid, string firstName, string lastname, DateTime dob,
                                                string countyCode, string zipcode, string RequestedLangCode)
        {
            try
            {
                string sql = $"CALL {BigQueryConnection.Proc("Get_Voter")}" +
                             "(@p_int_InternalID, @p_str_FirstName, @p_str_LastName, @p_dt_DOB," +
                             " @p_str_CountyCode, @p_str_Zipcode, @p_str_Requested_LangCode)";

                var parameters = new[]
                {
                    new BigQueryParameter("p_int_InternalID",         BigQueryDbType.Int64,  (long?)internalid),   // null allowed
                    new BigQueryParameter("p_str_FirstName",          BigQueryDbType.String, firstName),
                    new BigQueryParameter("p_str_LastName",           BigQueryDbType.String, lastname),
                    //new BigQueryParameter("p_dt_DOB",                 BigQueryDbType.Date,   dob.Date),
                    //new BigQueryParameter("p_dt_DOB",                 BigQueryDbType.String, dob.ToString("MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture)),
                    new BigQueryParameter("p_dt_DOB", BigQueryDbType.String,    dob.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)),
                    new BigQueryParameter("p_str_CountyCode",         BigQueryDbType.String, countyCode),
                    new BigQueryParameter("p_str_Zipcode",            BigQueryDbType.String, zipcode),
                    new BigQueryParameter("p_str_Requested_LangCode", BigQueryDbType.String, RequestedLangCode)
                };

                BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters);

                List<VoterSearch_Result> objVoter = results
                    .Select(dr => new VoterSearch_Result()
                    {
                        Internalid = Convert.ToInt32(dr["internalid"]),
                        MailingAddr = Convert.ToString(dr["MailingAddr"]),
                        CountyCode = Convert.ToString(dr["CountyCode"]),
                        CountyName = Convert.ToString(dr["CountyName"]),
                        Name = Convert.ToString(dr["Name"]),
                        Name1 = Convert.ToString(dr["Name1"]),
                        Statusdecription = Convert.ToString(dr["Statusdecription"]),
                        RegisteredAddress = Convert.ToString(dr["RegisteredAddress"]),
                        RegisteredAddressState = Convert.ToString(dr["RegisteredAddressState"]),
                        Address = Convert.ToString(dr["Address"]),
                        RegisteredCityZip = Convert.ToString(dr["RegisteredCityZip"]),
                        PoliticalParty = Convert.ToString(dr["PoliticalParty"]),
                        RegPrecinctCode = Convert.ToInt32(dr["RegPrecinctCode"]),
                        RegLegislativeDistrict = Convert.ToInt32(dr["RegLegislativeDistrict"]),
                        RegCongressionalDistrict = Convert.ToInt32(dr["RegCongressionalDistrict"]),
                        RegTownCity = Convert.ToString(dr["RegTownCity"]),
                        RegWardDistrict = Convert.ToString(dr["RegWardDistrict"]),
                        RegSenateDistrict = Convert.ToInt32(dr["RegSenateDistrict"]),
                        RegAssemblyDistrict = Convert.ToInt32(dr["RegAssemblyDistrict"]),
                        OtherIDProvided = Convert.ToString(dr["OtherIDProvided"]),
                        IDMet = Convert.ToString(dr["IDMet"]),
                        IDVerificationMsg = Convert.ToString(dr["IDVerificationMsg"]),
                        BOEContactUrl = Convert.ToString(dr["BOEContactUrl"]),
                        StreetNum = Convert.ToString(dr["StreetNum"]),
                        StreetName = Convert.ToString(dr["StreetName"]),
                        Polling_Place_Internal_Id = Convert.ToInt32(dr["Polling_Place_Internal_Id"]),
                        Polling_Place_Msg = Convert.ToString(dr["Polling_Place_Msg"]),
                        Search_Outcome_Msg = Convert.ToString(dr["Search_Outcome_Msg"]),
                        Early_Voting_msg = Convert.ToString(dr["Early_Voting_msg"]),
                        Notification_Msg = Convert.ToString(dr["Notification"]),
                        pre_Reg_voter_Msg = Convert.ToString(dr["pre_Reg_voter_Msg"]),
                        voter_Msg = Convert.ToString(dr["voter_Msg"]),
                        County_Voter_Id = Convert.ToString(dr["County_Voter_Id"]),
                    })
                    .ToList();

                return objVoter;
            }
            catch (Exception ex)
            {
                ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        //public List<VoterSearch_Result> getVoterDetails(int? internalid, string firstName, string lastname, DateTime dob, string countyCode, string zipcode, string RequestedLangCode)
        //{            
        //    try
        //    {
        //        List<VoterSearch_Result> objVoter;
        //        using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //        {
        //            cnDB.Open();
        //            using (SqlCommand cmd = cnDB.CreateCommand())
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.CommandText = "Get_Voter";

        //                using (SqlDataAdapter da = new SqlDataAdapter())
        //                {
        //                    using (DataTable dt = new DataTable())
        //                    {
        //                        da.SelectCommand = cmd;
        //                        cmd.Parameters.AddWithValue("@p_int_InternalID", internalid);
        //                        cmd.Parameters.AddWithValue("@p_str_FirstName", firstName);
        //                        cmd.Parameters.AddWithValue("@p_str_LastName", lastname);
        //                        cmd.Parameters.AddWithValue("@p_dt_DOB", dob);                           
        //                        cmd.Parameters.AddWithValue("@p_str_CountyCode", countyCode);
        //                        cmd.Parameters.AddWithValue("@p_str_Zipcode", zipcode);
        //                        cmd.Parameters.AddWithValue("@p_str_Requested_LangCode", RequestedLangCode);

        //                        da.Fill(dt);
        //                        cnDB.Close();

        //                        objVoter = (from DataRow dr in dt.Rows
        //                                    select new VoterSearch_Result()
        //                                    {
        //                                        Internalid = Convert.ToInt32(dr["internalid"]),
        //                                        MailingAddr = Convert.ToString(dr["MailingAddr"]),
        //                                        CountyCode = Convert.ToString(dr["CountyCode"]),
        //                                        CountyName = Convert.ToString(dr["CountyName"]),
        //                                        Name = Convert.ToString(dr["Name"]),
        //                                        Name1 = Convert.ToString(dr["Name1"]),
        //                                        Statusdecription = Convert.ToString(dr["Statusdecription"]),
        //                                        RegisteredAddress = Convert.ToString(dr["RegisteredAddress"]),
        //                                        RegisteredAddressState = Convert.ToString(dr["RegisteredAddressState"]),
        //                                        Address = Convert.ToString(dr["Address"]),
        //                                        RegisteredCityZip = Convert.ToString(dr["RegisteredCityZip"]),
        //                                        PoliticalParty = Convert.ToString(dr["PoliticalParty"]),
        //                                        RegPrecinctCode = Convert.ToInt32(dr["RegPrecinctCode"]),
        //                                        RegLegislativeDistrict = Convert.ToInt32(dr["RegLegislativeDistrict"]),
        //                                        RegCongressionalDistrict = Convert.ToInt32(dr["RegCongressionalDistrict"]),
        //                                        RegTownCity = Convert.ToString(dr["RegTownCity"]),
        //                                        RegWardDistrict = Convert.ToString(dr["RegWardDistrict"]),
        //                                        RegSenateDistrict = Convert.ToInt32(dr["RegSenateDistrict"]),
        //                                        RegAssemblyDistrict = Convert.ToInt32(dr["RegAssemblyDistrict"]),
        //                                        OtherIDProvided = Convert.ToString(dr["OtherIDProvided"]),
        //                                        IDMet = Convert.ToString(dr["IDMet"]),
        //                                        IDVerificationMsg = Convert.ToString(dr["IDVerificationMsg"]),
        //                                        BOEContactUrl = Convert.ToString(dr["BOEContactUrl"]),
        //                                        StreetNum = Convert.ToString(dr["StreetNum"]),
        //                                        StreetName = Convert.ToString(dr["StreetName"]),
        //                                        Polling_Place_Internal_Id = Convert.ToInt32(dr["Polling_Place_Internal_Id"]),
        //                                        Polling_Place_Msg = Convert.ToString(dr["Polling_Place_Msg"]),
        //                                        Search_Outcome_Msg = Convert.ToString(dr["Search_Outcome_Msg"]),
        //                                        Early_Voting_msg = Convert.ToString(dr["Early_Voting_msg"]),
        //                                        Notification_Msg = Convert.ToString(dr["Notification"]),
        //                                        pre_Reg_voter_Msg = Convert.ToString(dr["pre_Reg_voter_Msg"]),
        //                                        voter_Msg = Convert.ToString(dr["voter_Msg"]),
        //                                        County_Voter_Id = Convert.ToString(dr["County_Voter_Id"]),
        //                                    }).ToList();
        //                    }
        //                }
        //            }
        //        }
        //        return objVoter;
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw ex;
        //    }

        //}
        // To get Polling Place 

        public IEnumerable<PollingPlace_Result> getPollingPlace(int? internalid, string CountyCode, string PassphraseKey,
                                                       string GoogleAPIKeyToken, string RequestedLangCode)
        {
            try
            {
                string sql = $"CALL {BigQueryConnection.Proc("Get_Polling_Place")}" +
                             "(@p_int_Internal_ID, @p_str_CountyCode, @p_str_PassPhrase, @P_str_API_Key_Token, @p_str_Requested_LangCode)";

                var parameters = new[]
                {
            new BigQueryParameter("p_int_Internal_ID",        BigQueryDbType.Int64,  (long?)internalid),
            new BigQueryParameter("p_str_CountyCode",         BigQueryDbType.String, CountyCode),
            new BigQueryParameter("p_str_PassPhrase",         BigQueryDbType.String,  PassphraseKey),
            new BigQueryParameter("P_str_API_Key_Token",      BigQueryDbType.String, GoogleAPIKeyToken),
            new BigQueryParameter("p_str_Requested_LangCode", BigQueryDbType.String, RequestedLangCode)
        };

                BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters);

                List<PollingPlace_Result> objPollingPlaceResult = results
                    .Select(data => new PollingPlace_Result()
                    {
                        PollingPlaceName = Utility.ConvertFromDBVal<string>(data["PollingPlaceName"]),
                        FullPollingAddress = Utility.ConvertFromDBVal<string>(data["FullPollingAddress"]),
                        PollingAddress = Utility.ConvertFromDBVal<string>(data["PollingPlaceAddress"]),
                        PollingCityStateZip = Utility.ConvertFromDBVal<string>(data["PollingCityStateZip"]),
                        CountyName = Utility.ConvertFromDBVal<string>(data["CountyName"]),
                        Zip = Utility.ConvertFromDBVal<string>(data["Zip"]),
                        PollingPlaceMsg = Utility.ConvertFromDBVal<string>(data["PollingPlaceMsg"]),
                        LastUpdatedDate = Utility.ConvertFromDBVal<string>(data["LastUpdatedDate"]),
                        GoogleMaplink = Utility.ConvertFromDBVal<string>(data["GoogleMaplink"]),
                        GetDirectionlink = Utility.ConvertFromDBVal<string>(data["GetDirectionlink"]),
                        PollingPlaceComments = Utility.ConvertFromDBVal<string>(data["PollingPlaceComments"])
                    })
                    .ToList();

                return objPollingPlaceResult;
            }
            catch (Exception ex)
            {
                ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        //public IEnumerable<PollingPlace_Result> getPollingPlace(int? internalid,string CountyCode, string PassphraseKey, string GoogleAPIKeyToken, string RequestedLangCode)
        //{            
        //    try
        //    {
        //        IEnumerable<PollingPlace_Result> objPollingPlaceResult;
        //        using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //        {
        //            cnDB.Open();
        //            using (SqlCommand cmd = cnDB.CreateCommand())
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.CommandText = "Get_Polling_Place";

        //                using (SqlDataAdapter da = new SqlDataAdapter())
        //                {
        //                    da.SelectCommand = cmd;
        //                    using (DataSet ds = new DataSet())
        //                    {
        //                        da.SelectCommand = cmd;
        //                        cmd.Parameters.AddWithValue("@p_int_Internal_ID", internalid);
        //                        cmd.Parameters.AddWithValue("@p_str_CountyCode", CountyCode);
        //                        cmd.Parameters.AddWithValue("@p_str_PassPhrase", PassphraseKey);
        //                        cmd.Parameters.AddWithValue("@P_str_API_Key_Token", GoogleAPIKeyToken);
        //                        cmd.Parameters.AddWithValue("@p_str_Requested_LangCode", RequestedLangCode);

        //                        da.Fill(ds);
        //                        cnDB.Close();
        //                        objPollingPlaceResult = ds.Tables[0].AsEnumerable().Select(data => new PollingPlace_Result()
        //                        {
        //                            PollingPlaceName = (string)data["PollingPlaceName"],
        //                            FullPollingAddress = (string)data["FullPollingAddress"],
        //                            PollingAddress = (string)data["PollingPlaceAddress"],
        //                            PollingCityStateZip = (string)data["PollingCityStateZip"],
        //                            CountyName = (string)data["CountyName"],
        //                            Zip = (string)data["Zip"],
        //                            PollingPlaceMsg = (string)data["PollingPlaceMsg"],
        //                            LastUpdatedDate = (string)data["LastUpdatedDate"],
        //                            GoogleMaplink = (string)data["GoogleMaplink"],
        //                            GetDirectionlink = (string)data["GetDirectionlink"],
        //                            PollingPlaceComments = (string)data["PollingPlaceComments"]

        //                        });
        //                    }
        //                }
        //            }
        //        }
        //        return objPollingPlaceResult;
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw ex;
        //    }

        //}

        // To get Early Voting Polling Place

        public IEnumerable<Early_Voting_Polling_Place_Result> getEarlyVotingPollingPlace(int? internalid, string CountyCode, string PassphraseKey,
                                                                              string GoogleAPIKeyToken, string RequestedLangCode)
        {
            try
            {
                string sql = $"CALL {BigQueryConnection.Proc("Get_Early_Voting_Polling_Place")}" +
                             "(@p_int_Voter_Internal_ID, @p_str_CountyCode,@p_str_PassPhrase, @p_str_API_Key_Token, @p_str_Requested_LangCode)";

                var parameters = new[]
                {
                    new BigQueryParameter("p_int_Voter_Internal_ID",  BigQueryDbType.Int64,  (long?)internalid),
                    new BigQueryParameter("p_str_CountyCode",         BigQueryDbType.String, CountyCode),
                    new BigQueryParameter("p_str_PassPhrase",         BigQueryDbType.String,  PassphraseKey),
                    new BigQueryParameter("p_str_API_Key_Token",      BigQueryDbType.String, GoogleAPIKeyToken),
                    new BigQueryParameter("p_str_Requested_LangCode", BigQueryDbType.String, RequestedLangCode)
                };

                BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters);

                List<Early_Voting_Polling_Place_Result> objEVPPResult = results
                    .Select(data => new Early_Voting_Polling_Place_Result()
                    {
                        Polling_Place_Id = Utility.ConvertFromDBVal<int>(data["Polling_Place_Id"]),
                        Polling_Place_Name = Utility.ConvertFromDBVal<string>(data["Polling_Place_Name"]),
                        Full_Polling_Address = Utility.ConvertFromDBVal<string>(data["Full_Polling_Address"]),
                        Polling_Place_Address = Utility.ConvertFromDBVal<string>(data["Polling_Place_Address"]),
                        Polling_City_State_Zip = Utility.ConvertFromDBVal<string>(data["Polling_City_State_Zip"]),
                        Comments = Utility.ConvertFromDBVal<string>(data["Comments"]),
                        City = Utility.ConvertFromDBVal<string>(data["City"]),
                        Zip = Utility.ConvertFromDBVal<string>(data["Zip"]),
                        Direction_link = Utility.ConvertFromDBVal<string>(data["Direction_link"]),
                        Google_Map_Link = Utility.ConvertFromDBVal<string>(data["Google_Map_Link"]),
                        Early_Voting_Last_Date = Utility.ConvertFromDBVal<string>(data["Early_Voting_Last_Date"]),
                        Dropdown_Polling_Place_Name = Utility.ConvertFromDBVal<string>(data["Dropdown_Polling_Place_Name"]),
                        Day1_Time = Utility.ConvertFromDBVal<string>(data["Day1_Time"]),
                        Day2_Time = Utility.ConvertFromDBVal<string>(data["Day2_Time"]),
                        Day3_Time = Utility.ConvertFromDBVal<string>(data["Day3_Time"]),
                        Day4_Time = Utility.ConvertFromDBVal<string>(data["Day4_Time"]),
                        Day5_Time = Utility.ConvertFromDBVal<string>(data["Day5_Time"]),
                        Day6_Time = Utility.ConvertFromDBVal<string>(data["Day6_Time"]),
                        Day7_Time = Utility.ConvertFromDBVal<string>(data["Day7_Time"]),
                        Day8_Time = Utility.ConvertFromDBVal<string>(data["Day8_Time"]),
                        Day9_Time = Utility.ConvertFromDBVal<string>(data["Day9_Time"]),
                        Day10_Time = Utility.ConvertFromDBVal<string>(data["Day10_Time"]),
                        Early_Voting_Msg = Utility.ConvertFromDBVal<string>(data["Early_Voting_Msg"])
                    })
                    .ToList();

                return objEVPPResult;
            }
            catch (Exception ex)
            {
                ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        //public IEnumerable<Early_Voting_Polling_Place_Result> getEarlyVotingPollingPlace(int? internalid,string CountyCode, string PassphraseKey, string GoogleAPIKeyToken, string RequestedLangCode)
        //{

        //    try
        //    {
        //        IEnumerable<Early_Voting_Polling_Place_Result> objEVPPResult;
        //        using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //        {
        //            cnDB.Open();
        //            using (SqlCommand cmd = cnDB.CreateCommand())
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.CommandText = "Get_Early_Voting_Polling_Place";

        //                using (SqlDataAdapter da = new SqlDataAdapter())
        //                {
        //                    da.SelectCommand = cmd;
        //                    using (DataSet ds = new DataSet())
        //                    {
        //                        da.SelectCommand = cmd;
        //                        cmd.Parameters.AddWithValue("@p_int_Voter_Internal_ID", internalid);
        //                        cmd.Parameters.AddWithValue("@p_str_CountyCode", CountyCode);
        //                        cmd.Parameters.AddWithValue("@p_str_PassPhrase", PassphraseKey);
        //                        cmd.Parameters.AddWithValue("@p_str_API_Key_Token", GoogleAPIKeyToken);
        //                        cmd.Parameters.AddWithValue("@p_str_Requested_LangCode", RequestedLangCode);

        //                        da.Fill(ds);
        //                        cnDB.Close();
        //                        objEVPPResult = ds.Tables[0].AsEnumerable().Select(data => new Early_Voting_Polling_Place_Result()
        //                        {
        //                            Polling_Place_Id = (int)data["Polling_Place_Id"],
        //                            Polling_Place_Name = (string)data["Polling_Place_Name"],
        //                            Full_Polling_Address = (string)data["Full_Polling_Address"],
        //                            Polling_Place_Address = (string)data["Polling_Place_Address"],
        //                            Polling_City_State_Zip = (string)data["Polling_City_State_Zip"],
        //                            Comments = (string)data["Comments"],
        //                            City = (string)data["City"],
        //                            Zip = (string)data["Zip"],
        //                            Direction_link = (string)data["Direction_link"],
        //                            Google_Map_Link = (string)data["Google_Map_Link"],
        //                            Early_Voting_Last_Date = (string)data["Early_Voting_Last_Date"],
        //                            Dropdown_Polling_Place_Name = (string)data["Dropdown_Polling_Place_Name"],
        //                            Day1_Time = (string)data["Day1_Time"],
        //                            Day2_Time = (string)data["Day2_Time"],
        //                            Day3_Time = (string)data["Day3_Time"],
        //                            Day4_Time = (string)data["Day4_Time"],
        //                            Day5_Time = (string)data["Day5_Time"],
        //                            Day6_Time = (string)data["Day6_Time"],
        //                            Day7_Time = (string)data["Day7_Time"],
        //                            Day8_Time = (string)data["Day8_Time"],
        //                            Day9_Time = (string)data["Day9_Time"],
        //                            Day10_Time = (string)data["Day10_Time"],
        //                            Early_Voting_Msg = (string)data["Early_Voting_Msg"]
        //                        });
        //                    }
        //                }
        //            }
        //        }
        //        return objEVPPResult;
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw ex;
        //    }
        //}

        //get alll the Language Information
        public IEnumerable<Language_Results> GetLanguageList()
        {
            try
            {
                string sql = $"CALL {BigQueryConnection.Proc("Get_Language_List")}()";

                BigQueryResults results = BigQueryConnection.Client.ExecuteQuery(sql, parameters: null);

                List<Language_Results> obj = results
                    .Select(dr => new Language_Results()
                    {
                        Language_Code = Convert.ToString(dr["Language_Code"]),
                        Language_Name = Convert.ToString(dr["Language_Name"]),
                        Language_Name_Native = Convert.ToString(dr["Language_Name_Native"]),
                        Combined_Language_Name = Convert.ToString(dr["Combined_Language_Name"]),
                    })
                    .ToList();

                return obj;
            }
            catch (Exception ex)
            {
                ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        //public IEnumerable<Language_Results> GetLanguageList()
        //{
        //    IEnumerable<Language_Results> obj;
        //    try
        //    {
        //        using (SqlConnection cnDB = new SqlConnection(DBConnectionString.getConnectionString()))
        //        {
        //            cnDB.Open();
        //            using (SqlCommand cmd = cnDB.CreateCommand())
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.CommandText = "Get_Language_List";

        //                using (SqlDataAdapter da = new SqlDataAdapter())
        //                {
        //                    da.SelectCommand = cmd;

        //                    using (DataTable dt = new DataTable())
        //                    {
        //                        da.Fill(dt);
        //                        cnDB.Close();
        //                        obj = (from DataRow dr in dt.Rows
        //                               select new Language_Results()
        //                               {
        //                                   Language_Code = Convert.ToString(dr["Language_Code"]),
        //                                   Language_Name = Convert.ToString(dr["Language_Name"]),
        //                                   Language_Name_Native = Convert.ToString(dr["Language_Name_Native"]),
        //                                   Combined_Language_Name = Convert.ToString(dr["Combined_Language_Name"]),
        //                               });

        //                    }
        //                }
        //            }
        //        }
        //        return obj;
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogging.DALExceptionLogging(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw ex;
        //    }

        //}

    }
}