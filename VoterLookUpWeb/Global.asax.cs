using System;
using System.Security.Principal;
using System.Web;
using System.Linq;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using VoterLookUp.App_Start;
using VoterLookUp.VoterLookUpWCFService;
using System.Net;
using VoterLookUp.Models;

namespace VoterLookUp
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();
            var httpEx = exception as HttpException;

            
            if (httpEx != null && httpEx.GetHttpCode() == 403)
            {
                // ... log error here
                exceptionlogging(httpEx != null ? "Error Code : " + httpEx.GetHttpCode() + " " + exception.Message : null, exception.Source, "", exception.StackTrace, "Voterlookup --- Global.asax", " Exception coming from Application_Error", new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                Response.Redirect("~/Home/Search", true);
            }
            else if (httpEx != null && httpEx.GetHttpCode() == 404)
            {
                // ... log error here
                exceptionlogging(httpEx != null ? "Error Code : " + httpEx.GetHttpCode() + " " + exception.Message : null, exception.Source, "", exception.StackTrace, "Voterlookup --- Global.asax", " Exception coming from Application_Error", new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                Response.Redirect("~/Home/Search", true);
            }
            else if (httpEx != null && httpEx.GetHttpCode() == 400)
            {
                // ... log error here
                exceptionlogging(httpEx != null ? "Error Code : " + httpEx.GetHttpCode() + " " + exception.Message : null, exception.Source, "", exception.StackTrace, "Voterlookup --- Global.asax", " Exception coming from Application_Error", new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                Response.Redirect("~/Home/Search", true);
            }
            else
            {
                // ... log error here
                exceptionlogging(httpEx != null ? "Error Code : " + httpEx.GetHttpCode() + " " + exception.Message : null, exception.Source, "", exception.StackTrace, "Voterlookup --- Global.asax", " Exception coming from Application_Error", new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);
                Response.Redirect("~/Error.html", true);
            }
        }
        
        // passing IPaddress and Application name errors 07/15/2021 
        public void exceptionlogging(string msg, string URL, string methodname, string stacktrace, string ApplicationName, string UserData, string CompleteIPAddress, string ClientIPAddress)
        {

            using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
            {
                string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;
                obj.createErrorLog(msg, URL, methodname + " " + hostname, stacktrace,ApplicationName,UserData, CompleteIPAddress, ClientIPAddress);
            }
        }

        protected void Application_Start()
        {
            MvcHandler.DisableMvcResponseHeader = true; //<!--remove aspdotnetversion in response header 01062026-->

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            // Get County List   
            Application["countylist"] = VoterLookUpConfig.getCountyCodes();

            //Get System Parameter  
            Application["paralist"] = SystemParaConfig.getSystemParameterlist();

            // Get User Message 
            Application["usermsglist"] = UserMessageConfig.getUserMsglist();
            // 
            Application["GlobalError"] = UserMessageConfig.getUserMsglist().Where(x => x.UserMessageCode == "GlobalErrMsg").FirstOrDefault().UserMessageValue;
            ScreenLabelText.GetScreenLabelText();

            // Get Language List   
            Application["languagelist"] = VoterLookUpConfig.GetLanguageList();
        }
        protected void Application_PostAuthenticateRequest(Object sender, EventArgs e)
        {
            // Cookie # 1
            var authCookie = HttpContext.Current.Request.Cookies["cookie1"]; 
            if (authCookie != null )
            {
                FormsAuthenticationTicket authTicket = FormsAuthentication.Decrypt(authCookie.Value);
                if (authTicket != null && !authTicket.Expired)
                {
                    var roles = authTicket.UserData.Split(',');
                    HttpContext.Current.User = new System.Security.Principal.GenericPrincipal(new FormsIdentity(authTicket), roles);
                }
            }
           
        }

       
    }
}
