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
using Report.Models.CommonModel;
using Newtonsoft.Json;
using System.Configuration;

namespace Report.Controllers
{
    /// <summary>
    /// K项缺失分布
    /// </summary>
    public class ZZ_LotWipDataFormController : Controller
    {
        //连接数据库
        Avary.Utils.DB.DBHelper db = new Avary.Utils.DB.DBHelper("CAMSTAR");
        Avary.Utils.DB.DBHelper EAPdb = new Avary.Utils.DB.DBHelper("EAPDBO");

        public ActionResult Index()//界面的预先准备
        {
            return View();
        }
        public ActionResult GetData_PN()
        {
            try
            {
                var data = ExecuteComboboxItem(@"select pb.productname from product pd 
                            left join productbase pb on pd.productbaseid=pb.productbaseid
                            where pd.objecttype='PN'");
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

                var SQLLot = string.Format(@"
                    
                    select distinct wn.wipdatanamename as name,
                                     wds.ahitemno as itemno,
                wds.ahprobase       as probase,
                wds.isrequired      as ischecked,
                wds.defaultvalue    as defaultvalue,
                wds.upperlimit    as maxvalue,
                wds.lowerlimit    as minvalue,
                uom.uomname         as uom,
                wn.fieldtype        as type,
                wn.wipdatanameid    as wdsid,
                wn.ahlimitoflength as limitlength,
                c.containername,
                wd.wipdatasetupname
                    from container c 
                        left join currentstatus cs on c.currentstatusid = cs.currentstatusid
                        left join ahSpecWipDataCheckItem wds on wds.ahitemspecid = cs.specid
                        left join a_wipdatasetup wd on wds.ahwipdatasetupid = wd.wipdatasetupid
                        left join a_wipequipmenthistory eqp on c.containerid = eqp.containerid and eqp.equipmentid = wds.ahequipmentid
                        left join a_wipdatasetupdetails wds on wd.wipdatasetupid=wds.wipdatasetupid
                        left join a_wipdataname wn on wn.wipdatanameid=wds.wipdatanameid
                        --left join a_adhocwipdatarecord a on a.ahrecordspecid=cs.specid and a.objectname=c.containername and a.wipdatasetupid=wd.wipdatasetupid
                        --left join a_adhocwipdatarecorddetails ad on ad.adhocwipdatarecordid=a.adhocwipdatarecordid
                        left join uom uom on uom.uomid = wds.ss_uomid                                      
                        where c.containername ='" + lot + "'" + " AND wd.wipdatasetupname = '" + wd + "'" +
                        " ORDER BY wds.ahitemno,c.containername, wd.wipdatasetupname ");

                List<WIPDataSetup> data = new List<WIPDataSetup>();
                DataTable SQLdata = db.ExecuteDataTable(SQLLot);
                for (int i = 0; i < SQLdata.Rows.Count; i++)
                {
                    //每个项目的相关info
                    WIPDataSetup tmp_variable = new WIPDataSetup();
                    // data.Add();

                    tmp_variable.name = SQLdata.Rows[i]["name"].ToString();
                    tmp_variable.probase = SQLdata.Rows[i]["probase"].ToString();
                    tmp_variable.itemno = SQLdata.Rows[i]["itemno"].ToString();
                 //   tmp_variable.probase = SQLdata.Rows[i]["probase"].ToString();
                    if (SQLdata.Rows[i]["ischecked"].ToString() == "0")
                        tmp_variable.ischecked = false;
                    else
                        tmp_variable.ischecked = true;
                    //获取最近一笔tracedata
                    tmp_variable.defaultvalue = SQLdata.Rows[i]["defaultvalue"].ToString();
                    string tracevalue = GetTraceData(lot, tmp_variable.name);
                    if (!string.IsNullOrEmpty(tracevalue))
                        tmp_variable.defaultvalue = tracevalue;
                    tmp_variable.maxvalue = SQLdata.Rows[i]["maxvalue"].ToString();
                    tmp_variable.minvalue = SQLdata.Rows[i]["minvalue"].ToString();
                    tmp_variable.uom = SQLdata.Rows[i]["uom"].ToString();
                    tmp_variable.type = SQLdata.Rows[i]["type"].ToString();
                    tmp_variable.wdsid = SQLdata.Rows[i]["wdsid"].ToString();
                    tmp_variable.limitlength = SQLdata.Rows[i]["limitlength"].ToString();
                    if (tmp_variable.type == "NUMBER" && tmp_variable.limitlength != null && tmp_variable.limitlength != "")
                    {
                        string count_of_float = SQLdata.Rows[i]["limitlength"].ToString();
                        string defaultFloat = "0.";
                        for (int fcount = 0; fcount < Convert.ToDouble(count_of_float); fcount++)
                            defaultFloat += "0";
                        tmp_variable.defaultvalue = defaultFloat;
                    }

                    if (tmp_variable.type == "NUMBER" && tmp_variable.limitlength != null && tmp_variable.limitlength != "")
                    {
                        string count_of_float = SQLdata.Rows[i]["limitlength"].ToString();
                        string defaultFloat = "0.";
                        for (int fcount = 0; fcount < Convert.ToDouble(count_of_float); fcount++)
                            defaultFloat += "0";
                        tmp_variable.defaultvalue = defaultFloat;
                    }


                    //为了画面呈现出现default的下拉选
                    var SQLValue = string.Format(@"select wds.wipdatasetupname,wdn.wipdatanamename,wdsv.datavalue from a_wipdatasetup wds
                        left join a_wipdatasetupdetails wdsd on wds.wipdatasetupid=wdsd.wipdatasetupid
                        left join a_wipdataname wdn on wdsd.wipdatanameid=wdn.wipdatanameid
                        left join a_wipdatasetupdetailsvalues wdsv on wdsd.wipdatasetupdetailsid=wdsv.wipdatasetupdetailsid
                        where wds.wipdatasetupname='{0}' and  wdn.wipdatanamename='{1}'", SQLdata.Rows[i]["wipdatasetupname"].ToString(), SQLdata.Rows[i]["name"].ToString());
                    DataTable SQLValiddata = db.ExecuteDataTable(SQLValue);
                    List<string> tmp_valid = new List<string>();
                    //tmp_valid.Add(new string('0', ' '));
                    for (int t = 0; t < SQLValiddata.Rows.Count; t++)
                    {

                        if (SQLValiddata.Rows[t]["datavalue"].ToString() != null && SQLValiddata.Rows[t]["datavalue"].ToString() != "")
                            tmp_valid.Add(SQLValiddata.Rows[t]["datavalue"].ToString());

                    }
                    tmp_variable.ValidValue = tmp_valid;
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
                ReturnResult rs = new ReturnResult();
                rs.ErrorMsg = ex.Message;
                return new JsonResult()
                {
                    Data = Newtonsoft.Json.JsonConvert.SerializeObject(rs),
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
        public ActionResult GetGridData(AjaxWipDataDaily Parameter)//前台传过来的data，data2
        {
            try
            {
                ApiResult ar = new ApiResult();
                CheckDatas dailyReport = new CheckDatas();
                dailyReport.Lot_Name = Parameter.lot;
                dailyReport.ReportName = Parameter.wds;
                dailyReport.WorkNo = Parameter.employee;
                string[] limitlength = new string[500];
                string[] wdType = new string[500];
                bool isHold = false;

                for (int i =0; i < Parameter.DataPara.Count; i++)
                {
                    CheckItem tmpdetail = new CheckItem();
                    tmpdetail.key = GetWipDataName(Parameter.DataPara[i].Name.ToString().Substring(0, 16));
                    tmpdetail.value = Parameter.DataPara[i].Value;
                    dailyReport.FieldItems.Add(tmpdetail);

                    //----------update by LSC 20230529----------//
                    var SQL = string.Format(@"
                        select wn.wipdatanamename, wsd.lowerlimitfailureaction, wsd.upperlimitfailureaction, wsd.upperlimit, wsd.lowerlimit, wsd.isrequired from a_wipdatasetup ws
                        left join a_wipdatasetupdetails wsd on wsd.wipdatasetupid = ws.wipdatasetupid
                        left join a_wipdataname wn on wn.wipdatanameid = wsd.wipdatanameid
                        where ws.wipdatasetupname= N'{0}'", dailyReport.ReportName);

                    DataTable getHold = db.ExecuteDataTable(SQL);

                    DataRow[] rowHold = getHold.Select("wipdatanamename='" + tmpdetail.key.ToString() + "'");

                    limitlength[i] = GetLimitLength(tmpdetail.key);
                    wdType[i] = GetType(tmpdetail.key);

                    if (!string.IsNullOrEmpty(rowHold[0].ItemArray[2].ToString()))
                    {

                        if (rowHold[0].ItemArray[2].ToString() == "HOLD") //upperlimitfailureaction
                        {
                            if (wdType[i] == "NUMBER")
                            {
                                if (!string.IsNullOrEmpty(tmpdetail.value.ToString()) && !string.IsNullOrEmpty(rowHold[0].ItemArray[3].ToString())) // upperlimit
                                {
                                    if (Convert.ToDouble(tmpdetail.value) > Convert.ToDouble(rowHold[0].ItemArray[3].ToString())) isHold = true;
                                }
                                else
                                {
                                    throw new Exception(tmpdetail.value.ToString() + " 欄位或該欄位的上限值設定為空");
                                }
                            }
                            else if (wdType[i] == "STRING")
                            {
                                if (!string.IsNullOrEmpty(tmpdetail.value.ToString()) && !string.IsNullOrEmpty(rowHold[0].ItemArray[3].ToString()))
                                {
                                    if (tmpdetail.value.ToString() != rowHold[0].ItemArray[3].ToString()) isHold = true;
                                }
                                else
                                {
                                    throw new Exception(tmpdetail.value.ToString() + " 欄位或該欄位的上限值設定為空");
                                }
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(rowHold[0].ItemArray[1].ToString()))
                    {
                        if (rowHold[0].ItemArray[1].ToString() == "HOLD") //lowerlimitfailureaction
                        {
                            if (wdType[i] == "NUMBER")
                            {
                                if (!string.IsNullOrEmpty(tmpdetail.value.ToString()) && !string.IsNullOrEmpty(rowHold[0].ItemArray[4].ToString())) // lowerlimit
                                {
                                    if (Convert.ToDouble(tmpdetail.value) < Convert.ToDouble(rowHold[0].ItemArray[4].ToString())) isHold = true;
                                }
                                else
                                {
                                    throw new Exception(tmpdetail.value.ToString() + " 欄位或該欄位的下限值設定為空");
                                }
                            }
                            else if (wdType[i] == "STRING")
                            {
                                if (!string.IsNullOrEmpty(tmpdetail.value.ToString()) && !string.IsNullOrEmpty(rowHold[0].ItemArray[4].ToString()))
                                {
                                    if (tmpdetail.value.ToString() != rowHold[0].ItemArray[4].ToString()) isHold = true;
                                }
                                else
                                {
                                    throw new Exception(tmpdetail.value.ToString() + " 欄位或該欄位的下限值設定為空");
                                }
                            }
                        }
                    }
                    //----------update by LSC 20230529----------//


                    if (wdType[i] == "NUMBER")
                    {

                        //----------update by LSC 20230522----------//
                        string value = "";
                        value = Convert.ToString(tmpdetail.value);
                        if (limitlength[i] != null && limitlength[i] != "" && Convert.ToInt32(limitlength[i]) > 0)
                        {
                            if (value != null)
                            {
                                if (!value.Contains('.'))
                                {
                                    throw new Exception("點檢項目 : " + Convert.ToString(tmpdetail.key) + "需為小數!");
                                }
                                else
                                {
                                    string[] splitvalue = value.Split('.');
                                    if (splitvalue[1].Count() != Convert.ToInt32(limitlength[i]))
                                    {
                                        throw new Exception("點檢項目 : " + Convert.ToString(tmpdetail.key) + "小數位數不符!");
                                    }
                                }
                            }
                            else
                            {
                                if (rowHold[0].ItemArray[5].ToString() == "1")
                                {
                                    throw new Exception("必填項'" + tmpdetail.key + "'未填，請確認!");
                                }
                            }
                        }
                        else
                        {
                            if (value == null)
                            {
                                if (rowHold[0].ItemArray[5].ToString() == "1")
                                {
                                    throw new Exception("必填項'" + tmpdetail.key + "'未填，請確認!");
                                }
                            }
                        }
                        //----------update by LSC 20230522----------//
                    }
                    else if (wdType[i] == "STRING")
                    {
                        if (tmpdetail.value == null)
                        {
                            if (rowHold[0].ItemArray[5].ToString() == "1")
                            {
                                throw new Exception("必填項'" + tmpdetail.key + "'未填，請確認!");
                            }
                        }
                    }
                }




                string strErrorMsg = "";
                ar = Public.CallAPIServicet<CheckDatas>(ConfigurationManager.AppSettings["APP_IP"], ConfigurationManager.AppSettings["APP_Port_APP"], "Report_InputDatas", "Report_DailyReport", dailyReport, out strErrorMsg);

                ContentInfo info;
                if (strErrorMsg == null || strErrorMsg == "")
                {
                    info = JsonConvert.DeserializeObject<ContentInfo>(ar.Content.ToString());
                    if (info.IsSuccess == false)
                    {
                        info.Message = info.ExceptionData.Description;
                    }
                }
                else
                {
                    info = new ContentInfo();
                    info.IsSuccess = false;
                    info.Message = strErrorMsg;
                }
                if (info.IsSuccess == false)
                {
                    info.Message = info.ExceptionData.Description;
                }
                JsonResult error_data = CheckWipDataSetup(Parameter) as JsonResult;
                ReturnResult error_msg = Newtonsoft.Json.JsonConvert.DeserializeObject<ReturnResult>(error_data.Data.ToString());
                string[] sArray = ar.Content.ToString().Split('/');
                if (sArray.Length > 2 && sArray[1].ToInt() > 0)
                {
                    LotHoldInfo LOTHold = new LotHoldInfo();
                    LOTHold.lotid = dailyReport.Lot_Name;
                    LOTHold.HoldReason = "LotCheck";
                    LOTHold.ahComments = "生產日報表-" + dailyReport.ReportName + ":  有  " + sArray[1] + "  項超標進行設備(" + dailyReport.Lot_Name + ")Hold"+ error_msg.ErrorMsg;
                    LOTHold.ahAutoHoldSystemName = "APP";
                    if(isHold == true)  ar = Public.CallAPIServicet<LotHoldInfo>(ConfigurationManager.AppSettings["APP_IP"], ConfigurationManager.AppSettings["APP_Port_APP"], "SPC_LotHoldReport", "Report_DailyReportCheck", LOTHold, out strErrorMsg);

                    info.Message = "提交成功，但在项目中发现有" + sArray[1] + "笔超標！";
                }
                info = JsonConvert.DeserializeObject<ContentInfo>(ar.Content.ToString());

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


      
        public ActionResult CheckWipDataSetup(AjaxWipDataDaily Parameter)
        {
            try {
                ApiResult ar = new ApiResult();
                CheckDatas LotCheck = new CheckDatas();
                LotCheck.Lot_Name = Parameter.lot;
                LotCheck.ReportName = Parameter.wds;
                LotCheck.WorkNo = Parameter.employee;
                string[] limitlength = new string[500];

                if (LotCheck.WorkNo == null || LotCheck.WorkNo == "")
                {
                    throw new Exception("工号不可为空");
                }

                for (int i = 0; i < Parameter.DataPara.Count; i++)
                {
                    CheckItem tmpdetail = new CheckItem();
                    tmpdetail.key = GetWipDataName(Parameter.DataPara[i].Name.ToString().Substring(0, 16));
                    tmpdetail.value = Parameter.DataPara[i].Value;
                    limitlength[i] = GetLimitLength(tmpdetail.key);
                    LotCheck.FieldItems.Add(tmpdetail);
                }
                ReturnResult rs = new ReturnResult();
                rs.Errorcount = 0;
                rs.ErrorMsg = "";
                rs.Succ = true;
                List<WDSRule> data = GetWipdataRule(LotCheck.ReportName, LotCheck.Lot_Name);
                for (int i = 0; i < LotCheck.FieldItems.Count; i++)
                {
                    int index = data.FindIndex(x => x.name == LotCheck.FieldItems[i].key);
                    if (data[index].type == "NUMBER")
                    {

                        //----------update by LSC 20230522----------//
                        string value = "";
                        value = Convert.ToString(LotCheck.FieldItems[i].value);
                        if (limitlength[i] != null && limitlength[i] != "")
                        {
                            if (value != null)
                            {
                                if (!value.Contains('.'))
                                {
                                    throw new Exception("點檢項目 : " + Convert.ToString(LotCheck.FieldItems[i].key) + "需為小數!");
                                }
                                else
                                {
                                    string[] splitvalue = value.Split('.');
                                    if (splitvalue[1].Count() != Convert.ToInt32(limitlength[i]))
                                    {
                                        throw new Exception("點檢項目 : " + Convert.ToString(LotCheck.FieldItems[i].key) + "小數位數不符!");
                                    }
                                }
                            }
                        }
                        //----------update by LSC 20230522----------//
                        if (value != null)
                        {
                            if (!string.IsNullOrEmpty(data[index].maxvalue))
                            {
                                if (Convert.ToDouble(LotCheck.FieldItems[i].value) > Convert.ToDouble(data[index].maxvalue))
                                {
                                    rs.ErrorMsg += data[index].name + "超过上限!";
                                    rs.Errorcount++;
                                    rs.Succ = false;
                                }
                            }
                            if (!string.IsNullOrEmpty(data[index].minvalue))
                            {
                                if (Convert.ToDouble(LotCheck.FieldItems[i].value) < Convert.ToDouble(data[index].minvalue))
                                {
                                    rs.ErrorMsg += data[index].name + "低于下限!";
                                    rs.Errorcount++;
                                    rs.Succ = false;
                                }
                            }
                        }
                        else
                        {
                            if (data[index].ischecked)
                            {
                                rs.ErrorMsg += data[index].name + "為必填項!";
                                rs.Errorcount++;
                                rs.Succ = false;
                            }
                        }

                    }
                    else if (data[index].type == "STRING")
                    {
                        string value = "";
                        value = Convert.ToString(LotCheck.FieldItems[i].value);
                        if (value != null) {
                            if (!string.IsNullOrEmpty(data[index].maxvalue))
                            {
                                if (LotCheck.FieldItems[i].value != data[index].maxvalue)
                                {
                                    rs.ErrorMsg += data[index].name + "不符合答案!";
                                    rs.Errorcount++;
                                    rs.Succ = false;
                                }
                                else
                                {
                                    if (!string.IsNullOrEmpty(data[index].minvalue))
                                    {
                                        if (LotCheck.FieldItems[i].value != data[index].minvalue)
                                        {
                                            rs.ErrorMsg += data[index].name + "不符合答案!";
                                            rs.Errorcount++;
                                            rs.Succ = false;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (data[index].ischecked)
                            {
                                rs.ErrorMsg += data[index].name + "為必填項!";
                                rs.Errorcount++;
                                rs.Succ = false;
                            }
                        }

                    }

                }
                return new JsonResult()
                {
                    Data = Newtonsoft.Json.JsonConvert.SerializeObject(rs),
                    MaxJsonLength = int.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                };
            }
            catch (Exception ex)
            {
                ReturnResult rs = new ReturnResult();
                rs.ErrorMsg = ex.Message;
                return new JsonResult()
                {
                    Data = Newtonsoft.Json.JsonConvert.SerializeObject(rs),
                    MaxJsonLength = int.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                };
            }
        }
        public List<WDSRule> GetWipdataRule(string wds, string lotname)
        {

            string wd = wds;
            string lot = lotname;
            var SQLLot = string.Format(@" select distinct wn.wipdatanamename as name,
                                     wds.displaysequence as itemno,
                wds.ahprobase       as probase,
                wds.isrequired      as ischecked,
                wds.defaultvalue    as defaultvalue,
                wds.upperlimit    as maxvalue,
                wds.lowerlimit    as minvalue,
                uom.uomname         as uom,
                wn.fieldtype        as type,
                wn.wipdatanameid    as wdsid,
                c.containername,
                wd.wipdatasetupname
                    from container c 
                        left join currentstatus cs on c.currentstatusid = cs.currentstatusid
                        left join ahSpecWipDataCheckItem wds on wds.ahitemspecid = cs.specid
                        left join a_wipdatasetup wd on wds.ahwipdatasetupid = wd.wipdatasetupid
                        left join a_wipequipmenthistory eqp on c.containerid = eqp.containerid and eqp.equipmentid = wds.ahequipmentid
                        left join a_wipdatasetupdetails wds on wd.wipdatasetupid=wds.wipdatasetupid
                        left join a_wipdataname wn on wn.wipdatanameid=wds.wipdatanameid
                        left join uom uom on uom.uomid = wds.ss_uomid                                      
                        where c.containername ='" + lot + "'" + " AND wd.wipdatasetupname = '" + wd + "'" +
                        " ORDER BY wds.displaysequence,c.containername, wd.wipdatasetupname");
            List<WDSRule> data = new List<WDSRule>();
            DataTable SQLdata = db.ExecuteDataTable(SQLLot);
            for (int i = 0; i < SQLdata.Rows.Count; i++)
            {
                WDSRule tmp_variable = new WDSRule();
                // data.Add();

                tmp_variable.name = SQLdata.Rows[i]["name"].ToString();
                tmp_variable.nameid = SQLdata.Rows[i]["wdsid"].ToString();
                tmp_variable.maxvalue = SQLdata.Rows[i]["maxvalue"].ToString();
                tmp_variable.minvalue = SQLdata.Rows[i]["minvalue"].ToString();
                tmp_variable.type = SQLdata.Rows[i]["type"].ToString();
                data.Add(tmp_variable);

            }
            return data;
        }
        public string GetTraceData(string lot, string wipdataname)
        {
            string sqlstringpara = string.Format(@"select rd.resourcename as eqpid,para.ahsvid as svid from container c 
                                                inner join currentstatus cs on cs.currentstatusid=c.currentstatusid
                                                inner join a_wiplot wip on c.containerid=wip.containerid and wip.specid=cs.specid
                                                inner join a_wipequipmenthistory wipe on wip.wiplotid=wipe.wiplotlinkid
                                                left join resourcedef rd on rd.parentresourceid=wipe.equipmentid
                                                left join aheqpparamsets para on para.equipmentid=rd.resourceid
                                                inner join a_wipdataname wdn on wdn.wipdatanameid=para.ahwipdatanameid
                                                where c.containername='{0}' and wdn.wipdatanamename='{1}'", lot, wipdataname);
            DataTable SQLParadata = db.ExecuteDataTable(sqlstringpara);
            string tracevalue = "";
            if (SQLParadata.Rows.Count != 0 && !string.IsNullOrEmpty(SQLParadata.Rows[0]["eqpid"].ToString()) && !string.IsNullOrEmpty(SQLParadata.Rows[0]["svid"].ToString()))
            {
                string sqlstring = string.Format(@"select a.value from (select t.sub_eqp_id as eqpname,
                                       to_char(t.date_time, 'yyyy-mm-dd HH:MM:SS') as datet,
                                       t.item_id as svid,
                                       t.item_value as value
                                  from EAP_EQP_TRACE t
                                 where sub_eqp_id = '{0}'
                                   and item_id = '{1}'
                                   order by t.date_time desc) a where rownum=1", SQLParadata.Rows[0]["eqpid"].ToString(), SQLParadata.Rows[0]["svid"].ToString());
                DataTable SQLTracedata = EAPdb.ExecuteDataTable(sqlstring);
                if (SQLTracedata != null && SQLTracedata.Rows.Count>0)
                {
                    if (SQLTracedata.Rows[0]["value"] == DBNull.Value)
                        tracevalue = "";
                    else
                        tracevalue = SQLTracedata.Rows[0]["value"].ToString();
                }
                else
                    tracevalue = "";
            }


            return tracevalue;
        }
    }

}
public class AjaxWipDataDaily
{
    public string lot { get; set; }
    public string wds { get; set; }
    public string employee { get; set; }
    public List<AjaxWipDataName> DataPara { get; set; }

}
public class CheckDatas
{
    public string WorkNo { get; set; }//工號
    public string ReportName { get; set; }//數據採集項目集名稱
    public string reportcode { get; set; }//數據採集項目集ID
    public string Lot_Name { get; set; }//批號
    public string ServiceType { get; set; }
    public string ExtraLot { get; set; }
    public string PN { get; set; }
    public string Recipe { get; set; }
    public List<CheckItem> FieldItems { get; set; }//所有項目
    public CheckDatas()
    {
        FieldItems = new List<CheckItem>();
    }
}
public class CheckItem
{
    public string key { get; set; }
    public string value { get; set; }
}
public class ContentInfo
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
    public ExceptionData ExceptionData { get; set; }

}
public class ExceptionData
{
    public int Code { get; set; }
    public string Description { get; set; }
    public string Source { get; set; }
    public int ExceptionLevel { get; set; }
    public List<ExceptionParameters> ExceptionParameters { get; set; }//所有項目
    public ExceptionData()
    {
        ExceptionParameters = new List<ExceptionParameters>();
    }
}
public class ExceptionParameters
{
    public string Name { get; set; }
    public string Value { get; set; }
}
public class LotHoldInfo
{
    //设备编号
    public string lotid { get; set; }
    //设备Hold原因
    public string HoldReason { get; set; }
    public string ahComments { get; set; }
    public string ahAutoHoldSystemName { get; set; }
}

