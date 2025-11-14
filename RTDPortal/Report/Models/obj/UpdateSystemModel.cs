using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    /// <summary>
    /// DB表資訊
    /// </summary>
    public class UpdateSystemModel
    {
        /// <summary>
        ///數據採集項目名稱
        public string REQUESTITEM { get; set; }
        /// <summary>
        /// 數據採集項目類型
        /// </summary>
        public string UPDATEDATE { get; set; }
        /// <summary>
        /// 數據採集項目單位
        /// </summary>
        public string REQUESTEMP { get; set; }
        public string REQDESCRIPTION { get; set; }
        /// <summary>
        /// 數據採集項目參考
        /// </summary>
        public string FIRSTCHECKDATE { get; set; }
        //項目順序
        public string FIRSTCHECKRESULT { get; set; }
        //最大值
        public string FIRSTCHECKEMP { get; set; }
        //最小值
        public string FIRSTCOMFIRMEMP { get; set; }
        public string SECONDCHECKDATE { get; set; }
        //是否必須
        public string SECONDCHECKRESULT { get; set; }
        //設備過帳狀態
        public string SECONDCHECKEMP { get; set; }
        //已採集項目的數據
        public string SECONDCOMFIRMEMP { get; set; }
        

    }
    public class UpdateSystemModels
    {
        public List<UpdateSystemModel> Inserted { get; set; }
        public List<UpdateSystemModel> Deleted { get; set; }
        public List<UpdateSystemModel> Updated { get; set; }
    }
}