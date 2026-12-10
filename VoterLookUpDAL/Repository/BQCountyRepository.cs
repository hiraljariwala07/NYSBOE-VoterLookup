using Google.Cloud.BigQuery.V2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoterLookUpDAL.DataObjects;

namespace VoterLookUpDAL.Repository
{
    public class BQCountyRepository
    {
        public readonly BigQueryClient _bigQueryClient;

        // Add a constructor to inject or initialize BigQueryClient
        public BQCountyRepository(BigQueryClient bigQueryClient)
        {
            _bigQueryClient = bigQueryClient;
        }

        public async Task<List<County_Code_Result>> getCountyCodesAsync()
        {
           
            string sql = "CALL `boe-dev-datalake.BOE_UAT_OP_VOTERLOOKUP.Get_County_Codes`;";

            
            var results = await _bigQueryClient.ExecuteQueryAsync(sql, parameters: null);
            return results.Select(r => new County_Code_Result
            {
                County_Code = Convert.ToString(r["County_Code"]),
                County_Name = Convert.ToString(r["County_Name"])
            }).ToList();

        }

    }
}
