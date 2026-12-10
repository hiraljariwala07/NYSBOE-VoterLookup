using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static VoterLookUp.Models.GlobalConstantDB;

namespace VoterLookUp.Models
{
    public class IPAddressCountry
    {
        public string CompleteIPAddress { get; set; }
        public string ClientIPAddress { get; set; }
        IList<SystemParameterModel> sysparalist = new List<SystemParameterModel>();    

        /* Default Constuctor */
        public IPAddressCountry()
        {
            // From Global.asax  
            sysparalist = HttpContext.Current.Application["paralist"] as IList<SystemParameterModel>;
            //  
            string CompleteIPAddressHeader = sysparalist.Where(x => x.ParameterId == SystemParameter.CompleteIPAddress).First().ParameterValue;
            string ClientIPAddressHeader = sysparalist.Where(x => x.ParameterId == SystemParameter.ClientIPAddress).First().ParameterValue;

            const string INVALID_IP = "XX.XX.XX.XX";          
            this.CompleteIPAddress = GetCompleteIPAddress(CompleteIPAddressHeader);
            this.ClientIPAddress = GetClientIPAddress(ClientIPAddressHeader);

            if (string.IsNullOrEmpty(CompleteIPAddress))
            {
                this.CompleteIPAddress = INVALID_IP;
            }
            if (string.IsNullOrEmpty(ClientIPAddress))
            {
                this.ClientIPAddress = INVALID_IP;
            }
        }

         
        //HttpContext.Current.Request.Headers["X-FORWARDED-FOR"] = gives Cloudfare Ip address notclient IP address
        //HttpContext.Current.Request.Headers["CF-Connecting-IP"] : - gives the cilent Ip Address chnaged logic

        private string GetCompleteIPAddress(string CompleteIPAddressRequestHeader)
        {
             
            string IP;
            try
            {
                //IP = HttpContext.Current.Request.Headers["CF-Connecting-IP"];
                IP = HttpContext.Current.Request.Headers[CompleteIPAddressRequestHeader];
            }
            catch (Exception ex)
            {
                IP = "XX.XX.XX.XX";
            }
            return IP;
        }          

        private string GetClientIPAddress(string ClientIPAddressRequestHeader)
        {
              string IP;
                try
                {
                    //IP = HttpContext.Current.Request.Headers["CF-Connecting-IP"];
                    IP = HttpContext.Current.Request.Headers[ClientIPAddressRequestHeader];
                }
                catch (Exception ex)
                {
                    IP = "XX.XX.XX.XX";
                }
                return IP;
        }            
     }
}