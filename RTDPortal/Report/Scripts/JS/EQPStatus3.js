$(function () {
    $('.factory:eq(2)').combobox({
        url: '../EQPStatusDuration/getFactory',
        valueField: 'text',
        textField: 'text',
        editable: false,
        panelWidth: '130px',
        onLoadSuccess: function () {
            let _this = this;
            $.ajax({
                url: "../EQPStatusDuration/getWORKCENTER",
                type: "post",
                contentType: "application/x-www-form-urlencoded; ", //默认，表单提交格式
                dataType: "json",
                data: { factoryname: $(_this).combobox('getValue') },
                success: function (data, status) {
                    data.unshift({ id: -1, text: "ALL", selected: true });
                    if (data.length > 1)
                    {
                        data[1].selected = false;
                    }
                    $(".lineType:eq(2)").combobox('loadData', data);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        },
        onChange: function () {
            let _this = this;
            $.ajax({
                url: "../EQPStatusDuration/getWORKCENTER",
                type: "post",
                contentType: "application/x-www-form-urlencoded; ", //默认，表单提交格式
                dataType: "json",
                data: { factoryname: $(_this).combobox('getValue') },
                success: function (data, status) {
                    data.unshift({ id: -1, text: "ALL", selected: true });
                    if (data.length > 1) {
                        data[1].selected = false;
                    }
                    $(".lineType:eq(2)").combobox('loadData', data);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        }
    });
    $(".lineType:eq(2)").combobox({
        //url: '../SpeedCountBYS/getWORKCENTER',
        valueField: 'text',
        textField: 'text',
        panelWidth: '160px',
        onChange: function () {
            let _this = this;
            $.ajax({
                url: "../EQPStatusDuration/getOPERATION",
                type: "post",
                contentType: "application/x-www-form-urlencoded; ", //默认，表单提交格式
                dataType: "json",
                data: { factoryname: $('.factory:eq(2)').combobox('getValue'), lineType: $(_this).combobox('getValue') },
                success: function (data, status) {
                    data.unshift({ id: -1, text: "ALL", selected: true });
                    if (data.length > 1) {
                        data[1].selected = false;
                    }
                    $(".partNo:eq(2)").combobox('loadData', data);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        }
    });
    $(".partNo:eq(2)").combobox({
        //url: '../SpeedCountBYS/getOrderType',
        valueField: 'text',
        editable: false,
        textField: 'text',
        panelWidth: '160px',
        onChange: function () {
            let _this = this;
            $.ajax({
                url: "../EQPStatusDuration/getEQPType",
                type: "post",
                contentType: "application/x-www-form-urlencoded; ", //默认，表单提交格式
                dataType: "json",
                data: { factoryname: $('.factory:eq(2)').combobox('getValue'), lineType: $('.lineType:eq(2)').combobox('getValue'), OPERATION: $(_this).combobox('getValue') },
                success: function (data, status) {
                    data.unshift({ id: -1, text: "ALL", selected: true });
                    if (data.length > 1) {
                        data[1].selected = false;
                    }
                    $(".EQPType:eq(2)").combobox('loadData', data);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        }
    });
    $(".EQP:eq(1)").combobox({
        //url: '../ProductScrapAnalysis/getOrderType',
        valueField: 'text',
        editable: false,
        textField: 'text',
        panelWidth: '160px'
    });
    $(".EQPType:eq(2)").combobox({
        //url: '../SpeedCountBYS/getOrderType',
        valueField: 'text',
        editable: false,
        textField: 'text',
        panelWidth: '160px',
        onChange: function () {
            let _this = this;
            $.ajax({
                url: "../EQPStatusDuration/getEQP",
                type: "post",
                contentType: "application/x-www-form-urlencoded; ", //默认，表单提交格式
                dataType: "json",
                data: { factoryname: $('.factory:eq(2)').combobox('getValue'), lineType: $('.lineType:eq(2)').combobox('getValue'), OPERATION: $('.partNo:eq(2)').combobox('getValue'), EQPType: $(_this).combobox('getValue') },
                success: function (data, status) {
                    data.unshift({ id: -1, text: "ALL", selected: true });
                    if (data.length > 1) {
                        data[1].selected = false;
                    }
                    $(".EQP:eq(1)").combobox('loadData', data);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        }
    });

    //給條件添加ALL
    $(".partNo:eq(2)").combobox('loadData', [{ id: -1, text: "ALL", selected: true }]);
    $(".EQP:eq(1)").combobox('loadData', [{ id: -1, text: "ALL", selected: true }]);
    $(".EQPType:eq(2)").combobox('loadData', [{ id: -1, text: "ALL", selected: true }]);

    let nowyear = Number((new Date()).getFullYear());
    let yearlist = [];
    for (let i = 0; i < 5;i++)
    {
        yearlist.push({ text: nowyear - i, value: nowyear - i });
    }
    yearlist[0].selected = true;
    $("#yearlist").combobox({
        //url: '../ProductScrapAnalysis/getOrderType',
        valueField: 'value',
        editable: false,
        textField: 'text',
        panelWidth: '160px',
        data: yearlist
    });

    getWeekNum();

    $('#queryDiv1').hide();
    $(".SumType").combobox({
        //url: '../ProductScrapAnalysis/getOrderType',
        valueField: 'value',
        editable: false,
        textField: 'text',
        panelWidth: '160px',
        data: [
            {
                text: '周稼動率趨勢圖',
                value: '0',
                selected:true
            }, {
                text: '月稼動率趨勢圖',
                value: '1'
            }, {
                text: '各類時間分配圖',
                value: '2'
            }
        ],
        onChange: function (item) {
            if (item == '0')//周稼動率趨勢圖
            {
                getWeekNum();
            } else if (item == '1')//月稼動率趨勢圖
            {
                getMonthNum();
            } else if (item == '2') //各類時間分配圖
            {
                getDateNum();
            }
        }
    });

    $.ArrayToJson = function (array) {
        var obj = new Object;
        array.forEach(function (item) {
            obj[item.name] = item.value;
        });
        return obj;
    };


    let defaultqueryParams = $('#fm3').serializeArray();
    defaultqueryParams.push({ name: "type", value: $(".SumType").combobox('getValue') });

    $('#details3').datagrid({
        url: '../EQPStatusDuration/getSummaryChartData',
        fit: true,
        singleSelect: true, //單選
        rownumbers: true,//顯示行號
        striped: true,//顯示斑馬線
        loadMsg: "正在拼命加載中。。。。",//顯示加載時的內容
        //pageSize: 50,
        columns: [[
            { field: 'EQPNAME', title: '項目名稱', width: 100, align: 'left', halign: 'center' },
            { field: 'YEAR', title: '年份', width: 100, align: 'right', sortable: 'true' },
            { field: 'WEEK', title: '時間', width: 100, align: 'right', sortable: 'true' },
            { field: 'RUN', title: '平均稼動率', width: 100, align: 'right', sortable: 'true' },
            { field: 'IDEL', title: '平均待料率', width: 100, align: 'right', sortable: 'true' },
            { field: 'DOWN', title: '平均報警率', width: 100, align: 'right', sortable: 'true' },
            { field: 'PM', title: '平均保養率', width: 100, align: 'right', sortable: 'true' },
            { field: 'OFFLINE', title: '平均無數據率', width: 100, align: 'right', sortable: 'true' }
        ]],
        queryParams: JSON.parse(JSON.stringify($.ArrayToJson(defaultqueryParams))),
        onLoadSuccess:function(item)//datagrid數據加載成功后 畫圖
        {
            if ($(".SumType").combobox('getValue') == "0")//周
            {
                let dataArr = [[], [], []];
                let xAisData = [];
                for(let i=Number($('.wm:eq(0)').combobox('getValue'));i<=Number($('.wm:eq(1)').combobox('getValue'));i++)
                {
                    let temp = item.rows.filter(x=> x.WEEK == "W" + (i < 10 ? "0" + i : "" + i));
                    if(temp.length>0)
                    {
                        dataArr[0].push(temp[0].RUN.replace("%", ''));
                        dataArr[1].push(temp[0].IDEL.replace("%", ''));
                        dataArr[2].push(temp[0].DOWN.replace("%", ''));
                    }else
                    {
                        dataArr[0].push(0);
                        dataArr[1].push(0);
                        dataArr[2].push(0);
                    }
                    xAisData.push("W"+(i < 10 ? "0" + i : "" + i));
                }
                let myChart = echarts.init(document.getElementById('chart3'));
                myChart.clear();
                let option = {
                    xAxis: {
                        type: 'category',
                        data: xAisData,
                        axisTick: {
                            alignWithLabel: true
                        }
                    },
                    color: ['green', 'orange', 'red'],
                    yAxis: {
                        type: 'value'
                    },
                    legend: {
                        data: ['稼動率', '待料率', '機故率']
                    },
                    grid: {
                        height: 200,
                        width: 1000,
                        left: 50
                    },
                    series: [
                              {
                                  name: '稼動率',
                                  data: dataArr[0],
                                  type: 'line',
                                  smooth: true,
                                  itemStyle: {
                                      normal: {
                                          label: {
                                              show: true, formatter: function (val) {
                                                  return val.value + "%";
                                              },
                                              fontSize: 17
                                          },
                                          lineStyle: {
                                              color: 'green'
                                          }
                                      }
                                  }
                              }, {
                                  name: '待料率',
                                  data: dataArr[1],
                                  type: 'line',
                                  smooth: true,
                                  itemStyle: {
                                      normal: {
                                          label: {
                                              show: true, formatter: function (val) {
                                                  return val.value + "%";
                                              },
                                              fontSize: 17
                                          },
                                          lineStyle: {
                                              color: 'orange'
                                          }
                                      }
                                  }
                              }, {
                                  name: '機故率',
                                  data: dataArr[2],
                                  type: 'line',
                                  smooth: true,
                                  itemStyle: {
                                      normal: {
                                          label: {
                                              show: true, formatter: function (val) {
                                                  return val.value + "%";
                                              },
                                              fontSize: 17
                                          },
                                          lineStyle: {
                                              color: 'red'
                                          }
                                      }
                                  }
                              }
                    ]
                };
                myChart.setOption(option);


            } else//月
            {
                let dataArr = [[], [], []];
                let xAisData = [];
                for (let i = Number($('.wm:eq(0)').combobox('getValue')) ; i <= Number($('.wm:eq(1)').combobox('getValue')) ; i++) {
                    let temp = item.rows.filter(x=> x.WEEK == "M" + (i < 10 ? "0" + i : "" + i));
                    console.log(temp);
                    if (temp.length > 0) {
                        dataArr[0].push(temp[0].RUN.replace("%", ''));
                        dataArr[1].push(temp[0].IDEL.replace("%", ''));
                        dataArr[2].push(temp[0].DOWN.replace("%", ''));
                    } else {
                        dataArr[0].push(0);
                        dataArr[1].push(0);
                        dataArr[2].push(0);
                    }
                    xAisData.push("M"+(i < 10 ? "0" + i : "" + i));
                }
                let myChart = echarts.init(document.getElementById('chart3'));
                myChart.clear();
                let option = {
                    xAxis: {
                        type: 'category',
                        data: xAisData,
                        axisTick: {
                            alignWithLabel: true
                        }
                    },
                    yAxis: {
                        type: 'value'
                    },
                    color: ['green', 'orange', 'red'],
                    legend: {
                        data: ['稼動率', '待料率', '機故率']
                    },
                    grid: {
                        height: 200,
                        width: 1000,
                        left: 50
                    },
                    series: [
                              {
                                  name: '稼動率',
                                  data: dataArr[0],
                                  type: 'line',
                                  smooth: true,
                                  itemStyle: {
                                      normal: {
                                          label: {
                                              show: true, formatter: function (val) {
                                                  return val.value + "%";
                                              },
                                              fontSize: 17
                                          },
                                          lineStyle: {
                                              color: 'green'
                                          }
                                      }
                                  }
                              }, {
                                  name: '待料率',
                                  data: dataArr[1],
                                  type: 'line',
                                  smooth: true,
                                  itemStyle: {
                                      normal: {
                                          label: {
                                              show: true, formatter: function (val) {
                                                  return val.value + "%";
                                              },
                                              fontSize: 17
                                          },
                                          lineStyle: {
                                              color: 'orange'
                                          }
                                      }
                                  }
                              }, {
                                  name: '機故率',
                                  data: dataArr[2],
                                  type: 'line',
                                  smooth: true,
                                  itemStyle: {
                                      normal: {
                                          label: {
                                              show: true, formatter: function (val) {
                                                  return val.value + "%";
                                              },
                                              fontSize: 17
                                          },
                                          lineStyle: {
                                              color: 'red'
                                          }
                                      }
                                  }
                              }
                    ]
                };
                myChart.setOption(option);
            }
            

        }
    });
   
    $('.query:eq(2)').bind('click', function () {
        if ($(".SumType").combobox('getValue') != '2')//按周或者月查詢
        {
            $('#d3').show();
            var queryParams = $('#fm3').serializeArray();
            queryParams.push({ name: "type", value: $(".SumType").combobox('getValue') });
            $('#details3').datagrid('options').queryParams = JSON.parse(JSON.stringify($.ArrayToJson(queryParams)));// queryParams;
            $('#details3').datagrid('reload');
        }else//按天查詢
        {
            $('#d3').hide();
            let myChart = echarts.init(document.getElementById('chart3'));
            myChart.clear();
            $.ajax({
                url: "../EQPStatusDuration/getSummaryChartByDateTime",
                type: "post",
                contentType: "application/x-www-form-urlencoded; ", //默认，表单提交格式
                dataType: "json",
                data:$('#fm3').serializeArray(),
                success: function (data, status) {
                    let xAisData=[];//X軸日期
                    let staDateArr = $('.dtTime:eq(3)').datebox('getValue').split('-');
                    let staDate = new Date(Number(staDateArr[0]), Number(staDateArr[1]), Number(staDateArr[2]));
                    let endDateArr = $('.dtTime:eq(4)').datebox('getValue').split('-');
                    let endDate = new Date(Number(endDateArr[0]), Number(endDateArr[1]), Number(endDateArr[2]));
                    while (staDate <= endDate)
                    {
                        xAisData.push(staDate.getFullYear() + '-' + (staDate.getMonth() < 10 ? "0" + staDate.getMonth() : staDate.getMonth()) + '-' + (staDate.getDate() < 10 ? "0" + staDate.getDate() : staDate.getDate()));
                        staDate.setTime(staDate.getTime() + 1000 * 3600 * 24);
                    }


                    let dataArr = [[], [], [],[],[]];
                    let legendData = ["稼動時間","待料時間","保養時間","報警時間","無數據時間"];
                    for (let i = 0 ; i <= xAisData.length ; i++) {
                        let temp = data.filter(x=> x.WEEK == xAisData[i]);
                        if (temp.length > 0) {
                            dataArr[0].push(temp[0].RUN.replace("%", ''));
                            dataArr[1].push(temp[0].IDEL.replace("%", ''));
                            dataArr[2].push(temp[0].PM.replace("%", ''));
                            dataArr[3].push(temp[0].DOWN.replace("%", ''));
                            dataArr[4].push(temp[0].OFFLINE.replace("%", ''));
                        } else {
                            dataArr[0].push(0);
                            dataArr[1].push(0);
                            dataArr[2].push(0);
                            dataArr[3].push(0);
                            dataArr[4].push(0);
                        }
                    }
                    console.log(dataArr);
                    let serialData = [];
                    let colorlist = ["green","yellow","blue","red","gray"];
                    for(let i=0;i<5;i++)
                    {
                        serialData.push({
                            name: legendData[i],
                            type: 'bar',
                            stack: 'time',
                            data: dataArr[i],
                            itemStyle: {
                                normal: {
                                    color: colorlist[i]
                                }
                            }
                        });
                    }

                    let option = {
                        tooltip: {
                            axisPointer: {            // 坐标轴指示器，坐标轴触发有效
                                type: 'shadow'        // 默认为直线，可选为：'line' | 'shadow'
                            },
                            formatter : function(params, ticket, callback) {
                                console.log(params);
                                return params.name + '</br>' + params.seriesName + '</br>' + ((params.value) + '%');
                            }
                        },
                        legend: {
                            data: legendData
                        },
                        grid: {
                            height:180,
                            width: 1200,
                            left: 50
                        },
                        xAxis: [
                            {
                                type: 'category',
                                data: xAisData,
                                axisLabel: {
                                    interval: 0,
                                    rotate: 40
                                },
                                axisTick: {
                                    alignWithLabel: true
                                }
                            }
                        ],
                        yAxis: [
                            {
                                type: 'value'
                            }
                        ],
                        series: serialData
                    };

                    myChart.setOption(option);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        }
        
    });
});

function getWeekNum()
{
    $('#queryDiv1').hide();
    $('#queryDiv2').show();

    $.ajax({
        url: "../EQPStatusDuration/getWeekNum",
        type: "post",
        contentType: "application/x-www-form-urlencoded; ", //默认，表单提交格式
        dataType: "json",
        success: function (data, status) {
            let weekArr = [];
            for (let i = 1; i < 53; i++)
            {
                weekArr.push({ text: 'W' + i, value: plusZero(i) });
            }
            $('.wm').combobox({
                //url: '../ProductScrapAnalysis/getOrderType',
                valueField: 'value',
                editable: false,
                textField: 'text',
                panelWidth: '160px',
                data: weekArr
            });
            if (Number(data) < 9)//首先初始化 周别，然后设定选中值
            {
                $('.wm:eq(0)').combobox('select', "01");
                $('.wm:eq(1)').combobox('select', plusZero(Number(data)));
            }else
            {
                $('.wm:eq(0)').combobox('select', plusZero(Number(data) - 9));
                $('.wm:eq(1)').combobox('select', plusZero(Number(data) - 2));
            }
        },
        error: function (data, status) {
            alert(status);
        },
        async: false
    });
}
function getMonthNum() {

    $('#queryDiv1').hide();
    $('#queryDiv2').show();

    let monnum = (new Date()).getMonth();
    let weekArr = [];
    for (let i = 1; i < 13; i++) {

        weekArr.push({ text: 'M' + i, value: plusZero(i) });
    }
    $('.wm').combobox({
        //url: '../ProductScrapAnalysis/getOrderType',
        valueField: 'value',
        editable: false,
        textField: 'text',
        panelWidth: '160px',
        data: weekArr
    });
    $('.wm:eq(0)').combobox('select', "01");
    $('.wm:eq(1)').combobox('select', plusZero(monnum));
}
function getDateNum() {
    $('#queryDiv2').hide();
    $('#queryDiv1').show();

    $('.dtTime:gt(2)').datebox({
        editable: false,
        required: true,
        showSeconds: false,
        panelWidth: '160px',
        formatter: function (date) {
            var year = date.getFullYear();
            var month = date.getMonth() + 1;
            var day = date.getDate();
            month = month < 10 ? '0' + month : month;
            day = day < 10 ? '0' + day : day;
            return year + "-" + month + "-" + day;
        },
        parser: function (s) {
            var t = Date.parse(s);
            if (!isNaN(t)) {
                return new Date(t);
            } else {
                return new Date(s);
            }
        }
    });
    
    //如果日期減 31天 還是 本年
    //如果不是今年，則1.1
    //結束日期，默認前一天
    let d1 = new Date();
    let d2 = new Date();
    d1.setDate(d1.getDate() - 30);
    d2.setDate(d2.getDate() - 1);
    if (d1.getMonth() > (new Date()).getMonth())//跨年
    {
        if ((new Date()).getMonth() == 0 && (new Date()).getDate() == 1)//1.1
        {
            $('.dtTime:gt(2)').datebox('setValue', (new Date()).getFullYear() + '-' + 1 + '-' + 1);
        } else
        {
            d1 = new Date((new Date()).getFullYear(), 0, 1);
            $('.dtTime:eq(3)').datebox('setValue', (new Date()).getFullYear() + '-' + 1 + '-' + 1);
            $('.dtTime:eq(4)').datebox('setValue', d2.getFullYear() + '-' + (d2.getMonth() + 1) + '-' + d2.getDate());
        }
        
    }else//沒有跨年
    {
        $('.dtTime:eq(3)').datebox('setValue', d1.getFullYear() + '-' + (d1.getMonth() + 1) + '-' + d1.getDate());
        $('.dtTime:eq(4)').datebox('setValue', d2.getFullYear() + '-' + (d2.getMonth() + 1) + '-' + d2.getDate());
    }
    
    
}
function plusZero(i)
{
    if(i<9)
    {
        return "0" + i;
    }
    return i + "";
}
