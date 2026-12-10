using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VoterLookUp.Models
{
    public class ErrorViewModel
    {
        public string globalErrorMsg { get; set; }
    }

    public class ErrorConfigModel
    {
        public string ErrorConfigCode { get; set; }
        public string ErrorConfigValue { get; set; }
    }
}