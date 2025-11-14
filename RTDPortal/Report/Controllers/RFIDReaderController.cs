using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Configuration;
using Newtonsoft.Json;

namespace Report.Controllers
{
    /// <summary>
    /// QTime超時報警
    /// </summary>
    public class RFIDReaderController : Controller
    {
        //连接数据库
        Avary.Utils.DB.DBHelper db = new Avary.Utils.DB.DBHelper("CAMSTAR");

        public ActionResult LogInVerify()
        {
            try
            {
                string act = Request.QueryString["act"];
                string pwd = Request.QueryString["pwd"];
                ContentInfo info = new ContentInfo(); ;

                if (act == "admin" && pwd == "admin")
                    info.IsSuccess = true;
                else if (act == "vivian" && pwd == "asd0.123")
                    info.IsSuccess = true;
                else
                {
                    info = new ContentInfo();
                    info.IsSuccess = false;
                    info.Message = "账号密码错误！";
                }

                return new JsonResult()
                {
                    Data = Newtonsoft.Json.JsonConvert.SerializeObject(info),
                    MaxJsonLength = int.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                return Json(new { Result = false, Msx = ex.Message });
            }
        }

        public ActionResult LogInPortalVerify()
        {
            try
            {
                string act = Request.QueryString["act"];
                string pwd = Request.QueryString["pwd"];
                ContentInfo info = new ContentInfo(); ;

                if (act == "admin" && pwd == "admin")
                    info.IsSuccess = true;
                else
                {
                    info = new ContentInfo();
                    info.IsSuccess = false;
                    info.Message = "账号密码错误！";
                }

                return new JsonResult()
                {
                    Data = Newtonsoft.Json.JsonConvert.SerializeObject(info),
                    MaxJsonLength = int.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                return Json(new { Result = false, Msx = ex.Message });
            }
        }

        /// <summary>
        /// 接收 RFID 並回傳結果（依專案慣例以字串化 JSON 回傳）
        /// </summary>
        [HttpPost]
        public ActionResult ReceiveRFID(string rfid)
        {
            try
            {
                var trimmed = (rfid ?? string.Empty).Trim();
                var success = !string.IsNullOrEmpty(trimmed);

                var resp = new
                {
                    Success = success,
                    Rfid = trimmed,
                    Message = success ? "RFID接收成功" : "RFID不可為空",
                    Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                };

                return new JsonResult()
                {
                    Data = Newtonsoft.Json.JsonConvert.SerializeObject(resp),
                    MaxJsonLength = int.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        /// <summary>
        /// 接收 NFC（payload 與序號），依專案慣例回傳字串化 JSON。
        /// </summary>
        [HttpPost]
        public ActionResult ReceiveNFC(string rfid, string sn)
        {
            try
            {
                var payload = (rfid ?? string.Empty).Trim();
                var serial = (sn ?? string.Empty).Trim();
                var success = !string.IsNullOrEmpty(payload);

                var resp = new
                {
                    Success = success,
                    Rfid = payload,
                    Serial = serial,
                    Message = success ? "NFC接收成功" : "NFC Payload不可為空",
                    Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                };

                return new JsonResult
                {
                    Data = JsonConvert.SerializeObject(resp),
                    MaxJsonLength = int.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}