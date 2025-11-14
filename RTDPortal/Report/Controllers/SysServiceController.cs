using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Report.Controllers
{
    public class SysServiceController : Controller
    {
        //
        // GET: /SysService/

        public ActionResult PublicJS()//PublicJS
        {
            SysService _SysService = new SysService();

            return JavaScript(_SysService.PublicJS());
        }

    }
}
