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
    public class RTDModel
    {
        public bool IsOriginal { get; set; } 
        /// <summary>
        /// 是否排配
        /// </summary>
        public string ahIsDispatched { get; set; } 

        /// <summary>
        /// 排配顺序x
        /// </summary>
        public string ahPriorityCode { get; set; }
        /// <summary>
        /// 排配顺序
        /// </summary>
        public string ahSystemPriorityCode { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string ahLot { get; set; }
        /// <summary>
        /// 工单类型
        /// </summary>
        public string ordertype { get; set; }
        /// <summary>
        /// 排配设备
        /// </summary>
        public string ahMfgLine { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string ahNotes { get; set; }
        /// <summary>
        /// 片型数
        /// </summary>
        public string ahQty { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public string Qty { get; set; }
        /// <summary>
        /// ahLotDispatchPlan
        /// </summary>
        public string ahLotDispatchPlan { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string ahProductName { get; set; }
        /// <summary>
        /// 产品版本
        /// </summary>
        public string ahProductRev { get; set; }
        /// <summary>
        /// 工序名称
        /// </summary>
        public string ahSpecName { get; set; }
        /// <summary>
        /// 工序版本
        /// </summary>
        public string ahSpecRev { get; set; } = "1";
        /// <summary>
        /// ahStatus
        /// </summary>
        public string ahStatus { get; set; }
        /// <summary>
        /// 工单x
        /// </summary>
        public string ahWorkOrder { get; set; }
        /// <summary>
        /// 计划开始时间
        /// </summary>
        public DateTime DueDate { get; set; }
        public DateTime PLANSTARTDATE { get; set; }
        /// <summary>
        /// 计划开始时间
        /// </summary>
        public DateTime PLANENDDATE { get; set; }

        /// <summary>
        /// PI  名
        /// </summary>
        public string PINAME { get; set; }
        /// <summary>
        /// PI 值
        /// </summary>
        public string PIVALUE { get; set; }


    }
}