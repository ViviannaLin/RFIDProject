using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    /// <summary>
    /// WebConfig內連線字串資訊
    /// </summary>
    public class DB_DBInfo
    {
        /// <summary>
        /// 連線字段名稱
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 連線字段內容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 連線類型
        /// </summary>
        public string Type { get; set; }
    }
}