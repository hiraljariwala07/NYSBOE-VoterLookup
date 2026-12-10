using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Cmp;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Configuration; 
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Web.UI.WebControls;
using VoterLookUp.Models;
using VoterLookUp.VoterLookUpWCFService;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using static VoterLookUp.Models.EnhancedVotingTokenModel;
using static VoterLookUp.Models.GlobalConstantDB;
using static VoterLookUp.Models.ScreenLabelText;


namespace VoterLookUp.Controllers
{
    public class HomeController : Controller
    {
        IEnumerable<SelectListItem> countylist = new List<SelectListItem>();
        IList<SystemParameterModel> sysparalist = new List<SystemParameterModel>();
        IList<UserMessageModel> usermsglist = new List<UserMessageModel>();
        IEnumerable<LanguageModel> LanguageList = new List<LanguageModel>();

        #region language      
        //public ActionResult ChangeLanguage(string lang, string isaccessible, string isEMB)
        //{

        //    new LanguageMang().SetLanguage(lang);

        //    return RedirectToAction("Search", "Home", new { lang = lang });

        //}
        #endregion
        public ActionResult SessionExpired(string session)
        {

            // From Global.asax           
            countylist = HttpContext.Application["countylist"] as IEnumerable<SelectListItem>;
            sysparalist = HttpContext.Application["paralist"] as IList<SystemParameterModel>;
            usermsglist = HttpContext.Application["usermsglist"] as IList<UserMessageModel>;
            //
            VoterLookupModel objModel = new VoterLookupModel();
            objModel.SearchOutcomeMsg = @System.Configuration.ConfigurationManager.AppSettings["SessionMsg"];
            objModel.CountyList = countylist.ToList();
            objModel.googlerecaptchaflag = ConfigurationManager.AppSettings["reCaptchaflag"].ToString();
            objModel.sitekey = sysparalist.Where(x => x.ParameterId == SystemParameter.reCAPTCHASiteKey).First().ParameterValue;
            objModel.GlobalMsg = usermsglist.Where(x => x.UserMessageCode == "GlobalMsg" && x.LanguageCode == objModel.RequestSubmitLanguage.ToUpper()).First().UserMessageValue;
            ViewBag.sitekey = objModel.sitekey;

            return View("Search", objModel);
        }

        public ActionResult Search(string lang)
        
