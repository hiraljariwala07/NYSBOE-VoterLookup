using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VoterLookUp.Models
{

    public class CandidateInfoResultViewModel
    {
        public List<CandidateInfoViewModel> CandidateInfoList { get; set; }
        public List<ElectionViewModel> ElectionList { get; set; }
        public List<OfficeViewModel> OfficeCandidateInfoList { get; set; }
    }
    public class CandidateInfoViewModel
    {
        public int Internal_Id { get; set; }
        public string Election_Name { get; set; }
        public int Election_Id { get; set; }
        public string Election_Header { get; set; }
        public string Office { get; set; }
        public string Office_Header { get; set; }
        //public string Candidate_Name { get; set; }
        //public string Candidate_Party { get; set; }
        public string Display_Candidate_Name { get; set; }
        public string Display_Candidate_Party { get; set; }
        public string Ballot_Prop_Type_Desc { get; set; }
        public string Ballot_Prop_Desc { get; set; }
        public string Candidate_Display_Info { get; set; }
        public string County_Manual_Msg { get; set; }
        public int Candidate_Width { get; set; }
        public int Dash_Width { get; set; }
        public int Party_Width { get; set; }
    }
    public class ElectionViewModel
    {
        public int Election_Id { get; set; }
        public string Election_Name { get; set; }
       
        public string Election_Header { get; set; }
         
    }

    public class OfficeViewModel
    {
        public int Election_Id { get; set; }
        public string Office { get; set; }
        public string Office_Header { get; set; }

    }
}