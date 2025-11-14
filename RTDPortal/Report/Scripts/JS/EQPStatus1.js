$(function () {
    $('.factory:eq(0)').combobox({
        url: '../EQPStatusDuration/getFactory',
        valueField: 'text',
        textField: 'text',
        editable: false,
        panelWidth: '130px',
        onLoadSuccess: function ()
        {
            let _this = this;
            $.ajax({
                url: "../EQPStatusDuration/getWORKCENTER",
                type: "post",
                contentType: "application/x-www-form-urlencoded; ", //默认，表单提交格式
                dataType: "json",
                data: {factoryname:$(_this).combobox('getValue')},
                success: function (data,status) {
                    $(".lineType:eq(0)").combobox('loadData', data);
                },
                error:function (data,status)
                {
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
                    $(".lineType:eq(0)").combobox('loadData', data);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        }
    });
    //$('.factory').combobox('select',0);
    $(".lineType:eq(0)").combobox({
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
                data: { factoryname: $('.factory:eq(0)').combobox('getValue'), lineType: $(_this).combobox('getValue') },
                success: function (data, status) {
                    $(".partNo:eq(0)").combobox('loadData', data);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        }
    });
    $(".partNo:eq(0)").combobox({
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
                data: { factoryname: $('.factory:eq(0)').combobox('getValue'), lineType: $('.lineType:eq(0)').combobox('getValue'), OPERATION: $(_this).combobox('getValue'), EQPType:'' },
                success: function (data, status) {
                    $(".EQPType:eq(0)").combobox('loadData', data);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        }
    });
    $(".EQPType").combobox({
        //url: '../ProductScrapAnalysis/getOrderType',
        valueField: 'text',
        editable: false,
        textField: 'text',
        panelWidth: '160px'
    });
    let nowDate = new Date();
    let nowyear = nowDate.getFullYear();
    let nowmonth = nowDate.getMonth();
    let nowday = nowDate.getDate();
    nowDate.setTime(nowDate - 1000 * 3600 * 24);
    let yesyear = nowDate.getFullYear();
    let yesmonth = nowDate.getMonth();
    let yesday = nowDate.getDate();

    $('.dtTime:lt(3)').datebox({
        editable: false,
        required: true,
        showSeconds: false,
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
    $('.dtTime:lt(3)').datebox('setValue', yesyear + '-' + (yesmonth + 1) + '-' + yesday);
    $('.dtTime:eq(0)').datebox('setValue', nowyear + '-' + (nowmonth + 1) + '-' + nowday);


    $('#details1').datagrid({
        //url: '../ProductScrapAnalysis/GetGridDetailData',
        //fit: true,
        singleSelect: true, //單選
        rownumbers: true,//顯示行號
        striped: true,//顯示斑馬線
        loadMsg: "正在拼命加載中。。。。",//顯示加載時的內容
        //pageSize: 50,
        columns: [[
            { field: 'FACTORYNAME', title: '廠別', width: 120, halign: 'center' },
            { field: 'WORKCENTER', title: '課別', width: 100, halign: 'center' },
            { field: 'OPERATION', title: '工站', width: 100, align: 'left', halign: 'center' },
            { field: 'RESOURCEGROUPNAME', title: '設備類型', width: 100, align: 'right', sortable: 'true' },
            { field: 'RESOURCENAME', title: '設備名稱', width: 100, align: 'right', sortable: 'true' },
           // { field: 'OUTPUTQTY', title: '產出PCS', width: 100, align: 'right', sortable: 'true' },
            { field: 'RUN', title: '稼動率', width: 100, align: 'right', sortable: 'true' },
            { field: 'IDLE', title: '待料率', width: 100, align: 'right', sortable: 'true' },
            { field: 'DOWN', title: '報警率', width: 100, align: 'right', sortable: 'true' },
            { field: 'PM', title: '保養率', width: 100, align: 'right', sortable: 'true' },
            { field: 'OFFLINE1', title: '無數據率', width: 100, align: 'right', sortable: 'true' },
            { field: 'DAT', title: '日期', width: 100, align: 'right', sortable: 'true' }
        ]],
        ExportFileName: '機況每日狀態明細',
        //onLoadSuccess: function (data) { console.log(data); $(this).datagrid('options').SqlCmdStr = data.SqlCmd; },
        onRowContextMenu: function (e, index, row) { e.preventDefault(); $(this).datagrid('ShowGridMenu', e) }, //右鍵導出Excel
        ExportUrl: '../EQPStatusDuration/ExportData'
    });

    $('.query:eq(0)').bind('click', function () {
        let _this = this;
        $.ajax({
            url: "../EQPStatusDuration/getGantChartData",
            type: "post",
            contentType: "application/x-www-form-urlencoded; ", //默认，表单提交格式
            dataType: "json",
            data: $("#fm1").serializeArray(),
            success: function (data, status) {
                $('#details1').datagrid('options').SqlCmdStr = data.SqlCmd;
                //画图
                drawGant(data["alist"][0], $('.dtTime:eq(0)').datebox('getValue').split('-'));
                //表格
                $('#details1').datagrid('loadData', data["alist"][1]);
                
            },
            error: function (data, status) {
                alert(status);
            }
        });
    });

    function renderItem(params, api) {
        var categoryIndex = api.value(0);

        var start = api.coord([api.value(1), categoryIndex]);
        var end = api.coord([api.value(2), categoryIndex]);
        var height = api.size([0, 1])[1] * 0.5;//设置y轴图的宽度
        var rectShape = echarts.graphic.clipRectByRect({
            x: start[0],
            y: start[1] - height / 2,
            width: end[0] - start[0],
            height: height
        }, {
            x: params.coordSys.x,
            y: params.coordSys.y,
            width: params.coordSys.width,
            height: params.coordSys.height
        });

        return rectShape && {
            type: 'rect',
            shape: rectShape,
            style: api.style()
        };
    }

    function drawGant(data, startTimeA) {
        if (data.length == 0)
        {
            alert("查無數據");
            return;
        }
        var datatemp = [];
        var startTime = (new Date(Number(startTimeA[0]), Number(startTimeA[1])-1, Number(startTimeA[2]), 8, 0, 0)).getTime();
        let categorySet = new Set();
        data.forEach(function (item) {
            categorySet.add(item.RESOURCENAME);
        });

        var categories = Array.from(categorySet);//設備列表
        var types = [
            { name: 'Run', color: 'green' },
            { name: 'Down', color: 'red' },
            { name: 'Idle', color: 'yellow' },
            { name: 'PM', color: 'blue' },
            { name: 'Offline', color: 'gray' }
        ];

        for (let i = 0; i < data.length; i++) {
            var typeItem = types.filter(a=>a.name == data[i].STATUS)[0];
            datatemp.push({
                name: typeItem.name,
                value: [
                    categories.indexOf(data[i].RESOURCENAME),
                    data[i].DURSTARTTIME,
                    data[i].DURENDTIME
                    , Number(data[i].DURENDTIME.substr(6, 13)) - Number(data[i].DURSTARTTIME.substr(6, 13))//汇总时会用到
                ],
                itemStyle: {
                    normal: {
                        color: typeItem.color
                    }
                }
            });
        }
        datatemp.forEach(function (item) {
            item.value[1] = Number(item.value[1].substr(6, 13));
            item.value[2] = Number(item.value[2].substr(6, 13));
        });

        var options = {
            tooltip: {
                formatter: function (params) {//鼠标放上去自定义显示的内容（时间区间）
                    return (new Date(params.value[1])).getHours() + ':' + (new Date(params.value[1])).getMinutes() + '----'
                        + (new Date(params.value[2])).getHours() + ':' + (new Date(params.value[2])).getMinutes();
                }
            },
            title: {
                text: '',
                left: 'left'
            },
            grid: {
                height: 200,
                width: 1000,
                left: 100
            },
            legend: {
                data: ['Run', 'Down', 'Idle', 'PM', 'Offline'],
                selectedMode: false
            },
            color: ['green', 'red', 'yellow', 'blue', 'gray'],
            dataZoom: [{
                type: 'slider',
                zoomLock: true,
                xAxisIndex: [0],
                showDetail:true,
                left: '10%', //滚动条靠左侧的百分比
                bottom: -15,
                start: 0,//滚动条的起始位置
                end: 40 //滚动条的截止位置（按比例分割你的柱状图x轴长度）
            }] ,
            xAxis: {
                min: startTime,
                max: (startTime + 60 * 60 * 1000 * 24),
                type: 'time',
                splitNumber: 0,
                maxInterval: 3600 * 1000,
                scale: true,
                axisLabel: {
                    formatter: function (val) {
                        return (new Date(val)).getHours() + ":" + (new Date(val)).getMinutes();
                    }
                }
            },
            yAxis: {
                data: categories
            },
            series: [{
                name: 'Run',
                type: 'custom',
                renderItem: renderItem,
                itemStyle: {
                    opacity: 1
                },
                encode: {
                    x: [1, 2],
                    y: 0
                },
                data: datatemp
            },
            {
                name: 'Down',
                type: 'custom',
                renderItem: renderItem
            },
            {
                name: 'Idle',
                type: 'custom',
                renderItem: renderItem
            },
            {
                name: 'PM',
                type: 'custom',
                renderItem: renderItem
            },
            {
                name: 'Offline',
                type: 'custom',
                renderItem: renderItem
            }]
        };
        var myChart = echarts.init(document.getElementById('chart1'));
        myChart.clear();

        myChart.setOption(options);
        myChart.on('click', function (params) {//点击时间，可以获得数据
            $('#tt').tabs('select', '稼動率明細表');
            $('.dtTime:eq(1)').datebox('setValue', nowyear + '-' + (nowmonth + 1) + '-' + nowday);
            $('.dtTime:eq(2)').datebox('setValue', nowyear + '-' + (nowmonth + 1) + '-' + nowday);
            $('.query:eq(1)').click();
        });
    }
});