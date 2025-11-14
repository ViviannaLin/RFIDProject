using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    public class DropCht
    {
        public DropCht() {
            Item = new List<_DropBody>();

        }
       public List<_DropBody> Item { get; set; }
    }

    public class _DropBody{
        public _DropBody() {
            Con = new List<_DropCon>();
        }

        public int width { get; set; }
        public int height { get; set; }
        public int left { get; set; }
        public int top { get; set; }

        public List<_DropCon> Con {get;set;}
    }

    public class _DropCon{
        public string B_Color { get; set; }
        public string text { get; set; }
        public int width { get; set; }
        public int height { get; set; }
        public int left { get; set; }
        public int top { get; set; }
        public string cls { get; set; }
    }
}