using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Report
{
    public class nRPTFt_QC
    {
        public nRPTFt_QC()
        {
            Chart = new eChartsFt();
            DataGrid = new DataGrid();

            Datas = new DataTable();
            Datas.Columns.Add("Item");
            Datas.Columns.Add("M1");
            Datas.Columns.Add("M2");
            Datas.Columns.Add("M3");
            Datas.Columns.Add("W1");
            Datas.Columns.Add("W2");
            Datas.Columns.Add("W3");
            Datas.Columns.Add("W4");
            Datas.Columns.Add("W5");
            Datas.Columns.Add("D1");
            Datas.Columns.Add("D2");
            Datas.Columns.Add("D3");
            Datas.Columns.Add("D4");
            Datas.Columns.Add("D5");
            Datas.Columns.Add("D6");
            Datas.Columns.Add("D7");
        }
   
        public DataTable Datas { get; set; }

        public eChartsFt Chart { get; set; }
        public DataGrid DataGrid { get; set; }

    }
}