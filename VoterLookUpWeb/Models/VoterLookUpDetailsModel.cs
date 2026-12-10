using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static VoterLookUp.Models.EnhancedVotingTokenModel;
using static VoterLookUp.Models.ScreenLabelText;

namespace VoterLookUp.Models
{

    public class SearchVoterResultViewModel
    {
        public IList<SearchVoterResultModel> VoterInfoList { get; set; }
        public PollingPlaceResultModel PollingPlaceInfo { get; set; }
        public IList<EVPollingPlaceResultModel> EarlyVotingPollingPlaceInfo { get; set; }    
        public IList<CandidateInfoResultViewModel> CandidateInfo { get; set; }        
        public string EVLstDate { get; set; }
        public string GoogleMapFlag { get; set; }
        public string PollingPlacemsg { get; set; }
        public string EVdateValid { get; set; }
        public DateTime Earlyvotinglastdate { get; set; }
        public string CandidateInfoFlag { get; set; }
        // Ballot Tracking Info 
        public BallotTrackingViewModel BallotTrackingInfo { get; set; }        
        public SampleBallotViewModel SampleBallotInfo { get; set; }
        // Enhanced Voting Ballot Tracking Details : 02/02/2026
        public VoterPassthroughResponse EVBTResponse { get; set; }  
        public string EVBallotTrackingFlag { get; set; }        
        public string EVBTOrgId { get; set; }
        public string EVBTEndpointURL { get; set; }
        public string EVBTClientId { get; set; }
        public string EVBTClientSecret { get; set; }
        public string EVBTrequestUri { get; set; }
        public string EVBTMsg { get; set; }
        public VoterDetailsLabel VoterDetailsLabel { get; set; }
        public string RequestSubmitLanguage { get; set; }

    }
    public class SearchVoterResultModel
    {
        public string CountyCode { get; set; }
        public int? internalid { get; set; }
        public string CountyName { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public string PoliticalParty { get; set; }
        public string MailingAddress { get; set; }
        public string Statusdecription { get; set; }
        public string VoterStatus { get; set; }
        public int? ElectionDistrict { get; set; }
        public int? SenateDistrict { get; set; }
        public int? CongressionalDistrict { get; set; }
        public string Ward { get; set; }
        public int? CountyLegislativeDistrict { get; set; }
        public int? AssemblyDistrict { get; set; }
        public string Town { get; set; }
        public string IDVerificationMsg { get; set; }
        public string BOEContactUrl { get; set; }
        public string StreetNum { get; set; }
        public string StreetName { get; set; }
        public int? PollingPlaceInternalId { get; set; }
        public string PollingPlaceMsg { get; set; }
        public string SearchOutcomeMsg { get; set; }
        public string EarlyVotingmsg { get; set; }
        public string NotificationMsg { get; set; }
        public string preRegvoterMsg { get; set; }
        public string voterMsg { get; set; }
        public string County_Voter_Id { get; set; }
    }
    public class PollingPlaceResultModel
    {
        public string PollingPlaceName { get; set; }
        public string FullPollingAddress { get; set; }
        public string CountyName { get; set; }
        public string PollingAddress { get; set; }
        public string PollingCityStateZip { get; set; }
        public string Zip { get; set; }
        public string PollingPlaceMsg { get; set; }
        public string LastUpdatedDate { get; set; }
        public string GoogleMaplink { get; set; }
        public string GetDirectionlink { get; set; }
        public string EarlyVotingmsg { get; set; }
        public string PollingPlaceComments { get; set; }

    }
    public class EVPollingPlaceResultModel
    {
        public int PollingPlaceId { get; set; }
        public string PollingPlaceName { get; set; }
        public string FullPollingAddress { get; set; }
        public string DropdownPollingPlaceName { get; set; }
        public string LastUpdatedDate { get; set; }
        public string CountyName { get; set; }
        public string PollingPlaceAddress { get; set; }
        public string PollingCityStateZip { get; set; }
        public string Comments { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public string Directionlink { get; set; }
        public string GoogleMapLink { get; set; }
        public string EarlyVotingLastDate { get; set; }
        public string Day1Time { get; set; }
        public string Day2Time { get; set; }
        public string Day3Time { get; set; }
        public string Day4Time { get; set; }
        public string Day5Time { get; set; }
        public string Day6Time { get; set; }
        public string Day7Time { get; set; }
        public string Day8Time { get; set; }
        public string Day9Time { get; set; }
        public string Day10Time { get; set; }
        public string EarlyVotingMsg { get; set; }
    }

    //public class EVRegularPollingPlaceResultModel
    //{
    //    public string PollingPlaceName { get; set; }
    //    public string FullPollingAddress { get; set; }
    //    public string CountyName { get; set; }
    //    public string PollingAddress { get; set; }
    //    public string PollingCityStateZip { get; set; }
    //    public string Zip { get; set; }
    //    public string PollingPlaceMsg { get; set; }
    //    public string LastUpdatedDate { get; set; }
    //    public string GoogleMaplink { get; set; }
    //    public string GetDirectionlink { get; set; }
    //    public string EarlyVotingmsg { get; set; }
    //    public int evppPollingPlaceId { get; set; }
    //    public string evppPollingPlaceName { get; set; }
    //    public string evppFullPollingAddress { get; set; }
    //    public string evppLastUpdatedDate { get; set; }
    //    public string evppCountyName { get; set; }
    //    public string evppPollingPlaceAddress { get; set; }
    //    public string evppPollingCityStateZip { get; set; }
    //    public string evppComments { get; set; }
    //    public string evppCity { get; set; }
    //    public string evppZip { get; set; }
    //    public string evppDirectionlink { get; set; }
    //    public string evppGoogleMapLink { get; set; }
    //    public string evppDay1Time { get; set; }
    //    public string evppDay2Time { get; set; }
    //    public string evppDay3Time { get; set; }
    //    public string evppDay4Time { get; set; }
    //    public string evppDay5Time { get; set; }
    //    public string evppDay6Time { get; set; }
    //    public string evppDay7Time { get; set; }
    //    public string evppDay8Time { get; set; }
    //    public string evppDay9Time { get; set; }
    //    public string evppDay10Time { get; set; }
    //}
}