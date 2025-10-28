using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace _24DH111170_MyStone
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Route root URL "/" to Admin area's HomeController.Index
            var adminRoot = routes.MapRoute(
                name: "AdminRoot",
                url: "",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
            adminRoot.DataTokens = new RouteValueDictionary();
            adminRoot.DataTokens["area"] = "Admin";
            adminRoot.DataTokens["Namespaces"] = new[] { "_24DH111170_MyStone.Areas.Admin.Controllers" };
            adminRoot.DataTokens["UseNamespaceFallback"] = false;

            // Default public route
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
