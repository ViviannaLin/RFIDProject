using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    public class DataGridFt
    {
        public DataGridFt()
        {
            rows = new List<object>();
        }

        public int total { get; set; }
        public List<object> rows { get; set; }

        public string SqlCmd { get; set; }

        

    }
}