using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoterLookUpDAL.DataObjects
{

    public class PollingPlace_Result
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

}
