using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using static VoterLookUp.Models.DataAnnotationValidationModel;
using static VoterLookUp.Models.ScreenLabelText;

namespace VoterLookUp.Models
{
    public class VoterLookupModel 
    {


        public VoterSearchLabel VoterSearchLabel { get; set; }

        //[Required(ErrorMessage = "Error: Last Name is required")]
        [Required]
        [StringLength(50, ErrorMessage = "Error: Last name cannot exceed 50 character")]
        [Display(Name = "Last Name")]
        //[RegularExpression(@"^[a-zA-Z'_]*$", ErrorMessage = "Invalid Last Name")] // Venkat
        [RegularExpression(@"^([a-zA-Z0-9 \.\&\'\-]+)$", ErrorMessage = "Error: Invalid Last Name")]
        public string Lastname { get; set; }

        [Required(ErrorMessage = "Error: First Name is required")]
        [Display(Name = "First Name")]
        [StringLength(50, ErrorMessage = "Error: First name cannot exceed 50 character")]
        //[RegularExpression(@"^[a-zA-Z'_]*$", ErrorMessage = "Invalid First Name")]//Venkat
        [RegularExpression(@"^([a-zA-Z0-9 \.\&\'\-]+)$", ErrorMessage = "Error: Invalid First Name")]
        public string Firstname { get; set; }

        [Required(ErrorMessage = "Error: Date of Birth is required")]
        [DisplayName("Date Of Birth")]        
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        //[RegularExpression(@"((0[1-9]|1[0-2])\/((0|1)[0-9]|2[0-9]|3[0-1])\/((19|20)\d\d))$", ErrorMessage = "Invalid date format.")]
        [RegularExpression(@"((0[13578]|1[02])[\/.](0[1-9]|[12][0-9]|3[01])[\/.](18|19|20)[0-9]{2})|((0[469]|11)[\/.](0[1-9]|[12][0-9]|30)[\/.](18|19|20)[0-9]{2})|((02)[\/.](0[1-9]|1[0-9]|2[0-8])[\/.](18|19|20)[0-9]{2})|((02)[\/.]29[\/.](((18|19|20)(04|08|[2468][048]|[13579][26]))|2000))", ErrorMessage = "Error: Invalid Date format")]
        public string DateOfBirth { get; set; }

        [DisplayName("County")]
        [Required(ErrorMessage = "Error: County is required")]
        public string SelectedCountyId { get; set; }

        [Required(ErrorMessage = "Error: Zip Code is required")]        
        [RegularExpression(@"^\d{5}(-\d{4})?$", ErrorMessage = "Error: Invalid Zip")]
        [Display(Name = "Zip Code")]
        public string Zipcode { get; set; }
        public IList<SelectListItem> CountyList { get; set; }
        public string SearchOutcomeMsg { get; set; }
        public IList<SearchVoterResultModel> VoterInfoList { get; set; }
        public string StreetNum { get; set; }
        public string StreetName {get; set;}
        public int internalid { get; set; }
        public string lblCapchaExpired { get; set; }     
        public string googlerecaptchaflag { get; set; }       
        public string sitekey{ get; set; }        
        public IList<UserMessageModel> UserMsgList { get; set; }
        public string GlobalMsg { get; set; }
        public string JsVersionNo { get; set; }

        //public List<RequestSubmittLanguages> AvailableLanguages = new List<RequestSubmittLanguages>()
        //    {
        //        new RequestSubmittLanguages(){ LanguageFullName = "English", LanguageCultureName = "en" },
        //        new RequestSubmittLanguages(){ LanguageFullName = "Español", LanguageCultureName = "es" }

        //    };

        public IEnumerable<LanguageModel> AvailableLanguages;
        public string RequestSubmitLanguage { get; set; }
        public class ExceptionLogger
        {           
           
            public string ExceptionMessage { get; set; }
            public string URL { get; set; }
            public string ControllerName { get; set; }
            public string ExceptionMethodName { get; set; }
            public string ExceptionStackTrace { get; set; }
            public DateTime LogTime { get; set; }

        }
    }

    public class CaptchaResponseViewModel
    {
        public bool Success { get; set; }

        [JsonProperty(PropertyName = "error-codes")]
        public IEnumerable<string> ErrorCodes { get; set; }

        [JsonProperty(PropertyName = "challenge_ts")]
        public DateTime ChallengeTime { get; set; }

        public string HostName { get; set; }
        public double Score { get; set; }
        public string Action { get; set; }
    }
    public class RequestSubmittLanguages
    {
        public string LanguageFullName { get; set; }
        public string LanguageCultureName { get; set; }
    }

}