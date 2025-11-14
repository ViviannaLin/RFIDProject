using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    /// <summary>
    /// DB表資訊
    /// </summary>
    public class DB_TableInfo
    {
        /// <summary>
        /// DB資訊
        /// </summary>
        public DB_DBInfo DBInfo { get; set; }
        /// <summary>
        /// 表名
        /// </summary>
        public string TableName { get; set; }
        /// <summary>
        /// 備註
        /// </summary>
        public string Comment { get; set; }
        /// <summary>
        /// 數據庫
        /// </summary>
        public string DBName { get; set; }
    }
}