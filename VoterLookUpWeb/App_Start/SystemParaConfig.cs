using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VoterLookUp.Models;
using VoterLookUp.VoterLookUpWCFService;

namespace VoterLookUp.App_Start
{
    public class SystemParaConfig
    {
        public static IEnumerable<SystemParameterModel> getSystemParameterlist()
        {
            VoterLookUpServiceClient obj = new VoterLookUpServiceClient();
            {
                IEnumerable<SystemParameterModel> objResultList = obj.getSystemParameterList().Select(a => new SystemParameterModel()
                {
                    ParameterId = a.ParameterId,
                    ParameterName = a.ParameterName,
                    ParameterValue = a.ParameterValue,
                    Isdeleted = a.Isdeleted,
                }).ToList();
                return objResultList;
            }
        }
    }
}