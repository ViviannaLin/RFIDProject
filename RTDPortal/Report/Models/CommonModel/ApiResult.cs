/*=========================================================================================*/
/*  Date             Version         Author                        Desc                                                                                                                                 */
/*=======            =====           ========                      ========================*/
/*2020/03/27         V1.01           JedhaMHY                         //*/
/*=========================================================================================*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report.Models.CommonModel
{
    /// <summary>
    /// API呼叫时，传回统一类别
    /// </summary>
    public class ApiResult
    {
        /// <summary>
        /// 执行是否成功
        /// </summary>
        public bool bSucc { get; set; }
        /// <summary>
        /// 结果代码(0000=成功，其余为错误代码)
        /// </summary>
        public string strCode { get; set; }
        /// <summary>
        /// 错误讯息
        /// </summary>
        public string strMsg { get; set; }
        /// <summary>
        /// 资料时间
        /// </summary>
        public DateTime DataTime { get; set; }
        /// <summary>
        /// 资料详细内容
        /// </summary>
        public object Content { get; set; }

        public string TransionID { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ApiResult()
        {
            DataTime = DateTime.Now;
        }

        /// <summary>
        /// 建立成功结果
        /// </summary>
        /// <param name="data"></param>
        public ApiResult(object _data)
        {
            strCode = "0000";
            bSucc = true;
            DataTime = DateTime.Now;
            Content = _data;
        }

        /// <summary>
        /// 建立失败结果
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// /// <param name="Con"></param>
        public ApiResult(string _code, string _msg, object _data)
        {
            strCode = _code;
            bSucc = false;
            this.DataTime = DateTime.Now;
            Content = _data;
            strMsg = _msg;
        }

        public ApiResult(string _code, string _msg, object _data,string _transionid)
        {
            strCode = _code;
            bSucc = false;
            this.DataTime = DateTime.Now;
            Content = _data;
            strMsg = _msg;
            TransionID = _transionid;
        }
    }
}