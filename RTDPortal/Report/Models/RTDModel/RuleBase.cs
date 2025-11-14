/*=========================================================================================*/
/*  Date             Version         Author                        Desc                                                                                                                                 */
/*=======            =====           ========                      ========================*/
/*2020/03/27         V1.01           JedhaMHY                         //*/
/*=========================================================================================*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report.Models.RTDModel
{
    public class RuleBase
    {
        public string BaseRuleName { get; set; }
        public string BaseRuleNote { get; set; }
        public string BaseRuleID { get; set; }
        public string UpdateTime { get; set; }
        public string TxnUser { get; set; }
    }
}