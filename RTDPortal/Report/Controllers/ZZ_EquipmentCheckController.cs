/*======================================================================================================*/
/*  Date             Version         Author                        Desc                                 */
/*=======            =====           ========                      =====================================*/
/* 2020/01/18     K项缺失分布        陈绍意                       数据获取呈现表格与Excel导出功能     */
/*======================================================================================================*/
//代码中设计到的方法的调用包
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Reflection;

namespace Report.Controllers
{
    /// <summary>
    /// </summary>
    public class ZZ_EquipmentCheckController : Controller
    {
        //连接数据库
        Avary.Utils.DB.DBHelper db = new Avary.Utils.DB.DBHelper("CAMSTAR");
        public ActionResult Index()//界面的预先准备
        {
            
            return View();
        }
        public ActionResult GetData_EQP()
        {
           
            try
            {
                var data = ExecuteComboboxItem(@"select distinct t.resourcename from resourcewipdata t");
                return new JsonResult()
                {
                    Data = data,
                    MaxJsonLength = int.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                return Json(new { Result = false, Msx = ex.Message });
            }
        }
        public ActionResult GetData_wds(string lot)
        {
            try
            {
                string a = Request.Params["lot"];
                var data = ExecuteComboboxItem(@"select distinct t.wipdatasetupname from resourcewipdata t where t.resourcename= '" + a +"'");
                return new JsonResult()
                {
                    Data = data,
                    MaxJsonLength = int.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                return Json(new { Result = false, Msx = ex.Message });
            }
        }
        public List<ComboboxFt2> ExecuteComboboxItem(string sql)
        {
            // 這裡 sql 就是你要執行的查詢
            DataTable tb = db.ExecuteDataTable(sql);

            List<ComboboxFt2> ls = new List<ComboboxFt2>();
            ls.Add(new ComboboxFt2("0", ""));  // 第一筆預設空白

            foreach (DataRow dr in tb.Rows)
            {
                // PostgreSQL 欄位名稱/大小寫不敏感
                ls.Add(new ComboboxFt2(dr[0].ToString(), dr[0].ToString()));
            }
            return ls;
        }
    }

}