        {
            //// Clear the data when go back /forward or Refresh 
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            // From Global.asax           
            countylist = HttpContext.Application["countylist"] as IEnumerable<SelectListItem>;
            sysparalist = HttpContext.Application["paralist"] as IList<SystemParameterModel>;
            usermsglist = HttpContext.Application["usermsglist"] as IList<UserMessageModel>;
            LanguageList = HttpContext.Application["languagelist"] as IEnumerable<LanguageModel>;
            //
            //
            
            VoterLookupModel objModel = new VoterLookupModel();
            //if (lang == null || (!lang.Contains("EN") && !lang.Contains("ES")))
            if (lang == null || (!LanguageList.Any(l => l.LanguageCode == lang.ToUpper())))       
            {
                objModel.RequestSubmitLanguage = "EN";
            }
            else
            {
                objModel.RequestSubmitLanguage = lang;
            }

            objModel.CountyList = countylist.ToList();
            objModel.googlerecaptchaflag = ConfigurationManager.AppSettings["reCaptchaflag"].ToString();
            objModel.sitekey = sysparalist.Where(x => x.ParameterId == SystemParameter.reCAPTCHASiteKey).First().ParameterValue;
            objModel.GlobalMsg = usermsglist.Where(x => x.UserMessageCode == "GlobalMsg" && x.LanguageCode == objModel.RequestSubmitLanguage.ToUpper()).First().UserMessageValue;
            //new LanguageMang().SetLanguage(objModel.RequestSubmitLanguage);
            objModel.AvailableLanguages = LanguageList;

            objModel.VoterSearchLabel = new VoterSearchLabel(objModel.RequestSubmitLanguage.ToUpper());
            ViewBag.sitekey = objModel.sitekey;
            objModel.JsVersionNo = DateTime.Now.ToString("yyyyMMddHHmm");
            ViewBag.Jsversion = objModel.JsVersionNo;
            return View(objModel);
        }
      
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ExceptionHandler]
        public async Task<ActionResult> Search(VoterLookupModel model)
        {
            // (START) URL Referer
            URLReferer objURLReferer = new URLReferer();
            if (!objURLReferer.IsSameSourceURL)
            {
                return RedirectToAction("Search");
            }
            // (END) URL Referer

            #region Validation 
            //County
            int countyselected = Convert.ToInt32(model.SelectedCountyId);
            if (countyselected == 0)
            {
                ModelState.AddModelError("SelectedCountyId", "County is Mandatory Field");
            }
            else if (!(countyselected > 0 && countyselected < 63))
            {
                ModelState.AddModelError("SelectedCountyId", "Invalid County Name");
            }
            //FirstName
            if (model.Firstname == null)
            {
                ModelState.AddModelError("Firstname", "First Name is Required.");
            }
            else if (!Regex.Match(model.Firstname, @"^([a-zA-Z0-9 \.\&\'\-]+)$").Success)
            {
                ModelState.AddModelError("Firstname", "Invalid First Name");
            }

            //LastName
            if (model.Lastname == null)
            {
                ModelState.AddModelError("Lastname", "Last Name is Required.");
            }
            else if (!Regex.Match(model.Lastname, @"^([a-zA-Z0-9 \.\&\'\-]+)$").Success)
            {
                ModelState.AddModelError("Lastname", "Invalid Last Name");
            }


            //DOB
            if (model.DateOfBirth == null)
            {
                ModelState.AddModelError("DateOfBirth", "DOB is Required.");
            }
            else if (!Regex.Match(model.DateOfBirth, @"^((0[13578]|1[02])[\/.](0[1-9]|[12][0-9]|3[01])[\/.](18|19|20)[0-9]{2})|((0[469]|11)[\/.](0[1-9]|[12][0-9]|30)[\/.](18|19|20)[0-9]{2})|((02)[\/.](0[1-9]|1[0-9]|2[0-8])[\/.](18|19|20)[0-9]{2})|((02)[\/.]29[\/.](((18|19|20)(04|08|[2468][048]|[13579][26]))|2000))$").Success)
            {
                ModelState.AddModelError("DateOfBirth", "Invalid Date of Birth");
            }


            //Zip Validation
            int i = 0;
            int.TryParse(model.Zipcode, out i);
            if (model.Zipcode == null)
            {
                ModelState.AddModelError("Zipcode", "Zip code is Required.");
            }
            else if (i == 0)
            {
                ModelState.AddModelError("Zipcode", "Invalid Zip code");
            }
            else if (model.Zipcode.Length > 5)
            {
                ModelState.AddModelError("Zipcode", "Invalid Zip code");
            }
            #endregion
            // List of custom msgs - example voter not found, global error, multiple voters found etc. 
            usermsglist = HttpContext.Application["usermsglist"] as IList<UserMessageModel>;
            sysparalist = HttpContext.Application["paralist"] as IList<SystemParameterModel>;
            LanguageList = HttpContext.Application["languagelist"] as IEnumerable<LanguageModel>;
            try
            {
                model.AvailableLanguages = LanguageList;
                model.RequestSubmitLanguage = model.RequestSubmitLanguage.ToString().ToUpper();
                model.UserMsgList = usermsglist;
                // read from web.config file, whether to use google recaptcha or not 
                model.googlerecaptchaflag = ConfigurationManager.AppSettings["reCaptchaflag"].ToString();
                var paralist = IsReCaptchValid(); // Check googleRecaptcha is Valid                 
                if (paralist.ValidreCaptcha == "True")
                {
                    // Checking Date of birth is Valid 
                    DateTime dateTime;
                    bool isSuccess = DateTime.TryParse(model.DateOfBirth, out dateTime); // check correct date                                                                                           //
                    ViewBag.LastNameError = usermsglist.Where(x => x.UserMessageCode == "EnhancedVotingBallotTrackingMsg" && x.LanguageCode == model.RequestSubmitLanguage).First().UserMessageValue;

                    if (ModelState.IsValid && isSuccess == true)
                    {
                        DateTime dob = Convert.ToDateTime(model.DateOfBirth);
                        SearchVoterResultViewModel objModel = new SearchVoterResultViewModel();

                        if (model.internalid != 0) // Multiple Users Check 
                        {
                            objModel.VoterInfoList = getVoterDetails(model.internalid, model.Firstname, model.Lastname, dob, model.SelectedCountyId, model.Zipcode,model.RequestSubmitLanguage);
                        }
                        else // single users
                        {
                            objModel.VoterInfoList = getVoterDetails(null, model.Firstname, model.Lastname, dob, model.SelectedCountyId, model.Zipcode,model.RequestSubmitLanguage);
                        }
                        if (objModel.VoterInfoList.Count() == 0) // new code 09/09/2026 
                        {
                            sysparalist = HttpContext.Application["paralist"] as IList<SystemParameterModel>;
                            string pattern = "{{COUNTYLINK}}";
                            string countylink = sysparalist.Where(x => x.ParameterId == SystemParameter.CountyBoardURL).First().ParameterValue;
                            model.SearchOutcomeMsg = model.UserMsgList.Where(x => x.UserMessageCode == "VtrNotFound").First().UserMessageValue;
                            model.SearchOutcomeMsg = Regex.Replace(model.SearchOutcomeMsg, pattern, countylink);
                            pattern = "{{COUNTYNAME}}";
                            string countyname = model.CountyList.Where(x => x.Value == model.SelectedCountyId).First().Text;
                            model.SearchOutcomeMsg = Regex.Replace(model.SearchOutcomeMsg, pattern, countyname);
                            model.VoterSearchLabel = new VoterSearchLabel(model.RequestSubmitLanguage.ToUpper());
                            model.googlerecaptchaflag = ConfigurationManager.AppSettings["reCaptchaflag"].ToString();
                            model.sitekey = paralist.sitekey;
                            model.GlobalMsg = usermsglist.Where(x => x.UserMessageCode == "GlobalMsg" && x.LanguageCode == model.RequestSubmitLanguage.ToUpper()).First().UserMessageValue;

                            ViewBag.sitekey = model.sitekey;

                            return View("Search", model);
                        }
                        if(objModel.VoterInfoList.FirstOrDefault().internalid != 0 && objModel.VoterInfoList.Count() == 1)
                        {
                            objModel.RequestSubmitLanguage = model.RequestSubmitLanguage;
                            objModel.GoogleMapFlag = ConfigurationManager.AppSettings["GoogleMapFlag"]; // Flag value coming from web.config 

                         
                            objModel.PollingPlaceInfo = getPollingPlace(objModel.VoterInfoList.FirstOrDefault().internalid, model.SelectedCountyId, SafeBox.PassphraseKey, SafeBox.GoogleAPIKey, model.RequestSubmitLanguage);
                            objModel.EarlyVotingPollingPlaceInfo = getEVPollingPlace(objModel.VoterInfoList.FirstOrDefault().internalid, model.SelectedCountyId, SafeBox.PassphraseKey, SafeBox.GoogleAPIKey, model.RequestSubmitLanguage);
                            objModel.EVLstDate = objModel.EarlyVotingPollingPlaceInfo.Count() == 0 ? null : objModel.EarlyVotingPollingPlaceInfo.FirstOrDefault().EarlyVotingLastDate;
                            objModel.EVdateValid = (objModel.EVLstDate == null || objModel.EVLstDate == "") ? null : Convert.ToDateTime(objModel.EVLstDate) >= DateTime.Today ? null : "Acoordian";
                            objModel.PollingPlacemsg = objModel.PollingPlaceInfo == null ? objModel.VoterInfoList.FirstOrDefault().PollingPlaceMsg : null; // Any specific polling place msg 
                            objModel.Earlyvotinglastdate = (objModel.EVLstDate == null || objModel.EVLstDate == "") ? DateTime.Today : Convert.ToDateTime(objModel.EVLstDate); // Based on Early voting polling site accordian will collapse or not 
                          
                            // No need 09/02/2026
                            //objModel.CandidateInfo = getCandidateInfo((int)objModel.VoterInfoList.FirstOrDefault().internalid, model.SelectedCountyId);
                            //objModel.CandidateInfoFlag = objModel.CandidateInfo.Count() > 0 ? objModel.CandidateInfo.First().CandidateInfoList.First().County_Manual_Msg : "";// we can show or not based on flag

                            // Sample Ballot Details : 05/15/2024 
                            objModel.SampleBallotInfo = getSampleBTDetailsByVoter(objModel.VoterInfoList.FirstOrDefault().internalid, model.SelectedCountyId,model.RequestSubmitLanguage);

                            // Ballot Tracking Details : 03/10/2022 
                            objModel.BallotTrackingInfo = getBTDetailsByVoter(objModel.VoterInfoList.FirstOrDefault().internalid, model.SelectedCountyId, model.RequestSubmitLanguage);


                            /* Logic added on 02/18/2026
                             * IF BT EXists then try to call Enhanced Voting for Ballot tracking URL 
                             * IF BT URL is null then show objModel.BallotTrackingInfo.BTInfoList Data 
                             * ELSE show BT URL 
                             * If in case BT URL logic fails then show objModel.BallotTrackingInfo.BTInfoList Data 
                             */
                            if (objModel.BallotTrackingInfo.BTInfoList.Count() != 0)     // change to !=0                        
                            {
                                
                                objModel.EVBallotTrackingFlag = sysparalist.Where(x => x.ParameterId == SystemParameter.EVBallotTrackingFlag).First().ParameterValue;

                                if (objModel.EVBallotTrackingFlag == "Yes")
                                {
                                    objModel.EVBTOrgId = sysparalist.Where(x => x.ParameterId == SystemParameter.EVBTOrgId).First().ParameterValue;
                                    objModel.EVBTEndpointURL = sysparalist.Where(x => x.ParameterId == SystemParameter.EVBTEndpointURL).First().ParameterValue;
                                    objModel.EVBTClientId = sysparalist.Where(x => x.ParameterId == SystemParameter.EVBTClientId).First().ParameterValue;
                                    objModel.EVBTClientSecret = sysparalist.Where(x => x.ParameterId == SystemParameter.EVBTClientSecret).First().ParameterValue;
                                    objModel.EVBTrequestUri = sysparalist.Where(x => x.ParameterId == SystemParameter.EVBTrequestUri).First().ParameterValue;
                                    // Call Enhanced Voting API                               
                                    objModel.EVBTResponse = await getEVBTURL(model.SelectedCountyId + "-" + objModel.VoterInfoList.FirstOrDefault().County_Voter_Id, objModel.EVBTOrgId, objModel.EVBTEndpointURL, objModel.EVBTClientId, objModel.EVBTClientSecret, objModel.EVBTrequestUri);
                                     
                                    if(objModel.EVBTResponse != null)
                                    {
                                        if(objModel.EVBTResponse.Url == "")
                                        {
                                            objModel.EVBTResponse.Url = null;
                                        }
                                        
                                    }
                                    //objModel.EVBTResponse = await getEVBTURL("62-73246", objModel.EVBTOrgId, objModel.EVBTEndpointURL, objModel.EVBTClientId, objModel.EVBTClientSecret, objModel.EVBTrequestUri);
                                    objModel.EVBTMsg = (objModel.EVBTResponse == null || objModel.EVBTResponse.Url == null) ? "" : Regex.Replace(usermsglist.Where(x => x.UserMessageCode == "EnhancedVotingBallotTrackingMsg" && x.LanguageCode == model.RequestSubmitLanguage).First().UserMessageValue, "{{LINK}}", objModel.EVBTResponse.Url);
                                    //objModel.EVBTMsg = Regex.Replace(usermsglist.Where(x => x.UserMessageCode == "EnhancedVotingBallotTrackingMsg" && x.LanguageCode == model.RequestSubmitLanguage).First().UserMessageValue, "{{LINK}}", objModel.EVBTResponse.Url);


                                }
                               
                            }
                            objModel.VoterDetailsLabel = new VoterDetailsLabel(model.RequestSubmitLanguage.ToUpper());
                            return View("Result", objModel); // Redirecting to Search Result                             

                        }
                        else  // Multiple voters found or no voter found
                        {
                            model.SearchOutcomeMsg = objModel.VoterInfoList.FirstOrDefault().SearchOutcomeMsg;
                            model.VoterInfoList = objModel.VoterInfoList;
                            model.sitekey = paralist.sitekey;
                            model.GlobalMsg = usermsglist.Where(x => x.UserMessageCode == "GlobalMsg" && x.LanguageCode == model.RequestSubmitLanguage.ToUpper()).First().UserMessageValue;
                            model.VoterSearchLabel = new VoterSearchLabel(model.RequestSubmitLanguage.ToUpper());
                            ViewBag.sitekey = model.sitekey;
                            
                            return View("Search", model);
                        }
                    }
                    else // Model state is invalid  showing voter not found. 
                    {
                        sysparalist = HttpContext.Application["paralist"] as IList<SystemParameterModel>;
                        string pattern = "{{COUNTYLINK}}";
                        string countylink = sysparalist.Where(x => x.ParameterId == SystemParameter.CountyBoardURL).First().ParameterValue;
                        model.SearchOutcomeMsg = model.UserMsgList.Where(x => x.UserMessageCode == "VtrNotFound").First().UserMessageValue;
                        model.SearchOutcomeMsg = Regex.Replace(model.SearchOutcomeMsg, pattern, countylink);
                        pattern = "{{COUNTYNAME}}";
                        string countyname = model.CountyList.Where(x => x.Value == model.SelectedCountyId).First().Text;
                        model.SearchOutcomeMsg = Regex.Replace(model.SearchOutcomeMsg, pattern, countyname);
                        model.VoterSearchLabel = new VoterSearchLabel(model.RequestSubmitLanguage.ToUpper());
                        model.googlerecaptchaflag = ConfigurationManager.AppSettings["reCaptchaflag"].ToString();
                        model.sitekey = paralist.sitekey;
                        model.GlobalMsg = usermsglist.Where(x => x.UserMessageCode == "GlobalMsg" && x.LanguageCode == model.RequestSubmitLanguage.ToUpper()).First().UserMessageValue;

                        ViewBag.sitekey = model.sitekey;
                      
                        return View("Search", model);
                    }

                }
                else // Google Recaptcha is not valid or not found 
                {
                    model.SearchOutcomeMsg = model.UserMsgList.Where(x => x.UserMessageCode == "sessionMsg" && x.LanguageCode == model.RequestSubmitLanguage.ToUpper()).First().UserMessageValue;// @System.Configuration.ConfigurationManager.AppSettings["SessionMsg"];
                    model.sitekey = paralist.sitekey;
                    model.googlerecaptchaflag = ConfigurationManager.AppSettings["reCaptchaflag"].ToString();
                    model.GlobalMsg = usermsglist.Where(x => x.UserMessageCode == "GlobalMsg" && x.LanguageCode == model.RequestSubmitLanguage.ToUpper()).First().UserMessageValue;
                    model.VoterSearchLabel = new VoterSearchLabel(model.RequestSubmitLanguage.ToUpper());

                    ViewBag.sitekey = model.sitekey;
                    //SessionTimeOutlogging();
                    GooglereCaptchaTimeOutlog(paralist);
                    ModelState.Clear();
                    model.internalid = 0;
                    return View("Search", model);

                }
            }
            catch (Exception ex)
            {
                string serverMachineName = System.Environment.MachineName;
                string URL = System.Web.HttpContext.Current.Request.Url.OriginalString;

                using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
                {
                    obj.createErrorLog(ex.Message, URL, serverMachineName, ex.StackTrace, "VoterLookup", "Error : HTTPPost Search {try - catch block}", new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);

                }
                return new FilePathResult("~/Error.html", "text/html");

            }
        }
        [ExceptionHandler]
        public ActionResult Result()
        {
            // (START) URL Referer
            URLReferer objURLReferer = new URLReferer();
            if (!objURLReferer.IsSameSourceURL)
            {
                return RedirectToAction("Search");
            }
            // (END) URL Referer
            usermsglist = HttpContext.Application["usermsglist"] as IList<UserMessageModel>;

            try
            {
                return View();
            }
            catch (Exception ex)
            {
                string serverMachineName = System.Environment.MachineName;
                string URL = System.Web.HttpContext.Current.Request.Url.OriginalString;
                using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
                {
                    obj.createErrorLog(ex.Message, URL, serverMachineName, ex.StackTrace, "VoterLookup", " Error :Result HTTPGet Result {try - catch block}", new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);

                }

                return new FilePathResult("~/Error.html", "text/html");
            }
        }

