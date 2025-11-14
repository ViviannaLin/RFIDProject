$(function () {
    $('.factory:eq(1)').combobox({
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
                    if (data.length > 1) {
                        data[1].selected = false;
                    }
                    $(".lineType:eq(1)").combobox('loadData', data);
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
                    $(".lineType:eq(1)").combobox('loadData', data);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        }
    });
    $(".lineType:eq(1)").combobox({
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
                data: { factoryname: $('.factory:eq(1)').combobox('getValue'), lineType: $(_this).combobox('getValue') },
                success: function (data, status) {
                    data.unshift({ id: -1, text: "ALL", selected: true });
                    if (data.length > 1) {
                        data[1].selected = false;
                    }
                    $(".partNo:eq(1)").combobox('loadData', data);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        }
    });
    $(".partNo:eq(1)").combobox({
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
                data: { factoryname: $('.factory:eq(1)').combobox('getValue'), lineType: $('.lineType:eq(1)').combobox('getValue'), OPERATION: $(_this).combobox('getValue') },
                success: function (data, status) {
                    data.unshift({ id: -1, text: "ALL", selected: true });
                    if (data.length > 1) {
                        data[1].selected = false;
                    }
                    $(".EQPType:eq(1)").combobox('loadData', data);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        }
    });
    $(".EQP:eq(0)").combobox({
        //url: '../ProductScrapAnalysis/getOrderType',
        valueField: 'text',
        editable: false,
        textField: 'text',
        panelWidth: '160px'
    });
    $(".EQPType:eq(1)").combobox({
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
                data: { factoryname: $('.factory:eq(1)').combobox('getValue'), lineType: $('.lineType:eq(1)').combobox('getValue'), OPERATION: $('.partNo:eq(1)').combobox('getValue'), EQPType: $(_this).combobox('getValue') },
                success: function (data, status) {
                    data.unshift({ id: -1, text: "ALL", selected: true });
                    if (data.length > 1) {
                        data[1].selected = false;
                    }
                    $(".EQP:eq(0)").combobox('loadData', data);
                },
                error: function (data, status) {
                    alert(status);
                }
            });
        }
    });

    //給條件添加ALL
    $(".partNo:eq(1)").combobox('loadData', [{ id: -1, text: "ALL", selected: true }]);
    $(".EQP:eq(0)").combobox('loadData', [{ id: -1, text: "ALL", selected: true }]);
    $(".EQPType:eq(1)").combobox('loadData', [{ id: -1, text: "ALL", selected: true }]);

    $.ArrayToJson = function (array) {
        var obj = new Object;
        array.forEach(function (item) {
            obj[item.name] = item.value;
        });
        return obj;
    };
    let defaultqueryParams = $('#fm2').serializeArray();

    console.log(JSON.parse(JSON.stringify($.ArrayToJson(defaultqueryParams))));
    $('#details2').datagrid({
        url: '../EQPStatusDuration/GetGridDetailData',
        fit: true,
        //title: '生產報廢統計明細',
        pagination: true,  //顯示分頁功能
        singleSelect: true, //單選
        remoteSort: false,  //设置列排序就将remoteSort设置为false
        rownumbers: true,//顯示行號
        striped: true,//顯示斑馬線
        loadMsg: "正在拼命加載中。。。。",//顯示加載時的內容
        pageSize: 50,
        columns: [[
            { field: 'RESOURCENAME', title: '設備名稱', width: 150, align: 'left', sortable: 'true', halign: 'center' },
            { field: 'DURSTARTTIME', title: '開始時間', width: 150, align: 'center', sortable: 'true', halign: 'center' },
            { field: 'DURENDTIME', title: '結束時間', width: 150, align: 'center', sortable: 'true', halign: 'center' },
            { field: 'DURTIME', title: '運行時長', width: 100, align: 'right', sortable: 'true', halign: 'center' },
            { field: 'CURSTATUS', title: '運行狀態', width: 100, align: 'center', sortable: 'true', halign: 'center' }
        ]],
        queryParams: JSON.parse(JSON.stringify($.ArrayToJson(defaultqueryParams))),
        ExportFileName: '設備狀態明細',
        onLoadSuccess: function (data) { $(this).datagrid('options').SqlCmdStr = data.SqlCmd; },
        onRowContextMenu: function (e, index, row) { e.preventDefault(); $(this).datagrid('ShowGridMenu', e) }, //右鍵導出Excel
        ExportUrl: '../ProductScrapAnalysis/ExportData'
    });

    $('#details4').datagrid({
        url: '../EQPStatusDuration/getGantSummaryData',
        fit: true,
        pagination: true,  //顯示分頁功能
        singleSelect: true, //單選
        remoteSort: false,  //设置列排序就将remoteSort设置为false
        rownumbers: true,//顯示行號
        striped: true,//顯示斑馬線
        loadMsg: "正在拼命加載中。。。。",//顯示加載時的內容
        pageSize: 50,
        columns: [[
            { field: 'FACTORYNAME', title: '廠別', width: 120, align: 'center', halign: 'center', sortable: 'true' },
            { field: 'WORKCENTER', title: '課別', width: 100, align: 'center', halign: 'center', sortable: 'true' },
            { field: 'OPERATION', title: '工站', width: 100, align: 'center', halign: 'center', sortable: 'true' },
            { field: 'RESOURCEGROUPNAME', title: '設備類型', width: 150, align: 'center', halign: 'center', sortable: 'true' },
            { field: 'RESOURCENAME', title: '設備名稱', width: 150, align: 'center', halign: 'center', sortable: 'true' },
            { field: 'OUTPUTQTY', title: '產出PCS', width: 80, align: 'right', halign: 'center', sortable: 'true' },
            { field: 'RUN', title: '稼動率', width: 90, align: 'right', halign: 'center', sortable: 'true' },
            { field: 'IDLE', title: '待料率', width: 90, align: 'right', halign: 'center', sortable: 'true' },
            { field: 'DOWN', title: '報警率', width: 90, align: 'right', halign: 'center', sortable: 'true' },
            { field: 'PM', title: '保養率', width: 90, align: 'right', halign: 'center', sortable: 'true' },
            { field: 'OFFLINE1', title: '無數據率', width: 90, align: 'right', halign: 'center', sortable: 'true' },
            { field: 'DAT', title: '日期', width: 80, align: 'center', halign: 'center', sortable: 'true' },
            { field: 'WEEK', title: '週次', width: 80, align: 'center', halign: 'center', sortable: 'true' },
            { field: 'MON', title: '月份', width: 80, align: 'center', halign: 'center', sortable: 'true' },
            { field: 'YEAR', title: '年份', width: 80, align: 'center', halign: 'center', sortable: 'true' }
        ]],
        queryParams: JSON.parse(JSON.stringify($.ArrayToJson(defaultqueryParams))),
        ExportFileName: '機況每日狀態明細',
        onLoadSuccess: function (data) {  $(this).datagrid('options').SqlCmdStr = data.SqlCmd; },
        onRowContextMenu: function (e, index, row) { e.preventDefault(); $(this).datagrid('ShowGridMenu', e) }, //右鍵導出Excel
        ExportUrl: '../EQPStatusDuration/ExportData'
    });

    $('.query:eq(1)').bind('click', function () {
        var queryParams = $('#fm2').serializeArray();
        $('#details2').datagrid('options').queryParams = JSON.parse(JSON.stringify($.ArrayToJson(queryParams)));
        $('#details2').datagrid('reload');

        $('#details4').datagrid('options').queryParams = JSON.parse(JSON.stringify($.ArrayToJson(queryParams)));
        $('#details4').datagrid('reload');
    });
});