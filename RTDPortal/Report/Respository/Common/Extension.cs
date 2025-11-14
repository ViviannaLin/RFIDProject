using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using System.Configuration;
using Avary.Utils.DB;
using System.IO;
using NLog;
using Newtonsoft.Json.Linq;
using System.Data.Common;
using System.Reflection;

namespace Report
{
    /// <summary>
    /// 擴充靜態方法
    /// </summary>
    public static class Extension
    {

        public static Logger logger = NLog.LogManager.GetCurrentClassLogger();


        /// <summary>
        /// 將Json字串轉成指定類型
        /// </summary>
        /// <typeparam name="T">指定類型</typeparam>
        /// <param name="Content">Json字串</param>
        /// <returns></returns>
        public static T ToObject<T>(this string Content)
        {
            T o;
                o = JsonConvert.DeserializeObject<T>(Content);
                return o;
        }

        /// <summary>
        /// 取得WebConfig連線字段資訊
        /// </summary>
        public static List<DB_DBInfo> GetConnectionStrings
        {
            get
            {
                List<DB_DBInfo> ls = new List<DB_DBInfo>();
                var css = ConfigurationManager.ConnectionStrings;
                foreach(ConnectionStringSettings con in css)
                {
                    //不加入預設的LocalSqlServer連線
                    if (con.Name.Equals("LocalSqlServer"))
                    {
                        continue;
                    }
                    ls.Add(new DB_DBInfo { Name = con.Name, Type = con.ProviderName, Content = con.ConnectionString });
                }
                return ls; 
                
            }
        }

        /// <summary>
        /// 取得DB表清單
        /// </summary>
        public static List<DB_TableInfo> GetTables(string DBName)
        {
            var _DBHelp = new DBHelper(DBName);

            string SqlCmd = string.Format(@"select t.table_name TableName,t.comments ""Comment"" from user_tab_comments t order by table_name");

            List<DB_TableInfo> ls = _DBHelp.ExecuteList<DB_TableInfo>(SqlCmd);
         
            return ls;
        }

        /// <summary>
        /// 取得欄位資訊
        /// </summary>
        public static List<DB_ColumnInfo> GetColumns(string DBName,string TBName)
        {
            var _DBHelp = new DBHelper(DBName);
            string SqlCmd = string.Format(@"select a.COLUMN_NAME,a.DATA_TYPE,a.NULLABLE,b.comments from user_tab_columns a left join user_col_comments b on a.TABLE_NAME=b.table_name and a.COLUMN_NAME=b.column_name where a.TABLE_NAME='{0}'", TBName);
            List<DB_ColumnInfo> ls = _DBHelp.ExecuteList<DB_ColumnInfo>(SqlCmd);
            return ls;
        }

        /// <summary>
        /// 取得範例資料
        /// </summary>
        /// <param name="DBName"></param>
        /// <param name="TBName"></param>
        /// <returns></returns>
        public static object GetSampleData(string DBName, string TBName)
        {
            //宣告數據服務物件
            var _DBHelp = new DBHelper(DBName);
            //設定Sql字段
            string SqlCmd = string.Format(@"select * from {0} where rownum <=20", TBName);
            //宣告回傳物件
            object Result = new object();
            //使用using建立DB連線物件，以確保正常釋放連線資源
            using ( var conn = _DBHelp.CreateConnection())
            {
                var cmd = _DBHelp.CreateCommand();//產生連線
                cmd.Connection = conn;//綁定指令連線
                cmd.CommandText = SqlCmd;//綁定指令Sql字段
                conn.Open();//開始連線
                var DbRead = cmd.ExecuteReader();//讀取數據流

                //因欄位及表內容為動態，故用DataReader配合JArry進行物件的組合
                //產生欄位物件
                JArray Columns = new JArray();
                for (int i = 0; i < DbRead.FieldCount; i++)
                {
                    JObject Column = new JObject();
                    Column.Add("title", DbRead.GetName(i));
                    Column.Add("field","Column" + i);
                    Columns.Add(Column);
                }

                //產生資料物件
                JArray Datas = new JArray();
                while (DbRead.Read())
                {
                    JObject Data = new JObject();
                    for (int i = 0; i < DbRead.FieldCount; i++)
                    {
                        Data.Add("Column" + i, DbRead.GetValue(i).ToString());
                    }
                    Datas.Add(Data);
                }
                
                Result = new { Column = Columns, Data = Datas };//將查詢結果存入回傳物件
                conn.Close();//關閉連線
            }

