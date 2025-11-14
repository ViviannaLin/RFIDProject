using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Web;
using Avary.Utils.DB;
using System.Reflection;
using System.Data;

namespace Report
{
    public static class DBHelpExt
    {
        private static DbConnection _conn;
        private static DbCommand _Cmd;
        private static DbTransaction _Tran;
        private static int InsertQty = 200;

        /// <summary>
        /// 設定單次Insert插入筆數，預設200
        /// </summary>
        /// <param name="qty"></param>
        public static void SetInsertQty(this DBHelper db, int qty)
        {
            InsertQty = qty;
        }

        /// <summary>
        /// 創建交易區塊
        /// </summary>
        /// <param name="db"></param>
        public static void CreateTransaction(this DBHelper db)
        {
            _conn = db.CreateConnection();
            _conn.Open();
            _Cmd = _conn.CreateCommand();
            _Tran = _conn.BeginTransaction();
            _Cmd.Connection = _conn;
            //Cmd.CommandTimeout = 5;
            _Cmd.Transaction = _Tran;
        }

        /// <summary>
        /// 結束交易區塊
        /// </summary>
        /// <param name="db"></param>
        public static void ColseTransaction(this DBHelper db)
        {
            _Tran.Dispose();
            _conn.Close();
        }

        /// <summary>
        /// 提交
        /// </summary>
        /// <param name="db"></param>
        public static void Commit(this DBHelper db)
        {
            _Tran.Commit();
            _conn.Close();
        }

        /// <summary>
        /// 回滾
        /// </summary>
        /// <param name="db"></param>
        public static void Rollback(this DBHelper db)
        {
            _Tran.Rollback();
            _conn.Close();
        }

