using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VoterLookUp.VoterLookUpWCFService;

namespace VoterLookUp.Models
{

    public class BallotTrackingViewModel
    {
        public string Application_Msg { get; set; }
        public IList<BallotTrackingModel> BTInfoList { get; set; }
        public string No_Ballot_Msg { get; set; }
        //public IList<ApplicationModel> AppInfoList { get; set; }

       
    }
    public class BallotTrackingModel
    {
        public string County_Code { get; set; }         
        public string Election_Code { get; set; }
        public string Election_Date { get; set; }
        public string Election_Name { get; set; }
        public string Election_Display_Name { get; set; }
        //public string Application_Msg { get; set; }
        public string Ballot_Msg { get; set; }
        //public string No_Ballot_Msg { get; set; }
        public string Is_Collapsible { get; set; }
    }

    public class ApplicationModel
    {
        public string County_Code { get; set; }
        public string Application_Msg { get; set; }
        public string No_Ballot_Msg { get; set; }
    }

}