using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;


namespace VoterLookUpWCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IVoterLookUpService" in both code and config file together.
    [ServiceContract]
    public interface IVoterLookUpService
    {
        
        [OperationContract]
        IList<VoterSearchDataContract> getVoterDetails(int? internalid, string firstName, string lastname, DateTime dob, string countyCode, string zipcode, string RequestedLangCode);
        [OperationContract]
        IList<CountyCodesDataContract> getCountyCodes();
        [OperationContract]
        IEnumerable<PollinPlaceDataContract> getPollingPlace(int? internalId,string CountyCode, string PassphraseKey, string GoogleAPIKeyToken, string RequestedLangCode);

        [OperationContract]
        void exceptionMapping(Exception ex, string methodname);

        //[OperationContract]
        //void CreateErrorLogging(string ExceptionMsg, string ExceptionURL, string ExceptionSource, string StackTrace);
        [OperationContract]
        void createErrorLog(string ExceptionMsg, string ExceptionURL, string ExceptionSource, string StackTrace, string ApplicationName, string UserData, string CompleteIPAddress, string ClientIPAddress);
        [OperationContract]
        IEnumerable<SystemParameterDataContract> getSystemParameterList();
        [OperationContract]
        IEnumerable<EVPollingPlaceDataContract> getEarlyVotingPollingPlace(int? internalid,string CountyCode, string PassphraseKey, string GoogleAPIKeyToken, string RequestedLangCode);

        [OperationContract]
        IEnumerable<EVRegularPPDataContract> getPollingPlaceDetail(int? internalid, string CountyCode, string PassphraseKey, string GoogleAPIKeyToken, string RequestedLangCode);
        [OperationContract]
        IEnumerable<UserMessageDataContract> getUserMessageList();
        [OperationContract]
        string getSafeBoxList(string Passphrase);

        [OperationContract]
        IEnumerable<CandidateInfoDataContract> getCandidateInfoList(int internalid, string countycode);
        [OperationContract]
        IEnumerable<ErrorConfigDataContract> getErrorConfigList();    

        //[OperationContract]
        //IEnumerable<BTDataContract> getBTDetails(int internalid, string countycode);
        [OperationContract]
        BallotTrackingViewDataContract getBTByVoter(int InternalId, string CountyCode, string RequestedLangCode);

        [OperationContract]
        SampleBallotDataContract getSampleBallotByVoter(int InternalId, string CountyCode, string RequestedLangCode);

        [OperationContract]
        string getEnhancedVotingToken();
        [OperationContract]
        void createEVToken(string EVToken, int URLExpirationIn);

        [OperationContract]
        IEnumerable<ScreenLabelResultDataContract> GetScreenLabelTextList();
        [OperationContract]
        IEnumerable<LanguageDataContract> GetLanguageList();

    }   


}

