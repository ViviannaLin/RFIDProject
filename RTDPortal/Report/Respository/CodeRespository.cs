using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report.Respository
{
    /// <summary>
    /// CodeService實作
    /// </summary>
    public class CodeRespository
    {
        /// <summary>
        /// 依傳入的欄位資訊產生物件的屬性代碼
        /// </summary>
        /// <param name="cols"></param>
        /// <returns></returns>
        public string CreatedObject_GetPropertyStr(List<DB_ColumnInfo> cols)
        {
            string Result = string.Empty;

            //依傳入的欄位資訊逐筆產品程式碼
            foreach (DB_ColumnInfo column in cols)
            {
                //產生註釋
                Result += @"/// <summary>" + "\n";
                if (column.COMMENTS != null)
                {
                    Result += string.Format(@"/// {0} " + "\n", column.COMMENTS.Replace("\n", "").Replace("\t","").Replace("\r",""));
                }
                Result += @"/// </summary> " + "\n";

                //依類型產生屬性，目前只處理NUMBER及DATE，其他一律產生為string
                switch (column.DATA_TYPE)
                {
                    case "NUMBER":
                        Result += @"public decimal  " + column.COLUMN_NAME + " { get; set; } " + "\n";
                        break;
                    case "DATE":
                        Result += @"public DateTime " + column.COLUMN_NAME + " { get; set; } " + " \n";
                        break;
                    default:
                        Result += @"public string " + column.COLUMN_NAME + " { get; set; }" + " \n";
                        break;
                }
            }
            return Result;
        }

    }
}