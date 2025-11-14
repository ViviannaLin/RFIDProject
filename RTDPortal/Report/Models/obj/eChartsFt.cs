using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    public class eChartsFt
    {
        //物件主體
        public eChartsFt()
        {
            //初始化(預設平配置)
            title = new _title();
            grid = new _grid();
            legend = new _legend();
            xAxis = new _xAxis();
            yAxis = new List<_yAxis>();
            series = new List<_series>();
            tooltip = new _tooltip();

        }
        public _title title { get; set; }
        public _grid grid { get; set; }

        public _legend legend { get; set; }

        public _xAxis xAxis { get; set; }
        public List<_yAxis> yAxis { get; set; }
        public List<_series> series { get; set; }

        public _tooltip tooltip { get; set; }


        public class _tooltip
        { 
            public _tooltip()
            {
                trigger="item";
                formatter="{a} <br/>{b} <br/> {c}";
            }

            public string  trigger{get;set;}
            public string formatter{get;set;}
        }

        //元素物件
        public class _title
        {
            public _title()
            {
                left = "auto";
                top = "auto";
                right = "auto";
                bottom = "auto";
                show = true;
                textStyle = new _textStyle();
                offsetCenter = new string[] { "0", "0" };
            }
            public string text { get; set; }
            public string subtext { get; set; }

            public bool show { get; set; }

            /// <summary>
            /// left 的值可以是像 20 这样的具体像素值，可以是像 '20%' 这样相对于容器高宽的百分比，也可以是 'left', 'center', 'right'。
            /// </summary>
            public string left { get; set; }
            /// <summary>
            /// top 的值可以是像 20 这样的具体像素值，可以是像 '20%' 这样相对于容器高宽的百分比，也可以是 'top', 'middle', 'bottom'。
            /// </summary>
            public string top { get; set; }
            /// <summary>
            /// right 的值可以是像 20 这样的具体像素值，可以是像 '20%' 这样相对于容器高宽的百分比。
            /// </summary>
            public string right { get; set; }
            /// <summary>
            /// bottom 的值可以是像 20 这样的具体像素值，可以是像 '20%' 这样相对于容器高宽的百分比
            /// </summary>
            public string bottom { get; set; }

            public _textStyle textStyle { get; set; }
            public string[] offsetCenter { get; set; }


        }
        public class _grid
        {
            public _grid()
            {
                left = "5%";
                top = "60 ";
                right = "10%";
                bottom = "25";
                containLabel= true;

            }
            /// <summary>
            /// left 的值可以是像 20 这样的具体像素值，可以是像 '20%' 这样相对于容器高宽的百分比，也可以是 'left', 'center', 'right'。
            /// </summary>
            public string left { get; set; }
            /// <summary>
            /// top 的值可以是像 20 这样的具体像素值，可以是像 '20%' 这样相对于容器高宽的百分比，也可以是 'top', 'middle', 'bottom'。
            /// </summary>
            public string top { get; set; }
            /// <summary>
            /// right 的值可以是像 20 这样的具体像素值，可以是像 '20%' 这样相对于容器高宽的百分比。
            /// </summary>
            public string right { get; set; }
            /// <summary>
            /// bottom 的值可以是像 20 这样的具体像素值，可以是像 '20%' 这样相对于容器高宽的百分比
            /// </summary>
            public string bottom { get; set; }

            public bool containLabel { get; set; }
        }


        public class _legend
        {
            public _legend()
            {
                //初始化(預設平配置)
                data = new List<string>();
                width = "auto";
                height = "auto";
                orient = "horizontal";
                left = "auto";
                top = "auto";
                right = "auto";
                bottom = "auto";
                show = true;
            }

            public bool show { get; set; }
            public List<string> data { get; set; }
            /// <summary>
            /// 图例组件的宽度。默认自适应。
            /// </summary>
            public string width { get; set; }
            /// <summary>
            /// 图例组件的高度。默认自适应。
            /// </summary>
            public string height { get; set; }

            /// <summary>
            /// 图例列表的布局朝向。可选：'horizontal'、'vertical'
            /// </summary>
            public string orient { get; set; }
            /// <summary>
            /// left 的值可以是像 20 这样的具体像素值，可以是像 '20%' 这样相对于容器高宽的百分比，也可以是 'left', 'center', 'right'。
            /// </summary>
            public string left { get; set; }
            /// <summary>
            /// top 的值可以是像 20 这样的具体像素值，可以是像 '20%' 这样相对于容器高宽的百分比，也可以是 'top', 'middle', 'bottom'。
            /// </summary>
            public string top { get; set; }
            /// <summary>
            /// right 的值可以是像 20 这样的具体像素值，可以是像 '20%' 这样相对于容器高宽的百分比。
            /// </summary>
            public string right { get; set; }
            /// <summary>
            /// bottom 的值可以是像 20 这样的具体像素值，可以是像 '20%' 这样相对于容器高宽的百分比
            /// </summary>
            public string bottom { get; set; }
        }

        public class _xAxis
        {
            public _xAxis()
            {
                data = new List<string>();
                axisLabel = new _axisLabel();
                boundaryGap = true;
            }
            public string type { get { return "category"; } }
            public List<string> data { get; set; }

            public _axisLabel axisLabel { get; set; }
            public bool boundaryGap { get; set; }
        }

        public class _axisLabel
        {
            public _axisLabel()
            {
                show = true;
                interval = "auto";
                inside = false;
                rotate = 0;
                margin = 8;
                formatter = null;
                textStyle = new _textStyle();
                showMinLabel = true;
                showMaxLabel = true;
            }
            /// <summary>
            /// 是否显示刻度标签。
            /// </summary>
            public bool show { get; set; }
            /// <summary>
            /// 坐标轴刻度标签的显示间隔，在类目轴中有效。
            /// </summary>
            public string interval { get; set; }
            /// <summary>
            /// 刻度标签是否朝内，默认朝外。
            /// </summary>
            public bool inside { get; set; }
            /// <summary>
            /// 刻度标签旋转的角度，在类目轴的类目标签显示不下的时候可以通过旋转防止标签之间重叠(旋转的角度从 -90 度到 90 度。)。
            /// </summary>
            public int rotate { get; set; }
            /// <summary>
            /// 刻度标签与轴线之间的距离。
            /// </summary>
            public int margin { get; set; }
            /// <summary>
            /// 刻度标签的内容格式器，支持字符串模板和回调函数两种形式。<para></para>
            ///使用字符串模板，模板变量为刻度默认标签 {value}<para></para>
            ///formatter: '{value} kg'<para></para>
            ///使用函数模板，函数参数分别为刻度数值（类目），刻度的索引<para></para>
            ///formatter: function (value, index) {<para></para>
            ///格式化成月/日，只在第一个刻度显示年份<para></para>
            ///var date = new Date(value);<para></para>
            ///var texts = [(date.getMonth() + 1), date.getDate()];<para></para>
            ///if (index === 0) {<para></para>
            ///texts.unshift(date.getYear());<para></para>
            ///}<para></para>
            ///return texts.join('/');<para></para>
            ///}<para></para>
            /// </summary>
            public string formatter { get; set; }
            public _textStyle textStyle { get; set; }
            /// <summary>
            ///是否显示最小 tick 的 label。可取值 true, false, null。默认自动判定（即如果标签重叠，不会显示最小 tick 的 label）。
            /// <summary>
            public bool showMinLabel { get; set; }
            /// <summary>
            /// 是否显示最大 tick 的 label。可取值 true, false, null。默认自动判定（即如果标签重叠，不会显示最大 tick 的 label）。
            /// <summary>
            public bool showMaxLabel { get; set; }

        }

        public class _yAxis
        {
            public _yAxis()
            {
                min = "dataMin";
                max = "dataMax";
                axisLabel = new _axisLabel();
            }
            /// <summary>
            /// 'value' 数值轴，适用于连续数据。<para></para>
            /// 'category' 类目轴，适用于离散的类目数据，为该类型时必须通过 data 设置类目数据。<para></para>
            /// 'time' 时间轴，适用于连续的时序数据，与数值轴相比时间轴带有时间的格式化，在刻度计算上也有所不同，例如会根据跨度的范围来决定使用月，星期，日还是小时范围的刻度。<para></para>
            /// 'log' 对数轴。适用于对数数据。<para></para>
            /// </summary>
            public string type { get; set; }

            public string name { get; set; }

            public string min { get; set; }
            public string max { get; set; }

            public _axisLabel axisLabel { get; set; }

            public int splitNumber { get; set; }
            public int minInterval { get; set; }
        }

        public class _series
        {
            public _series(string _name, string tp, string[] Arry)
            {
                data = new List<object>();
                name = _name;
                data.AddRange(Arry);
                type = tp;
                label = new _label();
                xAxisIndex = 0;
                yAxisIndex = 0;
            }
            public _series()
            {
                data = new List<object>();
                label = new _label();
                xAxisIndex = 0;
                yAxisIndex = 0;
                axisLine = new _axisLine();
                min = 0;
                max = 100;
                splitNumber = 10;
                axisLabel = new _axisLabel();
                axisTick = new _axisTick();
                splitLine = new _splitLine();
                detail = new _detail();
                title = new _title();
                center = new string[] { "0", "0" };
                itemStyle = new _itemStyle();
                markLine = new _markLine();
                lineStyle = new _lineStyle();
                barWidth = "60%";
                stack ="";
                smooth = false;
            }
            public string name { get; set; }
            public string stack { get; set; }
            public bool smooth { get; set; }
            public List<object> data { get; set; }
            public string type { get; set; }
            public string barCategoryGap { get; set; }
            public _label label { get; set; }

            public int xAxisIndex { get; set; }
            public int yAxisIndex { get; set; }
            /// <summary>
            /// 最小的数据值，映射到
            /// </summary>
            public int min { get; set; }
            /// <summary>
            /// 最大的数据值，映射到
            /// </summary>
            public int max { get; set; }
            /// <summary>
            /// 仪表盘刻度的分割段数
            /// </summary>
            public int splitNumber { get; set; }
            /// <summary>
            /// 仪表盘半径，可以是相对于容器高宽中较小的一项的一半的百分比，也可以是绝对的数值。
            /// </summary>
            public string radius { get; set; }

            public _axisLine axisLine { get; set; }

            public _axisLabel axisLabel { get; set; }

            public _axisTick axisTick { get; set; }

            public _splitLine splitLine { get; set; }

            public _detail detail { get; set; }

            public _title title { get; set; }

            public string[] center { get; set; }
            public _itemStyle itemStyle { get; set; }

            public _markLine markLine { get; set; }

            public _lineStyle lineStyle { get; set; }
            public string barWidth { get; set; }
            public string barGap { get; set; }
        }

        public class _markLine
        {
            public _markLine()
            {
                label = new _label();
                lineStyle = new _lineStyle();
            }
            public _label label { get; set; }
            public _lineStyle lineStyle { get; set; }
        }
        public class _itemStyle
        {

            public _itemStyle()
            {
                normal = new _normal();
            }
            public _normal normal { get; set; }
        }
        public class _detail
        {
            public _detail()
            {
                show = true;
                width = 100;
                height = 40;
                textStyle = new _textStyle();
                Other = new object();
            }
            /// <summary>
            /// 是否显示详情。
            /// </summary>
            public bool show { get; set; }
            /// <summary>
            /// 详情宽度。
            /// </summary>
            public int width { get; set; }
            /// <summary>
            /// 详情高度。
            /// </summary>
            public int height { get; set; }

            /// <summary>
            /// 详情背景色。
            /// </summary>
            public string backgroundColor { get; set; }
            /// <summary>
            /// 详情边框宽度。
            /// </summary>
            public int borderWidth { get; set; }
            /// <summary>
            /// 详情边框颜色。
            /// </summary>
            public string borderColor { get; set; }

            /// <summary>
            /// 【定位】<para></para>
            /// 相对于仪表盘中心的偏移位置，数组第一项是水平方向的偏移，第二项是垂直方向的偏移。可以是绝对的数值，也可以是相对于仪表盘半径的百分比。
            /// </summary>
            public string[] offsetCenter { get; set; }
            /// <summary>
            /// 
            /// </summary>
            public _textStyle textStyle { get; set; }
            public object Other { get; set; }

        }
        public class _splitLine
        {
            public _splitLine()
            {
                show = true;
                length = "30";
                lineStyle = new _lineStyle();
            }

            /// <summary>
            /// 是否显示刻度。
            /// </summary>
            public Boolean show { get; set; }
            /// <summary>
            /// 刻度线长。支持相对半径的百分比。
            /// </summary>
            public string length { get; set; }
            public _lineStyle lineStyle { get; set; }
        }
        public class _axisTick
        {
            public _axisTick()
            {
                show = true;
                splitNumber = 10;
                length = "8";
                lineStyle = new _lineStyle();
            }

            /// <summary>
            /// 是否显示刻度。
            /// </summary>
            public Boolean show { get; set; }

            /// <summary>
            /// 分隔线之间分割的刻度数。
            /// </summary>
            public int splitNumber { get; set; }
            /// <summary>
            /// 刻度线长。支持相对半径的百分比。
            /// </summary>
            public string length { get; set; }
            public _lineStyle lineStyle { get; set; }
        }
        public class _axisLine
        {
            public _axisLine()
            {
                lineStyle = new _lineStyle();
            }
            public _lineStyle lineStyle { get; set; }
        }

        public class _lineStyle
        {
            public _lineStyle()
            {
                color = new List<object[]>();
                width = 30;
                opacity = 1;
                normal = new _normal();
            }
            /// <summary>
            /// 仪表盘的轴线可以被分成不同颜色的多段。每段的结束位置和颜色可以通过一个数组来表示。
            /// </summary>
            public List<object[]> color { get; set; }
            /// <summary>
            /// 轴线宽度。
            /// </summary>
            public int width { get; set; }

            /// <summary>
            /// 图形透明度。支持从 0 到 1 的数字，为 0 时不绘制该图形。
            /// </summary>
            public decimal opacity { get; set; }

            public _normal normal{get;set;}

        }


        public class _label
        {
            public _label()
            {
                normal = new _normal();
                normal.position = "top";
                normal.show = true;
            }

            public _normal normal { get; set; }
          

        }

        public class _normal
        {
            public _normal()
            {
                textStyle = new _textStyle();
                borderWidth = 1;
                borderType = "solid";
            }
            public bool show { get; set; }
            /// <summary>
            /// 標籤位置<para></para>
            /// 'top'<para></para>
            ///'left'<para></para>
            ///'right'<para></para>
            ///'bottom'<para></para>
            ///'inside'<para></para>
            ///'insideLeft'<para></para>
            ///'insideRight'<para></para>
            ///'insideTop'<para></para>
            ///'insideBottom'<para></para>
            ///'insideTopLeft'<para></para>
            ///'insideBottomLeft'<para></para>
            ///'insideTopRight'<para></para>
            ///'insideBottomRight'<para></para>
            /// </summary>
            public string position { get; set; }
            /// <summary>
            /// 模板变量有 {a}、{b}、{c}，分别表示系列名，数据名，数据值，例：{c}%。
            /// </summary>
            public string formatter { get; set; }

            public string color { get; set; }

            public int width { get; set; }
            /// <summary>
            /// 'solid'、'dashed'、'dotted'
            /// </summary>
            public string type { get; set; }

            public int borderWidth { get; set; }
            public string borderType { get; set; }

            public _textStyle textStyle { get; set; }

        }

        public class _textStyle
        {
            public _textStyle()
            {
                color = "#333";
                fontStyle = "normal";
                fontWeight = "normal";
                fontFamily = "sans-serif";
                fontSize = 12;
            }
            /// <summary>
            ///  文字的颜色預設：'#333'
            /// </summary>
            public string color { get; set; }
            /// <summary>
            /// 文字字体的风格(normal、italic、oblique)
            /// </summary>
            public string fontStyle { get; set; }
            /// <summary>
            /// 文字字体的粗细(normal、bold、bolder、lighter、100 | 200 | 300 | 400...)
            /// </summary>
            public string fontWeight { get; set; }
            /// <summary>
            /// 文字的字体系列，default: 'sans-serif'
            /// </summary>
            public string fontFamily { get; set; }
            /// <summary>
            /// 文字的字体大小，default: 12
            /// </summary>
            public int fontSize { get; set; }
        }
        public class _dataStyle
        {
            public string value { get; set; }
            public data_itemstyle itemStyle { get; set; }
        }
        public class data_itemstyle
        {
            public string color { get; set; }
        }
    }


}