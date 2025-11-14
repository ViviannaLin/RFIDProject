using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Report
{
    public class RPTWIP_QC
    {
        public RPTWIP_QC()
        {
            Chart = new eChartsFt();
            DataGrid1 = new DataGrid();
            DataGrid2 = new DataGrid();
            Datas = new DataTable();
            //Datas1 = new DataTable();
            //Datas2 = new DataTable();
        }
        public DataTable Datas { get; set; }
        //public DataTable Datas1 { get; set; }
        //public DataTable Datas2 { get; set; }
        public eChartsFt Chart { get; set; }
        public DataGrid DataGrid1 { get; set; }
        public DataGrid DataGrid2 { get; set; }

    }
}