        [HttpPost]
        [ExceptionHandler]
        public ActionResult Result(SearchVoterResultViewModel model)
        {
            usermsglist = HttpContext.Application["usermsglist"] as IList<UserMessageModel>;

            try
            {
                //// Clear the data when go back /forward or Refresh 
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.Cache.SetNoStore();

                //SearchVoterResultViewModel model = (SearchVoterResultViewModel)TempData["SearchVoterResultViewModel"];
                if (model == null)
                {
                    return RedirectToAction("Search");
                }
                else
                {
                    if (model.PollingPlaceInfo == null)
                    {
                        model.PollingPlacemsg = model.VoterInfoList.FirstOrDefault().PollingPlaceMsg;
                    }
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                string serverMachineName = System.Environment.MachineName;
                string URL = System.Web.HttpContext.Current.Request.Url.OriginalString;
                using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
                {
                    obj.createErrorLog(ex.Message, URL, serverMachineName, ex.StackTrace, "VoterLookup", " Error : Result HTTPPost Result {try - catch block}", new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);

                }
                return new FilePathResult("~/Error.html", "text/html");
            }

        }
        public ActionResult Error()
        {
            // (START) URL Referer
            URLReferer objURLReferer = new URLReferer();
            if (!objURLReferer.IsSameSourceURL)
            {
                return RedirectToAction("Search");
            }
            // (END) URL Referer

            //usermsglist = HttpContext.Application["usermsglist"] as IList<UserMessageModel>;
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                string serverMachineName = System.Environment.MachineName;
                string URL = System.Web.HttpContext.Current.Request.Url.OriginalString;
                using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
                {
                    obj.createErrorLog(ex.Message, URL, serverMachineName, ex.StackTrace, "VoterLookup", " Error : Error pge HTTPGet Error {try - catch block}", new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);

                }

                return new FilePathResult("~/Error.html", "text/html");
            }
        }

