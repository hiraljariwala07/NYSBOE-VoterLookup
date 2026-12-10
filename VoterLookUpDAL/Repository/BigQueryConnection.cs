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
    //    // The client is thread-safe, so the whole app shares one instance.
    //    //private static readonly Lazy<BigQueryClient> _client = new Lazy<BigQueryClient>(() =>
    //    //    BigQueryClient.Create(ProjectId, GoogleCredential.GetApplicationDefault()));

    //    private static readonly Lazy<BigQueryClient> _client = new Lazy<BigQueryClient>(() =>
    //    {
    //        if (string.IsNullOrWhiteSpace(ProjectId))
    //            throw new ConfigurationErrorsException("BigQueryProjectId is missing from Web.config.");

    //        string keyPath = ConfigurationManager.AppSettings["BQ_CredentialPath"];

    //        GoogleCredential credential = string.IsNullOrWhiteSpace(keyPath)
    //            ? GoogleCredential.GetApplicationDefault()
    //            : CredentialFactory.FromFile<ServiceAccountCredential>(keyPath).ToGoogleCredential();

    //        return BigQueryClient.Create(ProjectId, credential);

    //    });

    //    public static BigQueryClient Client => _client.Value;
    //    public static string ProjectId => ConfigurationManager.AppSettings["BQ_ProjectId"];
    //    public static string Dataset => ConfigurationManager.AppSettings["BQ_DatasetId"];

    //    // Builds a fully qualified name, e.g. `my-project.my_dataset.Get_Sample_Ballot`
    //    public static string Proc(string name) => $"`{ProjectId}.{Dataset}.{name}`";
    //}


    public static class BigQueryConnection
    {
        public static readonly string ProjectId = ConfigurationManager.AppSettings["BQ_ProjectId"];
        public static readonly string Dataset = ConfigurationManager.AppSettings["BQ_DatasetId"];
        private static readonly string ImpersonateSA = ConfigurationManager.AppSettings["BQ_ImpersonateSA"];

        private static readonly Lazy<BigQueryClient> _client = new Lazy<BigQueryClient>(() =>
        {
            // Picks up the login saved by "gcloud auth application-default login"
            GoogleCredential credential = GoogleCredential.GetApplicationDefault();

            // Option 4, Method B: impersonate the service account in code
            if (!string.IsNullOrWhiteSpace(ImpersonateSA))
            {
                credential = credential.Impersonate(new ImpersonatedCredential.Initializer(ImpersonateSA)
                {
                    Scopes = new[] { "https://www.googleapis.com/auth/bigquery" }
                });
            }

            return BigQueryClient.Create(ProjectId, credential);
        });

        public static BigQueryClient Client => _client.Value;
        //public static string ProjectId => ConfigurationManager.AppSettings["BQ_ProjectId"];
        //public static string Dataset => ConfigurationManager.AppSettings["BQ_DatasetId"];
        public static string Proc(string name) => $"`{ProjectId}.{Dataset}.{name}`";
    }
}
