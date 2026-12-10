using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VoterLookUp.Models;
using VoterLookUp.VoterLookUpWCFService;
//using static VoterLookUp.Models.LanguageMang;

namespace VoterLookUp
{
    public class VoterLookUpConfig
    {
        public static IEnumerable<SelectListItem> getCountyCodes()
        {
            VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
            IEnumerable<SelectListItem> CountyList = obj.getCountyCodes().Select(a => new SelectListItem()
            {
                Text = a.CountyName,
                Value = a.CountyCode
            });
            obj.Close();

            return CountyList;
        }

        public static IEnumerable<LanguageModel> GetLanguageList()
        {
            VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
            IEnumerable<LanguageModel> List = obj.GetLanguageList().Select(a => new LanguageModel()
            {
                LanguageName = a.LanguageName,
                LanguageCode = a.LanguageCode,
                LanguageNameNative = a.LanguageNameNative,
                CombinedLanguage_Name = a.CombinedLanguageName,
            });
            obj.Close();
            return List;


        }
    }
}
