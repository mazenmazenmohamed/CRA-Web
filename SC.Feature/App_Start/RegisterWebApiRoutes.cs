using Sitecore.Pipelines;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace SC.Feature.App_Start
{
    public class RegisterWebApiRoutes
    {
        public void Process(PipelineArgs args)
        {
            RouteTable.Routes.MapRoute("paynow", "api/PayNow", new
            {
                controller = "Workshops",
                action = "PayNow"

            });
            if (ConfigurationManager.AppSettings["role:define"] == "ContentDelivery")
            {
                RouteTable.Routes.MapRoute("Sitecore.Speak.Commands", "api/sitecore/{controller}/{action}");
            }
        }
    }
}