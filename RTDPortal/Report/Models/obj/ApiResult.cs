using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace Report
{

    /// <summary>
    /// API呼叫時，傳回的統一物件
    /// </summary>
    public class ApiResult
    {
        /// <summary>
        /// 執行成功與否
        /// </summary>
        public bool Succ { get; set; }
        /// <summary>
        /// 結果代碼(0000=成功，其餘為錯誤代號)
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 錯誤訊息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 資料時間
        /// </summary>
        public DateTime DataTime { get; set; }
        /// <summary>
        /// 資料本體
        /// </summary>
        public object Content { get; set; }

        /// <summary>
        /// 初始化物件
        /// </summary>
        public ApiResult()
        {
            DataTime = DateTime.Now;
        }

        /// <summary>
        /// 建立成功結果
        /// </summary>
        /// <param name="data"></param>
        public ApiResult(object data)
        {
            Code = "0000";
            Succ = true;
            DataTime = DateTime.Now;
            Content = data;
        }

        /// <summary>
        /// 建立失敗結果
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// /// <param name="Con"></param>
        public ApiResult(string code, string message,string Con)
        {
            Code = code;
            Succ = false;
            this.DataTime = DateTime.Now;
            Content = Con;
            Message = message;
        }
    }
    public class ApiResultInPlan
    {
        /// <summary>
        /// 執行成功與否
        /// </summary>
        public bool bSucc { get; set; }
        /// <summary>
        /// 結果代碼(0000=成功，其餘為錯誤代號)
        /// </summary>
        public string strCode { get; set; }
        /// <summary>
        /// 錯誤訊息
        /// </summary>
        public string strMsg { get; set; }
        /// <summary>
        /// 資料時間
        /// </summary>
        public DateTime DataTime { get; set; }
        /// <summary>
        /// 資料本體
        /// </summary>
        public object Content { get; set; }

        /// <summary>
        /// 初始化物件
        /// </summary>
        public ApiResultInPlan()
        {
            DataTime = DateTime.Now;
        }

        /// <summary>
        /// 建立成功結果
        /// </summary>
        /// <param name="data"></param>
        public ApiResultInPlan(object data)
        {
            strCode = "0000";
            bSucc = true;
            DataTime = DateTime.Now;
            Content = data;
        }

        /// <summary>
        /// 建立失敗結果
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// /// <param name="Con"></param>
        public ApiResultInPlan(string code, string message, string Con)
        {
            strCode = code;
            bSucc = false;
            this.DataTime = DateTime.Now;
            Content = Con;
            strMsg = message;
        }
    }
}
