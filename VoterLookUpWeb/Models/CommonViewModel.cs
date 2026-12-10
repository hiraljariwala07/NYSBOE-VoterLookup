using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VoterLookUp.Models
{
    public class URLReferer
    {
        public bool IsSameSourceURL { get; set; }

        public URLReferer()
        {
            if (HttpContext.Current.Request.UrlReferrer != null)
            {
                if (HttpContext.Current.Request.Url.Host.ToString() != HttpContext.Current.Request.UrlReferrer.Host.ToString())
                {
                    this.IsSameSourceURL = false;
                }
                else
                {
                    this.IsSameSourceURL = true;
                }
            }
            else
            {
                this.IsSameSourceURL = false;
            }
        }

    }
    
}
