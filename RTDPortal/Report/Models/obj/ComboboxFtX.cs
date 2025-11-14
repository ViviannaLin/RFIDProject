using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    public class ComboboxFtX
    {
        public ComboboxFtX(string _id,string _text,bool _selected=false)
        {
            id = _id;
            text = _text;
            selected = _selected;
        }

        public string id { get; set; }
        public string text { get; set; }
        public bool selected { get; set; }
    }
}