        #region Private Method       
        private IList<SearchVoterResultModel> getVoterDetails(int? internalid, string firstName, string lastname, DateTime dob, string countyCode, string zipcode, string RequestedLangCode)
        {
            //Exception and Error variables initialization  
            bool ExMsgExistsInTheCustomExList = false; // Exception Message exits in the custom exception list
            int maxattemptCount = Convert.ToInt16(ErrorConfig.ErrorConfigCount);
            IList<string> errorConfiglist = ErrorConfig.ErrorMsgList.ToList();
            // 

            IList<SearchVoterResultModel> objSearchVoterResultList = null;
            for (int i = 1; i <= maxattemptCount; i++)
            {
                try
                {
                    VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
                    {
                        objSearchVoterResultList = obj.getVoterDetails(internalid, firstName, lastname, dob, countyCode, zipcode, RequestedLangCode).Select(a => new SearchVoterResultModel()
                        {
                            FullName = a.FullName,
                            Address = a.Address,
                            MailingAddress = a.MailingAddress,
                            CountyName = a.CountyName,
                            CountyCode = a.CountyCode,
                            Statusdecription = a.Statusdecription,
                            PoliticalParty = a.PoliticalParty,
                            ElectionDistrict = a.ElectionDistrict,
                            SenateDistrict = a.SenateDistrict,
                            CongressionalDistrict = a.CongressionalDistrict,
                            Ward = a.Ward,
                            CountyLegislativeDistrict = a.CountyLegislativeDistrict,
                            AssemblyDistrict = a.AssemblyDistrict,
                            Town = a.Town,
                            internalid = a.internalid,
                            IDVerificationMsg = a.IDVerificationMsg.ToString(),
                            BOEContactUrl = a.BOEContactUrl,
                            StreetName = a.StreetName,
                            StreetNum = a.StreetNum,
                            PollingPlaceInternalId = a.PollingPlaceInternalId,
                            PollingPlaceMsg = a.PollingPlaceMsg, //(a.PollingPlaceInternalId == null && a.PollingPlaceMsg == null) ? null : (a.PollingPlaceInternalId != null) ? null: a.PollingPlaceMsg,
                            SearchOutcomeMsg = a.SearchOutcomeMsg,
                            EarlyVotingmsg = a.EarlyVotingmsg,
                            NotificationMsg = a.NotificationMsg,
                            preRegvoterMsg = a.preRegvoterMsg,
                            voterMsg = a.voterMsg,
                            County_Voter_Id = a.County_Voter_Id,

                        }).ToList();
                        obj.Close();
                        return objSearchVoterResultList;
                    }
                }
                catch (Exception ex)
                {
                    string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;

                    using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
                    {

                        //Check if exception message exists in the user defined exception list in the table (Error_Config)
                        ExMsgExistsInTheCustomExList = (errorConfiglist.Any(s => s.Contains(ex.Message.Substring(0, ErrorConfig.ErrorStringLength).Trim())) || (errorConfiglist.Any(s => s.Contains("ALL")) == true));

                        //if (exists == true || errorConfiglist.Any(s => s.Contains("ALL")) == true)                 
                        if (ExMsgExistsInTheCustomExList)
                        {
                            obj.createErrorLog(ex.Message, " Error : DMZ connects service model ", hostname + " Methodname : getVoterDetails", ex.StackTrace, "VoterLookup", " maxattemptCount : " + i + ", Lastname: " + lastname + " , Firstname: " + firstName + " , CountyCode: " + countyCode + " , DOB: " + dob + " , Zip :" + zipcode, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                            continue; // to loop 
                        }
                        else //if exception message does not exist in the user defined exception list
                        {
                            obj.createErrorLog(ex.Message, " Error : DMZ connects service model", "getVoterDetails", ex.StackTrace, "VoterLookup", " Lastname: " + lastname + " , Firstname: " + firstName + " , CountyCode: " + countyCode + " , DOB: " + dob + " , Zip :" + zipcode, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                            throw ex;
                        }
                    }
                }

            }
            return objSearchVoterResultList;
        }
        private PollingPlaceResultModel getPollingPlace(int? internalid, string CountyCode, string PassphraseKey, string GoogleAPIKeyToken, string RequestedLangCode)
        {
            //Exception and Error variables initialization  
            bool ExMsgExistsInTheCustomExList = false; // Exception Message exits in the custom exception list
            int maxattemptCount = Convert.ToInt16(ErrorConfig.ErrorConfigCount);
            IList<string> errorConfiglist = ErrorConfig.ErrorMsgList.ToList();
            // 

            PollingPlaceResultModel objPollingPlaceResult = new PollingPlaceResultModel();

            for (int i = 1; i <= maxattemptCount; i++)
            {
                try
                {
                    VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
                    {
                        IEnumerable<PollingPlaceResultModel> objPollingPlaceResultList = obj.getPollingPlace(internalid, CountyCode, PassphraseKey, GoogleAPIKeyToken, RequestedLangCode).Select(a => new PollingPlaceResultModel()
                        {
                            PollingPlaceName = a.PollingPlaceName,
                            FullPollingAddress = a.FullPollingAddress,
                            CountyName = a.CountyName,
                            PollingAddress = a.PollingAddress,
                            PollingCityStateZip = a.PollingCityStateZip,
                            Zip = a.Zip,
                            PollingPlaceMsg = a.PollingPlaceMsg,
                            LastUpdatedDate = a.LastUpdatedDate,
                            GoogleMaplink = a.GoogleMaplink,
                            GetDirectionlink = a.GetDirectionlink,
                            EarlyVotingmsg = a.EarlyVotingmsg,
                            PollingPlaceComments = a.PollingPlaceComments
                        });

                        if (objPollingPlaceResultList.Count() > 0)
                        {
                            objPollingPlaceResult = objPollingPlaceResultList.ToList().First();
                        }
                        else
                        {
                            objPollingPlaceResult = null;
                        }
                        obj.Close();
                        return objPollingPlaceResult;
                    }

                }
                catch (Exception ex)
                {
                    string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;

                    using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
                    {
                        //Check if exception message exists in the user defined exception list in the table (Error_Config)
                        ExMsgExistsInTheCustomExList = (errorConfiglist.Any(s => s.Contains(ex.Message.Substring(0, ErrorConfig.ErrorStringLength).Trim())) || (errorConfiglist.Any(s => s.Contains("ALL")) == true));

                        //if (exists == true || errorConfiglist.Any(s => s.Contains("ALL")) == true)                 
                        if (ExMsgExistsInTheCustomExList)
                        {
                            obj.createErrorLog(ex.Message, " Error : DMZ connects service model ", hostname + " Methodname : getPollingPlace", ex.StackTrace, "VoterLookup", " maxattemptCount : " + i + " - InternalId: " + internalid, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                            continue; // to loop 
                        }
                        else//if exception message does not exist in the user defined exception list
                        {
                            obj.createErrorLog(ex.Message, "  Error : DMZ connects service model ", "getPollingPlace", ex.StackTrace, "VoterLookup", " InternalId: " + internalid, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                        }
                        throw ex;
                    }
                }
            }
            return objPollingPlaceResult;
        }
        private IList<EVPollingPlaceResultModel> getEVPollingPlace(int? internalid, string CountyCode, string PassphraseKey, string GoogleAPIKeyToken, string RequestedLangCode)
        {
            //Exception and Error variables initialization  
            bool ExMsgExistsInTheCustomExList = false; // Exception Message exits in the custom exception list
            int maxattemptCount = Convert.ToInt16(ErrorConfig.ErrorConfigCount);
            IList<string> errorConfiglist = ErrorConfig.ErrorMsgList.ToList();
            // 

            IList<EVPollingPlaceResultModel> objEVPollingPlaceResultList = null;

            for (int i = 1; i <= maxattemptCount; i++)
            {
                try
                {
                    VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
                    {
                        objEVPollingPlaceResultList = obj.getEarlyVotingPollingPlace(internalid, CountyCode, PassphraseKey, GoogleAPIKeyToken, RequestedLangCode).Select(a => new EVPollingPlaceResultModel()
                        {
                            PollingPlaceId = a.PollingPlaceId,
                            PollingPlaceName = a.PollingPlaceName,
                            FullPollingAddress = a.FullPollingAddress,
                            DropdownPollingPlaceName = a.DropdownPollingPlaceName,
                            LastUpdatedDate = a.LastUpdatedDate,
                            CountyName = a.CountyName,
                            PollingPlaceAddress = a.PollingPlaceAddress,
                            PollingCityStateZip = a.PollingCityStateZip,
                            Comments = a.Comments,
                            City = a.City,
                            Zip = a.Zip,
                            Directionlink = a.Directionlink,
                            GoogleMapLink = a.GoogleMapLink,
                            EarlyVotingLastDate = a.EarlyVotingLastDate,
                            Day1Time = a.Day1Time,
                            Day2Time = a.Day2Time,
                            Day3Time = a.Day3Time,
                            Day4Time = a.Day4Time,
                            Day5Time = a.Day5Time,
                            Day6Time = a.Day6Time,
                            Day7Time = a.Day7Time,
                            Day8Time = a.Day8Time,
                            Day9Time = a.Day9Time,
                            Day10Time = a.Day10Time,
                            EarlyVotingMsg = a.EarlyVotingMsg
                        }).ToList();
                        obj.Close();
                        return objEVPollingPlaceResultList;
                    }
                }
                catch (Exception ex)
                {
                    string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;

                    using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
                    {
                        //Check if exception message exists in the user defined exception list in the table (Error_Config)
                        ExMsgExistsInTheCustomExList = (errorConfiglist.Any(s => s.Contains(ex.Message.Substring(0, ErrorConfig.ErrorStringLength).Trim())) || (errorConfiglist.Any(s => s.Contains("ALL")) == true));

                        //if (exists == true || errorConfiglist.Any(s => s.Contains("ALL")) == true)                 
                        if (ExMsgExistsInTheCustomExList)
                        {
                            obj.createErrorLog(ex.Message, " Error : DMZ connects service model ", hostname + " Methodname : getEVPollingPlace", ex.StackTrace, "VoterLookup", " maxattemptCount : " + i + " - InternalId: " + internalid, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                            continue; // to loop 
                        }
                        else //if exception message does not exist in the user defined exception list
                        {
                            obj.createErrorLog(ex.Message, "  Error : DMZ connects service model ", "getEVPollingPlace", ex.StackTrace, "VoterLookup", " InternalId: " + internalid, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                        }
                        throw ex;
                    }
                }
            }

            return objEVPollingPlaceResultList;
        }
        public SystemParameterModel IsReCaptchValid()
        {
            try
            {
                var result = false;

                var SystemParameterList = HttpContext.Application["paralist"] as IList<SystemParameterModel>;
                SystemParameterModel objModel = new SystemParameterModel();

                objModel.secretKey = SystemParameterList.Where(x => x.ParameterId == SystemParameter.reCAPTCHASecretKey).FirstOrDefault().ParameterValue;
                objModel.sitekey = SystemParameterList.Where(x => x.ParameterId == SystemParameter.reCAPTCHASiteKey).FirstOrDefault().ParameterValue;
                objModel.apiURL = SystemParameterList.Where(x => x.ParameterId == SystemParameter.reCAPTCHAURL).FirstOrDefault().ParameterValue;
                objModel.reCaptchaflag = ConfigurationManager.AppSettings["reCaptchaflag"].ToString(); //true or false;

                if (objModel.reCaptchaflag == "True")
                {
                    var captchaResponse = Request.Form["g-recaptcha-response"];
                    if (objModel.secretKey != "")
                    {
                        var requestUri = string.Format(objModel.apiURL, objModel.secretKey, captchaResponse);
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // added line on 05/26/2021 because google recaptcha giving error 

                        var request = (HttpWebRequest)WebRequest.Create(requestUri);
                        using (WebResponse response = request.GetResponse())
                        {
                            using (StreamReader stream = new StreamReader(response.GetResponseStream()))
                            {
                                JObject jResponse = JObject.Parse(stream.ReadToEnd());
                                bool isSuccess = jResponse.Value<bool>("success");
                                //var errorcode = jResponse.Value<string>("error-codes");
                                //var hostname = jResponse.Value<string>("hostname");

                                result = (isSuccess) ? true : false;
                                objModel.ValidreCaptcha = Convert.ToString(result);
                                //JToken J = jResponse.Root;
                                objModel.JTokenstring = jResponse.Root.ToString();

                            }
                        }
                    }
                }
                else
                {
                    objModel.ValidreCaptcha = "True"; // Case sensitive 
                }

                return objModel;
            }
            catch (Exception ex)
            {
                using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
                {
                    //obj.CreateErrorLogging(ex.Message, ex.HelpLink, "getCandidateList", ex.StackTrace);
                    obj.createErrorLog(ex.Message, ex.HelpLink, "IsReCaptchValid", ex.StackTrace, "VoterLookup", null, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);

                }
                throw ex;
            }
        }
        //No longer using 
        private void SessionTimeOutlogging()
        {
            string msg = "Session TimeOut";
            string URL = System.Web.HttpContext.Current.Request.Url.OriginalString;
            string methodname = "Home Controller / Search";
            string stacktrace = "";
            using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
            {
                //obj.CreateErrorLogging(msg, URL, methodname, stacktrace);
                obj.createErrorLog(msg, URL, methodname, stacktrace, "VoterLookup", null, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);

            }
        }
        //12/16/2025 
        private void GooglereCaptchaTimeOutlog(SystemParameterModel model)
        {
            string serverMachineName = System.Environment.MachineName;
            string URL = System.Web.HttpContext.Current.Request.Url.OriginalString;
            using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
            {
                //obj.CreateErrorLogging(msg, URL, methodname, stacktrace);
                obj.createErrorLog("Google-Recaptcha Session Timeout - GooglereCaptchaTimeOutlog", URL, serverMachineName, model.JTokenstring, "VoterLookup", null, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);

            }
        }
        private IList<CandidateInfoViewModel> getCandidateList(int internalid, string countyCode)
        {
            //Exception and Error variables initialization  
            bool ExMsgExistsInTheCustomExList = false; // Exception Message exits in the custom exception list
            int maxattemptCount = Convert.ToInt16(ErrorConfig.ErrorConfigCount);
            IList<string> errorConfiglist = ErrorConfig.ErrorMsgList.ToList();
            // 
            IList<CandidateInfoViewModel> objCandidateInfoList = null;
            for (int i = 1; i <= maxattemptCount; i++)
            {
                try
                {
                    VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
                    {
                        objCandidateInfoList = obj.getCandidateInfoList(internalid, countyCode).Select(a => new CandidateInfoViewModel()
                        {
                            Internal_Id = a.InternalId,
                            Election_Id = a.ElectionId,
                            Election_Name = a.ElectionName,
                            Election_Header = a.ElectionHeader,
                            Office = a.Office,
                            Office_Header = a.OfficeHeader,
                            Display_Candidate_Name = a.DisplayCandidateName,
                            Display_Candidate_Party = a.DisplayCandidateParty,
                            Ballot_Prop_Type_Desc = a.BallotPropTypeDesc,
                            Ballot_Prop_Desc = a.BallotPropDesc,
                            Candidate_Display_Info = a.CandidateDisplayInfo,
                            County_Manual_Msg = a.CountyManualMsg,
                            Candidate_Width = a.CandidateWidth,
                            Dash_Width = a.DashWidth,
                            Party_Width = a.PartyWidth

                        }).ToList();
                        obj.Close();
                        return objCandidateInfoList;
                    }
                }
                catch (Exception ex)
                {
                    string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;
                    using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
                    {

                        //Check if exception message exists in the user defined exception list in the table (Error_Config)
                        ExMsgExistsInTheCustomExList = (errorConfiglist.Any(s => s.Contains(ex.Message.Substring(0, ErrorConfig.ErrorStringLength).Trim())) || (errorConfiglist.Any(s => s.Contains("ALL")) == true));

                        //if (exists == true || errorConfiglist.Any(s => s.Contains("ALL")) == true)                 
                        if (ExMsgExistsInTheCustomExList)
                        {
                            obj.createErrorLog(ex.Message, " DMZ trying to connect service model", hostname + " Methodname : getCandidateList", ex.StackTrace, "VoterLookup", " maxattemptCount : " + i + " - InternalId: " + internalid, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                            continue; // to loop 
                        }
                        else//if exception message does not exist in the user defined exception list
                        {
                            obj.createErrorLog(ex.Message, " DMZ trying to connect service model", "getCandidateList", ex.StackTrace, "VoterLookup", " InternalId: " + internalid, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);

                        }


                    }
                    throw ex;
                }
            }
            return objCandidateInfoList;
        }
        private IList<CandidateInfoResultViewModel> getCandidateInfo(int internalid, string countycode)
        {
            //Exception and Error variables initialization  
            bool ExMsgExistsInTheCustomExList = false; // Exception Message exits in the custom exception list
            int maxattemptCount = Convert.ToInt16(ErrorConfig.ErrorConfigCount);
            IList<string> errorConfiglist = ErrorConfig.ErrorMsgList.ToList();
            // 
            List<CandidateInfoResultViewModel> objList = new List<CandidateInfoResultViewModel>();
            for (int i = 1; i <= maxattemptCount; i++)
            {
                try
                {
                    List<CandidateInfoViewModel> objCandidateList = new List<CandidateInfoViewModel>();
                    objCandidateList = getCandidateList(internalid, countycode).ToList();

                    var objDistinctCondidate = objCandidateList.Select(x => x.Election_Id).Distinct();

                    foreach (var obj in objDistinctCondidate)
                    {
                        int ElectionId = (int)obj;

                        CandidateInfoResultViewModel objTemp = new CandidateInfoResultViewModel();

                        objTemp.CandidateInfoList = objCandidateList.FindAll(p => p.Election_Id == ElectionId);
                        objTemp.ElectionList = objCandidateList.Select(p => new ElectionViewModel()
                        {
                            Election_Id = p.Election_Id,
                            Election_Header = p.Election_Header,
                            Election_Name = p.Election_Name
                        }).Where(x => x.Election_Id == ElectionId).DistinctBy(n => n.Election_Id).ToList();

                        objTemp.OfficeCandidateInfoList = objCandidateList.Select(p => new OfficeViewModel()
                        {
                            Election_Id = p.Election_Id,
                            Office = p.Office,
                            Office_Header = p.Office_Header
                        }).Where(x => x.Election_Id == ElectionId).DistinctBy(n => new { n.Election_Id, n.Office_Header }).ToList();

                        objList.Add(objTemp);

                    }
                    return objList;
                }
                catch (Exception ex)
                {
                    string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;

                    using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
                    {
                        //Check if exception message exists in the user defined exception list in the table (Error_Config)
                        ExMsgExistsInTheCustomExList = (errorConfiglist.Any(s => s.Contains(ex.Message.Substring(0, ErrorConfig.ErrorStringLength).Trim())) || (errorConfiglist.Any(s => s.Contains("ALL")) == true));

                        if (ExMsgExistsInTheCustomExList)
                        {
                            obj.createErrorLog(ex.Message, " DMZ trying to connect service model", hostname + " Methodname : getCandidateInfo", ex.StackTrace, "VoterLookup", " maxattemptCount : " + i + " - InternalId: " + internalid, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                            continue; // to loop 
                        }
                        else //if exception message does not exist in the user defined exception list
                        {

                            obj.createErrorLog(ex.Message, " DMZ trying to connect service model", "getCandidateInfo", ex.StackTrace, "VoterLookup", " InternalId: " + internalid, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);

                        }
                        throw ex;
                    }
                }
            }
            return objList;
        }
        private BallotTrackingViewModel getBTDetailsByVoter(int? internalid, string countycode, string RequestedLangCode)
        {
            int Voter_Internal_Id = internalid == null ? default(int) : internalid.Value;

            //Exception and Error variables initialization  
            bool ExMsgExistsInTheCustomExList = false; // Exception Message exits in the custom exception list
            int maxattemptCount = Convert.ToInt16(ErrorConfig.ErrorConfigCount);
            IList<string> errorConfiglist = ErrorConfig.ErrorMsgList.ToList();
            // 
            BallotTrackingViewModel objBTnull = null;
            for (int i = 1; i <= maxattemptCount; i++)
            {
                try
                {
                    BallotTrackingViewModel objBTList = new BallotTrackingViewModel();
                    VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
                    {

                        var objBTsvc = obj.getBTByVoter(Voter_Internal_Id, countycode, RequestedLangCode);
                        objBTList.Application_Msg = objBTsvc.AppInfoSvList.Count() == 0 ? null : objBTsvc.AppInfoSvList.FirstOrDefault().ApplicationMsg == "" ? null : objBTsvc.AppInfoSvList.FirstOrDefault().ApplicationMsg;
                        objBTList.No_Ballot_Msg = objBTsvc.AppInfoSvList.Count() == 0 ? null : objBTsvc.AppInfoSvList.FirstOrDefault().NoBallotMsg == "" ? null : objBTsvc.AppInfoSvList.FirstOrDefault().NoBallotMsg;

                        objBTList.BTInfoList = objBTsvc.BTInfoSvList.Select(a => new BallotTrackingModel()
                        {
                            County_Code = a.CountyCode,
                            Election_Code = a.ElectionCode == "" ? null : a.ElectionCode,
                            Election_Date = a.ElectionDate == "" ? null : a.ElectionDate,
                            Election_Name = a.ElectionName == "" ? null : a.ElectionName,
                            Election_Display_Name = a.ElectionDisplayName == "" ? null : a.ElectionDisplayName,
                            Ballot_Msg = a.BallotMsg == "" ? null : a.BallotMsg,
                            Is_Collapsible = a.IsCollapsible

                        }).ToList();


                        obj.Close();
                        return objBTList;
                    }
                }
                catch (Exception ex)
                {
                    string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;

                    using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
                    {
                        //Check if exception message exists in the user defined exception list in the table (Error_Config)
                        ExMsgExistsInTheCustomExList = (errorConfiglist.Any(s => s.Contains(ex.Message.Substring(0, ErrorConfig.ErrorStringLength).Trim())) || (errorConfiglist.Any(s => s.Contains("ALL")) == true));

                        //if (exists == true || errorConfiglist.Any(s => s.Contains("ALL")) == true)                 
                        if (ExMsgExistsInTheCustomExList)
                        {
                            obj.createErrorLog(ex.Message, " Error : DMZ connects service model ", hostname + " Methodname : getBTDetailsByVoter", ex.StackTrace, "VoterLookup", " maxattemptCount : " + i + ", internalId " + internalid, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                            continue; // to loop 
                        }
                        else //if exception message does not exist in the user defined exception list
                        {
                            obj.createErrorLog(ex.Message, " Error : DMZ connects service model", "getBTDetailsByVoter", ex.StackTrace, "VoterLookup", "internalId " + internalid, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                            //throw ex;
                            continue;
                        }
                    }
                }

            }
            return objBTnull;
            //return objBTList;

        }
        #endregion

        #region Sample Ballot Info
        private SampleBallotViewModel getSampleBTDetailsByVoter(int? internalid, string countycode, string RequestedLangCode)
        {
            int Voter_Internal_Id = internalid == null ? default(int) : internalid.Value;

            //Exception and Error variables initialization  
            bool ExMsgExistsInTheCustomExList = false; // Exception Message exits in the custom exception list
            int maxattemptCount = Convert.ToInt16(ErrorConfig.ErrorConfigCount);
            IList<string> errorConfiglist = ErrorConfig.ErrorMsgList.ToList();
            // 
            SampleBallotViewModel objSampleBTnull = null;
            for (int i = 1; i <= maxattemptCount; i++)
            {
                try
                {
                    SampleBallotViewModel objSampleBTList = new SampleBallotViewModel();
                    VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
                    {

                        var objSampleBTsvc = obj.getSampleBallotByVoter(Voter_Internal_Id, countycode, RequestedLangCode);

                        objSampleBTList.County_Code = objSampleBTsvc.County_Code;
                        objSampleBTList.Internal_Id = objSampleBTsvc.Internal_Id;
                        objSampleBTList.SampleBTBanner = objSampleBTsvc.SampleBTBanner;
                        objSampleBTList.SampleBTMsg = objSampleBTsvc.SampleBTMsg;
                        objSampleBTList.SampleBTLinkName = objSampleBTsvc.SampleBTLinkName;
                        objSampleBTList.SampleBTLink = HttpUtility.UrlPathEncode(objSampleBTsvc.SampleBTLink);
                        objSampleBTList.SampleBTFooterMsg = objSampleBTsvc.SampleBTFooterMsg;

                        obj.Close();
                        return objSampleBTList;
                    }
                }
                catch (Exception ex)
                {
                    string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;

                    using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
                    {
                        //Check if exception message exists in the user defined exception list in the table (Error_Config)
                        ExMsgExistsInTheCustomExList = (errorConfiglist.Any(s => s.Contains(ex.Message.Substring(0, ErrorConfig.ErrorStringLength).Trim())) || (errorConfiglist.Any(s => s.Contains("ALL")) == true));

                        //if (exists == true || errorConfiglist.Any(s => s.Contains("ALL")) == true)                 
                        if (ExMsgExistsInTheCustomExList)
                        {
                            obj.createErrorLog(ex.Message, " Error : DMZ connects service model ", hostname + " Methodname : getSampleBTDetailsByVoter", ex.StackTrace, "VoterLookup", " maxattemptCount : " + i + ", internalId " + internalid, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                            continue; // to loop 
                        }
                        else //if exception message does not exist in the user defined exception list
                        {
                            obj.createErrorLog(ex.Message, " Error : DMZ connects service model", "getSampleBTDetailsByVoter", ex.StackTrace, "VoterLookup", "internalId " + internalid, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                            //throw ex;
                            continue;
                        }
                    }
                }

            }
            return objSampleBTnull;

        }
        #endregion

        #region Enhanced Voting Ballot Tracking 
        
        // Create New Enhanced voting token in case of token is expired 
        public async Task<TokenResponse> createEVBTToken(string TokenEndpointUrl, string ClientId, string ClientSecret)
        {
            TokenResponse _token = null;
            try
            {
               using (var client = new HttpClient())
               {
                    // get token from Enhanced Voting 
                    var requestBody = new StringContent($"grant_type=client_credentials&client_id={ClientId}&client_secret={ClientSecret}", Encoding.UTF8, "application/x-www-form-urlencoded");

                    HttpResponseMessage response = await client.PostAsync(TokenEndpointUrl, requestBody);
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    _token = JsonConvert.DeserializeObject<TokenResponse>(jsonResponse);

                    // Insert New Token to the DB 
                    VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
                    obj.createEVToken(_token.AccessToken, _token.ExpiresIn); 
                     
                }                 
            }
            catch (Exception ex) {
                VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
                string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;
                obj.createErrorLog(ex.Message, "Error  :get GetAccessToken", hostname + " Methodname : GetAccessToken", ex.StackTrace, "VoterLookup", "", new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
            }
            return _token;
        }  
        // Get Latest Enhanced voting Token from the DB 
        private string getEVToken()
        {
            string EVToken = "";
            try
            {
                VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
                EVToken = obj.getEnhancedVotingToken();
            }
            catch (Exception ex) {
                VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
                string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;

                obj.createErrorLog(ex.Message, "Error  :get EV token", hostname + " Methodname : getEVToken", ex.StackTrace, "VoterLookup", "", new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);

            }

            return EVToken;
        }
        // Get Latest Enhanced voting URL for Voter (get Ballot tracker URL) 
        public async Task<VoterPassthroughResponse> getEVBTURL(string voterId, string OrgId,string TokenEndpointUrl,string ClientId, string ClientSecret, string ClientrequestUri)
        {
            VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
            string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;            

            VoterPassthroughResponse tokenResponse = new VoterPassthroughResponse();
            try
            {
                string jsonResponse;               
                var request = new VoterPassthroughRequest
                {
                    OrganizationId = OrgId,
                    VoterId = voterId,
                    Product = "BT",
                };
                string _gettoken = getEVToken(); // take a latest token 

                if(_gettoken == null) // If EVToken is expired 
                {
                    await createEVBTToken(TokenEndpointUrl, ClientId, ClientSecret);
                    _gettoken = getEVToken();
                }                
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _gettoken);
                    var requestBody = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync(ClientrequestUri, requestBody);

                    
                    if ((int)response.StatusCode == 200) // Success 
                    {
                        jsonResponse = await response.Content.ReadAsStringAsync();
                        tokenResponse = JsonConvert.DeserializeObject<VoterPassthroughResponse>(jsonResponse);
                        return tokenResponse;
                    }
                    if ((int)response.StatusCode == 401) // New Token Generation 
                    {
                        //await createEVToken(TokenEndpointUrl, ClientId, ClientSecret);
                        getEVBTResponse(voterId, OrgId, (int)response.StatusCode, TokenEndpointUrl, ClientId, ClientSecret,ClientrequestUri);
                        //await getEVURL(voterId, OrgId, TokenEndpointUrl, ClientId, ClientSecret);
                    }
                    if ((int)response.StatusCode == 400 || (int)response.StatusCode == 403 || (int)response.StatusCode == 404 || (int)response.StatusCode == 409) // Error
                    {
                        obj.createErrorLog("Enhanced Voting EV Response " + (int)response.StatusCode, "ErrorLog", hostname + " Methodname : getEVURL", "", "VoterLookup", " OrgId : " + OrgId + ", internalId " + voterId, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                        tokenResponse.Url = string.Empty;

                    }
                    return tokenResponse;
                }
            }
            catch (Exception ex) {                               
                obj.createErrorLog(ex.Message, "Error : getEVBTURL", hostname + " Methodname : getEVURL", ex.StackTrace, "VoterLookup", "internalId " + voterId, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
            }

            return tokenResponse; // Sent Empty URL 

        }                  
            
        // If StatusCode response 401, call the createEV token method  
        public async void getEVBTResponse(string voterId, string OrgId, int statuscode, string TokenEndpointUrl, string ClientId, string ClientSecret, string ClientrequestUri)
        {
            VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
            string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;
            try 
            {            
                if (statuscode == 401) // New Token 
                {
                    await createEVBTToken(TokenEndpointUrl, ClientId, ClientSecret);
                    //obj.createErrorLog("Enhanced Voting EV Response " + statuscode, "Creating New Access EV Token", hostname + " Methodname : getEVResponse","", "VoterLookup", " OrgId : " + OrgId + ", internalId " + voterId, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                }

                await getEVBTURL(voterId, OrgId, TokenEndpointUrl, ClientId, ClientSecret, ClientrequestUri);

            }
            catch (Exception ex) {
                obj.createErrorLog(ex.Message, "Error : getEVBTResponse", hostname + " Methodname : getEVBTResponse", ex.StackTrace, "VoterLookup", "internalId " + voterId, new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);

            }
        }

        #endregion



    }
}


