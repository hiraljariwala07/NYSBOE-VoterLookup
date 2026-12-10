using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VoterLookUp.Models;
using VoterLookUp.VoterLookUpWCFService;

namespace VoterLookUp.App_Start
{
    public class UserMessageConfig
    {
        public static IEnumerable<UserMessageModel> getUserMsglist()
        {
            VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
            {
                IEnumerable<UserMessageModel> objResultList = obj.getUserMessageList().Select(a => new UserMessageModel()
                {
                    UserMessageCode = a.UserMessageCode,
                    UserMessageValue = a.UserMessageValue,
                    LanguageCode = a.LanguageCode,

                }).ToList();
                return objResultList;
            }
        }     


    }
}