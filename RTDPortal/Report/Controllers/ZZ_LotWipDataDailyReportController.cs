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
    public class ZZ_LotWipDataDailyReportController : Controller
    {
        //连接数据库
        Avary.Utils.DB.DBHelper db = new Avary.Utils.DB.DBHelper("CAMSTAR");
        public ActionResult Index()//界面的预先准备
        {
            return View();
        }
        
        public ActionResult GetData_wds(string lot)
        {
            try
            {
                string a = Request.Params["lot"];
                var data = ExecuteComboboxItem(@" select distinct wd.wipdatasetupname from container c 
                    inner join currentstatus cs on c.currentstatusid = cs.currentstatusid
                    inner join ahSpecWipDataCheckItem wds on wds.ahitemspecid = cs.specid
                    inner join a_wipdatasetup wd on wds.ahwipdatasetupid = wd.wipdatasetupid
                    left join a_wipequipmenthistory eqp on c.containerid = eqp.containerid and eqp.equipmentid = wds.ahequipmentid
                    where c.containername = '" + a +"'");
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
        public List<ComboboxFt2> ExecuteComboboxItem(string TableName)
        {
            //設定查詢指令
            string SqlCmd = string.Format(TableName);

            //取得查詢結果
            DataTable tb = db.ExecuteDataTable(SqlCmd);

            //將查詢結果轉入Combobox格式物件
            List<ComboboxFt2> ls = new List<ComboboxFt2>();
            ls.Add(new ComboboxFt2("0", ""));
            int i = 1;
            foreach (DataRow dr in tb.Rows)
            {
                ls.Add(new ComboboxFt2(dr[0].ToString(),dr[0].ToString()));
                i++;
            }
            return ls;
        }
    }

}