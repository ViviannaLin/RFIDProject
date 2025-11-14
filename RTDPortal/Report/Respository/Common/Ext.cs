using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Avary.Utils.DB;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Data;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Data.Common;
using Oracle.ManagedDataAccess.Client;

namespace Report
{
    public static class Ext
    {

        public static object ToObject(this DataTable tb)
        {
            List<object> ls = new List<object>();

            foreach (DataRow r in tb.Rows)
            {
                Dictionary<string, string> dic = new Dictionary<string, string>();
                foreach (DataColumn c in tb.Columns)
                {
                    dic.Add(c.ColumnName, r[c.ColumnName].ToString());
                }
                ls.Add(dic);
            }

            return ls;
        }

        public static string ToInStr(this string str)
        {
            string InStr = string.Empty;

            string[] _str = str.Split(',');

            return "'" + string.Join("','", _str) + "'";
        }

        public static DataTable ToDataTable(this string Jstr)
        {
            DataTable Result = new DataTable();

            JArray _Jarry = new JArray();

            if (Jstr != null && Jstr != "") { _Jarry = JArray.Parse(Jstr); };

            JObject J = _Jarry[0].ToString().ToJObject();

            foreach (var dr in J.Properties())
            {
                Result.Columns.Add(dr.Name);
            }

            foreach (JObject dr in _Jarry)
            {
                DataRow nR = Result.NewRow();

                foreach (var p in J.Properties())
                {
                    nR[p.Name] = dr[p.Name];
                }

                Result.Rows.Add(nR);
            }

            return Result;
        }

        public static JObject ToJObject(this string Jstr)
        {
            JObject J = new JObject();
            if (Jstr != null && Jstr != "") { J = JObject.Parse(Jstr); };
            return J;
        }

        public static DataTable sort(this DataTable _tb, string[] ColunmName)
        {
            DataView tbView = _tb.DefaultView;
            tbView.Sort = string.Join(",", ColunmName) + " ASC";
            DataTable tb = tbView.ToTable(true, ColunmName);
            return tb;
        }


        public static DataTable Distinct(this DataTable _tb, string[] ColunmName)
        {
            DataView tbView = _tb.DefaultView;
            DataTable tb = tbView.ToTable(true, ColunmName);
            return tb;
        }

        public static DataTable Distinct(this DataTable _tb, string[] ColunmName, string Sort)
        {
            DataView tbView = _tb.DefaultView;
            tbView.Sort = Sort;
            DataTable tb = tbView.ToTable(true, ColunmName);
            return tb;
        }

        public static decimal Executedecimal(this DBHelper _db, string SqlCmd)
        {
            decimal R = 0;
            var data = _db.ExecuteDataTable(SqlCmd);
            if (data.Rows.Count == 0)
            {
                R = 0;
            }
            else
            {
                decimal.TryParse(data.Rows[0][0].ToString(), out R);
            }
            return R;
        }

        public static void AddColumn(this DataTable tb, DataTableColumns col)
        {
            var tmptb = tb.Copy();
            tb.Clear();

            foreach (var c in col.Column)
            {
                tb.Columns.Add(c);
            }

            foreach (DataRow dr in tmptb.Rows)
            {
                var nRow = tb.NewRow();
                foreach (DataColumn c in tmptb.Columns)
                {
                    nRow[c.ColumnName] = dr[c.ColumnName];
                }
                tb.Rows.Add(nRow);
            }
        }

        /// <summary>
        /// EasyUi Datagrid EditModule方法封裝
        /// </summary>
        /// <param name="db">數據庫服務</param>
        /// <param name="Datas">封裝資料</param>
        /// <param name="TableName">表名</param>
        /// <returns></returns>
        public static string TableEdit(this DBHelper db, string Datas, string TableName)
        {
            string Msg = string.Empty;

            JObject _Data = JObject.Parse(Datas);

            JObject NewData = JObject.Parse(_Data["NewData"].ToString());
            List<string> ColumnType_Date = new List<string>();


            string Act = _Data["Act"].ToString();

            string SqlCmd = string.Empty;

            switch (Act)
            {
                case "Add":
                    List<string> Columns = new List<string>();
                    List<string> Val = new List<string>();

                    foreach (var dr in NewData.Properties())
                    {
                        Columns.Add(dr.Name);
                        Val.Add(dr.Value.ToString());
                    }
                    SqlCmd = string.Format("Insert into {0}({1}) Values('{2}')", TableName, string.Join(",", Columns), string.Join("','", Val));
                    Msg = "新增完成";
                    break;

                case "Update":
                    List<string> UpdStr = new List<string>();
                    List<string> WhereStr = new List<string>();
                    JObject OldData = JObject.Parse(_Data["OldData"].ToString());

                    //取得DataType為Date的欄位
                    var data = db.ExecuteDataTable(string.Format("select * from all_tab_columns where data_type='DATE' and table_name='{0}'", TableName.ToUpper()));
                    foreach (DataRow dr in data.Rows)
                    {
                        ColumnType_Date.Add(dr["COLUMN_NAME"].ToString().ToUpper());
                    }



                    foreach (var dr in NewData.Properties())
                    {
                        string updSetStr = string.Empty;

                        updSetStr = string.Format("{0}='{1}'", dr.Name, dr.Value);

                        //處理Date類型欄位
                        var IsDate = ColumnType_Date.Find(delegate (string str) { return str.ToUpper() == dr.Name.ToUpper(); });
                        if (IsDate != null)
                        {
                            if (dr.Value.ToString().Length > 10)
                            {
                                updSetStr = string.Format("{0}=to_date('{1}','yyyy-mm-dd hh24:mi:ss')'", dr.Name, dr.Value);
                            }
                            else
                            {
                                updSetStr = string.Format("{0}=to_date('{1}','yyyy-mm-dd')", dr.Name, dr.Value);
                            }
                        }

                        UpdStr.Add(updSetStr);
                    }


                    foreach (var dr in OldData.Properties())
                    {
                        string updWhereStr = string.Empty;
                        updWhereStr = string.Format("{0}='{1}'", dr.Name, dr.Value);

                        //處理空值
                        if (dr.Value.ToString() == "")
                        {
                            updWhereStr = string.Format("nvl({0},5e039) = 5e039", dr.Name);
                        }

                        //處理Date類型欄位
                        var IsDate = ColumnType_Date.Find(delegate (string str) { return str.ToUpper() == dr.Name.ToUpper(); });
                        if (IsDate != null)
                        {
                            if (dr.Value.ToString().Length > 10)
                            {
                                updWhereStr = string.Format("{0}=to_date('{1}','yyyy-mm-dd hh24:mi:ss')'", dr.Name, dr.Value);
                            }
                            else
                            {
                                updWhereStr = string.Format("{0}=to_date('{1}','yyyy-mm-dd')", dr.Name, dr.Value);
                            }
                        }

                        WhereStr.Add(updWhereStr);
                    }

                    SqlCmd = string.Format("update {0} set {1} where {2}", TableName, string.Join(",", UpdStr), string.Join(" and ", WhereStr));
                    Msg = "修改完成";
                    break;
                case "Del":
                    JObject dOldData = JObject.Parse(_Data["OldData"].ToString());
                    List<string> DelWhere = new List<string>();
                    data = db.ExecuteDataTable(string.Format("select * from all_tab_columns where data_type='DATE' and table_name='{0}'", TableName.ToUpper()));
                    foreach (DataRow dr in data.Rows)
                    {
                        ColumnType_Date.Add(dr["COLUMN_NAME"].ToString().ToUpper());
                    }

                    foreach (var dr in dOldData.Properties())
                    {
                        string delWhereStr = string.Empty;
                        delWhereStr = string.Format("{0}='{1}'", dr.Name, dr.Value);

                        //處理空值
                        if (dr.Value.ToString() == "")
                        {
                            delWhereStr = string.Format("nvl({0},5e039) = 5e039", dr.Name);
                        }

                        //處理Date類型欄位
                        var IsDate = ColumnType_Date.Find(delegate (string str) { return str.ToUpper() == dr.Name.ToUpper(); });
                        if (IsDate != null)
                        {
                            if (dr.Value.ToString().Length > 10)
                            {
                                delWhereStr = string.Format("{0}=to_date('{1}','yyyy-mm-dd hh24:mi:ss')'", dr.Name, dr.Value);
                            }
                            else
                            {
                                delWhereStr = string.Format("{0}=to_date('{1}','yyyy-mm-dd')", dr.Name, dr.Value);
                            }
                        }

                        DelWhere.Add(delWhereStr);
                    }

                    SqlCmd = string.Format("delete from  {0} where {1}", TableName, string.Join(" and ", DelWhere));
                    Msg = "刪除完成";
                    break;
                default:
                    break;
            }
            db.ExecuteNonQuery(SqlCmd);
            return Msg;

        }



