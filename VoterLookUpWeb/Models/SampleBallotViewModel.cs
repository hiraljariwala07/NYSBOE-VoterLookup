using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VoterLookUp.Models
{
    public class SampleBallotViewModel
    {
        public int Internal_Id { get; set; }
        public string County_Code { get; set; }
        public string SampleBTBanner { get; set; }
        public string SampleBTMsg { get; set; }
        public string SampleBTLinkName { get; set; }
        public string SampleBTLink { get; set; }
        public string SampleBTFooterMsg { get; set; }
    }
}