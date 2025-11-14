using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    /// <summary>
    /// DB表資訊
    /// </summary>
    public class WIPDataSetup
    {
        /// <summary>
        ///數據採集項目名稱
        public string name { get; set; }
        /// <summary>
        /// 數據採集項目類型
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 數據採集項目單位
        /// </summary>
        public string uom { get; set; }
        public string wdsid { get; set; }
        /// <summary>
        /// 數據採集項目參考
        /// </summary>
        public string probase { get; set; }
        //項目順序
        public string itemno { get; set; }
        //最大值
        public string maxvalue { get; set; }
        //最小值
        public string minvalue { get; set; }
        public string defaultvalue { get; set; }
        //是否必須
        public bool ischecked { get; set; }
        //設備過帳狀態
        public string servicename { get; set; }
        //已採集項目的數據
        public string value { get; set; }

        public string limitlength { get; set; }

        public string recipename { get; set; }
 
        public string isActive { get; set; }
        public List<string> ValidValue { get; set; }
        

    }
}