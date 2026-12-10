using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoterLookUpDAL.DataObjects
{


    public class VoterSearch_Result
    {
        public string CountyCode { get; set; }
        public int Internalid { get; set; }
        public string CountyName { get; set; }      
        public string Name { get; set; }
        public string Name1 { get; set; }
        public string Statusdecription { get; set; }
        public string RegisteredAddress { get; set; }
        public string RegisteredAddressState { get; set; }
        public string Address { get; set; }
        public string RegisteredCityZip { get; set; }
        public string MailingAddr { get; set; }
        public string PoliticalParty { get; set; }
        public Nullable<int> RegPrecinctCode { get; set; }
        public Nullable<int> RegLegislativeDistrict { get; set; }
        public Nullable<int> RegCongressionalDistrict { get; set; }
        public string RegTownCity { get; set; }
        public string RegWardDistrict { get; set; }
        public Nullable<int> RegSenateDistrict { get; set; }
        public Nullable<int> RegAssemblyDistrict { get; set; }
        public string OtherIDProvided { get; set; }
        public string IDMet { get; set; }
        public string IDVerificationMsg { get; set; }
        public string BOEContactUrl { get; set; }
        public string StreetNum { get; set; }
        public string StreetName { get; set; }
        public int Polling_Place_Internal_Id { get; set; }
        public string Polling_Place_Msg { get; set; }
        public string Search_Outcome_Msg { get; set; }
        public string Early_Voting_msg { get; set; }
        public string Notification_Msg { get; set; }
        public string pre_Reg_voter_Msg { get; set; }
        public string voter_Msg { get; set; }
        public string County_Voter_Id { get; set; }

    }

}
