using System;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using VoterLookUp.Models;
using VoterLookUp.VoterLookUpWCFService;
using static VoterLookUp.Models.VoterLookupModel;

namespace VoterLookUp.Controllers
{
    public class ExceptionHandlerAttribute : FilterAttribute, IExceptionFilter
    {
        // go to site : https://www.dotnetcurry.com/aspnet-mvc/1260/exception-handling-logging-aspnet-mvc

        public void OnException(ExceptionContext filterContext)
        {
            if (!filterContext.ExceptionHandled)
            {
                if (!filterContext.Exception.StackTrace.Contains("Service")) // it'll avoid the DAL and Service layer Error
                {
                    ExceptionLogger logger = new ExceptionLogger()
                    {
                        ExceptionMessage = filterContext.Exception.Message,
                        URL = System.Web.HttpContext.Current.Request.Url.OriginalString, // System.Web.HttpContext.Current.Request.Path,
                        ExceptionMethodName = filterContext.Exception.TargetSite.Name, // Methodname / Source 
                        ControllerName = filterContext.RouteData.Values["controller"].ToString(), // ContollerName
                        ExceptionStackTrace = filterContext.Exception.StackTrace,
                        LogTime = DateTime.Now
                    };
                    exceptionlogging(logger.ExceptionMessage, logger.URL, logger.ControllerName, logger.ExceptionStackTrace);

                    //filterContext.Result = new ViewResult
                    //{
                    //    ViewName = "Redirect_ToSearch",    // it will redirect to Search Page                    
                    //};
                    // it will redirect to Search Page
                    filterContext.Result = new RedirectToRouteResult( new RouteValueDictionary(new { action = "Search", controller = "Home" }));
                    filterContext.ExceptionHandled = true;                  

                }             
                
            }
            

        }
        public void exceptionlogging(string msg, string URL, string methodname, string stacktrace)
        {
            
            using (VoterLookUpServiceClient obj = new VoterLookUpServiceClient())
            {
                string hostname = Dns.GetHostEntry(Dns.GetHostName()).HostName;
                //obj.CreateErrorLogging(msg, URL , methodname + " " + hostname, stacktrace);
                obj.createErrorLog(msg, URL, methodname + " " + hostname, stacktrace, "VoterLookup", "", new IPAddressCountry().CompleteIPAddress, new IPAddressCountry().ClientIPAddress);

            }
        }
    }
}