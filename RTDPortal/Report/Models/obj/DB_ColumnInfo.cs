using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    /// <summary>
    /// DB欄位資訊
    /// </summary>
    public class DB_ColumnInfo
    {
        /// <summary>
        /// 表資訊
        /// </summary>
        public DB_TableInfo TableInfo { get; set; }
        /// <summary>
        /// 欄位名稱
        /// </summary>
        public string COLUMN_NAME { get; set; }
        /// <summary>
        /// 資料類型
        /// </summary>
        public string DATA_TYPE { get; set; }
        /// <summary>
        /// Is Null
        /// </summary>
        public string NULLABLE { get; set; }
        /// <summary>
        /// 備註
        /// </summary>
        public string COMMENTS { get; set; }

    }
}