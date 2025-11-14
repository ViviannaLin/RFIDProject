/*======================================================================================================*/
/*  Date             Version         Author                        Desc                                 */
/*=======            =====           ========                      =====================================*/
/* 2020/01/18     K项缺失分布        陈绍意                       数据获取呈现表格与Excel导出功能     */
/*======================================================================================================*/
//代码中设计到的方法的调用包
using Avary.Utils.DB;
using Newtonsoft.Json;
using Report.Models.CommonModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Report.Controllers
{
    /// <summary>
    /// K项缺失分布
    /// </summary>
    public class ZZ_EquipmentCheckFormController : Controller
    {
        //连接数据库
        Avary.Utils.DB.DBHelper db = new Avary.Utils.DB.DBHelper("CAMSTAR");
        Avary.Utils.DB.DBHelper EAPdb = new Avary.Utils.DB.DBHelper("EAPDBO");

        int public_length = 0;
        public ActionResult Index()//界面的预先准备
        {
            return View();
        }
        public ActionResult GetData_Recipe(string EQP)
        {
            try
            {
                string nowRecipe = "";
                var SQLLot = string.Format(@"select aa.newvalue from(
                        select rownum as rn,tt.* from(
                        select rdd.resourcename,t.oldvalue,t.newvalue,hm.txndate from A_EQUIPMENTSETUPHISTORY tt
                        inner join A_EQUIPMENTSETUPHISTORYDETAILS t on tt.equipmentsetuphistoryid=t.equipmentsetuphistoryid 
                        inner join historymainline hm on hm.historymainlineid=tt.historymainlineid
                        inner join resourcedef rd on rd.resourceid=t.historyid
                        inner join resourcedef rdd on  rdd.parentresourceid=rd.resourceid
                        where rdd.resourcename='{0}' 
                        order by hm.txndate desc)tt)aa where aa.rn=1", EQP);
                DataTable SQLdata = db.ExecuteDataTable(SQLLot);

                var data = new List<ComboboxFt2>();
                if (SQLdata.Rows.Count != 0)
                    data = ExecuteComboboxItem(@"select dn.documentname from documentbase dn", SQLdata.Rows[0]["newvalue"].ToString());
                else
                    data = ExecuteComboboxItem(@"select dn.documentname from documentbase dn", "");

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
        public ActionResult GetData_PN()
        {
            try
            {
                var data = ExecuteComboboxItem(@"select pb.productname from product pd 
                            left join productbase pb on pd.productbaseid=pb.productbaseid
                            where pd.objecttype='PN'", "");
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


        public List<ComboboxFt2> ExecuteComboboxItem(string TableName, string nowRecipe)
        {
            //設定查詢指令
            string SqlCmd = string.Format(TableName);

            //取得查詢結果
            DataTable tb = db.ExecuteDataTable(SqlCmd);

            //將查詢結果轉入Combobox格式物件
            List<ComboboxFt2> ls = new List<ComboboxFt2>();
            ls.Add(new ComboboxFt2(nowRecipe, nowRecipe));
            int i = 1;
            foreach (DataRow dr in tb.Rows)
            {
                ls.Add(new ComboboxFt2(dr[0].ToString(), dr[0].ToString()));
                i++;
            }
            return ls;
        }
        public ActionResult GetData_wds(string wds)
        {
            try
            {
                string a = Request.Params["wds"];
                string[] strArr = a.Split(',');
                string wd = strArr[0];
                string lot = strArr[1];



                //-------------for test by LSC-------------//
                var SQLLot = string.Format(@"
                      select * from wipdatasetup t where t.RESOURCENAME='" + lot + "'" + " AND t.wipdatasetupname = '" + wd + "'" +
                      " ORDER BY t.ITEMNO,t.resourcename, t.wipdatasetupname ");

                List<WIPDataSetup> data = new List<WIPDataSetup>();
                DataTable SQLdata = db.ExecuteDataTable(SQLLot);





                for (int i = 0; i < SQLdata.Rows.Count; i++)
                {
                    WIPDataSetup tmp_variable = new WIPDataSetup();
                    //int check_data_num = SQLdata.Rows.Count;
                    // data.Add();

                    tmp_variable.name = SQLdata.Rows[i]["name"].ToString();
                    tmp_variable.probase = SQLdata.Rows[i]["probase"].ToString();
                    tmp_variable.itemno = SQLdata.Rows[i]["itemno"].ToString();
                    tmp_variable.probase = SQLdata.Rows[i]["probase"].ToString();
                    if (SQLdata.Rows[i]["ischecked"].ToString() == "0")
                        tmp_variable.ischecked = false;
                    else
                        tmp_variable.ischecked = true;

                    tmp_variable.maxvalue = SQLdata.Rows[i]["maxvalue"].ToString();
                    tmp_variable.minvalue = SQLdata.Rows[i]["minvalue"].ToString();
                    tmp_variable.uom = SQLdata.Rows[i]["uom"].ToString();
                    tmp_variable.type = SQLdata.Rows[i]["type"].ToString();
                    tmp_variable.wdsid = SQLdata.Rows[i]["wdsid"].ToString();




                    data.Add(tmp_variable);


                }

                return new JsonResult()
                {
                    Data = data,
                    MaxJsonLength = int.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                return new JsonResult()
                {
                    Data = Newtonsoft.Json.JsonConvert.SerializeObject(ex),
                    MaxJsonLength = int.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                };
            }
        }

        public string GetWipDataName(string wdsid)
        {
            var SQL = string.Format(@"
                   select a.wipdatanamename wdsn from a_wipdataname a
                    where a.wipdatanameid='{0}'", wdsid);
            DataTable wdsn = db.ExecuteDataTable(SQL);
            return wdsn.Rows[0]["wdsn"].ToString();
        }

        public string GetLimitLength(string wdname)
        {
            var SQL = string.Format(@"
                select a.ahlimitoflength limitlength from a_wipdataname a
                where a.wipdatanamename= N'{0}'", wdname);
            DataTable wdn = db.ExecuteDataTable(SQL);
            return wdn.Rows[0]["limitlength"].ToString();
        }

        public string GetType(string wdname)
        {
            var SQL = string.Format(@"
                select a.fieldtype Type from a_wipdataname a
                where a.wipdatanamename= N'{0}'", wdname);
            DataTable wdtype = db.ExecuteDataTable(SQL);
            return wdtype.Rows[0]["Type"].ToString();
        }

        //[AcceptVerbs(HttpVerbs.Post)]
        public ActionResult GetGridData(AjaxWipDataEQP Parameter)//前台传过来的data，data2
        {
            try
            {

                CheckDatas EQPCheck = new CheckDatas();
                EQPCheck.Lot_Name = Parameter.lot;
                EQPCheck.ReportName = Parameter.wds;
                EQPCheck.WorkNo = Parameter.employee;




                if (EQPCheck.WorkNo == null || EQPCheck.WorkNo == "")
                {
                    throw new Exception("工号不可为空");
                }

                string strErrorMsg = "";
                string groupid = Guid.NewGuid().ToString();
                StringBuilder sb = new StringBuilder();

                // 組合所有 INSERT SQL
                for (int i = 0; i < Parameter.DataPara.Count; i++)
                {
                    sb.AppendFormat(@"
        INSERT INTO wipdatarecord
        (groupid, eqp, userid, wipdatasetupname, wipdatanameid, wipdatavalue, createdate)
        VALUES
        ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', CURRENT_TIMESTAMP);
        ",
                        groupid,
                        EQPCheck.Lot_Name?.Replace("'", "''"),
                        EQPCheck.WorkNo?.Replace("'", "''"),
                        EQPCheck.ReportName?.Replace("'", "''"),
                        Parameter.DataPara[i].Name?.Replace("'", "''"),
                        Parameter.DataPara[i].Value?.Replace("'", "''")
                    );
                }

                // 包成一個 Transaction 區塊
                string sqlAll = "BEGIN;\n" + sb.ToString() + "\nCOMMIT;";

                ContentInfo info = new ContentInfo();

                try
                {
                    // 嘗試執行全部 SQL
                    db.ExecuteNonQuery(sqlAll);

                    // 若成功
                    strErrorMsg = $"✅ 成功插入 {Parameter.DataPara.Count} 筆資料，GroupID={groupid}";
                    info.IsSuccess = true;
                    info.Message = "数据提交成功！";
                    info.ExceptionData = new ExceptionData
                    {
                        Code = 0,
                        Description = strErrorMsg,
                        Source = "DBHelper.ExecuteNonQuery",
                        ExceptionLevel = 0
                    };
                }
                catch (Exception ex)
                {
                    try
                    {
                        // 任一筆失敗 → 回滾
                        db.ExecuteNonQuery("ROLLBACK;");
                    }
                    catch
                    {
                        // 即使 rollback 自身出錯也不要中斷
                    }

                    strErrorMsg = $"❌ 插入失敗，已回滾所有資料。GroupID={groupid}\r\n錯誤訊息：{ex.Message}";
                    info.IsSuccess = false;
                    info.Message = "数据提交失败！";
                    info.ExceptionData = new ExceptionData
                    {
                        Code = -1,
                        Description = strErrorMsg,
                        Source = "DBHelper.ExecuteNonQuery",
                        ExceptionLevel = 2
                    };
                }

                // 回傳 JSON 結果
                return new JsonResult()
                {
                    Data = Newtonsoft.Json.JsonConvert.SerializeObject(info),
                    MaxJsonLength = int.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                };

            }
            catch (Exception ex)
            {
                return new JsonResult()
                {
                    Data = Newtonsoft.Json.JsonConvert.SerializeObject(ex),
                    MaxJsonLength = int.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                };
            }
        }

 
        public List<WDSRule> GetWipdataRule(string wds, string lotname)
        {

            string wd = wds;
            string lot = lotname;
            /*
            var SQLLot = string.Format(@"
                    
                    select distinct wn.wipdatanamename  as name,
                wds.displaysequence as itemno,
                wds.ahprobase       as probase,
                wds.isrequired      as ischecked,
                wds.defaultvalue    as defaultvalue,
                wds.upperlimit    as maxvalue,
                wds.lowerlimit    as minvalue,
                uom.uomname         as uom,
                wn.fieldtype        as type,
                wn.wipdatanameid    as wdsid,
                wn.ahlimitoflength as limitlength,
                rd.resourcename,
                wd.wipdatasetupname
                  from  AHEQPWIPDATACHECKITEM wds
                 left join a_wipdatasetup wd on wds.ahwipdatasetupid = wd.wipdatasetupid
                 left join resourcedef rd on rd.resourceid=wds.ahitemequipmentid
                  left join a_wipdatasetupdetails wds
                    on wd.wipdatasetupid = wds.wipdatasetupid
                  left join a_wipdataname wn
                    on wn.wipdatanameid = wds.wipdatanameid
                  left join uom uom
                    on uom.uomid = wds.ss_uomid      
                        where rd.resourcename ='" + lot + "'" + " AND wd.wipdatasetupname = '" + wd + "'" +
                    " ORDER BY wds.displaysequence,rd.resourcename, wd.wipdatasetupname ");
            List<WDSRule> data = new List<WDSRule>();
            DataTable SQLdata = db.ExecuteDataTable(SQLLot);
            */

            //-------------for test by LSC-------------//
            var SQLLot = string.Format(@"
                      select distinct wn.wipdatanamename  as name,
                      wds.ahitemno as itemno,
                      wds.ahprobase       as probase,
                      wds.isrequired      as ischecked,
                      wds.defaultvalue    as defaultvalue,
                      wds.upperlimit    as maxvalue,
                      wds.lowerlimit    as minvalue,
                      uom.uomname         as uom,
                      wn.fieldtype        as type,
                      wn.wipdatanameid    as wdsid,
                      rd.resourcename,
                      wd.wipdatasetupname,
                      wn.ahlimitoflength as limitlength
                      --dn.documentname as recipename,
                      --rcpd.lowerlimit as lowerl,
                      --rcpd.upperlimit as upperl,
                      --wds.isuseactive as isAvtive
                      from  AHEQPWIPDATACHECKITEM wds
                      left join a_wipdatasetup wd on wds.ahwipdatasetupid = wd.wipdatasetupid
                      left join resourcedef rd on rd.resourceid=wds.ahitemequipmentid
                      left join a_wipdatasetupdetails wds on wd.wipdatasetupid = wds.wipdatasetupid
                      left join a_wipdataname wn on wn.wipdatanameid = wds.wipdatanameid
                      left join uom uom on uom.uomid = wds.ss_uomid
                      --left join AHRECIPELIMITDETAILS rcpd on rcpd.wipdatasetupdetailsid = wds.WIPDATASETUPDETAILSID
                      --left join document d on d.documentid=rcpd.ahrecipeid
                      --left join documentbase dn on dn.documentbaseid = d.documentbaseid
                      where rd.resourcename ='" + lot + "'" + " AND wd.wipdatasetupname = '" + wd + "'" +
                  " ORDER BY wds.ahitemno,rd.resourcename, wd.wipdatasetupname ");

            List<WDSRule> data = new List<WDSRule>();
            DataTable SQLdata = db.ExecuteDataTable(SQLLot);

            /*
            var SQLRecipe = string.Format(@"select aa.newvalue from(
                        select rownum as rn,tt.* from(
                        select rdd.resourcename,t.oldvalue,t.newvalue,hm.txndate from A_EQUIPMENTSETUPHISTORY tt
                        inner join A_EQUIPMENTSETUPHISTORYDETAILS t on tt.equipmentsetuphistoryid=t.equipmentsetuphistoryid 
                        inner join historymainline hm on hm.historymainlineid=tt.historymainlineid
                        inner join resourcedef rd on rd.resourceid=t.historyid
                        inner join resourcedef rdd on  rdd.parentresourceid=rd.resourceid
                        where rdd.resourcename='" + lot + "'order by hm.txndate desc)tt)aa where aa.rn=1");

            DataTable SQLdata2 = db.ExecuteDataTable(SQLRecipe);
            string nowRecipe = "";
            if (SQLdata2.Rows.Count!=0) nowRecipe = SQLdata2.Rows[0]["newvalue"].ToString();
            */
            //-------------for test by LSC-------------//



            for (int i = 0; i < SQLdata.Rows.Count; i++)
            {
                WDSRule tmp_variable = new WDSRule();
                // data.Add();

                tmp_variable.name = SQLdata.Rows[i]["name"].ToString();
                tmp_variable.nameid = SQLdata.Rows[i]["wdsid"].ToString();
                /*
                //-------------for active Recipe by LSC-------------//
                if (SQLdata.Rows[i]["isAvtive"].ToString() == "1" && (nowRecipe != "" || nowRecipe != null))
                {
                    if (SQLdata.Rows[i]["recipename"].ToString() == nowRecipe)
                    {
                        tmp_variable.maxvalue = SQLdata.Rows[i]["upperl"].ToString();
                        tmp_variable.minvalue = SQLdata.Rows[i]["lowerl"].ToString();
                    }
                    else
                    {
                        tmp_variable.maxvalue = SQLdata.Rows[i]["maxvalue"].ToString();
                        tmp_variable.minvalue = SQLdata.Rows[i]["minvalue"].ToString();
                    }
                }
                else
                {
                    tmp_variable.maxvalue = SQLdata.Rows[i]["maxvalue"].ToString();
                    tmp_variable.minvalue = SQLdata.Rows[i]["minvalue"].ToString();
                }
                //-------------for active Recipe test by LSC-------------//
                */
                tmp_variable.maxvalue = SQLdata.Rows[i]["maxvalue"].ToString();
                tmp_variable.minvalue = SQLdata.Rows[i]["minvalue"].ToString();
                tmp_variable.type = SQLdata.Rows[i]["type"].ToString();
                if (SQLdata.Rows[i]["limitlength"].ToString() != "null") tmp_variable.limitlength = SQLdata.Rows[i]["limitlength"].ToString();

                if (SQLdata.Rows[i]["ischecked"].ToString() == "0")
                    tmp_variable.ischecked = false;
                else
                    tmp_variable.ischecked = true;

                //tmp_variable.recipename = SQLdata.Rows[i]["recipename"].ToString();
                //tmp_variable.isActive = SQLdata.Rows[i]["isAvtive"].ToString();
                data.Add(tmp_variable);

            }

            /*
            //-------------for test by LSC-------------//
            for (int t = 0; t < data.Count; t++)
            {
                if (data[t].recipename != "" && data[t].recipename != null && data[t].recipename != nowRecipe) data.RemoveAt(t);

            }
            //-------------for test by LSC-------------//
            */

            return data;
        }
 
    }

}
public class AjaxWipDataEQP
{
    public string lot { get; set; }
    public string wds { get; set; }
    public string employee { get; set; }
    public string lot_extra { get; set; }
    public string PN { get; set; }
    public string Recipe { get; set; }
    public List<AjaxWipDataName> DataPara { get; set; }

}
public class AjaxWipDataName
{
    public string Name { get; set; }
    public string Value { get; set; }

}
public class ReturnResult
{
    public bool Succ { get; set; }
    public int Errorcount { get; set; }
    public string ErrorMsg { get; set; }
}
public class WDSRule
{
    public string name { get; set; }
    public string nameid { get; set; }
    public string type { get; set; }
    public string maxvalue { get; set; }
    public string minvalue { get; set; }

    public string limitlength { get; set; }
    public string recipename { get; set; }

    public string isActive { get; set; }
    public bool ischecked { get; set; }
}
public class EqpHoldInfo
{
    //设备编号
    public string SubEqpID { get; set; }
    //设备Hold原因
    public string HoldReason { get; set; }
    public string ahNewComments { get; set; }
}

