using System.Web;
using System.Web.Optimization;
using Report.Models.CommonModel;
using Newtonsoft.Json;
using System;
namespace Report
{
    public class Public
    {
        public static bool DserializeObject<T>(string req, out string msg, out T obj)
        {
            //初始化
            msg = string.Empty;
            obj = default(T);

            try
            {
                if (string.IsNullOrEmpty(req))
                {
                    msg = "没有数据!";
                    return false;
                }
                obj = JsonConvert.DeserializeObject<T>(req);
                if (obj == null)
                {
                    msg = "请求数据转化对象为空!";
                    return false;
                }
            }
            catch (Exception ex)
            {
                msg = ex.Message;
                return false;
            }
            return true;
        }
        public static ApiResult CallAPIServicet<T>(string strHostName, string strPort, string strInterface, string strType, T t, out string strErrorMsg)
        {
            var ar = new ApiResult();
            strErrorMsg = string.Empty;
            try
            {
                var c = new APIClient.Client();
                c.Url = string.Format("http://" + strHostName + ":" + strPort + "/api/{0}", strInterface);
                c.Prams.Add("From", strType);
                c.Prams.Add("Message", strInterface);
                c.Prams.Add("DateTime", DateTime.Now.ToString("yyyy/mm/dd hh:mm:ss"));
                c.Prams.Add("Content", JsonConvert.SerializeObject(t));
                c.Post();
                ar = JsonConvert.DeserializeObject<ApiResult>(c.Result);
            }
            catch (Exception ex)
            {
                strErrorMsg = ex.Message;
                ar = new ApiResult("0001", strErrorMsg, null);
            }
            return ar;
        }
        public static ApiResultInPlan CallAPIServicetInplan<T>(string strHostName, string strPort, string strInterface, string strType, T t, out string strErrorMsg)
        {
            var ar = new ApiResultInPlan();
            strErrorMsg = string.Empty;
            try
            {
                var c = new APIClient.Client();
                c.Url = string.Format("http://" + strHostName + ":" + strPort + "/api/{0}", strInterface);
                c.Prams.Add("From", strType);
                c.Prams.Add("Message", strInterface);
                c.Prams.Add("DateTime", DateTime.Now.ToString("yyyy/mm/dd hh:mm:ss"));
                c.Prams.Add("Content", JsonConvert.SerializeObject(t));
                c.Post();
                ar = JsonConvert.DeserializeObject<ApiResultInPlan>(c.Result);
            }
            catch (Exception ex)
            {
                strErrorMsg = ex.Message;
                ar = new ApiResultInPlan("0001", strErrorMsg, null);
            }
            return ar;
        }
    }
}
