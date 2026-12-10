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
    //public static class BigQueryConnection
    //{

    //    public static readonly string ProjectId = ConfigurationManager.AppSettings["BQ_ProjectId"];
    //    public static readonly string DatasetId = ConfigurationManager.AppSettings["BQ_DatasetId"];

    //    // BigQueryClient is thread-safe. Create it once and reuse it.
    //    private static readonly Lazy<BigQueryClient> _client = new Lazy<BigQueryClient>(() =>
    //    {
    //        string keyPath = ConfigurationManager.AppSettings["BQ_CredentialPath"]; // optional
    //        var client = BigQueryClient.Create("boe-dev-datalake");  // no key path needed
    //        if (!string.IsNullOrEmpty(keyPath))
    //        {
    //            var credential = GoogleCredential.FromFile(keyPath);
    //            return BigQueryClient.Create(ProjectId, credential);
    //        }
    //        // Otherwise use Application Default Credentials (GOOGLE_APPLICATION_CREDENTIALS, GCE/GKE, etc.)
    //        return BigQueryClient.Create(ProjectId);
    //    });

    //    public static BigQueryClient GetClient() => _client.Value;
    //}
}

