using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace VoterLookUpWCF
{
    [DataContract]
    public class CountyCodesDataContract
    {
        [DataMember]
        public string CountyCode { get; set; }
        [DataMember]
        public string CountyName { get; set; }
    }
    [DataContract]
    public class VoterSearchDataContract
    {
        [DataMember]
        public string CountyCode { get; set; }
        [DataMember]
        public int? internalid { get; set; }
        [DataMember]
        public string CountyName { get; set; }
        [DataMember]
        public string FullName { get; set; }
        [DataMember]
        public string Address { get; set; }
        [DataMember]
        public string PoliticalParty { get; set; }
        [DataMember]
        public string MailingAddress { get; set; }
        [DataMember]
        public string Statusdecription { get; set; }
        [DataMember]
        public string VoterStatus { get; set; }       
        [DataMember] public int? ElectionDistrict { get; set; }
        [DataMember] public int? SenateDistrict { get; set; }

        [DataMember] public int? CongressionalDistrict { get; set; }
        [DataMember] public string Ward { get; set; }
        [DataMember] public int? CountyLegislativeDistrict { get; set; }
        [DataMember] public int? AssemblyDistrict { get; set; }
        [DataMember] public string Town { get; set; }
        [DataMember] public string IDVerificationMsg { get; set; }
        [DataMember] public string BOEContactUrl { get; set; }
        [DataMember] public string StreetNum { get; set; }
        [DataMember] public string StreetName { get; set; }
        [DataMember] public int? PollingPlaceInternalId { get; set; }
        [DataMember] public string PollingPlaceMsg { get; set; }
        [DataMember] public string SearchOutcomeMsg { get; set; }
        [DataMember] public string EarlyVotingmsg { get; set; }
        [DataMember] public string NotificationMsg { get; set; }
        [DataMember]public string preRegvoterMsg { get; set; }
        [DataMember] public string voterMsg { get; set; }
        [DataMember] public string County_Voter_Id { get; set; }
    }
    [DataContract]
    public class PollinPlaceDataContract
    {
        [DataMember] public string PollingPlaceName { get; set; }
        [DataMember] public string FullPollingAddress { get; set; }
        [DataMember] public string CountyName { get; set; }
        [DataMember] public string PollingAddress { get; set; }
        [DataMember] public string PollingCityStateZip { get; set; }
        [DataMember] public string Zip { get; set; }
        [DataMember] public string PollingPlaceMsg { get; set; }
        [DataMember] public string LastUpdatedDate { get; set; }
        [DataMember] public string GoogleMaplink { get; set; }
        [DataMember] public string GetDirectionlink { get; set; }
        [DataMember] public string EarlyVotingmsg { get; set; }
        [DataMember] public string PollingPlaceComments { get; set; }
    }

    [DataContract]
    public class SystemParameterDataContract
    {
        [DataMember] public int ParameterId { get; set; }
        [DataMember] public string ParameterName { get; set; }
        [DataMember] public string ParameterValue { get; set; }
        [DataMember] public bool Isdeleted { get; set; }
    }
    [DataContract]
    public class EVPollingPlaceDataContract
    {
        [DataMember] public int PollingPlaceId { get; set; }
        [DataMember] public string PollingPlaceName { get; set; }
        [DataMember] public string FullPollingAddress { get; set; }
        [DataMember] public string LastUpdatedDate { get; set; }
        [DataMember] public string CountyName { get; set; }
        [DataMember] public string PollingPlaceAddress { get; set; }
        [DataMember] public string PollingCityStateZip { get; set; }
        [DataMember] public string Comments { get; set; }
        [DataMember] public string City { get; set; }
        [DataMember] public string Zip { get; set; }
        [DataMember] public string Directionlink { get; set; }
        [DataMember] public string GoogleMapLink { get; set; }
        [DataMember] public string EarlyVotingLastDate { get; set; }
        [DataMember] public string DropdownPollingPlaceName { get; set; }
        [DataMember] public string Day1Time { get; set; }
        [DataMember] public string Day2Time { get; set; }
        [DataMember] public string Day3Time { get; set; }
        [DataMember] public string Day4Time { get; set; }
        [DataMember] public string Day5Time { get; set; }
        [DataMember] public string Day6Time { get; set; }
        [DataMember] public string Day7Time { get; set; }
        [DataMember] public string Day8Time { get; set; }
        [DataMember] public string Day9Time { get; set; }
        [DataMember] public string Day10Time { get; set; }
        [DataMember] public string EarlyVotingMsg { get; set; }
    }
    [DataContract]
    public class EVRegularPPDataContract
    {
        [DataMember] public string PollingPlaceName { get; set; }
        [DataMember] public string FullPollingAddress { get; set; }
        [DataMember] public string CountyName { get; set; }
        [DataMember] public string PollingAddress { get; set; }
        [DataMember] public string PollingCityStateZip { get; set; }
        [DataMember] public string Zip { get; set; }
        [DataMember] public string PollingPlaceMsg { get; set; }
        [DataMember] public string LastUpdatedDate { get; set; }
        [DataMember] public string GoogleMaplink { get; set; }
        [DataMember] public string GetDirectionlink { get; set; }
        [DataMember] public string EarlyVotingmsg { get; set; }
   
        [DataMember] public int evppPollingPlaceId { get; set; }
        [DataMember] public string evppPollingPlaceName { get; set; }
        [DataMember] public string evppFullPollingAddress { get; set; }
        [DataMember] public string evppLastUpdatedDate { get; set; }
        [DataMember] public string evppCountyName { get; set; }
        [DataMember] public string evppPollingPlaceAddress { get; set; }
        [DataMember] public string evppPollingCityStateZip { get; set; }
        [DataMember] public string evppComments { get; set; }
        [DataMember] public string evppCity { get; set; }
        [DataMember] public string evppZip { get; set; }
        [DataMember] public string evppDirectionlink { get; set; }
        [DataMember] public string evppGoogleMapLink { get; set; }
        [DataMember] public string evppDay1Time { get; set; }
        [DataMember] public string evppDay2Time { get; set; }
        [DataMember] public string evppDay3Time { get; set; }
        [DataMember] public string evppDay4Time { get; set; }
        [DataMember] public string evppDay5Time { get; set; }
        [DataMember] public string evppDay6Time { get; set; }
        [DataMember] public string evppDay7Time { get; set; }
        [DataMember] public string evppDay8Time { get; set; }
        [DataMember] public string evppDay9Time { get; set; }
        [DataMember] public string evppDay10Time { get; set; }
        [DataMember] public string evppEarlyVotingMsg { get; set; }
    }

    [DataContract]
    public class ExceptionDataContract
    {
        [DataMember] public Exception ex { get; set; }
        [DataMember] public string methodname { get; set; }
    }
    [DataContract]
    public class ErrorConfigDataContract
    {

        [DataMember] public string ErrorConfigCode { get; set; }
        [DataMember] public string ErrorConfigValue { get; set; }
         
    }
    [DataContract]
    public class UserMessageDataContract
    {
        [DataMember] public string UserMessageCode { get; set; }
        [DataMember] public string UserMessageValue { get; set; }
        [DataMember] public string LanguageCode { get; set; }
    }
    // Candidate Info 
    [DataContract]
    public class CandidateInfoDataContract
    {
        [DataMember] public int InternalId { get; set; }
        [DataMember] public string ElectionName { get; set; }
        [DataMember] public int ElectionId { get; set; }
        [DataMember] public string ElectionHeader { get; set; }
        [DataMember] public string Office { get; set; }
        [DataMember] public string OfficeHeader { get; set; }       
        [DataMember] public string DisplayCandidateName { get; set; }
        [DataMember] public string DisplayCandidateParty { get; set; }
        [DataMember] public string BallotPropTypeDesc { get; set; }
        [DataMember] public string BallotPropDesc { get; set; }
        [DataMember] public string CandidateDisplayInfo { get; set; }
        [DataMember] public string CountyManualMsg { get; set; }
        [DataMember] public int CandidateWidth { get; set; }
        [DataMember] public int DashWidth { get; set; }
        [DataMember] public int PartyWidth { get; set; }
    }
    //Ballot Tracking 
    [DataContract]
    public class BTDataContract
    {
        [DataMember] public string CountyCode { get; set; }
        //[DataMember] public string CountyName { get; set; }
        //[DataMember] public string VoterInternalId { get; set; }
        [DataMember] public string ElectionCode { get; set; }
        [DataMember] public string ElectionDate { get; set; }
        [DataMember] public string ElectionName { get; set; }
        [DataMember] public string ElectionDisplayName { get; set; }
        //[DataMember] public string ApplicationMsg { get; set; }
        //[DataMember] public string NoBallotMsg { get; set; }
        [DataMember] public string BallotMsg { get; set; }
        [DataMember] public string IsCollapsible { get; set; }
    }
    [DataContract]
    public class BallotTrackingViewDataContract
    {
        //[DataMember] public string ApplicationMsg { get; set; }
        //[DataMember] public string NoBallotMsg { get; set; }
        [DataMember] public IList<ApplicationDataContract> AppInfoSvList { get; set; }
        [DataMember] public IList<BTDataContract> BTInfoSvList { get; set; }
         
    }
    [DataContract]
    public class ApplicationDataContract
    {
        [DataMember] public string CountyCode { get; set; }
        [DataMember] public string ApplicationMsg { get; set; }
        [DataMember] public string NoBallotMsg { get; set; }
    }
    [DataContract]
    public class SampleBallotDataContract
    {
        [DataMember] public int Internal_Id { get; set; }
        [DataMember] public string County_Code { get; set; }
        [DataMember] public string SampleBTBanner { get; set; }
        [DataMember] public string SampleBTMsg { get; set; }
        [DataMember] public string SampleBTLinkName{ get; set; }
        [DataMember] public string SampleBTLink { get; set; }
        [DataMember] public string SampleBTFooterMsg { get; set; }
    }

    [DataContract]
    //ScreenLabelResultDataContract
    public class ScreenLabelResultDataContract
    {
        [DataMember] public string ScreenName { get; set; }
        [DataMember] public string FieldName { get; set; }
        [DataMember] public string LanguageCode { get; set; }
        [DataMember] public string LabelText { get; set; }

    }
    [DataContract]
    public class LanguageDataContract
    {
        [DataMember] public string LanguageCode { get; set; }
        [DataMember] public string LanguageName { get; set; }
        [DataMember] public string LanguageNameNative { get; set; }
        [DataMember] public string CombinedLanguageName { get; set; }
    }

}