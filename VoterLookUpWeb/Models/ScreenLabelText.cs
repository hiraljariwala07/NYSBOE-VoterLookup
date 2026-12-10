using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VoterLookUp.VoterLookUpWCFService;

namespace VoterLookUp.Models
{
    public class ScreenLabel
    {
        public string ScreenName { get; set; }
        public string FieldName { get; set; }
        public string Language { get; set; }
        public string LabelText { get; set; }
    }
    public static class ScreenLabelText
    {

        public static List<ScreenLabel> VoterSearchLabelText;
        public static List<ScreenLabel> VoterDetailsLabelText;
        //public static List<ScreenLabel> RequestFormAccLabelText;
        //public static List<ScreenLabel> RequestFormEMBLabelText;
        //public static List<ScreenLabel> ConfirmationLabelText;


        /* This method is called from global.asax */
        public static void GetScreenLabelText()
        {

            //define a screen constant here
            const string VOTERSEARCH = "VTR_SEARCH";
            const string VTRDETAILS = "VTR_DETAILS";
            //const string REQUESTACCFORM = "REQUEST_FORM_ACC";
            //const string CONFIRMATION = "CONFIRMATION";
            //const string REQUESTEMBFORM = "REQUEST_FORM_EMB";

            List<ScreenLabel> objScreenLabelList = new List<ScreenLabel>();

            using (VoterLookUpServiceClient objWCF = new VoterLookUpServiceClient())
            {
                IEnumerable<ScreenLabel> objList = objWCF.GetScreenLabelTextList().Select(a => new ScreenLabel()
                {
                    ScreenName = a.ScreenName,
                    FieldName = a.FieldName,
                    Language = a.LanguageCode,
                    LabelText = a.LabelText
                });

                objScreenLabelList = objList.ToList();
            }


            //get each screen label
            ScreenLabelText.VoterSearchLabelText = objScreenLabelList.Where(item => item.ScreenName == VOTERSEARCH).ToList();
            ScreenLabelText.VoterDetailsLabelText = objScreenLabelList.Where(item => item.ScreenName == VTRDETAILS).ToList();
            //ScreenLabelText.ConfirmationLabelText = objScreenLabelList.Where(item => item.ScreenName == CONFIRMATION).ToList();
            //ScreenLabelText.RequestFormAccLabelText = objScreenLabelList.Where(item => item.ScreenName == REQUESTACCFORM).ToList();
            //ScreenLabelText.RequestFormEMBLabelText = objScreenLabelList.Where(item => item.ScreenName == REQUESTEMBFORM).ToList();
        }

        public class VoterDetailsLabel
        {
            public string Header { get; set; }
            public string PPHeader { get; set; }
            public string EVHeader { get; set; } // Early Voting Header
            public string EVDropSelect { get; set; } // Early Voting Drop down Message: Select early voting polling place
            public string EVDropAriaLbl { get; set; } // Early Voting Drop down Message :Please select early voting polling place 
            public string EDHeader { get; set; } // Election Day Header :             
            public string VIHeader { get; set; } // Voter Information Header
            public string VIName { get; set; }
            public string VIAddress { get; set; }
            public string VIMailAddress { get; set; }
            public string VIPoliticalParty { get; set; }
            public string VIStatus { get; set; }
            public string VDIHeader { get; set; } // Voter District Information Header
            public string VDIED { get; set; }
            public string VDICLD { get; set; }
            public string VDISD { get; set; }
            public string VDIAD { get; set; }
            public string VDICD { get; set; }
            public string VDITown { get; set; }
            public string VDIWard { get; set; }
            public string NewSearchbtn { get; set; }
            public string BTHeader { get; set; }
            public VoterDetailsLabel(string Language)
            {
                this.Header = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "Header" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.PPHeader = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "PPHeader" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.EVHeader = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "EVHeader" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.EVDropSelect = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "EVDropSelect" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.EVDropAriaLbl = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "EVDropAriaLbl" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.EDHeader = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "EDHeader" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VIHeader = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VIHeader" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VIName = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VIName" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VIAddress = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VIAddress" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VIMailAddress = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VIMailAddress" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VIPoliticalParty = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VIPoliticalParty" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VIStatus = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VIStatus" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VDIHeader = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VDIHeader" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VDIED = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VDIED" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VDICLD = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VDICLD" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VDISD = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VDISD" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VDIAD = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VDIAD" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VDICD = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VDICD" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VDITown = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VDITown" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.VDIWard = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "VDIWard" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.NewSearchbtn = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "NewSearchbtn" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.BTHeader = ScreenLabelText.VoterDetailsLabelText.Where(item => item.FieldName == "BTHeader" && item.Language == Language).ToList().FirstOrDefault().LabelText;

            }



        }


