using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    /// <summary>
    /// 統一請求類型
    /// </summary>
    public class IRequest
    {
        /// <summary>
        /// 結果代碼(0000=成功，其餘為錯誤代號)
        /// </summary>
        public string From { get; set; }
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
        public string Content { get; set; }


    }
}