            return Result;
        }


        
        /// <summary>
        /// 資料集合類型轉換方法，共有三種模式
        /// <para>1.相同屬性名自動對映</para>
        /// <para>__傳入參數：(資料集合)</para>
        /// <para>2.相同屬性名自動對映且依照手動對映集合修改</para>
        /// <para> __傳入參數：(資料集合,手動對映之資料集合)</para>
        /// <para>3.供依照手動對映集合進行對映</para>
        /// <para>__傳入參數：(資料集合,手動對映之資料集合,false)</para>
        /// </summary>
        /// <typeparam name="T">要轉換的類型</typeparam>
        /// <param name="ls">來源資料集合</param>
        /// <param name="MappingData">手動對映之資料集合(預設為null)</param>
        /// <param name="AutoMapping">是否自動對映(預設為true)</param>
        /// <returns></returns>
        public static List<T> ChangeClassTo<T>(object ls, List<ObjectMappingData> MappingData = null, bool AutoMapping = true)
            where T : new()
        {
            var lstoObj = new List<T>();

            //自動對映
            if (AutoMapping)
            {
                //取得傳入對象的類型
                IEnumerable<object> list = ls as IEnumerable<object>;
                if (list != null)
                {
                    foreach (var fromObj in list)
                    {
                        var obj = new T();
                        Type fromObjType = fromObj.GetType();
                        Type toObjType = obj.GetType();

                        foreach (PropertyInfo toProperties in toObjType.GetProperties())
                        {
                            //定義變數
                            string toPropertiesName = toProperties.Name;//目的屬性名稱
                            Type toPropertiesType = toObjType.GetProperty(toPropertiesName).PropertyType;//目的屬性類型
                            //若取得之目的屬性為null則結不處理
                            if (toPropertiesType == null) { continue; }
                            
                            //來源屬性類型
                            var fromProperties = fromObjType.GetProperty(toPropertiesName);
                            if (fromProperties == null) { continue; }//若来源无此属性则不处理
                            Type fromPropertiesType = fromProperties.PropertyType;

                            object fromValue = fromObjType.GetProperty(toPropertiesName).GetValue(fromObj, null);//來源屬性值

                            //判斷屬性是否符合，不符合則不處理
                            if (!toPropertiesType.Equals(fromPropertiesType)) { continue; }

                            obj.GetType().GetProperty(toPropertiesName).SetValue(obj, fromValue, null); //將傳填入obj
                        }
                        lstoObj.Add(obj);//將資料加入List
                    }
                }
            }

            //手動對映
            if (MappingData != null)
            {
                //如果未經過自動對映，則以新增的方式進行操作

                //取得傳入對象的類型
                IEnumerable<object> list = ls as IEnumerable<object>;
                if (list != null)
                {
                    int ind = 0;
                    foreach (var fromObj in list)
                    {
                        var obj = new T();
                        Type fromObjType = fromObj.GetType();
                        Type toObjType = obj.GetType();

                        foreach (var mData in MappingData)
                        {
                            string fromPropertiesName = mData.FromName;//來源屬性名稱
                            string toPropertiesName = mData.ToName;//目的屬性名稱
                            Type toPropertiesType = toObjType.GetProperty(toPropertiesName).PropertyType;//目的屬性類型
                            if (toPropertiesType == null) { continue; }//若取得目的屬性類型為null則不處理

                            //來源屬性類型
                            var fromProperties = fromObjType.GetProperty(fromPropertiesName);
                            if (fromProperties == null) { continue; }//若来源无此属性则不处理
                            Type fromPropertiesType = fromProperties.PropertyType;

                            if (fromPropertiesType == null) { continue; }//若取得來源屬性類型類型為null則不處理
                            object fromValue = fromObjType.GetProperty(fromPropertiesName).GetValue(fromObj, null);//來源屬性值

                            //判斷屬性是否符合，不符合直接結束本次迴圈
                            if (!toPropertiesType.Equals(fromPropertiesType)) { continue; }
                            //未經過自動對映，以新增的方式操作
                            if (!AutoMapping)
                            {
                                obj.GetType().GetProperty(toPropertiesName).SetValue(obj, fromValue, null); //將傳填入obj
                                lstoObj.Add(obj);//將資料加入List
                            }
                            //已經過自動對映，以修改的方式操作
                            else
                            {
                                lstoObj[ind].GetType().GetProperty(toPropertiesName).SetValue(lstoObj[ind], fromValue, null);//修改參數值
                            }
                        }
                        ind++;
                    }
                }
            }
            return lstoObj;
        }
    }


    

    /// <summary>
    /// 擴充Exception建構方法
    /// </summary>
    public class MyException : Exception
    {
        /// <summary>
        /// 實現統一異常訊息回傳
        /// </summary>
        /// <param name="ErrorCode">異常代碼</param>
        /// <param name="ErrorMessage">異常訊息</param>
        public MyException(string ErrorCode,string ErrorMessage):base(ErrorMessage)
        {
            HelpLink = ErrorCode;
        }
    }

    
}