        /// <summary>
        /// 取已配置數據的RPTFt_QC對象設定相關格式
        /// </summary>
        /// <param name="obj"></param>
        public static void SetOption(this RPTFt_QC obj)
        {
            var tb = obj.Datas;

            eChartsFt cht = new eChartsFt();

            cht.grid.left = "5%";
            cht.grid.right = "0";

            //設定標題
            cht.title.show = false;
            //設定X軸坐標：将每个栏位的名称放进X轴
            cht.xAxis.data.Add(tb.Columns[1].ColumnName.ToString() + "M");
            cht.xAxis.data.Add(tb.Columns[2].ColumnName.ToString() + "M");
            cht.xAxis.data.Add(tb.Columns[3].ColumnName.ToString() + "M");
            cht.xAxis.data.Add("");
            cht.xAxis.data.Add(tb.Columns[4].ColumnName.ToString() + "W");
            cht.xAxis.data.Add(tb.Columns[5].ColumnName.ToString() + "W");
            cht.xAxis.data.Add(tb.Columns[6].ColumnName.ToString() + "W");
            cht.xAxis.data.Add(tb.Columns[7].ColumnName.ToString() + "W");
            cht.xAxis.data.Add(tb.Columns[8].ColumnName.ToString() + "W");
            cht.xAxis.data.Add("");
            cht.xAxis.data.Add(tb.Columns[9].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[10].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[11].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[12].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[13].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[14].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[15].ColumnName.ToString());

            cht.xAxis.axisLabel.interval = "0";
            cht.xAxis.axisLabel.textStyle.fontSize = 16;

            //設定Y軸坐標
            var y1 = new eChartsFt._yAxis();
            y1.name = "良率";
            y1.type = "value";
            y1.axisLabel.textStyle.fontSize = 14;
            cht.yAxis.Add(y1);

            //設定圖型內容

            foreach (DataRow dr in tb.Rows)
            {
                var ChtData = new eChartsFt._series();
                ChtData.name = dr[0].ToString();
                ChtData.type = "line";
                ChtData.label.normal.formatter = "{c}%";//加後綴
                ChtData.label.normal.textStyle.fontSize = 16;
                ChtData.itemStyle.normal.color = null;
                ChtData.lineStyle.normal.width = 5;

                //設定圖例
                cht.legend.data.Add(dr[0].ToString());

                ChtData.data.Add(dr[1].ToString());
                ChtData.data.Add(dr[2].ToString());
                ChtData.data.Add(dr[3].ToString());
                ChtData.data.Add(null);
                ChtData.data.Add(dr[4].ToString());
                ChtData.data.Add(dr[5].ToString());
                ChtData.data.Add(dr[6].ToString());
                ChtData.data.Add(dr[7].ToString());
                ChtData.data.Add(dr[8].ToString());
                ChtData.data.Add(null);
                ChtData.data.Add(dr[9].ToString());
                ChtData.data.Add(dr[10].ToString());
                ChtData.data.Add(dr[11].ToString());
                ChtData.data.Add(dr[12].ToString());
                ChtData.data.Add(dr[13].ToString());
                ChtData.data.Add(dr[14].ToString());
                ChtData.data.Add(dr[15].ToString());

                cht.series.Add(ChtData);//插入圖型內容
            }

            obj.Chart = cht;

            //设定DataGrid的列名
            DataGrid dg = new DataGrid();
            List<Column> col = new List<Column>();
            col.Add(new Column { title = "項目", field = tb.Columns[0].ColumnName.ToString(), halign = "left", align = "left", width = "8%" });

            col.Add(new Column { title = tb.Columns[1].ColumnName.ToString() + "M", field = tb.Columns[1].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[2].ColumnName.ToString() + "M", field = tb.Columns[2].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[3].ColumnName.ToString() + "M", field = tb.Columns[3].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = "", field = "e1", halign = "right", align = "right", width = "1%" });

            col.Add(new Column { title = tb.Columns[4].ColumnName.ToString() + "W", field = tb.Columns[4].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[5].ColumnName.ToString() + "W", field = tb.Columns[5].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[6].ColumnName.ToString() + "W", field = tb.Columns[6].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[7].ColumnName.ToString() + "W", field = tb.Columns[7].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[8].ColumnName.ToString() + "W", field = tb.Columns[8].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = "", field = "e2", halign = "right", align = "right", width = "1%" });

            col.Add(new Column { title = tb.Columns[9].ColumnName.ToString(), field = tb.Columns[9].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[10].ColumnName.ToString(), field = tb.Columns[10].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[11].ColumnName.ToString(), field = tb.Columns[11].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[12].ColumnName.ToString(), field = tb.Columns[12].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[13].ColumnName.ToString(), field = tb.Columns[13].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[14].ColumnName.ToString(), field = tb.Columns[14].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[15].ColumnName.ToString(), field = tb.Columns[15].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            dg.columns.Add(col);

            dg.fitColumns = true;
            dg.autoRowHeight = true;

            //设定DataGrid的行值
            List<object> RowsData = new List<object>();
            foreach (DataRow r in tb.Rows)
            {
                Dictionary<string, string> Data = new Dictionary<string, string>();
                foreach (DataColumn Col in tb.Columns)
                {
                    if (Col.ColumnName == "" || Col.ColumnName == "Item")
                    {
                        Data.Add(Col.ColumnName.ToString().Replace("/", ""), r[Col.ColumnName].ToString());
                    }
                    else
                    {
                        Data.Add(Col.ColumnName.ToString().Replace("/", ""), r[Col.ColumnName].ToString() + "%");
                    }


                }
                RowsData.Add(Data);
            }

            dg.data = RowsData;

            obj.DataGrid = dg;

            obj.Datas = null;
        }
        /// <summary>
        /// 取已配置數據的RPTWIP_QC對象設定相關格式
        /// </summary>
        /// <param name="obj"></param>
        public static void SetOption(this RPTWIP_QC obj)
        {
            var tb = obj.Datas;

            eChartsFt cht = new eChartsFt();

            cht.grid.left = "2%";
            cht.grid.right = "0";

            //設定標題
            cht.title.show = false;
            //設定X軸坐標：将每个栏位的名称放进X轴
            for (int i = 0; i < tb.Columns.Count-1; i++)
            {
                cht.xAxis.data.Add(tb.Columns[i + 1].ColumnName.ToString());
            }
            //cht.xAxis.axisLabel.interval = "0";
           // cht.xAxis.axisLabel.rotate = 90;
            //cht.xAxis.axisLabel.textStyle.fontSize = 9;

            //設定Y軸坐標
            var y1 = new eChartsFt._yAxis();
            y1.name = "WIP数量(PNL)";
            y1.type = "value";
            y1.axisLabel.textStyle.fontSize = 15;
            y1.axisLabel.interval = "0";
            cht.yAxis.Add(y1);

            //設定圖型內容
            foreach (DataRow dr in tb.Rows)
            {
                var ChtData = new eChartsFt._series();
                ChtData.name = dr[0].ToString();
                if (ChtData.name== "WIP(PNL)") {
                    ChtData.type = "bar";
                    ChtData.itemStyle.normal.color = null;
                }
                else
                {
                    ChtData.type = "line";
                    ChtData.itemStyle.normal.color = null;
                }
                //ChtData.label.normal.formatter = "{c}%";//加後綴
                ChtData.label.normal.textStyle.fontSize = 12;
                
                ChtData.lineStyle.normal.width = 3;

                //設定圖例
                cht.legend.data.Add(dr[0].ToString());

                for (int i = 0; i < tb.Columns.Count-1; i++)
                {
                    if (ChtData.name == "WIP(PNL)")
                    {
                        var item = new eChartsFt._dataStyle();
                        item.value = dr[i + 1].ToString();
                        item.itemStyle = new eChartsFt.data_itemstyle() { color = "#3cb371" };
                        var d1 = double.Parse(dr[i + 1].ToString() == "" ? "0" : dr[i + 1].ToString());
                        var d2 = double.Parse(tb.Rows[1][i + 1].ToString() == "" ? "0" : tb.Rows[1][i + 1].ToString());
                        if (d1 > d2)
                        {
                            item.itemStyle.color = "#ff0000";
                        }
                        ChtData.data.Add(item);
                    }
                    else
                    {
                        ChtData.data.Add(dr[i + 1].ToString());
                    }
                }
                cht.series.Add(ChtData);//插入圖型內容
            }

            obj.Chart = cht;



            //分为多个DataGrid
            if (tb.Columns.Count > 25)
            {
                DataGrid dg1 = new DataGrid();/*遍历DataGrid1的列名*/
                List<Column> col1 = new List<Column>();
                col1.Add(new Column { title = "項目", field = tb.Columns[0].ColumnName.ToString(), halign = "left", align = "left", width = "4%" });
                for (int i = 1; i < 25; i++)
                {
                    col1.Add(new Column { title = tb.Columns[i].ColumnName.ToString(), field = tb.Columns[i].ColumnName.ToString().Replace("/", "").Replace("+", ""), halign = "left", align = "left", width = "4%" });
                }
                dg1.columns.Add(col1);
                dg1.fitColumns = false;
                dg1.autoRowHeight = true;
                dg1.fit = false;

                DataGrid dg2 = new DataGrid();/*遍历DataGrid2的列名*/
                List<Column> col2 = new List<Column>();
                for (int i = 25; i < tb.Columns.Count; i++)
                {
                    col2.Add(new Column { title = tb.Columns[i].ColumnName.ToString(), field = tb.Columns[i].ColumnName.ToString().Replace("/", "").Replace("+", ""), halign = "left", align = "left", width = "4%" });
                }
                dg2.columns.Add(col2);
                dg2.fitColumns = false;
                dg2.autoRowHeight = true;
                dg2.fit = false;
                //设定DataGrid的行值
                List<object> RowsData1 = new List<object>();/*遍历RowsData1值*/
                                                            //   foreach (DataRow r in tb.Rows)
                foreach (DataRow r in tb.Rows)
                {
                    Dictionary<string, string> Data = new Dictionary<string, string>();
                    for (int i = 0; i < 25; i++)
                    {
                        Data.Add(tb.Columns[i].ColumnName.ToString().Replace("/", "").Replace("+", ""), r[tb.Columns[i].ColumnName].ToString());
                    }
                    RowsData1.Add(Data);
                }
                dg1.data = RowsData1;
                obj.DataGrid1 = dg1;

                List<object> RowsData2 = new List<object>();/*遍历RowsData2值*/
                foreach (DataRow r in tb.Rows)
                {
                    Dictionary<string, string> Data = new Dictionary<string, string>();
                    for (int i = 25; i < tb.Columns.Count; i++)
                    {
                        Data.Add(tb.Columns[i].ColumnName.ToString().Replace("/", "").Replace("+", ""), r[tb.Columns[i].ColumnName].ToString());
                    }
                    RowsData2.Add(Data);
                }
                dg2.data = RowsData2;
                obj.DataGrid2 = dg2;
            }
            else {
                DataGrid dg1 = new DataGrid();/*遍历DataGrid1的列名*/
                List<Column> col1 = new List<Column>();
                col1.Add(new Column { title = "項目", field = tb.Columns[0].ColumnName.ToString(), halign = "left", align = "left", width = "4%" });
                for (int i = 1; i < tb.Columns.Count; i++)
                {
                    col1.Add(new Column { title = tb.Columns[i].ColumnName.ToString(), field = tb.Columns[i].ColumnName.ToString().Replace("/", "").Replace("+", ""), halign = "left", align = "left", width = "4%" });
                }
                dg1.columns.Add(col1);
                dg1.fitColumns = false;
                dg1.autoRowHeight = true;
                dg1.fit = false;

                List<object> RowsData1 = new List<object>();/*遍历RowsData1值*/
                foreach (DataRow r in tb.Rows)
                {
                    Dictionary<string, string> Data = new Dictionary<string, string>();
                    foreach (DataColumn Col in tb.Columns)
                    {
                        Data.Add(Col.ColumnName.ToString().Replace("/", "").Replace("+", ""), r[Col.ColumnName].ToString());
                    }
                    RowsData1.Add(Data);
                }
                dg1.data = RowsData1;
                obj.DataGrid1 = dg1;

            }
            obj.Datas = null;
        }

        public static DataGrid ExecuteDataGrid(this DBHelper db, string SqlCmd)
        {
            var Datas = db.ExecuteDataTable(SqlCmd);

            DataGrid dg = new DataGrid();
            List<Column> col = new List<Column>();

            int i = 0;
            foreach (DataColumn c in Datas.Columns)
            {
                col.Add(new Column { title = c.ColumnName, field = "C" + i.ToString(), halign = "center", align = "left", });//LKY：我看到data的field都是C1、C2、C3……我真的有點無語
                i++;
            }
            dg.columns.Add(col);

            dg.fitColumns = true;
            dg.autoRowHeight = true;
            dg.SqlCmd = SqlCmd;


            List<object> RowsData = new List<object>();

            foreach (DataRow r in Datas.Rows)
            {
                i = 0;
                Dictionary<string, string> Data = new Dictionary<string, string>();
                foreach (DataColumn Col in Datas.Columns)
                {
                    Data.Add("C" + i.ToString(), r[Col.ColumnName].ToString());
                    i++;
                }
                RowsData.Add(Data);
            }
            dg.data = RowsData;

            return dg;
        }
        /// <summary>
        /// 下面這個方法，劉凱雲添加的。（比如我的列是：specID,需要看到的列頭是：工序代碼）所以將表格的title由參數傳過來，然後列的Field是數據庫查詢語句的列名。這是一種比較好的方式！！！
        /// </summary>
        /// <param name="db"></param>
        /// <param name="SqlCmd"></param>
        /// <param name="titleNameArr">表格的列名</param>
        /// <returns></returns>
        public static DataGrid ExecuteDataGrid_new(this DBHelper db, string SqlCmd,string[] titleNameArr)
        {
            var Datas = db.ExecuteDataTable(SqlCmd);

            DataGrid dg = new DataGrid();
            List<Column> col = new List<Column>();
            if (titleNameArr != null && Datas.Columns.Count == titleNameArr.Length)
            {
                for (int x = 0; x < Datas.Columns.Count; x++)
                {
                    col.Add(new Column { title = titleNameArr[x], width = Math.Floor(Convert.ToDouble( 100 / titleNameArr.Length)) + "%", field = Datas.Columns[x].ColumnName, halign = "center", align = "left", });
                }
            }
            else
            {
                foreach (DataColumn c in Datas.Columns)
                {
                    col.Add(new Column { title = c.ColumnName, width = Math.Floor(Convert.ToDouble(100 / titleNameArr.Length)) + "%", field = c.ColumnName, halign = "center", align = "left", });
                }
            }
            dg.columns.Add(col);

            dg.fitColumns = true;
            dg.autoRowHeight = true;
            dg.SqlCmd = SqlCmd;


            List<object> RowsData = new List<object>();

            foreach (DataRow r in Datas.Rows)
            {
                int i = 0;
                Dictionary<string, string> Data = new Dictionary<string, string>();
                foreach (DataColumn Col in Datas.Columns)
                {
                    Data.Add(Col.ColumnName, r[Col.ColumnName].ToString());
                    i++;
                }
                RowsData.Add(Data);
            }
            dg.data = RowsData;

            return dg;
        }



        /// 讀取數據庫資料，並轉換成DataGrid不分頁格式
        /// </summary>
        /// <param name="db"></param>
        /// <param name="SqlCmd"></param>
        /// <returns></returns>
        public static object ExecuteDataList(this DBHelper db, string SqlCmd)
        {
            var Datas = db.ExecuteDataTable(SqlCmd);

            //將查詢到的結果轉入分頁格式物件內
            List<object> RowsData = new List<object>();
            foreach (DataRow r in Datas.Rows)
            {
                Dictionary<string, string> Data = new Dictionary<string, string>();
                foreach (DataColumn Col in Datas.Columns)
                {
                    Data.Add(Col.ColumnName.ToString(), r[Col.ColumnName].ToString());
                }
                RowsData.Add(Data);
            }

            var obj = new { SqlCmd = SqlCmd, rows = RowsData };

            return obj;
        }

        /// <summary>
        /// DataTable轉換成DataGrid不分頁格式
        /// </summary>
        /// <param name="db"></param>
        /// <returns></returns>
        public static object ToDataList(this DataTable db)
        {

            List<object> RowsData = new List<object>();
            foreach (DataRow r in db.Rows)
            {
                Dictionary<string, string> Data = new Dictionary<string, string>();
                foreach (DataColumn Col in db.Columns)
                {
                    Data.Add(Col.ColumnName.ToString(), r[Col.ColumnName].ToString());
                }
                RowsData.Add(Data);
            }

            var obj = new { rows = RowsData };

            return obj;
        }

        /// <summary>
        /// 讀取數據庫資料，並轉換成DataGrid分頁格式
        /// </summary>
        /// <param name="db">數據庫服務</param>
        /// <param name="SqlCmd">查詢指令</param>
        /// <param name="row">每頁資料筆數</param>
        /// <param name="page">第幾頁</param>
        /// <returns></returns>
        public static DataGridFt ExecutePageData(this DBHelper db, string SqlCmd, int row, int page)
        {
            //計算分頁取得第幾筆資料
            var Datas = db.ExecuteDataTable(SqlCmd);
            //建立分頁格式物件
            DataGridFt pd = new DataGridFt();

            //計算分頁取得第幾筆資料
            int startRecord = (row * (page - 1));
            int maxRecords = (startRecord + row);
            startRecord = startRecord == 1 ? 0 : startRecord;
            maxRecords = maxRecords > Datas.Rows.Count ? Datas.Rows.Count : maxRecords;

            pd.total = Datas.Rows.Count;

            //將查詢到的結果轉入分頁格式物件內
            List<object> RowsData = new List<object>();
            for (int r = startRecord; r < maxRecords; r++)
            // for (int r = 0; r < row; r++)
            {
                Dictionary<string, string> Data = new Dictionary<string, string>();
                foreach (DataColumn Col in Datas.Columns)
                {
                    Data.Add(Col.ColumnName.ToString(), Datas.Rows[r][Col.ColumnName].ToString());
                }
                RowsData.Add(Data);
            }

            pd.rows = RowsData;
            pd.SqlCmd = SqlCmd;

            return pd;
        }

        /// <summary>
        /// 將DataTable轉換成DataGrid分頁格式
        /// </summary>
        /// <param name="Datas">數據源</param>
        /// <param name="row">每頁資料筆數</param>
        /// <param name="page">第幾頁</param>
        /// <returns></returns>
        public static DataGridFt ToPageData(this DataTable Datas, int row, int page)
        {
            DataGridFt pd = new DataGridFt();



            //計算分頁取得第幾筆資料
            int startRecord = (row * (page - 1));
            int maxRecords = (startRecord + row);
            startRecord = startRecord == 1 ? 0 : startRecord;
            maxRecords = maxRecords > Datas.Rows.Count ? Datas.Rows.Count : maxRecords;

            //建立分頁格式物件


            pd.total = Datas.Rows.Count;//設定總筆數

            //將查詢到的結果轉入分頁格式物件內
            List<object> RowsData = new List<object>();

            for (int r = startRecord; r < maxRecords; r++)
            {
                Dictionary<string, string> Data = new Dictionary<string, string>();
                foreach (DataColumn Col in Datas.Columns)
                {
                    Data.Add(Col.ColumnName.ToString(), Datas.Rows[r][Col.ColumnName].ToString());
                }
                RowsData.Add(Data);
            }



            pd.rows = RowsData;

            return pd;
        }

        /// <summary>
        /// 讀取數據庫資料，並轉成Combobox物件格式
        /// </summary>
        /// <param name="db">數據庫服務</param>
        /// <param name="TableName">表格名稱</param>
        /// <param name="ColumnName">欄位名稱</param>
        /// <returns></returns>
        public static List<ComboboxFt> ExecuteComboboxItem(this DBHelper db, string TableName, string ColumnName)
        {
            //設定查詢指令
            string SqlCmd = string.Format("select distinct {0} from {1} order by {0}", ColumnName, TableName);

            //取得查詢結果
            DataTable tb = db.ExecuteDataTable(SqlCmd);

            //卡控只能查詢一個欄位
            if (tb.Columns.Count > 1)
            {
                throw new Exception("Combobox控件查詢欄位數量只能為1");
            }

            //將查詢結果轉入Combobox格式物件
            List<ComboboxFt> ls = new List<ComboboxFt>();
            ls.Add(new ComboboxFt(0, ""));//第一筆強制設為空字串
            int i = 1;
            foreach (DataRow dr in tb.Rows)
            {
                ls.Add(new ComboboxFt(i, dr[0].ToString()));
                i++;
            }

            return ls;
        }

        /// <summary>
        /// 讀取數據庫資料，並轉成Combobox物件格式
        /// </summary>
        /// <param name="db">數據庫服務</param>
        /// <param name="TableName">表格名稱</param>
        /// <param name="ColumnName">欄位名稱</param>
        /// <returns></returns>
        public static List<ComboboxFt> ToComboboxFt(this DataTable db, string ColumnName)
        {

            //將查詢結果轉入Combobox格式物件
            List<ComboboxFt> ls = new List<ComboboxFt>();
            ls.Add(new ComboboxFt(0, ""));//第一筆強制設為空字串
            int i = 1;
            foreach (DataRow dr in db.Rows)
            {
                ls.Add(new ComboboxFt(i, dr[0].ToString()));
                i++;
            }

            return ls;
        }

        /// <summary>
        /// DataTable批量插入數據庫
        /// </summary>
        /// <param name="db">數據庫服務</param>
        /// <param name="tb">欲插入的DataTable數據源，TableName必需與數據庫表名相同</param>
        public static void InsertDataTable(this DBHelper db, DataTable tb)
        {
            //建立連線交易服務
            var conn = db.CreateConnection();
            conn.Open();
            var cmd = db.CreateCommand();
            var Tran = conn.BeginTransaction();
            cmd.Connection = conn;
            cmd.Transaction = Tran;

            try
            {
                //取得欄位名稱，供生成插入指令用
                List<string> Columns = new List<string>();
                foreach (DataColumn col in tb.Columns)
                {
                    Columns.Add(col.ColumnName);
                }

                //依DataTable數據源逐筆產生指入指令並執行插入
                foreach (DataRow row in tb.Rows)
                {
                    //產生插入資料字段
                    List<string> val = new List<string>();
                    foreach (string col in Columns)
                    {
                        val.Add(row[col].ToString());
                    }
                    string SqlCmd = string.Format(@"insert into {0}({1}) values('{2}')", tb.TableName, string.Join(",", Columns), string.Join("','", val));
                    cmd.CommandText = SqlCmd;
                    cmd.ExecuteNonQuery();//執行插入
                }

                Tran.Commit();//提交
                conn.Close();
            }
            catch (Exception ex)
            {
                Tran.Rollback();//插入若有錯誤即回滾
                conn.Close();
                throw new Exception(ex.Message);
            }
        }
        /// <summary>
        /// 批量處理數據庫語句
        /// </summary>
        /// <param name="db"></param>
        /// <param name="list"></param>
        public static void OperationData(this DBHelper db, List<string> list)
        {
            //建立連線交易服務
            var conn = db.CreateConnection();
            conn.Open();
            var cmd = db.CreateCommand();
            var Tran = conn.BeginTransaction();
            cmd.Connection = conn;
            cmd.Transaction = Tran;

            try
            {
                foreach (string SqlCmd in list)
                {
                    cmd.CommandText = SqlCmd;
                    cmd.ExecuteNonQuery();//執行插入
                }
                Tran.Commit();//提交
                conn.Close();
            }
            catch (Exception ex)
            {
                Tran.Rollback();//插入若有錯誤即回滾
                conn.Close();
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// 讀取上傳的Excl檔，並轉成DataTable
        /// </summary>
        /// <param name="file">上傳的檔案流</param>
        /// <returns></returns>
        public static DataTable ReadExcel(this HttpPostedFileBase file)
        {
            string FileName = file.FileName;
            string[] sp = FileName.Split('.');

            if (sp[1] == "xls")
            {
                return file.InputStream.ReadExcel2003();
            }
            else if (sp[1] == "xlsx")
            {
                return file.InputStream.ReadExcel2007();
            }
            else
            {
                throw new Exception("附檔名不為Excel格式");
            }
            ;
        }

        #region Excel操作相關功能
        public static DataTable ReadExcel2003(this System.IO.Stream file)
        {
            DataTable dt = new DataTable();
            HSSFWorkbook hssfworkbook = new HSSFWorkbook(file);
            ISheet sheet = hssfworkbook.GetSheetAt(0);

            //表头
            IRow header = sheet.GetRow(sheet.FirstRowNum);
            List<int> columns = new List<int>();
            for (int i = 0; i < header.LastCellNum; i++)
            {
                object obj = GetValueTypeForXLS(header.GetCell(i) as HSSFCell);
                if (obj == null || obj.ToString() == string.Empty)
                {
                    dt.Columns.Add(new DataColumn("Columns" + i.ToString()));
                    //continue;
                }
                else
                    dt.Columns.Add(new DataColumn(obj.ToString()));
                columns.Add(i);
            }
            //数据
            for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
            {
                DataRow dr = dt.NewRow();
                bool hasValue = false;
                foreach (int j in columns)
                {
                    dr[j] = GetValueTypeForXLS(sheet.GetRow(i).GetCell(j) as HSSFCell);
                    if (dr[j] != null && dr[j].ToString() != string.Empty)
                    {
                        hasValue = true;
                    }
                }
                if (hasValue)
                {
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        /// <summary>
        /// 获取单元格类型(xls)
        /// </summary>
        /// <param name="cell"></param>
        /// <returns></returns>
        private static object GetValueTypeForXLS(HSSFCell cell)
        {
            if (cell == null)
                return null;
            switch (cell.CellType)
            {
                case CellType.Blank: //BLANK:
                    return null;
                case CellType.Boolean: //BOOLEAN:
                    return cell.BooleanCellValue;
                case CellType.Numeric: //NUMERIC:
                    return cell.NumericCellValue;
                case CellType.String: //STRING:
                    return cell.StringCellValue;
                case CellType.Error: //ERROR:
                    return cell.ErrorCellValue;
                case CellType.Formula: //FORMULA:
                default:
                    return "=" + cell.CellFormula;
            }
        }

        /// <summary>
        /// 将Excel文件中的数据读出到DataTable中(xlsx)
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public static DataTable ReadExcel2007(this System.IO.Stream file)
        {
            DataTable dt = new DataTable();
            //using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read))
            //{
            XSSFWorkbook xssfworkbook = new XSSFWorkbook(file);
            ISheet sheet = xssfworkbook.GetSheetAt(0);

            //表头
            IRow header = sheet.GetRow(sheet.FirstRowNum);
            List<int> columns = new List<int>();
            for (int i = 0; i < header.LastCellNum; i++)
            {
                object obj = GetValueTypeForXLSX(header.GetCell(i) as XSSFCell);
                if (obj == null || obj.ToString() == string.Empty)
                {
                    dt.Columns.Add(new DataColumn("Columns" + i.ToString()));
                    //continue;
                }
                else
                    dt.Columns.Add(new DataColumn(obj.ToString()));
                columns.Add(i);
            }
            //数据
            for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
            {
                DataRow dr = dt.NewRow();
                bool hasValue = false;
                foreach (int j in columns)
                {
                    dr[j] = GetValueTypeForXLSX(sheet.GetRow(i).GetCell(j) as XSSFCell);
                    if (dr[j] != null && dr[j].ToString() != string.Empty)
                    {
                        hasValue = true;
                    }
                }


                if (hasValue)
                {
                    dt.Rows.Add(dr);
                }
            }
            //}
            return dt;
        }

        /// <summary>
        /// 获取单元格类型(xlsx)
        /// </summary>
        /// <param name="cell"></param>
        /// <returns></returns>
        private static object GetValueTypeForXLSX(XSSFCell cell)
        {
            if (cell == null)
                return null;
            switch (cell.CellType)
            {
                case CellType.Blank: //BLANK:
                    return null;
                case CellType.Boolean: //BOOLEAN:
                    return cell.BooleanCellValue;

                case CellType.Numeric: //NUMERIC:
                    if (HSSFDateUtil.IsCellDateFormatted(cell))
                    {
                        return cell.DateCellValue;
                    }
                    else
                    {
                        return cell.NumericCellValue;
                    }
                case CellType.String: //STRING:
                    return cell.StringCellValue;
                case CellType.Error: //ERROR:
                    return cell.ErrorCellValue;
                case CellType.Formula: //FORMULA:
                default:
                    return "=" + cell.CellFormula;
            }
        }
        #endregion

        /// <summary>
        /// 将DataTable数据导出到Excel文件中(xls)
        /// </summary>
        /// <param name="dt"></param>
        public static byte[] ToExcelStream(this DataTable dt)
        {
            HSSFWorkbook hssfworkbook = new HSSFWorkbook();
            ISheet sheet = hssfworkbook.CreateSheet("Sheet1");

            //表头
            IRow row = sheet.CreateRow(0);
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                ICell cell = row.CreateCell(i);
                cell.SetCellValue(dt.Columns[i].ColumnName);
            }

            //数据
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                IRow row1 = sheet.CreateRow(i + 1);
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    ICell cell = row1.CreateCell(j);
                    cell.SetCellValue(dt.Rows[i][j].ToString());
                }
            }

            //转为字节数组
            MemoryStream stream = new MemoryStream();
            hssfworkbook.Write(stream);

            return stream.ToArray();
        }

        /// <summary>
        /// 将DataTable数据导出到Excel文件中(xls)
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="Column">標題名稱(以逗號分隔)</param>
        /// <returns></returns>
        public static byte[] ToExcelStream(this DataTable dt, string Column)
        {
            HSSFWorkbook hssfworkbook = new HSSFWorkbook();
            ISheet sheet = hssfworkbook.CreateSheet("Sheet1");

            //表头
            IRow row = sheet.CreateRow(0);


            string[] Columns = Column.Split(',');
            int c = 0;
            foreach (string col in Columns)
            {
                ICell cell = row.CreateCell(c);
                cell.SetCellValue(col);
                c++;
            }

            //数据
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                IRow row1 = sheet.CreateRow(i + 1);
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    ICell cell = row1.CreateCell(j);
                    cell.SetCellValue(dt.Rows[i][j].ToString());
                }
            }

            //转为字节数组
            MemoryStream stream = new MemoryStream();
            hssfworkbook.Write(stream);

            return stream.ToArray();
        }
        /// <summary>
        /// 處理行數超出：65535的情況
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="Column"></param>
        /// <returns></returns>
        public static byte[] ToExcelStreamNew(this DataTable dt, string Column)
        {
            int countSheet = dt.Rows.Count / 65535;
            HSSFWorkbook hssfworkbook = new HSSFWorkbook();
            for (int ind=0; ind <= countSheet; ind++)
            {
                ISheet sheet = hssfworkbook.CreateSheet("Sheet"+ind);

                //表头
                IRow row = sheet.CreateRow(0);


                string[] Columns = Column.Split(',');
                int c = 0;
                foreach (string col in Columns)
                {
                    ICell cell = row.CreateCell(c);
                    cell.SetCellValue(col);
                    c++;
                }
                int star = ind * 65535;
                int end = ((ind + 1) * 65535 > dt.Rows.Count) ? dt.Rows.Count : (ind + 1) * 65535;
                int sheetRow = 0;
                //数据
                for (int i = star; i < end; i++)
                {
                    IRow row1 = sheet.CreateRow(sheetRow + 1);
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        ICell cell = row1.CreateCell(j);
                        cell.SetCellValue(dt.Rows[i][j].ToString());
                    }
                    sheetRow++;
                }
            }
            
            //转为字节数组
            MemoryStream stream = new MemoryStream();
            hssfworkbook.Write(stream);

            return stream.ToArray();
        }
        /// <summary>
        /// 將字段轉成Html垂直顯示
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string ToVertical(this string str)
        {
            string Result = string.Empty;

            for (int i = 0; i < str.Length; i++)
            {
                Result += str.Substring(i, 1) + "</br>";
            }

            return Result;
        }

        /// <summary>
        /// 將字段轉成\n垂直顯示
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string ToVertical_n(this string str)
        {
            string Result = string.Empty;

            for (int i = 0; i < str.Length; i++)
            {
                Result += str.Substring(i, 1) + "\n";
            }

            return Result;
        }

        /// <summary>
        /// 字段轉整數，若轉換失數則回傳0
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static int ToInt(this string str)
        {
            int Result = 0;
            int.TryParse(str, out Result);
            return Result;
        }

        /// <summary>
        /// 讀取數據庫資料，並轉成Combobox物件格式  --xyw
        /// </summary>
        /// <param name="db">數據庫服務</param>
        /// <param name="TableName">表格名稱</param>
        /// <param name="ColumnName">欄位名稱</param>
        /// <returns></returns>
        public static List<ComboboxFtX> ExecuteComboboxItem(this DBHelper db, string TableName, string ColumnName, string ColumnValue)
        {
            //設定查詢指令
            string SqlCmd = string.Format("select distinct {0},{2} from {1} ", ColumnName, TableName, ColumnValue);

            //取得查詢結果
            DataTable tb = db.ExecuteDataTable(SqlCmd);

            //卡控只能查詢一個欄位
            if (tb.Columns.Count > 2)
            {
                throw new Exception("Combobox控件查詢欄位數量只能為2");
            }

            //將查詢結果轉入Combobox格式物件
            List<ComboboxFtX> ls = new List<ComboboxFtX>();
            ls.Add(new ComboboxFtX("", ""));//第一筆強制設為空字串
            int i = 1;
            foreach (DataRow dr in tb.Rows)
            {
                ls.Add(new ComboboxFtX(dr[0].ToString(), dr[1].ToString()));
                i++;
            }

            return ls;
        }

        /// <summary>
        /// 讀取數據庫資料，並轉成Combobox物件格式（需要綁定三個欄位，值是有兩個欄位通過 ---  拼接起來）  --xyw
        /// </summary>
        /// <param name="db">數據庫服務</param>
        /// <param name="TableName">表格名稱</param>
        /// <param name="ColumnName">欄位名稱</param>
        /// <param name="ColumnValue1">欄位值1</param>
        /// <param name="ColumnValu21">欄位值2</param>
        /// <returns></returns>
        public static List<ComboboxFtX> ExecuteComboboxItem(this DBHelper db, string TableName, string ColumnName, string ColumnValue1, string ColumnValue2)
        {
            //設定查詢指令
            string SqlCmd = string.Format("select distinct {0},{0}||'---'||{2}||'---'||{3} from {1}", ColumnName, TableName, ColumnValue1, ColumnValue2);

            //取得查詢結果
            DataTable tb = db.ExecuteDataTable(SqlCmd);

            //卡控只能查詢一個欄位
            if (tb.Columns.Count > 2)
            {
                throw new Exception("Combobox控件查詢欄位數量只能為2");
            }

            //將查詢結果轉入Combobox格式物件
            List<ComboboxFtX> ls = new List<ComboboxFtX>();
            ls.Add(new ComboboxFtX("", ""));//第一筆強制設為空字串
            int i = 1;
            foreach (DataRow dr in tb.Rows)
            {
                ls.Add(new ComboboxFtX(dr[1].ToString(), dr[0].ToString()));
                i++;
            }

            return ls;
        }

        /// <summary>
        ///getProcedureDataTable方法封裝--執行存儲過程--返回dataTable
        /// </summary>
        /// <param name="db">數據庫服務</param>
        /// <param name="Datas">封裝資料</param>
        /// <param name="TableName">表名</param>
        /// <returns></returns>
        public static DataTable getProcedureDataTable(this DBHelper db, string ProcedureName, List<string[]> paramList)
        {
            var conn = db.CreateConnection();
            conn.Open();
            try
            {

                var cmd = db.CreateCommand();
                cmd.Connection = conn;

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = ProcedureName;
                foreach (string[] paramArray in paramList)
                {
                    OracleParameter param1 = new OracleParameter("@" + paramArray[0], OracleDbType.Varchar2);
                    param1.Direction = ParameterDirection.Input;
                    param1.Value = paramArray[1];
                    cmd.Parameters.Add(param1);
                }

                OracleParameter param2 = new OracleParameter("@ocur_result", OracleDbType.RefCursor);
                param2.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(param2);

                var Data = db.ExecuteDataTable(cmd);
                conn.Close();
                return Data;
            }
            catch (Exception ex)
            {
                conn.Close();
                throw new Exception(ex.Message);
            }

        }

        /// <summary>
        ///impleProcedureDataTable方法封裝--執行存儲過程--返回執行結果
        /// </summary>
        /// <param name="db">數據庫服務</param>
        /// <param name="Datas">封裝資料</param>
        /// <param name="TableName">表名</param>
        /// <returns></returns>
        public static string impleProcedureDataTable(this DBHelper db, string ProcedureName, List<string[]> paramList)
        {
            var conn = db.CreateConnection();
            conn.Open();
            var result = "1";
            try
            {

                var cmd = db.CreateCommand();
                cmd.Connection = conn;

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = ProcedureName;
                foreach (string[] paramArray in paramList)
                {
                    OracleParameter param1 = new OracleParameter("@" + paramArray[0], OracleDbType.Varchar2);
                    param1.Direction = ParameterDirection.Input;
                    param1.Value = paramArray[1];
                    cmd.Parameters.Add(param1);
                }

                OracleParameter param2 = new OracleParameter("@status", OracleDbType.Varchar2);
                param2.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(param2);

                db.ExecuteNonQuery(cmd);

                conn.Close();

            }
            catch (Exception ex)
            {
                conn.Close();
                result = ex.Message;
                throw new Exception(ex.Message);
            }

            return result;

        }
        public static void SetOption2(this RPTFt_QC obj)
        {
            var tb = obj.Datas;
            eChartsFt cht = new eChartsFt();

            cht.grid.left = "2%";
            cht.grid.right = "0";

            //設定標題
            cht.title.show = false;
            cht.xAxis.data.Add(tb.Columns[1].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[2].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[3].ColumnName.ToString());
            cht.xAxis.data.Add("");
            cht.xAxis.data.Add(tb.Columns[4].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[5].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[6].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[7].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[8].ColumnName.ToString());
            cht.xAxis.data.Add("");
            cht.xAxis.data.Add(tb.Columns[9].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[10].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[11].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[12].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[13].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[14].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[15].ColumnName.ToString());

            cht.xAxis.axisLabel.interval = "0";
            cht.xAxis.axisLabel.textStyle.fontSize = 16;

            //設定Y軸坐標
            var y1 = new eChartsFt._yAxis();
            y1.name = "yield(%)";
            y1.type = "value";
            y1.axisLabel.textStyle.fontSize = 14;
            cht.yAxis.Add(y1);

            //設定圖型內容

            foreach (DataRow dr in tb.Rows)
            {
                var ChtData = new eChartsFt._series();
                ChtData.name = dr[0].ToString();
                ChtData.type = "line";
                ChtData.label.normal.formatter = "{c}%";//加後綴
                ChtData.label.normal.textStyle.fontSize = 16;
                ChtData.itemStyle.normal.color = null;
                ChtData.lineStyle.normal.width = 5;

                //設定圖例
                cht.legend.data.Add(dr[0].ToString());

                ChtData.data.Add(dr[1].ToString());
                ChtData.data.Add(dr[2].ToString());
                ChtData.data.Add(dr[3].ToString());
                ChtData.data.Add(null);
                ChtData.data.Add(dr[4].ToString());
                ChtData.data.Add(dr[5].ToString());
                ChtData.data.Add(dr[6].ToString());
                ChtData.data.Add(dr[7].ToString());
                ChtData.data.Add(dr[8].ToString());
                ChtData.data.Add(null);
                ChtData.data.Add(dr[9].ToString());
                ChtData.data.Add(dr[10].ToString());
                ChtData.data.Add(dr[11].ToString());
                ChtData.data.Add(dr[12].ToString());
                ChtData.data.Add(dr[13].ToString());
                ChtData.data.Add(dr[14].ToString());
                ChtData.data.Add(dr[15].ToString());

                cht.series.Add(ChtData);//插入圖型內容
            }

            obj.Chart = cht;


            DataGrid dg = new DataGrid();
            List<Column> col = new List<Column>();
            col.Add(new Column { title = "日期", field = tb.Columns[0].ColumnName.ToString(), halign = "left", align = "left", width = "8%" });

            col.Add(new Column { title = tb.Columns[1].ColumnName.ToString(), field = tb.Columns[1].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[2].ColumnName.ToString(), field = tb.Columns[2].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[3].ColumnName.ToString(), field = tb.Columns[3].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = "", field = "e1", halign = "right", align = "right", width = "1%" });

            col.Add(new Column { title = tb.Columns[4].ColumnName.ToString(), field = tb.Columns[4].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[5].ColumnName.ToString(), field = tb.Columns[5].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[6].ColumnName.ToString(), field = tb.Columns[6].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[7].ColumnName.ToString(), field = tb.Columns[7].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[8].ColumnName.ToString(), field = tb.Columns[8].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = "", field = "e2", halign = "right", align = "right", width = "1%" });

            col.Add(new Column { title = tb.Columns[9].ColumnName.ToString(), field = tb.Columns[9].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[10].ColumnName.ToString(), field = tb.Columns[10].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[11].ColumnName.ToString(), field = tb.Columns[11].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[12].ColumnName.ToString(), field = tb.Columns[12].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[13].ColumnName.ToString(), field = tb.Columns[13].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[14].ColumnName.ToString(), field = tb.Columns[14].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[15].ColumnName.ToString(), field = tb.Columns[15].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            dg.columns.Add(col);

            dg.fitColumns = true;
            dg.autoRowHeight = true;

            List<object> RowsData = new List<object>();
            foreach (DataRow r in tb.Rows)
            {
                Dictionary<string, string> Data = new Dictionary<string, string>();
                foreach (DataColumn Col in tb.Columns)
                {
                    double x = 1;
                    if (Col.ColumnName == "" || Col.ColumnName == "日期")
                    {
                        Data.Add(Col.ColumnName.ToString().Replace("/", ""), r[Col.ColumnName].ToString());
                    }
                    else if (Double.TryParse(r[Col.ColumnName].ToString(), out x))
                    {
                        Data.Add(Col.ColumnName.ToString().Replace("/", ""), r[Col.ColumnName].ToString() + "%");
                    }
                    else
                    {
                        Data.Add(Col.ColumnName.ToString().Replace("/", ""), r[Col.ColumnName].ToString());
                    }
                }
                RowsData.Add(Data);
            }

            dg.data = RowsData;

            obj.DataGrid = dg;

            obj.Datas = null;
        }
        public static void SetOption3(this RPTFt_QC obj)
        {
            var tb = obj.Datas;
            eChartsFt cht = new eChartsFt();

            cht.grid.left = "2%";
            cht.grid.right = "0";

            //設定標題
            cht.title.show = false;
            cht.xAxis.data.Add(tb.Columns[2].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[3].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[4].ColumnName.ToString());
            cht.xAxis.data.Add("");
            cht.xAxis.data.Add(tb.Columns[5].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[6].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[7].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[8].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[9].ColumnName.ToString());
            cht.xAxis.data.Add("");
            cht.xAxis.data.Add(tb.Columns[10].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[11].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[12].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[13].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[14].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[15].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[16].ColumnName.ToString());
            cht.xAxis.axisLabel.interval = "0";
            cht.xAxis.axisLabel.textStyle.fontSize = 16;

            //設定Y軸坐標
            var y1 = new eChartsFt._yAxis();
            y1.name = "yield(%)";
            y1.type = "value";
            y1.axisLabel.textStyle.fontSize = 14;
            cht.yAxis.Add(y1);

            //設定圖型內容

            foreach (DataRow dr in tb.Rows)
            {
                var ChtData = new eChartsFt._series();
                ChtData.name = dr[0].ToString();
                ChtData.type = "line";
                ChtData.label.normal.formatter = "{c}%";//加後綴
                ChtData.label.normal.textStyle.fontSize = 16;
                ChtData.itemStyle.normal.color = null;
                ChtData.lineStyle.normal.width = 5;

                //設定圖例
                cht.legend.data.Add(dr[1].ToString());

                ChtData.data.Add(dr[2].ToString());
                ChtData.data.Add(dr[3].ToString());
                ChtData.data.Add(dr[4].ToString());
                ChtData.data.Add(null);
                ChtData.data.Add(dr[5].ToString());
                ChtData.data.Add(dr[6].ToString());
                ChtData.data.Add(dr[7].ToString());
                ChtData.data.Add(dr[8].ToString());
                ChtData.data.Add(dr[9].ToString());
                ChtData.data.Add(null);
                ChtData.data.Add(dr[10].ToString());
                ChtData.data.Add(dr[11].ToString());
                ChtData.data.Add(dr[12].ToString());
                ChtData.data.Add(dr[13].ToString());
                ChtData.data.Add(dr[14].ToString());
                ChtData.data.Add(dr[15].ToString());
                ChtData.data.Add(dr[16].ToString());
                cht.series.Add(ChtData);//插入圖型內容
            }

            obj.Chart = cht;


            DataGrid dg = new DataGrid();
            List<Column> col = new List<Column>();
            col.Add(new Column { title = "日期", field = tb.Columns[1].ColumnName.ToString(), halign = "left", align = "left", width = "8%" });
            col.Add(new Column { title = tb.Columns[0].ColumnName.ToString(), field = tb.Columns[0].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[2].ColumnName.ToString(), field = tb.Columns[2].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[3].ColumnName.ToString(), field = tb.Columns[3].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[4].ColumnName.ToString(), field = tb.Columns[4].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = "", field = "e1", halign = "right", align = "right", width = "1%" });

            col.Add(new Column { title = tb.Columns[5].ColumnName.ToString(), field = tb.Columns[5].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[6].ColumnName.ToString(), field = tb.Columns[6].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[7].ColumnName.ToString(), field = tb.Columns[7].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[8].ColumnName.ToString(), field = tb.Columns[8].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[9].ColumnName.ToString(), field = tb.Columns[9].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = "", field = "e2", halign = "right", align = "right", width = "1%" });

            col.Add(new Column { title = tb.Columns[10].ColumnName.ToString(), field = tb.Columns[10].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[11].ColumnName.ToString(), field = tb.Columns[11].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[12].ColumnName.ToString(), field = tb.Columns[12].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[13].ColumnName.ToString(), field = tb.Columns[13].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[14].ColumnName.ToString(), field = tb.Columns[14].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[15].ColumnName.ToString(), field = tb.Columns[15].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[16].ColumnName.ToString(), field = tb.Columns[16].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[17].ColumnName.ToString(), field = tb.Columns[17].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[18].ColumnName.ToString(), field = tb.Columns[18].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            dg.columns.Add(col);

            dg.fitColumns = true;
            dg.autoRowHeight = true;

            List<object> RowsData = new List<object>();
            foreach (DataRow r in tb.Rows)
            {
                Dictionary<string, string> Data = new Dictionary<string, string>();
                foreach (DataColumn Col in tb.Columns)
                {
                    double x = 1;
                    if (Col.ColumnName == "" || Col.ColumnName == "item")
                    {
                        Data.Add(Col.ColumnName.ToString().Replace("/", ""), r[Col.ColumnName].ToString());
                    }
                    else if (Double.TryParse(r[Col.ColumnName].ToString(), out x))
                    {
                        Data.Add(Col.ColumnName.ToString().Replace("/", ""), r[Col.ColumnName].ToString() + "%");
                    }
                    else
                    {
                        Data.Add(Col.ColumnName.ToString().Replace("/", ""), r[Col.ColumnName].ToString());
                    }
                }
                RowsData.Add(Data);
            }

            dg.data = RowsData;

            obj.DataGrid = dg;

            obj.Datas = null;
        }
        public static void SetOption4(this RPTFt_QC obj)//oay良率全好
        {
            var tb = obj.Datas;
            eChartsFt cht = new eChartsFt();

            cht.grid.left = "2%";
            cht.grid.right = "0";

            //設定標題
            cht.title.show = false;
            cht.xAxis.data.Add(tb.Columns[1].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[2].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[3].ColumnName.ToString());
            cht.xAxis.data.Add("");
            cht.xAxis.data.Add(tb.Columns[4].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[5].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[6].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[7].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[8].ColumnName.ToString());
            cht.xAxis.data.Add("");
            cht.xAxis.data.Add(tb.Columns[9].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[10].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[11].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[12].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[13].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[14].ColumnName.ToString());
            cht.xAxis.data.Add(tb.Columns[15].ColumnName.ToString());

            cht.xAxis.axisLabel.interval = "0";
            cht.xAxis.axisLabel.textStyle.fontSize = 16;

            //設定Y軸坐標
            var y1 = new eChartsFt._yAxis();
            y1.name = "yield(%)";
            y1.type = "value";
            y1.axisLabel.textStyle.fontSize = 14;
            cht.yAxis.Add(y1);

            //設定圖型內容

            foreach (DataRow dr in tb.Rows)
            {
                if (tb.Rows.IndexOf(dr) == 0)
                {
                    continue;
                }
                var ChtData = new eChartsFt._series();
                ChtData.name = dr[0].ToString();
                ChtData.type = "line";
                ChtData.label.normal.formatter = "{c}%";//加後綴
                ChtData.label.normal.textStyle.fontSize = 16;
                ChtData.itemStyle.normal.color = null;
                ChtData.lineStyle.normal.width = 5;

                //設定圖例
                cht.legend.data.Add(dr[0].ToString());

                ChtData.data.Add(dr[1].ToString());
                ChtData.data.Add(dr[2].ToString());
                ChtData.data.Add(dr[3].ToString());
                ChtData.data.Add(null);
                ChtData.data.Add(dr[4].ToString());
                ChtData.data.Add(dr[5].ToString());
                ChtData.data.Add(dr[6].ToString());
                ChtData.data.Add(dr[7].ToString());
                ChtData.data.Add(dr[8].ToString());
                ChtData.data.Add(null);
                ChtData.data.Add(dr[9].ToString());
                ChtData.data.Add(dr[10].ToString());
                ChtData.data.Add(dr[11].ToString());
                ChtData.data.Add(dr[12].ToString());
                ChtData.data.Add(dr[13].ToString());
                ChtData.data.Add(dr[14].ToString());
                ChtData.data.Add(dr[15].ToString());

                cht.series.Add(ChtData);//插入圖型內容
            }

            obj.Chart = cht;


            DataGrid dg = new DataGrid();
            List<Column> col = new List<Column>();
            col.Add(new Column { title = "日期", field = tb.Columns[0].ColumnName.ToString(), halign = "left", align = "left", width = "8%" });

            col.Add(new Column { title = tb.Columns[1].ColumnName.ToString(), field = tb.Columns[1].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[2].ColumnName.ToString(), field = tb.Columns[2].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[3].ColumnName.ToString(), field = tb.Columns[3].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = "", field = "e1", halign = "right", align = "right", width = "1%" });

            col.Add(new Column { title = tb.Columns[4].ColumnName.ToString(), field = tb.Columns[4].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[5].ColumnName.ToString(), field = tb.Columns[5].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[6].ColumnName.ToString(), field = tb.Columns[6].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[7].ColumnName.ToString(), field = tb.Columns[7].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[8].ColumnName.ToString(), field = tb.Columns[8].ColumnName.ToString(), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = "", field = "e2", halign = "right", align = "right", width = "1%" });

            col.Add(new Column { title = tb.Columns[9].ColumnName.ToString(), field = tb.Columns[9].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[10].ColumnName.ToString(), field = tb.Columns[10].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[11].ColumnName.ToString(), field = tb.Columns[11].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[12].ColumnName.ToString(), field = tb.Columns[12].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[13].ColumnName.ToString(), field = tb.Columns[13].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[14].ColumnName.ToString(), field = tb.Columns[14].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            col.Add(new Column { title = tb.Columns[15].ColumnName.ToString(), field = tb.Columns[15].ColumnName.ToString().Replace("/", ""), halign = "right", align = "right", width = "6%" });
            dg.columns.Add(col);

            dg.fitColumns = true;
            dg.autoRowHeight = true;

            List<object> RowsData = new List<object>();
            foreach (DataRow r in tb.Rows)
            {
                Dictionary<string, string> Data = new Dictionary<string, string>();
                foreach (DataColumn Col in tb.Columns)
                {
                    double x = 1;
                    if (Double.TryParse(r[Col.ColumnName].ToString(), out x) && tb.Rows.IndexOf(r)!=0)
                    {
                        Data.Add(Col.ColumnName.ToString().Replace("/", ""), r[Col.ColumnName].ToString() + "%");
                    }
                    else
                    {
                        Data.Add(Col.ColumnName.ToString().Replace("/", ""), r[Col.ColumnName].ToString());
                    }
                }
                RowsData.Add(Data);
            }

            dg.data = RowsData;

            obj.DataGrid = dg;

            obj.Datas = null;
        }
    }
}