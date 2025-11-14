using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Report.Respository;

namespace Report.Service
{
    /// <summary>
    /// 代碼相關服務
    /// </summary>
    public class CodeService 
    {
        /// <summary>
        /// 取得DB連線清單
        /// </summary>
        /// <returns></returns>
        public List<DB_DBInfo> GetConnectionStrings()
        {
            return Extension.GetConnectionStrings;
        }


        /// <summary>
        /// 取得DB Table清單
        /// </summary>
        /// <returns></returns>
        public List<DB_TableInfo> GetTables(IRequest RequestData)
        {
            var D = RequestData.Content.ToObject<DB_ColumnInfo>();

            return Extension.GetTables(D.TableInfo.DBInfo.Name);
        }

        /// <summary>
        /// 取得DB Column清單及程式碼
        /// </summary>
        /// <returns></returns>
        public object GetColumns(IRequest RequestData)
        {
            //1.取得RequestData的Content內容並轉型
            //2.傳入DB連線名及表名取得欄位清單
            //3.宣告實作物件
            //4.透過實作物件取得欄位程式碼
            //5.取得範例資料
            //6.組成物件並回傳

            //1.取得RequestData的Content內容並轉型
            var D = RequestData.Content.ToObject<DB_ColumnInfo>();

            //2.傳入DB連線名及表名取得欄位清單
            var lsColumns = Extension.GetColumns(D.TableInfo.DBInfo.Name, D.TableInfo.TableName);

            //3.宣告實作物件
            CodeRespository _CodeRespository = new CodeRespository();

            //4.透過實作物件取得欄位程式碼
            string ObjStr = _CodeRespository.CreatedObject_GetPropertyStr(lsColumns); ;

            //5.取得範例資料
            var SampleData = Extension.GetSampleData(D.TableInfo.DBInfo.Name, D.TableInfo.TableName);

            //6.組成物件並回傳
            var Result = new { ColumnData = lsColumns, ColumnCode = ObjStr, SampleData = SampleData };

            //Extension.logger.Trace("記Log");

            //throw new MyException("異常代碼", "異常訊息");

            return Result;
        }

    }
}