        public class VoterSearchLabel
        {
            public string Header { get; set; }
            public string Header1 { get; set; }
            public string Header2 { get; set; }
            public string Header3 { get; set; }
            public string Msg { get; set; }           
            public string Mandatory { get; set; }
            public string County { get; set; }
            public string LastName { get; set; }
            public string FirstName { get; set; }
            public string DOB { get; set; }
            public string Zip { get; set; }
            public string SearchBtn { get; set; }
            public string ClearBtn { get; set; }
            public string CountySelect { get; set; }
            public string SearchbtnAriaLabel { get; set; }
            public string SearchbtnLang { get; set; }
            public string ClearbtnAriaLabel { get; set; }
            //public string ClearbtnLang { get; set; }
            public string CountyAriaLabel { get; set; }
            public string FirstNameAriaLabel { get; set; }
            public string LastNameAriaLabel { get; set; }
            public string DOBAriaLabel { get; set; }
            public string ZIPAriaLabel { get; set; }
            public string CountyWithPortal { get; set; }
            public string HeaderAcc { get; set; }
            public string HeaderEMB { get; set; }
            public string CountyHasNoVillageElection { get; set; }
            public string MultiMatchHeader { get; set; }
            public string MultiMatchName { get; set; }
            public string MultiMatchAddress { get; set; }
            public string MultiMatchAction { get; set; }
            public string MultiMatchActionName { get; set; }
            public string LNameReq { get; set; }    
            public string FNameReq { get; set; }
            public string DOBNameReq { get; set; }
            public string CountyReq { get; set; }
            public string ZipReq { get; set; }
            public string LNameInvalid { get; set; }
            public string FNameInvalid { get; set; }
            public string DOBInvalid { get; set; }
            public string ZipInvalid { get; set; }           


            public VoterSearchLabel(string Language)
            {
                //this.Header = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "Header" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.Header = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "Header" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.Header1 = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "Header1" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.Header2 = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "Header2" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.Header3 = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "Header3" && item.Language == Language).ToList().FirstOrDefault().LabelText;

                this.Msg = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "Msg" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                
                this.Mandatory = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "Mandatory" && item.Language == Language).ToList().FirstOrDefault().LabelText;

                this.County = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "County" && item.Language == Language).ToList().FirstOrDefault().LabelText;

                this.LastName = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "LastName" && item.Language == Language).ToList().FirstOrDefault().LabelText;

                this.FirstName = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "FirstName" && item.Language == Language).ToList().FirstOrDefault().LabelText;

                this.DOB = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "DOB" && item.Language == Language).ToList().FirstOrDefault().LabelText;

                this.Zip = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "Zip" && item.Language == Language).ToList().FirstOrDefault().LabelText;

                this.SearchBtn = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "SearchBtn" && item.Language == Language).ToList().FirstOrDefault().LabelText;

                this.ClearBtn = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "ClearBtn" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.CountySelect = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "CountySelect" && item.Language == Language).ToList().FirstOrDefault().LabelText;

                this.SearchbtnAriaLabel = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "SearchbtnAriaLabel" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                //this.SearchbtnLang = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "SearchbtnLang" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.ClearbtnAriaLabel = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "ClearbtnAriaLabel" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                //this.ClearbtnLang = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "ClearbtnLang" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.CountyAriaLabel = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "CountyAriaLabel" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.FirstNameAriaLabel = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "FirstNameAriaLabel" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.LastNameAriaLabel = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "LastNameAriaLabel" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.DOBAriaLabel = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "DOBAriaLabel" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.ZIPAriaLabel = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "ZIPAriaLabel" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.CountyWithPortal = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "CountyWithPortal" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.CountyHasNoVillageElection = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "CountyHasNoVillageElection" && item.Language == Language).ToList().FirstOrDefault().LabelText;

                this.MultiMatchHeader = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "MultiMatchHeader" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.MultiMatchName = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "MultiMatchName" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.MultiMatchAddress = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "MultiMatchAddress" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.MultiMatchAction = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "MultiMatchAction" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.MultiMatchActionName = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "MultiMatchActionName" && item.Language == Language).ToList().FirstOrDefault().LabelText;

                this.LNameReq = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "LNameReq" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.FNameReq = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "FNameReq" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.DOBNameReq = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "DOBNameReq" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.CountyReq = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "CountyReq" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.ZipReq = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "ZipReq" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.LNameInvalid = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "LNameInvalid" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.FNameInvalid = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "FNameInvalid" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.DOBInvalid = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "DOBInvalid" && item.Language == Language).ToList().FirstOrDefault().LabelText;
                this.ZipInvalid = ScreenLabelText.VoterSearchLabelText.Where(item => item.FieldName == "ZipInvalid" && item.Language == Language).ToList().FirstOrDefault().LabelText;

            }

        }

    }
}