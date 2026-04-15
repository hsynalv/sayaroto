using System;
using System.Web;
using System.Web.Mvc;

namespace sayaroto.Areas.Admin.Filters
{
    public class AdminAuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            // Session'da admin bilgisi var mı kontrol et
            if (httpContext.Session["AdminID"] != null && httpContext.Session["AdminUsername"] != null)
            {
                return true;
            }
            return false;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            // Eğer yetkisiz erişim varsa login sayfasına yönlendir
            filterContext.Result = new RedirectResult("~/Admin/Login/Index");
        }
    }
}



