using System;
using System.Web;
using System.Web.Mvc;

namespace Report
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new MyAuthorizeAttribute());
        }
    }
    public class MyAuthorizeAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            //base.OnAuthorization(filterContext);
            string controllerName = filterContext.RouteData.Values["controller"].ToString();
            if (controllerName!= "SysService")
            {
                try {
                    //記錄點擊率！！平時調試代碼的時候，把這3行注釋！！
                    //string sql = string.Format("insert into RPT_REPORTCLICKROCORD(cname) values('{0}')", controllerName);
                    //Avary.Utils.DB.DBHelper db = new Avary.Utils.DB.DBHelper("CAMRPT");
                    //db.OperationData(new System.Collections.Generic.List<string>() { sql});
                }
                catch (Exception e) {

                }
            }
        }
    }
}
