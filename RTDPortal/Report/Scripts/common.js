/*======================================================================================================*/
/*  Date             Version         Author                        Desc                                 */
/*=======            =====           ========                      =====================================*/
/* 2020/11/7           1                lky                         將一些html經常要用到的js代碼放在這兒*/
/*======================================================================================================*/
//此處可以放一下比較通用的js代碼
function myformatter(date) {
    var y = date.getFullYear();
    var m = date.getMonth() + 1;
    var d = date.getDate();
    var time = date.getHours() + ":" + date.getMinutes() + ":" + date.getSeconds();
    return y + '-' + (m < 10 ? ('0' + m) : m) + '-' + (d < 10 ? ('0' + d) : d) + " " + time;
}
function myparser(s) {
    if (!s) return new Date();
    var ss = (s.split('-'));
    var y = parseInt(ss[0], 10);
    var m = parseInt(ss[1], 10);
    var d = parseInt(ss[2], 10);
    if (!isNaN(y) && !isNaN(m) && !isNaN(d)) {
        //return new Date(y, m - 1, d);
        return new Date(s);
    } else {
        return new Date();
    }
}