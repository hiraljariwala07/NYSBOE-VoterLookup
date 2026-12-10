using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoterLookUpDAL.DataObjects
{

    public class BallotTrackingViewResult
    {
        public string Application_Msg { get; set; }
        public IList<BT_Results> BTInfoList { get; set; }
        public string No_Ballot_Msg { get; set; }

        public IList<Application_Results> AppInfoList { get; set; }
      
    }

    public class BT_Results
    {
        public string County_Code { get; set; }
        //public int Voter_Internal_Id { get; set; }
        public string Election_Code { get; set; }
        public string Election_Date { get; set; }
        public string Election_Name { get; set; }
        public string Election_Display_Name { get; set; }
        //public string Application_Msg { get; set; }
        public string Ballot_Msg { get; set; }
        //public string No_Ballot_Msg { get; set; }
        public string Is_Collapsible { get; set; }
    }
    public class Application_Results
    {
        public string County_Code { get; set; }
        public string Application_Msg { get; set; }        
        public string No_Ballot_Msg { get; set; }
    }
}
