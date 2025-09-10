using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace SC.Feature
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            if (ConfigurationManager.AppSettings["role:define"] == "ContentDelivery")
            {
                RouteTable.Routes.MapRoute("Sitecore.Speak.Commands", "api/sitecore/{controller}/{action}");
            }
            // routes.MapRoute("RegisterNow", "RegisterNow/", new { controller = "Workshops", action = "RegisterNow" });
            //   routes.MapRoute("RegisterNow", "RegisterNow/{*WorkshopId}", new { scItemPath = "/{*WorkshopId}" });
        }
    }
}
