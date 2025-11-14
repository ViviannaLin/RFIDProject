using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    public class DataGrid
    {
        public DataGrid()
        {
            columns = new List<List<Column>>();
            fitColumns = true;
            singleSelect = true;
            pageSize = 30;
            pageList = new int[] {10,20,30,40,50,100 };
            showHeader = true;
            scrollbarSize = 18;
            frozenColumns = new List<List<Column>>();
            fit = true;
        }

        public List<List<Column>> frozenColumns { get; set; }
        public List<List<Column>> columns { get; set; }
        public string title { get; set; }
        public bool fitColumns { get; set; }
        public bool autoRowHeight { get; set; }
        public string url { get; set; }
        public object data { get; set; }
        public bool singleSelect { get; set; }

        public int pageSize { get; set; }

        public int[] pageList { get; set; }

        public bool showHeader { get; set; }

        public int scrollbarSize { get; set; }

        public string SqlCmd { get; set; }

        public bool fit { get; set; }
       

        public int total { get; set; }

    }
}