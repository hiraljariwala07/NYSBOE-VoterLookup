using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Web.Hosting;
using VoterLookUpDAL.Repository;

namespace VoterLookUpWCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "VoterLookUpService" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select VoterLookUpService.svc or VoterLookUpService.svc.cs at the Solution Explorer and start debugging.
    public class VoterLookUpService : IVoterLookUpService 
    {
         
        public IList<CountyCodesDataContract> getCountyCodes()
        {
            try
            {
                VoterLookUpDAL.Repository.VoterRepository Voterlook = new VoterLookUpDAL.Repository.VoterRepository();
                IList<CountyCodesDataContract> objCountyList = Voterlook.getCountyCodes().Select(a => new CountyCodesDataContract()
                {
                    CountyCode = a.County_Code,
                    CountyName = a.County_Name,
                }).ToList();
                 
                return objCountyList;
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }
        }
        public IList<VoterSearchDataContract> getVoterDetails(int? internalid, string firstName, string lastname, DateTime dob,  string countyCode, string zipcode, string RequestedLangCode)
        {             
            try
            {
                VoterLookUpDAL.Repository.VoterRepository Voterlook = new VoterLookUpDAL.Repository.VoterRepository();
                IList<VoterSearchDataContract> objVoterDetails = Voterlook.getVoterDetails(internalid, firstName, lastname, dob, countyCode, zipcode, RequestedLangCode).Select(a => new VoterSearchDataContract()
                {
                    FullName = a.Name,
                    Address = a.RegisteredAddress,
                    CountyName = a.CountyName,
                    CountyCode = a.CountyCode,
                    Statusdecription = a.Statusdecription,
                    PoliticalParty = a.PoliticalParty,
                    ElectionDistrict = a.RegPrecinctCode,
                    SenateDistrict = a.RegSenateDistrict,
                    CongressionalDistrict = a.RegCongressionalDistrict,
                    Ward = a.RegWardDistrict,
                    CountyLegislativeDistrict = a.RegLegislativeDistrict,
                    AssemblyDistrict = a.RegAssemblyDistrict,
                    Town = a.RegTownCity,
                    internalid = a.Internalid,
                    IDVerificationMsg = a.IDVerificationMsg,
                    BOEContactUrl = a.BOEContactUrl,
                    StreetNum = a.StreetNum,
                    StreetName = a.StreetName,
                    PollingPlaceInternalId = a.Polling_Place_Internal_Id,
                    PollingPlaceMsg = a.Polling_Place_Msg,
                    SearchOutcomeMsg = a.Search_Outcome_Msg,
                    EarlyVotingmsg = a.Early_Voting_msg,
                    NotificationMsg = a.Notification_Msg,
                    preRegvoterMsg = a.pre_Reg_voter_Msg,
                    voterMsg = a.voter_Msg,
                    County_Voter_Id = a.County_Voter_Id,

                }).ToList();
                return objVoterDetails;
             
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }
        }
        public IEnumerable<PollinPlaceDataContract> getPollingPlace(int? internalId, string CountyCode, string PassphraseKey, string GoogleAPIKeyToken, string RequestedLangCode)
        {
            try
            {
                VoterLookUpDAL.Repository.VoterRepository objPollingPlace = new VoterLookUpDAL.Repository.VoterRepository();
                IEnumerable<PollinPlaceDataContract> objPollingplaceInfo = objPollingPlace.getPollingPlace(internalId,CountyCode, PassphraseKey, GoogleAPIKeyToken, RequestedLangCode).Select(a => new PollinPlaceDataContract()
                {
                    PollingPlaceName = a.PollingPlaceName,
                    FullPollingAddress = a.FullPollingAddress,
                    CountyName = a.CountyName,
                    PollingAddress = a.PollingAddress,
                    PollingCityStateZip = a.PollingCityStateZip,
                    Zip = a.Zip,
                    PollingPlaceMsg = a.PollingPlaceMsg,
                    LastUpdatedDate = a.LastUpdatedDate,
                    GoogleMaplink = a.GoogleMaplink,
                    GetDirectionlink = a.GetDirectionlink,
                    EarlyVotingmsg = a.EarlyVotingmsg,
                    PollingPlaceComments = a.PollingPlaceComments,
                });
                return objPollingplaceInfo;
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }
        }
       
        public IEnumerable<SystemParameterDataContract> getSystemParameterList()
        {
            try
            { 
                VoterLookUpDAL.Repository.SystemParameterRepository obj = new VoterLookUpDAL.Repository.SystemParameterRepository();
                IEnumerable<SystemParameterDataContract> objsystemparaInfo = obj.getSystemParameterList().Select(a => new SystemParameterDataContract()
                {
                    ParameterId = a.Parameter_Id,
                    ParameterName = a.Parameter_Name,
                    ParameterValue = a.Parameter_Value,
                    Isdeleted = a.Is_deleted,
                
                });
                return objsystemparaInfo;
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }
        }
        public IEnumerable<EVPollingPlaceDataContract> getEarlyVotingPollingPlace(int? internalid,string CountyCode, string PassphraseKey, string GoogleAPIKeyToken, string RequestedLangCode)
        {
            try
            {
                VoterLookUpDAL.Repository.VoterRepository objEVPollingPlace = new VoterLookUpDAL.Repository.VoterRepository();
                IEnumerable<EVPollingPlaceDataContract> objEVPollingplaceInfo = objEVPollingPlace.getEarlyVotingPollingPlace(internalid, CountyCode, PassphraseKey, GoogleAPIKeyToken, RequestedLangCode).Select(a => new EVPollingPlaceDataContract()
                {
                    PollingPlaceId = a.Polling_Place_Id,
                    PollingPlaceName = a.Polling_Place_Name,
                    FullPollingAddress = a.Full_Polling_Address,
                    LastUpdatedDate = a.Last_Updated_Date,
                    CountyName = a.County_Name,
                    PollingPlaceAddress = a.Polling_Place_Address,
                    PollingCityStateZip = a.Polling_City_State_Zip,
                    Comments = a.Comments,
                    City = a.City,
                    Zip = a.Zip,
                    Directionlink = a.Direction_link,
                    GoogleMapLink = a.Google_Map_Link,
                    EarlyVotingLastDate = a.Early_Voting_Last_Date,
                    DropdownPollingPlaceName = a.Dropdown_Polling_Place_Name,
                    Day1Time = a.Day1_Time,
                    Day2Time = a.Day2_Time,
                    Day3Time = a.Day3_Time,
                    Day4Time = a.Day4_Time,
                    Day5Time = a.Day5_Time,
                    Day6Time = a.Day6_Time,
                    Day7Time = a.Day7_Time,
                    Day8Time = a.Day8_Time,
                    Day9Time = a.Day9_Time,
                    Day10Time = a.Day10_Time,
                    EarlyVotingMsg = a.Early_Voting_Msg
                });
                return objEVPollingplaceInfo;
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }
        }
        public IEnumerable<EVRegularPPDataContract> getPollingPlaceDetail(int? internalid, string CountyCode, string PassphraseKey, string GoogleAPIKeyToken, string RequestedLangCode)
        {
            try
            {
                VoterLookUpDAL.Repository.VoterRepository objPollingPlace = new VoterLookUpDAL.Repository.VoterRepository();

                // Early voting Data
                IEnumerable<EVRegularPPDataContract> evppobj = objPollingPlace.getEarlyVotingPollingPlace(internalid,CountyCode, PassphraseKey, GoogleAPIKeyToken,RequestedLangCode).Select(a => new EVRegularPPDataContract()
                {
                    evppPollingPlaceId = a.Polling_Place_Id,
                    evppPollingPlaceName = a.Polling_Place_Name,
                    evppFullPollingAddress = a.Full_Polling_Address,
                    evppLastUpdatedDate = a.Last_Updated_Date,
                    evppCountyName = a.County_Name,
                    evppPollingPlaceAddress = a.Polling_Place_Address,
                    evppPollingCityStateZip = a.Polling_City_State_Zip,
                    evppComments = a.Comments,
                    evppCity = a.City,
                    evppZip = a.Zip,
                    evppDirectionlink = a.Direction_link,
                    evppGoogleMapLink = a.Google_Map_Link,
                    evppDay1Time = a.Day1_Time,
                    evppDay2Time = a.Day2_Time,
                    evppDay3Time = a.Day3_Time,
                    evppDay4Time = a.Day4_Time,
                    evppDay5Time = a.Day5_Time,
                    evppDay6Time = a.Day6_Time,
                    evppDay7Time = a.Day7_Time,
                    evppDay8Time = a.Day8_Time,
                    evppDay9Time = a.Day9_Time,
                    evppDay10Time = a.Day10_Time,
                    evppEarlyVotingMsg = a.Early_Voting_Msg
                });

                //Regular Polling Place 
                IEnumerable<EVRegularPPDataContract> objPollingplace = objPollingPlace.getPollingPlace(internalid,CountyCode, PassphraseKey, GoogleAPIKeyToken, RequestedLangCode).Select(a => new EVRegularPPDataContract()
                {
                    PollingPlaceName = a.PollingPlaceName,
                    FullPollingAddress = a.FullPollingAddress,
                    CountyName = a.CountyName,
                    PollingAddress = a.PollingAddress,
                    PollingCityStateZip = a.PollingCityStateZip,
                    Zip = a.Zip,
                    PollingPlaceMsg = a.PollingPlaceMsg,
                    LastUpdatedDate = a.LastUpdatedDate,
                    GoogleMaplink = a.GoogleMaplink,
                    GetDirectionlink = a.GetDirectionlink,
                    EarlyVotingmsg = a.EarlyVotingmsg
                });

                return evppobj.Concat(objPollingplace).ToList();
            }
            catch (Exception ex)
            {
               exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }
        }

        #region Error
        public void exceptionMapping(Exception ex,string methodname) // Only call from WCF 
        {             
            string Machine_Name = Environment.MachineName;
            // check 1 : Error is not in DAL Layer 
            if (!(ex.Source.ToString().Contains("Sql"))) // not in DAL Error
            {
                createErrorLog(ex.Message, System.Web.HttpContext.Current.Request.Path, methodname, ex.StackTrace, "VoterLookup", null, null, null);

            }
            // check 2 : Error is in Service Layer 
            //Below If condition: Not in SQL or Service Layers
            if (!(ex.Source.ToString().Contains("Sql")) && !(System.Web.HttpContext.Current.Request.Path.Contains(".svc"))) 
            {
                createErrorLog(ex.Message, System.Web.HttpContext.Current.Request.Path, methodname, ex.StackTrace, "VoterLookup", null, null, null);
            }
        }
      
        //Created on 05/21/2021 
        public void createErrorLog(string ExceptionMsg, string ExceptionURL, string ExceptionSource, string StackTrace, string ApplicationName, string UserData, string CompleteIPAddress, string ClientIPAddress)
        {
            VoterLookUpDAL.Repository.ErrorLogging exception = new VoterLookUpDAL.Repository.ErrorLogging();
            exception.CreateErrorLogging(ExceptionMsg, ExceptionURL, ExceptionSource, StackTrace, ApplicationName, UserData, CompleteIPAddress, ClientIPAddress);
        }
        #endregion

        #region User Message
        public IEnumerable<UserMessageDataContract> getUserMessageList()
        {
            try
            {
                VoterLookUpDAL.Repository.UserMessageRepository obj = new VoterLookUpDAL.Repository.UserMessageRepository();
                IEnumerable<UserMessageDataContract> objInfo = obj.getUserMessageList().Select(a => new UserMessageDataContract()
                {
                    UserMessageCode = a.User_Message_Code,
                    UserMessageValue = a.User_Message_Value,
                    LanguageCode = a.Language_Code


                });
                return objInfo;
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }
        }
        #endregion

        public string getSafeBoxList(string Passphrase)
        {
            try
            {
                string objresult;

                VoterLookUpDAL.Repository.SafeBoxRepository objsafeBox = new VoterLookUpDAL.Repository.SafeBoxRepository();
                objresult = objsafeBox.getSafeBoxList(Passphrase);
                return objresult;
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }
            
        }
        public IEnumerable<CandidateInfoDataContract> getCandidateInfoList(int internalid, string countycode)
        {
            try
            {
                VoterLookUpDAL.Repository.CandidateRepository obj = new VoterLookUpDAL.Repository.CandidateRepository();
                IEnumerable<CandidateInfoDataContract> objInfo = obj.getCandidateInfoList(internalid, countycode).Select(a => new CandidateInfoDataContract()
                {
                    InternalId = a.Internal_Id,
                    ElectionName = a.Election_Name,
                    ElectionId = a.Election_Id,
                    ElectionHeader = a.Election_Header,
                    Office = a.Office,
                    OfficeHeader = a.Office_Header,
                    //CandidateName = a.Candidate_Name,
                    //CandidateParty = a.Candidate_Party,
                    DisplayCandidateName = a.Display_Candidate_Name,
                    DisplayCandidateParty = a.Display_Candidate_Party,
                    BallotPropTypeDesc = a.Ballot_Prop_Type_Desc,
                    BallotPropDesc = a.Ballot_Prop_Desc,
                    CandidateDisplayInfo = a.Candidate_Display_Info,
                    CountyManualMsg = a.County_Manual_Msg,
                    CandidateWidth = a.Candidate_Width,
                    DashWidth = a.Dash_Width,
                    PartyWidth = a.Party_Width


                });
                return objInfo;
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }
        }
        public IEnumerable<ErrorConfigDataContract> getErrorConfigList()
        {
            try
            {
                VoterLookUpDAL.Repository.ErrorLogging obj = new VoterLookUpDAL.Repository.ErrorLogging();
                IEnumerable<ErrorConfigDataContract> objInfo = obj.getErrorConfigList().Select(a => new ErrorConfigDataContract()
                {
                    ErrorConfigCode = a.Error_Config_Code,
                    ErrorConfigValue = a.Error_Config_Value,

                });
                return objInfo;
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }
        }
        #region Ballot Tracking      
       
        public BallotTrackingViewDataContract getBTByVoter(int InternalId, string CountyCode, string RequestedLangCode)
        {
            BallotTrackingViewDataContract objBTnull = null;
            try
            {                
                BallotTrackingViewDataContract objBTDetails = new BallotTrackingViewDataContract();                 
                VoterLookUpDAL.Repository.BallotTrackingRepository objBTDAL = new VoterLookUpDAL.Repository.BallotTrackingRepository();

                var objBTList = objBTDAL.getBTByVoter(InternalId, CountyCode, RequestedLangCode);
                objBTDetails.BTInfoSvList = objBTList.BTInfoList.Select(a => new BTDataContract()
                {
                    CountyCode = a.County_Code,
                    ElectionCode = a.Election_Code,
                    ElectionDate = a.Election_Date,
                    ElectionName = a.Election_Name,
                    ElectionDisplayName = a.Election_Display_Name,
                    BallotMsg = a.Ballot_Msg,
                    IsCollapsible = a.Is_Collapsible,

                }).ToList();

                objBTDetails.AppInfoSvList = objBTList.AppInfoList.Select(a => new ApplicationDataContract()
                {
                    CountyCode = a.County_Code,                     
                    ApplicationMsg = a.Application_Msg,                     
                    NoBallotMsg = a.No_Ballot_Msg,                    

                }).ToList();

                return objBTDetails;

            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                //throw ex;
            }
            return objBTnull;
        }
        #endregion

        #region Sample Ballot
        public SampleBallotDataContract getSampleBallotByVoter(int InternalId, string CountyCode, string RequestedLangCode)
        {
            SampleBallotDataContract objSampleBT = new SampleBallotDataContract();
            try
            {               
                VoterLookUpDAL.Repository.SampleBallotRepository objSampleBTDAL = new VoterLookUpDAL.Repository.SampleBallotRepository();
                var objSampleBTList = objSampleBTDAL.getSampleBallotByVoter(InternalId, CountyCode, RequestedLangCode);
                if (objSampleBTList.SampleBTBanner == null)
                {
                    objSampleBT = null;
                }
                else
                {
                    objSampleBT.County_Code = objSampleBTList.County_Code;
                    objSampleBT.Internal_Id = objSampleBTList.Internal_Id;
                    objSampleBT.SampleBTBanner = objSampleBTList.SampleBTBanner;
                    objSampleBT.SampleBTMsg = objSampleBTList.SampleBTMsg;
                    objSampleBT.SampleBTLinkName = objSampleBTList.SampleBTLinkName;
                    objSampleBT.SampleBTLink = objSampleBTList.SampleBTLink;
                    objSampleBT.SampleBTFooterMsg = objSampleBTList.SampleBTFooterMsg;
                }
                
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
            }
            return objSampleBT;
        }
        #endregion

        #region Enhanced Voting Token 
        public string getEnhancedVotingToken()
        {
            try
            {
                string objresult;

                VoterLookUpDAL.Repository.EnhancedVotingRepository obj  = new VoterLookUpDAL.Repository.EnhancedVotingRepository();
                objresult = obj.getEnhancedVotingToken();
                return objresult;
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }

        }
        public void createEVToken(string EVToken, int URLExpirationIn) // Only call from WCF 
        {
            try
            {                
                VoterLookUpDAL.Repository.EnhancedVotingRepository obj  = new VoterLookUpDAL.Repository.EnhancedVotingRepository();
                obj.createEVToken(EVToken, URLExpirationIn);
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }

        }
        #endregion

        public IEnumerable<ScreenLabelResultDataContract> GetScreenLabelTextList()
        {
            ScreenLabelRepository objDAL = new ScreenLabelRepository();

            IEnumerable<ScreenLabelResultDataContract> objScreenLabelResult = objDAL.GetScreenLabelTextList().Select(a => new ScreenLabelResultDataContract ()
            {
                ScreenName = a.Screen_Name,
                FieldName = a.Field_Name,
                LanguageCode = a.Language_Code,
                LabelText = a.Label_Text
            });

            return objScreenLabelResult;
        }

        public IEnumerable<LanguageDataContract> GetLanguageList()
        {
            try
            {
                VoterLookUpDAL.Repository.VoterRepository obj = new VoterLookUpDAL.Repository.VoterRepository();
               
                IList<LanguageDataContract> objList = new List<LanguageDataContract>();
                LanguageDataContract objListData;
                var objResult = obj.GetLanguageList().ToList();
                foreach (var item in objResult)
                {
                    objListData = new LanguageDataContract();
                    objListData.LanguageCode = item.Language_Code;
                    objListData.LanguageName = item.Language_Name;
                    objListData.LanguageNameNative = item.Language_Name_Native;
                    objListData.CombinedLanguageName = item.Combined_Language_Name;
                    objList.Add(objListData);
                }
                return objList;
            }
            catch (Exception ex)
            {
                exceptionMapping(ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw ex;
            }
        }
    }
}