        /// <summary>
        /// 執行語句
        /// </summary>
        /// <param name="db"></param>
        /// <param name="CmdStr"></param>
        public static void ExecuteCommand(this DBHelper db, string CmdStr)
        {
            _Cmd.CommandText = CmdStr;
            _Cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// 執行語句
        /// </summary>
        /// <param name="db"></param>
        /// <param name="CmdStr"></param>
        public static void ExecuteCommand(this DBHelper db, List<string> CmdStr)
        {
            foreach (string str in CmdStr)
            {
                _Cmd.CommandText = str;
                _Cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// 釋放連線
        /// </summary>
        /// <param name="db"></param>
        public static void Dispose(this DBHelper db)
        {
            _conn.Close();
        }

        /// <summary>
        /// 將list或object插入數據庫
        /// </summary>
        /// <param name="db"></param>
        /// <param name="Datas">資料對象</param>
        /// <param name="TableName">表名</param>
        /// <param name="AutoCommit">是否自動提交</param>
        public static void InsertTable(this DBHelper db, object Datas, string TableName = null, bool AutoCommit = false)
        {
            //暫存數量
            List<string> Columns = new List<string>();
            List<string> Values = new List<string>();
            string SqlCmd = string.Empty;

            try
            {
                //判斷是否為List
                IEnumerable<object> list = Datas as IEnumerable<object>;
                if (list != null)
                //若是List則逐筆處理
                {
                    List<string> InsertCmd = new List<string>();//存Into ......value ......內容
                    int ind = 0;//計量變量
                    var fObj = list.First();
                    foreach (var obj in list)
                    {
                        if (obj.Equals(fObj) && TableName == null) { TableName = obj.GetType().Name; }//取物件名稱當表名

                        //依計量數進行插入動作
                        if (ind % InsertQty == 0 && ind >= InsertQty)
                        {
                            SqlCmd = string.Format(@"insert all {0} SELECT * FROM dual", string.Join(" ", InsertCmd));//指令語句
                            db.ExecuteCommand(SqlCmd);//執行語句
                            InsertCmd.Clear();//清除已插入之內容
                        }
                        //取得object屬性名及值

                        var GetGetPropertys = GetPropertys(obj);
                        foreach (var dic in GetGetPropertys)
                        {
                            Columns.Add(dic.Key);
                            Values.Add(dic.Value);
                        }
                        InsertCmd.Add(string.Format("Into {0}({1}) Values('{2}') ", TableName, string.Join(",", Columns), string.Join("','", Values)));//添加Into ......value ......內容
                        ind++;
                    }
                    SqlCmd = string.Format(@"insert all {0} SELECT * FROM dual", string.Join(" ", InsertCmd));//指令語句
                    db.ExecuteCommand(SqlCmd);//執行語句
                }
                else
                //非List單筆處理
                {
                    //取得object屬性名及值
                    var GetGetPropertys = GetPropertys(Datas);
                    if (TableName == null) { TableName = Datas.GetType().Name; };//取物件名稱
                    foreach (var dic in GetGetPropertys)
                    {
                        Columns.Add(dic.Key);
                        Values.Add(dic.Value);
                    }
                    SqlCmd = string.Format("insert into {0}({1}) Values('{2}')", TableName, string.Join(",", Columns), string.Join("','", Values));//指令語句
                    db.ExecuteCommand(SqlCmd);//執行語句
                }
                //若為自動Commit則進行提交
                if (AutoCommit) { db.Commit(); };
            }
            catch (Exception ex)
            {
                db.Rollback();
                db.Dispose();
                throw new MyException("E9002", ex.Message);
            }
        }

        /// <summary>
        /// 依list或object修改數據庫
        /// </summary>
        /// <param name="db"></param>
        /// <param name="Datas">資料對象</param>
        /// <param name="TableName">表名</param>
        /// <param name="AutoCommit">是否自動提交</param>
        public static void UpdateTable(this DBHelper db, object Datas, string TableName = null, bool AutoCommit = false)
        {
            //暫存數量
            Dictionary<string, string> Propertys = new Dictionary<string, string>();
            List<string> Set = new List<string>();
            List<string> Where = new List<string>();

            List<TableKey> Keys = GetTableKeys(db, TableName);
            string SqlCmd = string.Empty;

            try
            {
                //判斷是否為List
                IEnumerable<object> list = Datas as IEnumerable<object>;
                if (list != null)
                //若是List則逐筆處理
                {
                    var fObj = list.First();
                    List<string> updateCmd = new List<string>();//存update....set.... where....內容
                    foreach (var obj in list)
                    {
                        if (obj.Equals(fObj) && TableName == null){TableName = obj.GetType().Name;}//取物件名稱當表名
                        Propertys = GetPropertys(obj);//取Propertys

                        //清除暫存List
                        Set.Clear();
                        Where.Clear();

                        //依Propertys產生設定字段
                        foreach (var p in Propertys)
                        {
                            if (Keys.Find(o => o.COLUMN_NAME == p.Key) != null)
                            //為key值
                            {
                                Where.Add(string.Format("{0}='{1}'", p.Key, p.Value));
                            }
                            else
                            //非key值
                            {
                                Set.Add(string.Format("{0}='{1}'", p.Key, p.Value));
                            }
                        }

                        SqlCmd = string.Format("update {0}  set {1} where {2}", TableName, string.Join(",", Set), string.Join(" And ", Where));
                        db.ExecuteCommand(SqlCmd);//執行語句
                    }
                }
                else
                //非List單筆處理
                {
                    Propertys = GetPropertys(Datas);//取Propertys
                    if (TableName == null) { TableName = Datas.GetType().Name; };//取物件名稱
                    //依Propertys產生設定字段
                    foreach (var p in Propertys)
                    {
                        if (Keys.Find(o => o.COLUMN_NAME == p.Key) != null)
                        //為key值
                        {
                            Where.Add(string.Format("{0}='{1}'", p.Key, p.Value));
                        }
                        else
                        //非key值
                        {
                            Set.Add(string.Format("{0}='{1}'", p.Key, p.Value));
                        }
                    }
                    SqlCmd = string.Format("update {0}  set {1} where {2}", TableName, string.Join(",", Set), string.Join(" And ", Where));
                    db.ExecuteCommand(SqlCmd);//執行語句
                }
                //若為自動Commit則進行提交
                if (AutoCommit) { db.Commit(); };
            }
            catch (Exception ex)
            {
                db.Rollback();
                db.Dispose();
                throw new MyException("E9002", ex.Message);
            }
        }

        /// <summary>
        /// 依list或object數據庫
        /// </summary>
        /// <param name="db"></param>
        /// <param name="Datas">資料對象</param>
        /// <param name="TableName">表名</param>
        /// <param name="AutoCommit">是否自動提交</param>
        public static void DeleteTable(this DBHelper db, object Datas, string TableName = null , bool AutoCommit = false)
        {
            db.CreateTransaction();
            //暫存數量
            Dictionary<string, string> Propertys = new Dictionary<string, string>();
            List<string> Where = new List<string>();

            List<TableKey> Keys = GetTableKeys(db, TableName);
            string SqlCmd = string.Empty;

            try
            {
                //判斷是否為List
                IEnumerable<object> list = Datas as IEnumerable<object>;
                if (list != null)
                //若是List則逐筆處理
                {
                    var fObj = list.First();
                    List<string> updateCmd = new List<string>();//存update....set.... where....內容
                    foreach (var obj in list)
                    {
                        if (obj.Equals(fObj) && TableName == null) { TableName = obj.GetType().Name; }//取物件名稱當表名
                        Propertys = GetPropertys(obj);//取Propertys

                        //清除暫存List
                        Where.Clear();

                        //依Propertys產生設定字段
                        foreach (var p in Propertys)
                        {
                            if (Keys.Find(o => o.COLUMN_NAME == p.Key) != null)
                            //為key值
                            {
                                Where.Add(string.Format("{0}='{1}'", p.Key, p.Value));
                            }
                        }

                        SqlCmd = string.Format("delete {0} where {1}", TableName, string.Join(" And ", Where));
                        db.ExecuteCommand(SqlCmd);//執行語句
                    }
                }
                else
                //非List單筆處理
                {
                    Propertys = GetPropertys(Datas);//取Propertys
                    if (TableName == null) { TableName = Datas.GetType().Name; };//取物件名稱
                    //依Propertys產生設定字段
                    foreach (var p in Propertys)
                    {
                        if (Keys.Find(o => o.COLUMN_NAME == p.Key) != null)
                        //為key值
                        {
                            Where.Add(string.Format("{0}='{1}'", p.Key, p.Value));
                        }
                    }
                    SqlCmd = string.Format("delete {0} where {1}", TableName, string.Join(" And ", Where));
                    db.ExecuteCommand(SqlCmd);//執行語句
                }
                //若為自動Commit則進行提交
                if (AutoCommit) { db.Commit(); };
                db.ColseTransaction();
            }
            catch (Exception ex)
            {
                db.Rollback();
                db.Dispose();
                db.ColseTransaction();
                throw new MyException("E9002", ex.Message);
            }
        }

        /// <summary>
        /// 將物件轉成Dictionary
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private static Dictionary<string, string> GetPropertys(object obj)
        {
            Dictionary<string, string> Result = new Dictionary<string, string>();

            var Propertys = obj.GetType().GetProperties();

            foreach (PropertyInfo p in Propertys)
            {
                Result.Add(p.Name, p.GetValue(obj, null).ToString());
            }
            return Result;
        }


        private static List<TableKey> GetTableKeys(DBHelper db, string TableName)
        {
            string SqlCmd = string.Format(@"SELECT C.OWNER, C.TABLE_NAME, D.POSITION, D.COLUMN_NAME 
                                            FROM ALL_CONSTRAINTS C 
                                            JOIN ALL_CONS_COLUMNS D ON C.OWNER = D.OWNER AND C.CONSTRAINT_NAME = D.CONSTRAINT_NAME
                                            WHERE C.CONSTRAINT_TYPE='P' And C.TABLE_NAME='{0}'", TableName);
            var Result = db.ExecuteList<TableKey>(SqlCmd);
            if (Result.Count == 0) { throw new MyException("E002", "Table必需要有Primary key值"); };
            return Result;
        }

    }

    public class TableKey
    {
        public string OWNER { get; set; }
        public string TABLE_NAME { get; set; }
        public string POSITION { get; set; }
        public string COLUMN_NAME { get; set; }
    }
}