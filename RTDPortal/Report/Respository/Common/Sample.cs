using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Avary.Utils.DB;
using System.Data;

namespace Report.Respository.Common
{
    //1.object
    //2.codeservice
    //3.easyui
    //4.datagrid
    //5.echarts
    //6.Excel
    
    //7.Result Class
    //  ApiResult
    //  DataGrid
    //  DataGridFt
    //  DataGridColumns
    //  eChartsFt
    //  IRequest
    //  JsosResult
    //  RPTFt_QC

    //8.Js function
    //  .form('GetData'),
    //  .datagrid('EditModule')
    //  API()
    //  Msg_show(title, msg)
    //   $.download(Url, {})
    //  GetDataGridColumns(dg)
    //  .datagrid('autoMergeCells')
    //  



    public class Sample
    {
        /// <summary>
        /// 範例代碼
        /// </summary>
        public void sample()
        {
            //整理Table物件，ls：100筆的集合資料、obj：單筆資料
            List<AHTARGETSET> ls = new List<AHTARGETSET>();
            for (int i = 0; i < 100; i++)
            {
                ls.Add(new AHTARGETSET { TARGETNAME = "A" + i.ToString(), TARGETVALUE = 99552288 });
            }
            AHTARGETSET obj = new AHTARGETSET { TARGETNAME = "A50", TARGETVALUE = 99552288 };

            ls.ForEach(x =>
            {
                if (x.TARGETNAME == "aaa") { x.TARGETVALUE = 999; }
                if (true) { ;}
            });

            //object操作范例
            obj.TARGETNAME = "aaa";
            obj.TARGETVALUE = 999;


            //List操作范例
            //取值
            var singObject = ls.Find(o => o.TARGETNAME == "aaa" & o.TARGETVALUE == 100);
            var motuleObject = ls.FindAll(o => o.TARGETNAME == "aaa");

            //改值
            ls.ForEach(o => o.TARGETNAME = "name");
            ls.ForEach(o =>
                {
                    if (o.TARGETNAME.Equals("aaaa")) { o.TARGETVALUE = 999; }
                }
                );

            //对象转换范例
            //建立对映表
            List<ObjectMappingData> mapData = new List<ObjectMappingData>();
            mapData.Add(new ObjectMappingData { FromName = "TARGETNAME", ToName = "AAA" });

            var aaa = Extension.ChangeClassTo<SampleDatas>(ls);//自动转换
            var bbb = Extension.ChangeClassTo<SampleDatas>(ls,mapData);//自动转换后再依对映表转换
            var ccc = Extension.ChangeClassTo<SampleDatas>(ls, mapData,false);//仅依对映表转换

            //记日志
            Extension.logger.Trace("记录日志");

            return;

            //数据库操作範晚
            DBHelper db = new DBHelper("CAMSTAR");//創建數據庫服務

            db.CreateTransaction();//創建交易區塊
            db.SetInsertQty(500);//設定Insert實作時，每次插入的數據量(預設200)
            db.ColseTransaction();//結束交易區塊

            db.InsertTable(obj);//插入數據
            db.UpdateTable(obj);//修改數據
            db.DeleteTable(obj);//刪除數據

            db.InsertTable(ls, "TableName", true);//全參數範例，第一項為必需，後兩項為可選

            List<string> lsSqlCmd = new List<string>();

            db.ExecuteCommand("Sql command string...........");//執行指令語句(不提交)
            db.ExecuteCommand(lsSqlCmd);//執行多行指令語句(不提交)

            db.Commit();//提交交易區塊
            db.Rollback();//回滾交易區塊

            db.ColseTransaction();//結束交易區塊

            var cmd = db.CreateCommand("存儲名稱");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.AddWithValue("參數名", "參數值");//加入參數
            var Result = db.ExecuteScalar<object>(cmd);

        }


        public class AHTARGETSET
        {
            public string TARGETNAME { get; set; }
            public int TARGETVALUE { get; set; }
        }


        public class SampleDatas
        {
            public string TARGETNAME { get; set; }

            public string AAA { get; set; }
            public string BBB { get; set; }
        }
    }
}