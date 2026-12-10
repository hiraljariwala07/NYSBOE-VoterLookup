using Google.Apis.Auth.OAuth2;
using Google.Cloud.BigQuery.V2;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VoterLookUpDAL.Repository
{
    public static class DBConnectionString
    {
        public static string getConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["VoterLookup"].ToString();
        }       

    }


}
