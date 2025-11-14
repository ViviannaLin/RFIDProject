using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    public class ComboboxFt
    {
        public ComboboxFt(int _id,string _text,bool _selected=false)
        {
            id = _id;
            text = _text;
            selected = _selected;
        }

        public int id { get; set; }
        public string text { get; set; }
        public bool selected { get; set; }
    }
    public class ComboboxFt2
    {
        public ComboboxFt2(string _id, string _text, bool _selected = false)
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