using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VoterLookUp.VoterLookUpWCFService;

namespace VoterLookUp.Models
{
    public static class GlobalConstantDB
    {
        public struct SystemParameter
        {
            public static int CountyBoardURL = 1010;
            public static int NYCInfoURL = 1014;
            public static int SCYTLMaxRecordCountPerTransaction = 1015;
            public static int SCYTLBallotSentReceivedEmail = 1016;
            public static int reCAPTCHASecretKey = 1017;
            public static int reCAPTCHASiteKey = 1018;
            public static int reCAPTCHAURL = 1019;
            public static int RensselaerPollSiteURL = 1020;
            public static int AlbanyPollSiteURL = 1020;
            public static int CompleteIPAddress = 1022;
            public static int ClientIPAddress = 1023;
            public static int EVBallotTrackingFlag = 1035;
            public static int EVBTOrgId = 1036;
            public static int EVBTEndpointURL = 1037;
            public static int EVBTClientId = 1038;
            public static int EVBTClientSecret = 1039;
            public static int EVBTrequestUri = 1040;
        }
        public struct SafeBox //Database table: Ballot_Activity_Type
        {
            public static string PassphraseKey = "YphJ@LvM8509ShSv#W[]";
            //public static string GoogleAPIKey = GetSafeBoxValue(PassphraseKey).ToString(); // cant use this in BigQuery 
            public static string GoogleAPIKey = "AIzaSyBoO8Ya6mv9090PkAFxtGloHyypvvDP4wY"; 


        }
        public struct ErrorConfig //Database table: Eror Config
        {
            public static string ErrorConfigCount =  getErrorConfigList().Where(x => x.ErrorConfigCode == "MaxattemptCount").FirstOrDefault().ErrorConfigValue;
            public static IList<string> ErrorMsgList = getErrorConfigList().Where(x => x.ErrorConfigCode.Contains("Error_Msg")).Select(x=> x.ErrorConfigValue).ToList();
            public static int ErrorStringLength = Convert.ToInt16(getErrorConfigList().Where(x => x.ErrorConfigCode.Contains("ErrorStringLength")).FirstOrDefault().ErrorConfigValue);
        }
        private static string GetSafeBoxValue(string PassphraseKey)
        {
            string objvalue = null;
            using (VoterLookUpServiceClient objWCF = new VoterLookUpServiceClient())
            {
                objvalue = objWCF.getSafeBoxList(PassphraseKey).ToString(); 
               
            }
            return objvalue;

        }
        private static IList<ErrorConfigModel> getErrorConfigList()
        {
            IList<ErrorConfigModel> objList = null;
             
                    VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
                    {
                        objList = obj.getErrorConfigList().Select(a => new ErrorConfigModel()
                        {
                            ErrorConfigCode = a.ErrorConfigCode,
                            ErrorConfigValue = a.ErrorConfigValue,


                        }).ToList();
                        return objList;
                    }               
              
        }

    }
}