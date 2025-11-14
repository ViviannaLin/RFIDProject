using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report
{
    public class SysService
    {
        /// <summary>
        /// 取得公用的JavaScript字串
        /// </summary>
        /// <returns></returns>
        public string PublicJS()
        {
            string JSSrt = string.Empty;

            #region JavaScript字串

            //供舊代碼用
            JSSrt += string.Format("var ApiUrl_Title =getRootPath() + '/';");

            //下載方法
            JSSrt += "$.download = function (url, data) {" +
                     "if (url && data) {" +
                         "var form = $('<form></form>');" +
                         "form.attr('action', url + (url.indexOf(\"?\") != -1 ? \"&\" : \"?\") + \"rand=\" + Math.random());" +
                         "form.attr('method', 'post');" +
                         "for (var item in data) {" +
                             "var input = $('<input type=\"hidden\" />');" +
                             "input.attr('name', item);" +
                             "input.attr('value', data[item]);" +
                             "form.append(input);" +
                         "}" +
                         "form.appendTo('body').submit().remove();" +
                     "};};";

            //訊息視窗方法
            JSSrt += @"function Msg_show(title, msg) {
                                    $.messager.show({
                                        title: title,
                                        msg: msg,
                                        showType: 'show'
                                    });
                                };";


            //調用API方法
            JSSrt += @"function API(API_Function, data) {
                            var result;
                            url = API_Function;
                            $.ajax({
                                url: url
                               , data: data
                               , dataType: JSON
                               , timeout: 30000
                               , type: 'POST'
                               , async: false
                            }).complete(function (data) { result = $.parseJSON(data.responseText) });
                            return result;
                        };";

            //            //調用API方法
            //            JSSrt += @"function API(API_Function, data) {
            //                            var result;
            //                            url = getRootPath() +'/'+ API_Function;
            //                            $.ajax({
            //                                url: url
            //                               , data: data
            //                               , dataType: JSON
            //                               , timeout: 30000
            //                               , type: 'POST'
            //                               , async: false
            //                            }).complete(function (data) { result = $.parseJSON(data.responseText) });
            //                            return result;
            //                        };";

            //調用API方法
            JSSrt += @"function API_Url(API_Function, data) {
                            var result;
                            url =  API_Function;
                            $.ajax({
                                url: url
                               , data: data
                               , dataType: JSON
                               , timeout: 30000
                               , type: 'POST'
                               , async: false
                            }).complete(function (data) { result = $.parseJSON(data.responseText) });
                            return result;
                        };";


            //取得網站根目錄
            JSSrt += @"function getRootPath() {
                           var strFullPath = window.document.location.href;
                           var strPath = window.document.location.pathname;
                           var pos = strFullPath.indexOf(strPath);
                           var prePath = strFullPath.substring(0, pos);
                           var postPath = strPath.substring(0, strPath.substr(1).indexOf('/') + 1);
                           return (prePath + postPath);
                       };";

            //取得Url參數
            JSSrt += @"function getUrlVars() {
                        var vars = [], hash;
                        var hashes = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
                            for (var i = 0; i < hashes.length; i++) {
                                hash = hashes[i].split('=');
                                vars.push(hash[0]);
                                vars[hash[0]] = hash[1];
                            }
                        return vars;
                        };
                        function getUrlVar(name) {
                            return getUrlVars()[name];
                        }
                        ";
            JSSrt += @"(function ($) {
                            $.extend($.fn.datagrid.methods, {
                                    CalcelAllRow: function (jq, e) {
                                    jq.datagrid('loadData', [{}]);
                                    jq.datagrid('deleteRow', 0);
                            }
                        });
                        })(jQuery);";


            //顯示DataGridMenu右鍵菜單
            JSSrt += @"function ShowGridMenu(e,dg)
                        {
                            var MenuTemp = $('#DataGridMenuTemp');

                            //產生菜單內容
                            if(!$('#DataGridMenuTemp').length)
                            {
                                $('body').append('<div id=""DataGridMenuTemp"" style=\""width:120px;\"">'+
                                '<div id=""DataGridExportExcel"">導出Excel</div>'+
                                '</div>');
                                $('#DataGridMenuTemp').menu({});
                            }

                            $('#DataGridMenuTemp').menu('show', { left: e.pageX, top: e.pageY });//顯示菜單

                            //Excel導出實作
                            $(""#DataGridExportExcel"").click(function () {
                            var Url ='';
                            if(dg.datagrid(""options"").ExportUrl == null)
                            {
                                Url = dg.datagrid(""options"").url;
                                var ExportUrl = dg.datagrid(""options"").url.split('/');
                                Url = Url.replace(ExportUrl[ExportUrl.length - 1], 'ExportData');
                            }
                            else
                            {
                                Url=dg.datagrid(""options"").ExportUrl;
                            }

                         

                            var d = new Date();
                            var FileName;

                            if (dg.datagrid(""options"").ExportFileName == '') {
                                FileName = 'ExcelExport';
                            } else {
                                FileName = dg.datagrid(""options"").ExportFileName;
                            }
                            
                            //若SqlCmd內有<、>符號後連接英文字體未空隔，會被視為Html標籤，此處強制在符號前後加空隔
                            var SqlCmd = dg.datagrid(""options"").SqlCmdStr;
                            SqlCmd=SqlCmd.replace('<',' < ');
                            SqlCmd=SqlCmd.replace('>',' > ');

                            $.download(Url, {
                                SqlCmd: SqlCmd, //查詢語句
                                Columns: GetDataGridColumns(dg), //取得欄位名稱傳送至後台
                                FileName: FileName + '.xls'//導出檔名
                            })
                            })
                
                    }";

            //擴充方法
            JSSrt += @"(function ($) {
                        //DataGrid右鍵菜單導出
                        $.extend($.fn.datagrid.methods, {
                                ShowGridMenu: function (jq, e) {
                            ShowGridMenu(e,jq);
                            }
                            });
                        //DataGrid Edit Module                            
                        $.extend($.fn.datagrid.methods, {
                            EditModule: function (jq, e) {
                                _EditDataGrid(jq,e);
                            }
                        });
                        //取得Form方法
                        $.extend($.fn.form.methods, {
                            GetDatas: function (Frm, e) {
                               return _GetFormData(Frm,e);
                            }
                        });
                    })(jQuery);";

            //取得Form資料
            JSSrt += @"function _GetFormData(Frm,e){
                      var o = {};
                      var _tmpValueID = null;
                      var F = $('#'+ Frm[0].id +' input[type!=""hidden""]');
                      $.each(F, function (ind, obj) {
                          if (obj.id.indexOf('_easyui_textbox_') == -1) {
                              o[this.id] = [o[this.id]];
                              o[this.id] = null;
                              _tmpValueID = this.id;
                          }
                          else {
                              o[_tmpValueID] = this.value;
                          }
                      })
                        return o;
                      }";


            //取得欄位
            JSSrt += @"function GetDataGridColumns(dg) {
                        var Columns = [];
                        //Columns.push('rn');
                        var fields = dg.datagrid('getColumnFields', true).concat(dg.datagrid('getColumnFields', false));
                        for (var i = 0; i < fields.length; i++) {
                            var col = dg.datagrid('getColumnOption', fields[i]);
                            Columns.push(col.title);
                        }
                        //var Columns = dg.datagrid('getColumnOption')//, true).concat(dg.datagrid('getColumnFields', false));
                        return Columns;
                    }";


            //相同資料合併
            JSSrt += @"$.extend($.fn.datagrid.methods, {
                            autoMergeCells: function(jq, fields) {
                            return jq.each(function() {
                            var target = $(this);
                            if (!fields) {
                                fields = target.datagrid(""getColumnFields"");
                            }
                            var rows = target.datagrid(""getRows"");
                            var i = 0,
                            j = 0,
                            temp = {};
                            for (i; i < rows.length; i++) {
                                var row = rows[i];
                                j = 0;
                                for (j; j < fields.length; j++) {
                                    var field = fields[j];
                                    var tf = temp[field];
                                    if (!tf) {
                                        tf = temp[field] = {};
                                        tf[row[field]] = [i];
                                        } else {
                                            var tfv = tf[row[field]];
                                        if (tfv) {
                                            tfv.push(i);
                                        } else {
                                            tfv = tf[row[field]] = [i];
                                        }
                                    }
                                }
                            }
                            $.each(temp,
                            function(field, colunm) {
                                $.each(colunm,
                                function() {
                                    var group = this;
                
                                    if (group.length > 1) {
                                        var before, after, megerIndex = group[0];
                                        for (var i = 0; i < group.length; i++) {
                                            before = group[i];
                                            after = group[i + 1];
                                            if (after && (after - before) == 1) {
                                                continue;
                                            }
                                            var rowspan = before - megerIndex + 1;
                                            if (rowspan > 1) {
                                                target.datagrid('mergeCells', {
                                                    index: megerIndex,
                                                    field: field,
                                                    rowspan: rowspan
                                                });
                                            }
                                            if (after && (after - before) != 1) {
                                                megerIndex = after;
                                            }
                                        }
                                    }
                                });
                            });
                        });
                    }
                });";
            //列拖动
            JSSrt += @" $.extend($.fn.datagrid.methods, {
                columnMoving: function (jq) {
                    return jq.each(function () {
                        var target = this;
                        var cells = $(this).datagrid('getPanel').find('div.datagrid-header td[field]');
                        cells.draggable({
                            revert: true,
                            cursor: 'pointer',
                            edge: 5,
                            proxy: function (source) {
                                var p = $('<div class=""tree-node-proxy tree-dnd-no"" style="" position: absolute; border: 1px solid #999999 ""/>').appendTo('body');
                                p.html($(source).text());
                                p.hide();
                                return p;
                               },
                            onBeforeDrag: function(e)
                             {
                              e.data.startLeft = $(this).offset().left;
                              e.data.startTop = $(this).offset().top;
                             },
                            onStartDrag: function()
                             {
                                $(this).draggable('proxy').css({
                                    left: -10000,
                                    top:-10000
                                });
                             },
                            onDrag: function(e)
                            {
                                $(this).draggable('proxy').show().css({
                                    left: e.pageX + 15,
                                    top: e.pageY + 15
                                });
                              return false;
                           }
            }).droppable({
                        accept: 'td[field]',
                            onDragOver: function(e, source) {
                                $(source).draggable('proxy').removeClass('tree-dnd-no').addClass('tree-dnd-yes');
                                $(this).css('border-left', '1px solid #ff0000');
        },
                            onDragLeave: function(e, source) {
                                $(source).draggable('proxy').removeClass('tree-dnd-yes').addClass('tree-dnd-no');
                                $(this).css('border-left', 0);
        },
                            onDrop: function(e, source) {
                                $(this).css('border-left', 0);
            var fromField = $(source).attr('field');
            var toField = $(this).attr('field');
            setTimeout(function() {
                swapField(fromField, toField);
                                    $(target).datagrid();
                                    $(target).datagrid('columnMoving');
            }, 0);
        }
    });

                        // swap Field to another location
                        function swapField(from, to)
    {
        var columns = $(target).datagrid('options').columns;
        var cc = columns[0];
        _swap(from, to);
        function _swap(fromfiled, tofiled) {
            var fromtemp;
            var totemp;
            var fromindex = 0;
            var toindex = 0;
            for (var i = 0; i < cc.length; i++)
            {
                if (cc[i].field == fromfiled)
                {
                    fromindex = i;
                    fromtemp = cc[i];
                }
                if (cc[i].field == tofiled)
                {
                    toindex = i;
                    totemp = cc[i];
                }
            }
            cc.splice(fromindex, 1, totemp);
            cc.splice(toindex, 1, fromtemp);
        }
                        }
        });
                }
            });";


            JSSrt += @"function _EditDataGrid(jq, e) {

            //產Button內容
            if ($('#_tmpdgEditWinsdow').length == 0) {

                //产生控件html
                var _tmpEditFrmColHtmlStr = '';
                var Column = jq.datagrid('options').columns;
                $.each(Column[0], function (index, obj) {
                    if (obj.eM == null) { return false };
                    var _editModule = obj.eM;
                    _tmpEditFrmColHtmlStr += '<input  id=""_tmpEditFrmCol' + obj.field + '"" name=""' + obj.field + '""></p>';
                })

                //加入html
                $('body').append('<div id=""_tmpdgEditWinsdow"" style=""padding:10px""><form  novalidate=""true""  id=""_tmpdgEditFrm"" method=""post"" enctype=""multipart/form-data"">' + _tmpEditFrmColHtmlStr + '<div style=""text-align:center;""><a id=""_tmpdgEditBtnSend""><a id=""_tmpdgEditBtnExit""></div></form></div>');

                $.each(Column[0], function (index, obj) {
                    var _editModule = obj.eM;
                    if (_editModule == null) { return true };
                    switch (_editModule.type) {//如果擴充控件，抓值的地方也要新增
                        case 'datebox':
                            $('#_tmpEditFrmCol' + obj.field).datebox({
                                label: obj.title,
                                readonly: _editModule.protection,
                                required: _editModule.Required,
                                width:'100%'
                            });
                            break;
                        case 'numberbox':
                            $('#_tmpEditFrmCol' + obj.field).numberbox({
                                label: obj.title,
                                readonly: _editModule.protection,
                                required: _editModule.Required,
                                width: '100%'
                            });
                            break;
                        case 'combobox':
                            $('#_tmpEditFrmCol' + obj.field).combobox({
                                label: obj.title,
                                readonly: _editModule.protection,
                                required: _editModule.Required,
                                url: _editModule.url,
                                queryParams: { ColumnName: _editModule.Column },
                                width: '100%'
                            });
                            break;
                        default:
                            $('#_tmpEditFrmCol' + obj.field).textbox({
                                label: obj.title,
                                readonly: _editModule.protection,
                                required: _editModule.Required,
                                width: '100%'
                            });
                            break;
                    }
                })

                //Form動作按鍵
                $('#_tmpdgEditBtnSend').linkbutton({
                    iconCls: 'icon-save',
                    width: '35%'
                });
                $('#_tmpdgEditBtnSend').bind('click', function () {
                    var Url = '';
                    Url = jq.datagrid('options').ActionUrl;
                            var FrmData = {};    
                            var OldData = {};    
                            var row = jq.datagrid('getSelected');
                            var Column = jq.datagrid('options').columns;
                            $.each(Column[0], function (index, obj) {
                                if(obj.IsKey){OldData[obj.field]=row[obj.field]};
                                if (obj.eM == null) { return false };
                                var _editModule = obj.eM;
                                //取值
                                switch (_editModule.type) {
                                    case  'datebox': FrmData[obj.field] = $('#_tmpEditFrmCol' + obj.field).datebox('getText'); break;
                                    case  'numberbox':FrmData[obj.field] = $('#_tmpEditFrmCol' + obj.field).numberbox('getText'); break;
                                    case  'combobox':FrmData[obj.field] = $('#_tmpEditFrmCol' + obj.field).combobox('getText'); break;
                                    default: FrmData[obj.field] = $('#_tmpEditFrmCol' + obj.field).textbox('getText'); break;
                                 }
                            })
                            var Params = $('#_tmpdgEditFrm').form('options').queryParams;
                            var Datas = {};
                            
                            console.log(OldData);

                            Datas.OldData=OldData;
                            Datas.NewData=FrmData;
                            Datas.Act=jq.datagrid('options').ActModule;
                            Params.Datas=JSON.stringify(Datas);

                            $('#_tmpdgEditFrm').form('options').queryParams=Params;

                    
                    $('#_tmpdgEditFrm').form('submit', {
                        url: Url,
                        onSubmit: function (param) {
                            return $(this).form('enableValidation').form('validate');
                        },
                        success:function(data){
                            var d =$.parseJSON(data)
                            Msg_show('系統提示',d.Msg);
                            if(d.Result){jq.datagrid('reload'); $('#_tmpdgEditWinsdow').window('close');return;}                            
                    }
                    })
                })

                //Form離開按鍵
                $('#_tmpdgEditBtnExit').linkbutton({
                    iconCls: 'icon-exit',
                    text:'離開',
                    width: '35%'
                });
                $('#_tmpdgEditBtnExit').bind('click', function () {
                    $('#_tmpdgEditWinsdow').window('close');
                })
                
                
                //windwo参数
                var _Woptions = jq.datagrid('options').EditWindow;

                $('#_tmpdgEditWinsdow').window({
                    width: _Woptions.width,
                    height: _Woptions.height,
                    modal: true,
                    closed: true,
                });
            }

            function ReSetControl(IsAdd){
                 $.each(Column[0], function (index, obj) {
                    var _editModule = obj.eM;
                    if (_editModule == null) { return true };
                    var IsProtection = _editModule.protection;
                    if(IsAdd){IsProtection = false}else{IsProtection = _editModule.protection};
                    switch (_editModule.type) {//如果擴充控件，抓值的地方也要新增
                        case 'datebox':
                            $('#_tmpEditFrmCol' + obj.field).datebox({
                                label: obj.title,
                                readonly: IsProtection,
                                required: _editModule.Required,
                                width:'100%'
                            });
                            break;
                        case 'numberbox':
                            $('#_tmpEditFrmCol' + obj.field).numberbox({
                                label: obj.title,
                                readonly: IsProtection,
                                required: _editModule.Required,
                                width: '100%'
                            });
                            break;
                        case 'combobox':
                            $('#_tmpEditFrmCol' + obj.field).combobox({
                                label: obj.title,
                                readonly: IsProtection,
                                required: _editModule.Required,
                                url: _editModule.url,
                                queryParams: { ColumnName: _editModule.Column },
                                width: '100%'
                            });
                            break;
                        default:
                            $('#_tmpEditFrmCol' + obj.field).textbox({
                                label: obj.title,
                                readonly:IsProtection,
                                required: _editModule.Required,
                                width: '100%'
                            });
                            break;
                    }
                })
            }
          
            //DataGrid加載綁定
            jq.datagrid({
                toolbar: [{
                iconCls: 'icon-add',
                text:'新增',
                handler: function () {
                    $('#_tmpdgEditWinsdow').window({ title: '新增' });
                    $('#_tmpdgEditBtnSend').linkbutton({ text: '新增' });
                    jq.datagrid('options').ActModule = 'Add';
                    $('#_tmpdgEditFrm').form('clear');
                    ReSetControl(true);
                    $('#_tmpdgEditWinsdow').window('open');
                    }
                }, '-', {
                    iconCls: 'icon-edit',
                    text: '修改',
                    handler: function () {
                        $('#_tmpdgEditWinsdow').window({ title: '修改' });
                        $('#_tmpdgEditBtnSend').linkbutton({ text: '修改' });
                        jq.datagrid('options').ActModule = 'Update';
                        $('#_tmpdgEditFrm').form('clear');
                        var row = jq.datagrid('getSelected');
                        $('#_tmpdgEditFrm').form('load', row);
                        ReSetControl(false);
                        $('#_tmpdgEditWinsdow').window('open');
                    }
                }, '-', {
                    iconCls: 'icon-del',
                    text: '刪除',
                    handler: function () {
                        $.messager.confirm('確認刪除', '確認刪除該筆資料?', function (r) {
                            if (r) {
                                var row = jq.datagrid('getSelected');
                                //刪除事件動作

                               // var Data ={Act:'Del',OldData:JSON.stringify(row)}
                                //var Result = API(jq.datagrid('options').ActionUrl,{ Datas:JSON.stringify(Data)});

                                var Params = $('#_tmpdgEditFrm').form('options').queryParams;
                                var Datas = {};
                                var row = jq.datagrid('getSelected');
                               
                                Datas.OldData=row;
                                Datas.Act='Del';
                                Datas.NewData={};
                                Params.Datas=JSON.stringify(Datas);
                               
                                $('#_tmpdgEditFrm').form('options').queryParams=Params;
                  
                    $('#_tmpdgEditFrm').form('submit', {
                        url: jq.datagrid('options').ActionUrl,
                        onSubmit: function (param) {
                           console.log(param)
                        },
                        success:function(data){
                            var d =$.parseJSON(data)
                            Msg_show('系統提示',d.Msg);
                            if(d.Result){jq.datagrid('reload'); $('#_tmpdgEditWinsdow').window('close');return;}                            
                    }
                    })
                                

                                //jq.datagrid('reload');
                            }
                        });
                    }
                }, '-', {
                    iconCls: 'icon-Export',
                    text: '導出',
                    handler: function () { var Url = jq.datagrid(""options"").url;
                        var ExportUrl = jq.datagrid(""options"").url.split('/');
                        var Url = Url.replace(ExportUrl[ExportUrl.length - 1], 'ExportData');
                        var FileName;
                        if (jq.datagrid(""options"").ExportFileName == '') {
                            FileName = 'ExcelExport';
                        } else {
                            FileName = jq.datagrid(""options"").ExportFileName;
                        }

                        $.download(Url, {
                            SqlCmd: jq.datagrid(""options"").SqlCmdStr, //查詢語句
                            Columns: GetDataGridColumns(jq), //取得欄位名稱傳送至後台
                            FileName: FileName + '.xls'//導出檔名
                    }) }
                }, '-'],
                onDblClickRow: function (index, row) {
                    $('#_tmpdgEditWinsdow').window({ title: '修改' });
                    $('#_tmpdgEditBtnSend').linkbutton({ text: '修改' });
                    jq.datagrid('options').ActModule = 'Update';
                    $('#_tmpdgEditFrm').form('clear');
                    $('#_tmpdgEditFrm').form('load',row);
                    ReSetControl(false);
                    $('#_tmpdgEditWinsdow').window('open');
                }

            });
        }";


            JSSrt += @"$.fn.GetFormData = function () {
            var o = {};
            var a = this.serializeArray();
            $.each(a, function () {
                    console.log(a);
                if (o[this.name] !== undefined) {
                    if (!o[this.name].push) {
                        o[this.name] = [o[this.name]];
                    }
                    o[this.name].push($(this.name).textbox('getText') || '');
                } else {
                    o[this.name] = $('#'+this.name).textbox('getText') || '';
                }
            });
            return o;
        };";


            JSSrt += @"  Date.toString = function (mask)
        {
            var d = new Date();
            var zeroize = function (value, length)
            {
                if (!length) length = 2;
                value = String(value);
                for (var i = 0, zeros = ''; i < (length - value.length); i++)
                {
                    zeros += '0';
                }
                return zeros + value;
            };
 
            return mask.replace(/'[^']*'|'[^']*'|\b(?:d{1,4}|m{1,4}|yy(?:yy)?|([hHMstT])\1?|[lLZ])\b/g, function ($0)
            {
                switch ($0)
                {
                    case 'd': return d.getDate();
                    case 'dd': return zeroize(d.getDate());
                    case 'ddd': return ['Sun', 'Mon', 'Tue', 'Wed', 'Thr', 'Fri', 'Sat'][d.getDay()];
                    case 'dddd': return ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'][d.getDay()];
                    case 'M': return d.getMonth() + 1;
                    case 'MM': return zeroize(d.getMonth() + 1);
                    case 'MMM': return ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'][d.getMonth()];
                    case 'MMMM': return ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'][d.getMonth()];
                    case 'yy': return String(d.getFullYear()).substr(2);
                    case 'yyyy': return d.getFullYear();
                    case 'h': return d.getHours() % 12 || 12;
                    case 'hh': return zeroize(d.getHours() % 12 || 12);
                    case 'H': return d.getHours();
                    case 'HH': return zeroize(d.getHours());
                    case 'm': return d.getMinutes();
                    case 'mm': return zeroize(d.getMinutes());
                    case 's': return d.getSeconds();
                    case 'ss': return zeroize(d.getSeconds());
                    case 'l': return zeroize(d.getMilliseconds(), 3);
                    case 'L': var m = d.getMilliseconds();
                        if (m > 99) m = Math.round(m / 10);
                        return zeroize(m);
                    case 'tt': return d.getHours() < 12 ? 'am' : 'pm';
                    case 'TT': return d.getHours() < 12 ? 'AM' : 'PM';
                    case 'Z': return d.toUTCString().match(/[A-Z]+$/);
                        // Return quoted strings with the surrounding quotes removed
                    default: return $0.substr(1, $0.length - 2);
                }
            });
        };";

            JSSrt += @" function pagerFilter(data){
                                       if ($.isArray(data)){    // is array
                                           data = {
                                               total: data.length,
                                               rows: data
                                           }
                                       }
                                       var target = this;
                                       var dg = $(target);
                                       var state = dg.data('datagrid');
                                       var opts = dg.datagrid('options');
                                       if (!state.allRows){
                                           state.allRows = (data.rows);
                                       }
                                       if (!opts.remoteSort && opts.sortName){
                                           var names = opts.sortName.split(',');
                                           var orders = opts.sortOrder.split(',');
                                           state.allRows.sort(function(r1,r2){
                                               var r = 0;
                                               for(var i=0; i<names.length; i++){
                                                   var sn = names[i];
                                                   var so = orders[i];
                                                   var col = $(target).datagrid('getColumnOption', sn);
                                                   var sortFunc = col.sorter || function(a,b){
                                                       return a==b ? 0 : (a>b?1:-1);
                                                   };
                                                   r = sortFunc(r1[sn], r2[sn]) * (so=='asc'?1:-1);
                                                   if (r != 0){
                                                       return r;
                                                   }
                                               }
                                               return r;
                                           });
                                       }
                                       var start = (opts.pageNumber-1)*parseInt(opts.pageSize);
                                       var end = start + parseInt(opts.pageSize);
                                       data.rows = state.allRows.slice(start, end);
                                       return data;
                                   }
                        
                                   var loadDataMethod = $.fn.datagrid.methods.loadData;
                                   var deleteRowMethod = $.fn.datagrid.methods.deleteRow;

                                   $.extend($.fn.datagrid.methods, {
                                       clientPaging: function(jq){
                                           return jq.each(function(){
                                               var dg = $(this);
                                               var state = dg.data('datagrid');
                                               var opts = state.options;
                                               opts.loadFilter = pagerFilter;
                                               var onBeforeLoad = opts.onBeforeLoad;
                                               opts.onBeforeLoad = function(param){
                                                   state.allRows = null;
                                                   return onBeforeLoad.call(this, param);
                                               }
                                               var pager = dg.datagrid('getPager');
                                               pager.pagination({
                                                   onSelectPage:function(pageNum, pageSize){
                                                       opts.pageNumber = pageNum;
                                                       opts.pageSize = pageSize;
                                                       pager.pagination('refresh',{
                                                           pageNumber:pageNum,
                                                           pageSize:pageSize
                                                       });
                                                       dg.datagrid('loadData',state.allRows);
                                                   }
                                               });
                                               $(this).datagrid('loadData', state.data);
                                               if (opts.url){
                                                   $(this).datagrid('reload');
                                               }
                                           });
                                       },
                                       loadData: function(jq, data){
                                           jq.each(function(){
                                               $(this).data('datagrid').allRows = null;
                                           });
                                           return loadDataMethod.call($.fn.datagrid.methods, jq, data);
                                       },
                                       deleteRow: function(jq, index){
                                           return jq.each(function(){
                                               var row = $(this).datagrid('getRows')[index];
                                               deleteRowMethod.call($.fn.datagrid.methods, $(this), index);
                                               var state = $(this).data('datagrid');
                                               if (state.options.loadFilter == pagerFilter){
                                                   for(var i=0; i<state.allRows.length; i++){
                                                       if (state.allRows[i] == row){
                                                           state.allRows.splice(i,1);
                                                           break;
                                                       }
                                                   }
                                                   $(this).datagrid('loadData', state.allRows);
                                               }
                                           });
                                       },
                                       getAllRows: function(jq){
                                           return jq.data('datagrid').allRows;
                                       }
                                   })";


            #endregion

            return JSSrt;
        }

    }
}