using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VoterLookUp.Models
{
    public class EnhancedVotingTokenModel
    {
        public class TokenResponse
        {
            [JsonProperty("access_token")]
            public string AccessToken { get; set; }
            [JsonProperty("expires_in")]
            public int ExpiresIn { get; set; }
        }

        public class VoterPassthroughRequest
        {
            [JsonProperty("organizationId")]
            public string OrganizationId { get; set; }
            [JsonProperty("voterId")]
            public string VoterId { get; set; }
            [JsonProperty("product")]
            public string Product { get; set; }
        }

        public class VoterPassthroughResponse
        {
            [JsonProperty("url")]
            public string Url { get; set; }
        }
    }
}