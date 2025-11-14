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
    public class ApiRequest
    {
        /// <summary>
        /// 调用接口来源
        /// </summary>
        public string From { get; set; }
        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public string DateTime { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }
        public string TransionID { get; set; }
    }
}