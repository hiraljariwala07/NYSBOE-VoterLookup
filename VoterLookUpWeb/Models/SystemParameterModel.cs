using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VoterLookUp.Models
{
    public class SystemParameterModel
    {
        public int ParameterId { get; set; }
        public string ParameterName { get; set; }
        public string ParameterValue { get; set; }
        public bool Isdeleted { get; set; }
        public string sitekey { get; set; }
        public string secretKey { get; set; }
        public string apiURL { get; set; }
        public string reCaptchaflag { get; set; }
        public string ValidreCaptcha { get; set; }
        public string JTokenstring { get; set; } // 12/16/2025 
       
    }

}