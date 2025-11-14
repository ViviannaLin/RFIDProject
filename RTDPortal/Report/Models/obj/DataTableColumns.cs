using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Report
{
    public class DataTableColumns
    {
        public DataTableColumns()
        {
            Column = new List<DataColumn>();
        }

        public void Add(string Name,string DefaultValue,Type DataType) {
            DataColumn col = new DataColumn();
            col.DefaultValue = DefaultValue;
            col.ColumnName = Name;
            col.DataType = DataType;
            Column.Add(col);
        }

        public void Add(string Name, string DefaultValue)
        {
            DataColumn col = new DataColumn();
            col.DefaultValue = DefaultValue;
            col.ColumnName = Name;
            Column.Add(col);
        }

       public List<DataColumn> Column { get; set; }
    }
}