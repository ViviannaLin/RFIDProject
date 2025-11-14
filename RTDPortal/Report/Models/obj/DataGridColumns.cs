using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    /// <summary>
    /// EasyUI DataGrid Columns格式
    /// </summary>
    public class DataGridColumns
    {
        public DataGridColumns()
        {
            Columns = new List<Column>();
        }

        public List<Column> Columns { get; set; }
    }

    public class Column
    {
        public Column()
        {
            title = string.Empty;
            field = string.Empty;
            width = null;
            rowspan = 0;
            colspan = 0;
            align = "left";
            halign = "left";
            sortable = false;
            order = "asc";
            hidden = false;
            checkbox = false;
        }


        /// <summary>
        /// 列的标题文本。
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 列的字段名。
        /// </summary>
        public string field { get; set; }
        /// <summary>
        /// 列的宽度。如果未定义，则宽度会自动扩展以适应它的内容。没有定义宽度将会降低性能。
        /// </summary>
        public string width { get; set; }
        /// <summary>
        /// 指示一个单元格占据多少行。
        /// </summary>
        public int rowspan { get; set; }
        /// <summary>
        /// 指示一个单元格占据多少列。
        /// </summary>
        public int colspan { get; set; }
        /// <summary>
        /// 指示如何对齐该列的数据，可以用 'left'、'right'、'center'。
        /// </summary>
        public string align { get; set; }

        /// <summary>
        /// 指示如何对齐该列的头部，可能的值：'left'、'right'、'center'。如果没有分配值，则头部对齐方式将与通过 'align' 属性定义的数据对齐方式一致。该属性自版本 1.3.2 起可用。
        /// </summary>
        public string halign { get; set; }

        /// <summary>
        /// 设置为 true，则允许该列被排序。
        /// </summary>
        public bool sortable { get; set; }
        /// <summary>
        /// 默认的排序顺序，只能用 'asc' 或 'desc'。该属性自版本 1.3.2 起可用。
        /// </summary>
        public string order { get; set; }
        /// <summary>
        /// 设置为 true，则隐藏该列。
        /// </summary>
        public bool hidden { get; set; }
        /// <summary>
        /// 设置为 true，则显示复选框。复选框有固定宽度。
        /// </summary>
        public bool checkbox { get; set; }
    }
}