using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoterLookUpDAL.DataObjects
{
    public class Candidate_Info_Result
    {
        public int Internal_Id { get; set; }
        public string Election_Name { get; set; }
        public int Election_Id { get; set; }
        public string Election_Header { get; set; }
        public string Office { get; set; }
        public string Office_Header { get; set;  }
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
}
