using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.Base.FlexField.ValueSet;
using UFIDA.U9.CBO.SCM.Customer;
using UFSoft.UBF.Business;
using UFSoft.UBF.PL;
using UFSoft.UBF.Util.DataAccess;
using UFSoft.UBF.Util.Log;


namespace UFIDA.U9.Cust.HanYu.HanYuBP.InterfaceLogBP
{
    /// <summary>
    /// 
    /// </summary>
    public class Tools
    {
        #region 接口地址

        /// <summary>
        /// 接口地址
        /// </summary>
        /// <returns></returns>
        public static string GetUrl(string OAUrl)
        {
            string OA = System.Configuration.ConfigurationManager.AppSettings[OAUrl];
            if (string.IsNullOrEmpty(OA))
            {
                OA = "http://10.1.69.225:9997";
            }
            ///fld/plm_u9/doc/bom/update
            return OA;
        }

        /// <summary>
        /// 获取OAURL
        /// </summary>
        /// <param name="VSDCode"></param>
        /// <param name="DocTypeCode"></param>
        /// <returns></returns>
        public static string GetDefineValueUrl(string VSDCode, string DocTypeCode)
        {
            string result = System.Configuration.ConfigurationManager.AppSettings["OAUrl"];
            DefineValue dv = DefineValue.Finder.Find("ValueSetDef.Code = @VSDCode and Code = @Code",
                                                new OqlParam("VSDCode", VSDCode), new OqlParam("Code", DocTypeCode));
            if (dv != null)
            {
                result = dv.Description;
            }
            else
            {
                if (dv == null && VSDCode.Equals("OAURLSM"))
                    throw new Exception("没有配置值集:" + DocTypeCode + "OAURLSM,请先维护！");
                if (dv == null || string.IsNullOrWhiteSpace(dv.Code))
                    throw new Exception("没有配置值集:" + DocTypeCode + "OAURLSM,请先维护！");

                if (dv != null && string.IsNullOrEmpty(dv.Name))
                {
                    throw new Exception("没有配置值集:" + VSDCode + "编码：" + DocTypeCode + "的名称！请维护。");
                }
            }
            return result;
        }


        /// <summary>
        /// 获取OAURL
        /// </summary>
        /// <param name="VSDCode"></param>
        /// <param name="DocTypeCode"></param>
        /// <returns></returns>
        public static DefineValue GetDefineValueUrls(string VSDCode, string DocTypeCode)
        {

            DefineValue dv = DefineValue.Finder.Find("ValueSetDef.Code = @VSDCode and Code = @Code",
                                                new OqlParam("VSDCode", VSDCode), new OqlParam("Code", DocTypeCode));
            if (dv != null)
            {
                if (string.IsNullOrEmpty(dv.Name))
                {
                    throw new Exception("没有配置值集:" + VSDCode + "编码：" + DocTypeCode + "的名称！请维护。");
                }
                if (string.IsNullOrEmpty(dv.Description))
                {
                    throw new Exception("没有配置值集:" + VSDCode + "编码：" + DocTypeCode + "的名称！请维护。");
                }
            }
            else
            {
                if (dv == null && VSDCode.Equals("OAURLSM"))
                    throw new Exception("没有配置值集:" + DocTypeCode + "OAURLSM,请先维护！");
                if (dv == null || string.IsNullOrWhiteSpace(dv.Code))
                    throw new Exception("没有配置值集:" + DocTypeCode + "OAURLSM,请先维护！");

            }
            return dv;
        }

        /// <summary>
        /// 获取用户账号
        /// </summary>
        /// <param name="EValue"></param>
        /// <returns></returns>
        public static string GetUserCode(string EValue)
        {

            string r = "admin";
            try
            {
                DataSet ds1 = new DataSet();
                string sql = string.Format(@"SELECT [dbo].[Cust_F_GetUserCode]('{0}') AS Name", EValue);
                DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                if (ds1 != null && ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
                {
                    r = ds1.Tables[0].Rows[0]["Name"].ToString();
                    DataRow row1 = ds1.Tables[0].Rows[0];
                }
            }
            catch (Exception e)
            {
            }
            return r;
        }


        /// <summary>
        /// 接口地址
        /// </summary>
        /// <returns></returns>
        public static string GetOAUrl()
        {
            string OA = System.Configuration.ConfigurationManager.AppSettings["OAUrl"];
            if (string.IsNullOrEmpty(OA))
            {
                OA = "http://192.168.0.23:9999";
            }
            return OA;
        }

        /// <summary>
        /// 接口地址
        /// </summary>
        /// <returns></returns>
        public static string GetERPOAUrl()
        {
            string OA = System.Configuration.ConfigurationManager.AppSettings["ERPOAUrl"];
            if (string.IsNullOrEmpty(OA))
            {
                OA = "http://10.1.13.240:9998";
            }
            return OA;
        }
        /// <summary>
        /// 使用Post方式
        /// </summary>
        /// <param name="posturl">请求Url</param>
        /// <param name="postData">请求主体</param>
        /// <returns></returns>
        public static string HttpPost(string posturl, string postData)
        {
            // posturl = System.Configuration.ConfigurationManager.AppSettings["WebConn"];
            Stream outstream = null;
            Stream instream = null;
            StreamReader sr = null;
            HttpWebResponse response = null;
            HttpWebRequest request = null;
            Encoding encoding = Encoding.UTF8;
            byte[] data = encoding.GetBytes(postData);
            // 准备请求...
            try
            {
                // 设置参数
                request = WebRequest.Create(posturl) as HttpWebRequest;
                CookieContainer cookieContainer = new CookieContainer();
                request.CookieContainer = cookieContainer;
                request.AllowAutoRedirect = true;
                request.Method = "POST";
                request.ContentType = "application/json; utf-8";
                //request.ContentType = "application/x-www-form-urlencoded";
                request.UserAgent = @"Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; SV1; .NET CLR 1.1.4322; .NET CLR 2.0.50727)";
                request.KeepAlive = false;
                request.ContentLength = data.Length;
                outstream = request.GetRequestStream();
                outstream.Write(data, 0, data.Length);
                outstream.Close();
                //发送请求并获取相应回应数据
                // response = request.GetResponse() as HttpWebResponse;
                try
                {
                    response = request.GetResponse() as HttpWebResponse;
                }
                catch (WebException ex)
                {
                    response = ex.Response as HttpWebResponse;
                }
                //直到request.GetResponse()程序才开始向目标网页发送Post请求
                instream = response.GetResponseStream();
                sr = new StreamReader(instream, encoding);
                //返回结果网页（html）代码
                string content = sr.ReadToEnd();
                string err = string.Empty;

                return content;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("OA接口请求抛错: 【{0}】,出错位置: 【{1}】", ex.Message, ex.StackTrace));
                //string err = ex.Message;
                //return string.Empty;
            }
        }
        ///<summary>
        /// sign用MD5加密
        ///</summary>
        ///<param name="str">要加密的字符串</param>
        ///<param name="charset">编码方式</param>
        ///<returns>密文</returns>
        public static string Getmd5Encrypt(Object data, string apiName, long timestamp)
        {
            string secret = "2fbca36490a148aea7a71943c842156e";
            string sign = secret + Newtonsoft.Json.JsonConvert.SerializeObject(data) + apiName + timestamp + secret;
            byte[] buffer = Encoding.UTF8.GetBytes(sign);
            try
            {
                System.Security.Cryptography.MD5CryptoServiceProvider check;
                check = new System.Security.Cryptography.MD5CryptoServiceProvider();
                byte[] somme = check.ComputeHash(buffer);
                string ret = "";
                foreach (byte a in somme)
                {
                    if (a < 16)
                        ret += "0" + a.ToString("X");
                    else
                        ret += a.ToString("X");
                }
                return ret.ToLower();
            }
            catch (Exception ex)
            {
                //Tools.SetLog("sign用MD5加密请求错误：" + ex.Message, data.GetType().FullName);
                return null;
                throw;
            }
        }

        public static bool GetDocType(string VSDCode, string DocTypeCode)
        {
            bool result = false;

            DefineValue dv = DefineValue.Finder.Find("ValueSetDef.Code = @VSDCode and Code = @Code",
                                                new OqlParam("VSDCode", VSDCode), new OqlParam("Code", DocTypeCode));
            if (dv != null)
            {
                result = true;
            }
            return result;
        }


        /// <summary>
        /// GetQueueName
        /// </summary>
        /// <param name="sDCode"></param>
        /// <param name="sValue"></param>
        /// <returns></returns>
        public static string GetQueueName(string sDCode)
        {
            string result = "";
            string strSql = string.Format("SELECT Top 1 QueueName FROM [dbo].[Cust_Interface_Send] WHERE QueueName='{0}'", sDCode);
            object obj = new object();
            DataAccessor.RunSQL(DataAccessor.GetConn(), strSql, null, out obj);
            if (obj != null)
            {
                result = Tools.uStr(obj);
            }
            return result;
        }
        ///<summary>
        /// sign用MD5加密
        ///</summary> 
        ///<returns>密文</returns>
        public static string Getmd5Encrypt(Object data)
        {
            string sign = Newtonsoft.Json.JsonConvert.SerializeObject(data);
            byte[] buffer = Encoding.UTF8.GetBytes(sign);
            try
            {
                System.Security.Cryptography.MD5CryptoServiceProvider check;
                check = new System.Security.Cryptography.MD5CryptoServiceProvider();
                byte[] somme = check.ComputeHash(buffer);
                string ret = "";
                foreach (byte a in somme)
                {
                    if (a < 16)
                        ret += "0" + a.ToString("X");
                    else
                        ret += a.ToString("X");
                }
                return ret.ToLower();
            }
            catch (Exception ex)
            {
                //Tools.SetLog("sign用MD5加密请求错误：" + ex.Message, data.GetType().FullName);
                return "";
                throw;
            }
        }

        /// <summary>
        /// 使用Post方式
        /// </summary>
        /// <param name="SrcSystem">来源系统</param>
        /// <param name="TargetSystem">目标系统</param>
        /// <param name="QueueName">队列名称</param>
        /// <param name="InterfaceCode">接口编码</param>
        /// <param name="InterfaceName">接口名称</param>
        /// <param name="InterfaceUrl">接口URL</param>
        /// <param name="InterfaceDesc">接口描述</param> 
        /// <param name="DataJson">接口JSON数据串</param>
        /// <param name="IsSend">是否已发送</param>
        /// <param name="SendTime">发送时间</param>
        /// <param name="SendCount">发送次数</param>
        /// <param name="SuccessMsg">发送结果</param>
        /// <param name="FailMsg">失败原因</param>
        /// <returns></returns>
        public static string HttpPostU9(string SrcSystem, string TargetSystem, string QueueName, string InterfaceCode, string InterfaceName, string InterfaceUrl, string InterfaceDesc, string DataJson
            , string IsSend, string SendTime, int SendCount, string SuccessMsg, string FailMsg)
        {
            Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "InterfaceSend");
            String LogModuleNM = "UFIDA.U9.Cust.HanYu.InterfaceSV.IInterfaceSend";
            UFSoft.UBF.Util.Log.ILogger logger = UFSoft.UBF.Util.Log.LoggerManager.GetLogger(LogModuleNM);

            // 准备请求...
            try
            {
                IDictionary<string, object> Body = new Dictionary<string, object>();
                IDictionary<string, object> Context = new Dictionary<string, object>();
                //语言
                Context.Add("CultureName", "zh-CN");
                //企业编号
                Context.Add("EntCode", UFSoft.UBF.Util.Context.PlatformContext.Current.EnterpriseID);
                //组织编号
                Context.Add("OrgCode", UFSoft.UBF.Util.Context.PlatformContext.Current.OrgCode);
                //U9用户Code
                Context.Add("UserCode", UFSoft.UBF.Util.Context.PlatformContext.Current.UserCode);

                Body.Add("context", Context);

                //来源系统
                Body.Add("srcSystem", SrcSystem);
                // 目标系统
                Body.Add("targetSystem", TargetSystem);
                // 队列名称
                Body.Add("queueName", QueueName);
                // 接口编码
                Body.Add("interfaceCode", InterfaceCode);
                // 接口名称
                Body.Add("interfaceName", InterfaceName);
                // 接口URL
                Body.Add("interfaceUrl", InterfaceUrl);
                // 接口描述
                Body.Add("interfaceDesc", InterfaceDesc);
                // 接口JSON数据串
                Body.Add("dataJson", DataJson);
                // 是否已发送
                Body.Add("isSend", IsSend);
                // 发送时间
                Body.Add("sendTime", SendTime);
                // 发送次数
                Body.Add("sendCount", SendCount);
                // 发送结果
                Body.Add("successMsg", SuccessMsg);
                // 失败原因
                Body.Add("failMsg", FailMsg);

                string postData = JsonConvert.SerializeObject(Body);
                string posturl = Tools.ReplaceUrl(DV.Description); 
                //"http://localhost:667/U9/RestServices/UFIDA.U9.Cust.HanYu.InterfaceSV.IInterfaceSend.svc/Do";

                logger.Error("接口请求Urls:" + posturl);
                logger.Error("接口请求Data:" + postData);


                System.Net.HttpWebRequest request;
                request = (HttpWebRequest)WebRequest.Create(posturl);
                request.Method = "POST";
                request.ContentType = "application/json; charset=utf-8";
                request.Timeout = 500;
                //lineDTOs参数类型为DTO的集合对象。故拼接Json时需要[]，多条数据就是多个{};如果lineDTOs在UBF定义的类型是DTO对象，拼接Json时类似context的DTO拼接方法；如果lineDTOs在UBF定义的是一个常用类型（如字符串、整数）等，拼接时作为服务的直接参数（示例：\"lineDTOs\":\" 这里是传入的参数值，字符串或整数类型的值\"）

                //context 是UBF自动生成的，类型为DTO类型，拼接成JSON


                string data = " ";//（服务的直接参数首字母小写（直接参数是指UBF新建服务的时候定义的参数名称，context为UBF默认生成参数名称，类型是DTO））
                byte[] param;
                param = System.Text.Encoding.UTF8.GetBytes(postData);
                request.ContentLength = param.Length;
                System.IO.Stream writer = request.GetRequestStream();
                writer.Write(param, 0, param.Length);
                writer.Close();
                System.Net.HttpWebResponse response;


                //Uri target = new Uri("http://payroll");

                //string responseContent;
                //HttpWebRequest request = (HttpWebRequest)WebRequest.Create(target);

                //request.CookieContainer = new CookieContainer();
                //request.CookieContainer.Add(new Cookie("AspxAutoDetectCookieSupport", "1") { Domain = target.Host });

                //using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                //{
                //    using (Stream responseStream = response.GetResponseStream())
                //    {
                //        using (StreamReader sr = new StreamReader(responseStream))
                //            responseContent = sr.ReadToEnd();
                //    }
                //}

                response = (System.Net.HttpWebResponse)request.GetResponse();
                try
                {
                }
                catch (WebException ex)
                {
                    //response = (HttpWebResponse)ex.Response;
                }

                //System.IO.StreamReader myreader = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                //string responseText = myreader.ReadToEnd();
                //myreader.Close();

                return data;
            }
            catch (Exception ex)
            {
                //throw new Exception(string.Format("OA接口请求抛错【{0}】", ex.Message));
                //string err = ex.Message;
                //return string.Empty;
                logger.Error("接口请求Message:" + ex.Message);
                return ex.Message;
            }
        }

        /// <summary>
        /// 转换地址
        /// </summary>
        /// <param name="Meaning"></param>
        /// <returns></returns>
        public static string ReplaceUrl(string Meaning)
        {
            if (!string.IsNullOrWhiteSpace(Meaning))
            {
                string plm = System.Configuration.ConfigurationManager.AppSettings["plm"];
                if (string.IsNullOrEmpty(plm))
                {
                    plm = "https://wec.idearhanyu.com/plm";
                }
                Meaning = Meaning.Replace("[plm]", plm);
                string erpMq = System.Configuration.ConfigurationManager.AppSettings["erpMq"];
                if (string.IsNullOrEmpty(erpMq))
                {
                    erpMq = "https://wec.idearhanyu.com/erpMq";
                }
                Meaning = Meaning.Replace("[erpMq]", erpMq);
                string erpApi = System.Configuration.ConfigurationManager.AppSettings["erpApi"];
                if (string.IsNullOrEmpty(erpApi))
                {
                    erpApi = "https://wec.idearhanyu.com/erpApi";
                }
                Meaning = Meaning.Replace("[erpApi]", erpApi);
                string doc = System.Configuration.ConfigurationManager.AppSettings["doc"];
                if (string.IsNullOrEmpty(doc))
                {
                    doc = "https://wec.idearhanyu.com/doc";
                }
                Meaning = Meaning.Replace("[doc]", doc);
                string U9Url = System.Configuration.ConfigurationManager.AppSettings["U9Url"];
                if (string.IsNullOrEmpty(U9Url))
                {
                    U9Url = "https://erp.idearhanyu.com:668";
                }
                Meaning = Meaning.Replace("[U9Url]", U9Url);
            }
            return Meaning;
        }
        #endregion 接口地址

        #region C#封装的方法
        /// <summary>
        /// 发送请求
        /// </summary>
        /// <returns></returns>
        public static string GetWebRequest(string url, CookieContainer cookie, string jsonData)
        {
            try
            {
                HttpWebRequest webRequest = (HttpWebRequest)HttpWebRequest.Create(url);
                webRequest.Method = "POST";
                webRequest.Timeout = 100000;
                webRequest.ContentType = "application/json;charset=utf-8";
                webRequest.CookieContainer = cookie;
                byte[] dataEncode = Encoding.UTF8.GetBytes(jsonData);
                Stream requestStream = webRequest.GetRequestStream();
                requestStream.Write(dataEncode, 0, dataEncode.Length);
                requestStream.Close();
                HttpWebResponse rsp = (HttpWebResponse)webRequest.GetResponse();
                Encoding encoding = Encoding.GetEncoding(rsp.CharacterSet);
                Stream stream = null;
                stream = rsp.GetResponseStream();
                StreamReader streamReader = new StreamReader(rsp.GetResponseStream(), encoding);
                string responseContent = streamReader.ReadToEnd();
                if (streamReader != null)
                    streamReader.Close();
                if (stream != null)
                    stream.Close();
                if (rsp != null)
                    rsp.Close();
                return responseContent;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("OA接口请求抛错【{0}】", ex.Message));
            }
        }

        ///<summary>
        /// 字符串MD5加密
        ///</summary>
        ///<param name="str">要加密的字符串</param>
        ///<param name="charset">编码方式</param>
        ///<returns>密文</returns>
        public string MD5(string str, string charset)
        {
            byte[] buffer = System.Text.Encoding.GetEncoding(charset).GetBytes(str);
            try
            {
                System.Security.Cryptography.MD5CryptoServiceProvider check;
                check = new System.Security.Cryptography.MD5CryptoServiceProvider();
                byte[] somme = check.ComputeHash(buffer);
                string ret = "";
                foreach (byte a in somme)
                {
                    if (a < 16)
                        ret += "0" + a.ToString("X");
                    else
                        ret += a.ToString("X");
                }
                return ret.ToLower();
            }
            catch
            {
                throw;
            }
        }
        /// <summary>
        /// base64编码
        /// </summary>
        /// <param name="str">内容</param>
        /// <param name="charset">编码方式</param>
        /// <returns></returns>
        public string base64(String str, String charset)
        {
            return Convert.ToBase64String(System.Text.Encoding.GetEncoding(charset).GetBytes(str));
        }
        /// <summary>
        /// Post方式提交数据，返回网页的源代码
        /// </summary>
        /// <param name="url">发送请求的 URL</param>
        /// <param name="postData">请求报文参数</param>
        /// <returns>远程资源的响应结果</returns>
        public static string SendPost(string url, string postData)
        {
            //postData = string.Empty;
            string result = "";
            byte[] byteData = Encoding.GetEncoding("UTF-8").GetBytes(postData.ToString());
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.ContentType = "application/x-www-form-urlencoded";
                request.Referer = url;
                request.Accept = "*/*";
                request.Timeout = 30 * 1000;
                request.UserAgent = "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.1; SV1; .NET CLR 2.0.50727; .NET CLR 3.0.04506.648; .NET CLR 3.0.4506.2152; .NET CLR 3.5.30729)";
                request.Method = "POST";
                request.ContentLength = byteData.Length;
                Stream stream = request.GetRequestStream();
                stream.Write(byteData, 0, byteData.Length);
                stream.Flush();
                stream.Close();
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                Stream backStream = response.GetResponseStream();
                StreamReader sr = new StreamReader(backStream, Encoding.GetEncoding("UTF-8"));
                result = sr.ReadToEnd();
                sr.Close();
                backStream.Close();
                response.Close();
                request.Abort();
            }
            catch (Exception ex)
            {
                result = ex.ToString();
                throw new Exception(result);
            }
            return result;
        }
        #endregion C#封装的方法

        #region 接口地址 
        /// <summary>
        /// 接口地址
        /// </summary>
        /// <returns></returns>
        public static string[] getU9MMSURLANDCode(string ZJCode, string Code)
        {
            string[] ret = new string[2];

            DefineValue dv = DefineValue.Finder.Find("ValueSetDef.Code = @ZJCode and Code = @Code",
                                                new OqlParam("ZJCode", ZJCode),
                                                new OqlParam("Code", Code)
                                                );
            if (dv == null && Code.Equals("OAURLSM"))
                throw new Exception("没有配置值集编码:[" + ZJCode + "], 值集值定义编码:[" + Code + "],请先维护！");
            if (dv == null || string.IsNullOrWhiteSpace(dv.Code))
                throw new Exception("没有配置值集编码:[" + ZJCode + "], 值集值定义编码:[" + Code + "],请先维护！");

            ret[0] = dv.Code;
            if (dv != null && string.IsNullOrEmpty(dv.Name))
            {
                throw new Exception("没有配置值集:" + ZJCode + ",值集值定义编码：" + Code + "的名称！请维护。");
            }
            ret[1] = dv.Name;
            return ret;
        }

        #endregion 接口地址

        #region 日志 
        /// <summary>
        /// 日志信息
        /// </summary>
        /// <param name="Push"></param>
        /// <param name="OrgCode"></param>
        /// <param name="Url"></param>
        /// <param name="FunNo"></param>
        /// <param name="User"></param>
        /// <param name="Data"></param>
        /// <param name="SrcID"></param>
        /// <param name="Status"></param>
        /// <param name="Msg"></param>
        /// <param name="StackTrace"></param>
        /// <param name="ResultDoc"></param>
        /// <param name="DocNo"></param>
        /// <param name="DocID"></param>
        public static void InsertU9Log(DateTime oldTime, string OrgCode, string Url, string FunNo, string User, string Data, string SrcID, int Status, string Msg, string StackTrace, string ResultDoc, string DocNo, string DocID)
        {
            //将信息写入日志中   
            //try
            //{
            //    DataParamList list = new DataParamList();
            //    list.Add(DataParamFactory.CreateInput("Push", "推送"));   //推送
            //    list.Add(DataParamFactory.CreateInput("OrgCode", OrgCode)); //U9组织编号
            //    list.Add(DataParamFactory.CreateInput("Url", Url)); //Url
            //    list.Add(DataParamFactory.CreateInput("FunNo", FunNo)); //FunNo
            //    list.Add(DataParamFactory.CreateInput("User", User)); //User
            //    list.Add(DataParamFactory.CreateInput("Data", Data)); //Data
            //    list.Add(DataParamFactory.CreateInput("SrcID", SrcID)); //SrcID
            //    list.Add(DataParamFactory.CreateInput("Status", CHelper.ConvertToStr(Status))); //Status
            //    list.Add(DataParamFactory.CreateInput("Msg", Msg)); //Msg
            //    list.Add(DataParamFactory.CreateInput("StackTrace", StackTrace)); //StackTrace
            //    list.Add(DataParamFactory.CreateInput("ResultDoc", ResultDoc)); //ResultDoc
            //    list.Add(DataParamFactory.CreateInput("DocNo", DocNo)); //DocNo
            //    list.Add(DataParamFactory.CreateInput("DocID", DocID)); //DocID

            //    DataAccessor.RunSP(DataAccessor.GetConn(), "PR_Cust_APIPack", list);
            //}
            //catch (Exception ex)
            //{
            //    SetLog("U9服务接囗功能点错误: \r\n" + ex.Message + "\r\n 出错位置:" + ex.StackTrace, "Tools");
            //}

            try
            {
                //StringBuilder stry = new StringBuilder();
                //stry.Append("INSERT INTO [dbo].[Inter_APIPack]([CreatedOn],[Push],[OrgCode],[Url],[FunNo],[User]," +
                //            "[Data],[SrcID],[Status],[Msg],[StackTrace],[ResultDoc],[DocNo],[DocID]) VALUES " +
                //            "(getdate(),'推送','" + OrgCode + "','" + Url + "','" + FunNo + "','" + User + "','" +
                //            Data + "','" + SrcID + "','" + Status + "','" + Msg + "','" + StackTrace + "','" +
                //            ResultDoc + "','" + DocNo + "','" + DocID + "')");


                //SetLog("U9服务接囗功能点SQL: \r\n" + stry.ToString(), "Tools");
                //UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), stry.ToString(), null);

                //StringBuilder stry = new StringBuilder();


                //stry.Append(string.Format("INSERT INTO [dbo].[Inter_APIPack]([CreatedOn],[Push],[OrgCode],[Url],[FunNo],[User],[Data],[SrcID],[Status],[Msg],[StackTrace],[ResultDoc],[DocNo],[DocID]) VALUES "));
                //stry.Append(string.Format("(getdate(),'{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')"
                //    , "推送", OrgCode, Transferred(Url), Transferred(FunNo), Transferred(User), Transferred(Data), Transferred(SrcID), Status,
                //    Transferred(Msg), Transferred(StackTrace), Transferred(ResultDoc), Transferred(DocNo), Transferred(DocID)));



                WriteLogs(oldTime, "推送日志", FunNo, Url, Data, StackTrace, ResultDoc);
            }
            catch (Exception ex)
            {
                SetLog("U9服务接囗功能点错误: \r\n" + ex.Message + "\r\n 出错位置:" + ex.StackTrace, "Tools");
            }
        }



        public static string GetDefineValueName(string sDCode, string sValue)
        {
            string result = "";
            string strSql = string.Format("SELECT [dbo].[Cust_GetDefineValueName]('{0}', '{1}')", sDCode, sValue);
            object obj = new object();
            DataAccessor.RunSQL(DataAccessor.GetConn(), strSql, null, out obj);
            if (obj != null)
            {
                result = Tools.uStr(obj);
            }
            return result;
        }

        /// <summary>
        /// 日志部分
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="type"></param>
        /// <param name="content"></param>
        public static void WriteLogs(DateTime oldTime, string fileName, string type, string Url, string content, string StackTrace, string result)
        {
            string SrcPath = AppDomain.CurrentDomain.BaseDirectory;
            if (!string.IsNullOrEmpty(SrcPath))
            {
                SrcPath = AppDomain.CurrentDomain.BaseDirectory + "log\\" + fileName;
                if (!Directory.Exists(SrcPath))
                {
                    Directory.CreateDirectory(SrcPath);
                }
                //path = path + "\\" + DateTime.Now.ToString("yyyyMMdd");
                //if (!Directory.Exists(path))
                //{
                //    Directory.CreateDirectory(path);
                //}
                //string path = SrcPath + "\\" + type + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                string path = SrcPath + "\\" + type + DateTime.Now.ToString("yyyyMMdd") + ".txt";

                long lSize = 0;
                int i = 0;
                do
                {
                    if (i > 0)
                    {
                        path = SrcPath + "\\" + type + DateTime.Now.ToString("yyyyMMdd") + i.ToString() + ".txt";
                    }
                    if (!File.Exists(path))
                    {
                        FileStream fs = File.Create(path);
                        fs.Close();
                    }

                    lSize = new FileInfo(path).Length;
                    i = i + 1;

                } while (lSize >= 10485760M);



                if (File.Exists(path))
                {
                    try
                    {

                        StringBuilder sw = new StringBuilder();
                        sw.AppendLine("--------------------------开始：" + oldTime.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------" + "\r\n");
                        sw.AppendLine("推送服务:" + type + "\r\n");

                        IDictionary<string, object> Context = new Dictionary<string, object>();
                        //语言
                        Context.Add("CultureName", "zh-CN");
                        //企业编号
                        Context.Add("EntCode", UFSoft.UBF.Util.Context.PlatformContext.Current.EnterpriseID);
                        //组织编号
                        Context.Add("OrgCode", UFSoft.UBF.Util.Context.PlatformContext.Current.OrgCode);
                        //U9用户Code
                        Context.Add("UserCode", UFSoft.UBF.Util.Context.PlatformContext.Current.UserCode);

                        string context = JsonConvert.SerializeObject(Context);
                        sw.AppendLine("推送context:" + ConvertJsonString(context));
                        sw.AppendLine("推送 Url:" + Url + "\r\n");
                        TimeSpan ts = DateTime.Now.Subtract(oldTime);
                        sw.AppendLine("推送耗时:" + ts.TotalSeconds.ToString() + "秒");
                        sw.AppendLine("推送JOSN:" + ConvertJsonString(content) + "\r\n");
                        sw.AppendLine("出错位置:" + StackTrace + "\r\n");
                        sw.AppendLine("返回结果:" + ConvertJsonString(result) + "\r\n");
                        sw.AppendLine("--------------------------结束：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------" + "\r\n");


                        WriteLog(path, sw.ToString());
                        sw.Clear();
                         
                    }
                    catch (IOException e)
                    { 
                    }
                }
            }
        }


        static int LogCount = 1000;
        static int SumLogCount = 0;
        static int WritedCount = 0;
        static int FailedCount = 0;
        //读写锁，当资源处于写入模式时，其他线程写入需要等待本次写入结束之后才能继续写入
        static System.Threading.ReaderWriterLockSlim LogWriteLock = new System.Threading.ReaderWriterLockSlim();
        static void WriteLog(string logFilePath, string logContent)
        {
            try
            {
                //设置读写锁为写入模式独占资源，其他写入请求需要等待本次写入结束之后才能继续写入
                //注意：长时间持有读线程锁或写线程锁会使其他线程发生饥饿 (starve)。 为了得到最好的性能，需要考虑重新构造应用程序以将写访问的持续时间减少到最小。
                //      从性能方面考虑，请求进入写入模式应该紧跟文件操作之前，在此处进入写入模式仅是为了降低代码复杂度
                //      因进入与退出写入模式应在同一个try finally语句块内，所以在请求进入写入模式之前不能触发异常，否则释放次数大于请求次数将会触发异常
                LogWriteLock.EnterWriteLock();

                //var logFilePath = "log.txt";
                //var now = DateTime.Now;
                //var logContent = string.Format("Tid: {0}{1} {2}.{3}\r\n", System.Threading.Thread.CurrentThread.ManagedThreadId.ToString().PadRight(4), now.ToLongDateString(), now.ToLongTimeString(), now.Millisecond.ToString());

                File.AppendAllText(logFilePath, logContent);
                WritedCount++;
            }
            catch (Exception)
            {
                FailedCount++;
            }
            finally
            {
                //退出写入模式，释放资源占用
                //注意：一次请求对应一次释放
                //      若释放次数大于请求次数将会触发异常[写入锁定未经保持即被释放]
                //      若请求处理完成后未释放将会触发异常[此模式不下允许以递归方式获取写入锁定]
                LogWriteLock.ExitWriteLock();
            }
        }



        /// <summary>
        /// 日志部分
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="type"></param>
        /// <param name="content"></param>
        public static void WriteLogs2(DateTime oldTime, string fileName, string type, string Url, string content, string StackTrace, string result)
        {
            string SrcPath = AppDomain.CurrentDomain.BaseDirectory;
            if (!string.IsNullOrEmpty(SrcPath))
            {
                SrcPath = AppDomain.CurrentDomain.BaseDirectory + "log\\" + fileName;
                if (!Directory.Exists(SrcPath))
                {
                    Directory.CreateDirectory(SrcPath);
                }
                //path = path + "\\" + DateTime.Now.ToString("yyyyMMdd");
                //if (!Directory.Exists(path))
                //{
                //    Directory.CreateDirectory(path);
                //}
                //string path = SrcPath + "\\" + type + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                string path = SrcPath + "\\" + type + DateTime.Now.ToString("yyyyMMdd") + ".txt";

                long lSize = 0;
                int i = 0;
                do
                {
                    if (i > 0)
                    {
                        path = SrcPath + "\\" + type + DateTime.Now.ToString("yyyyMMdd") + i.ToString() + ".txt";
                    }
                    if (!File.Exists(path))
                    {
                        FileStream fs = File.Create(path);
                        fs.Close();
                    }

                    lSize = new FileInfo(path).Length;
                    i = i + 1;

                } while (lSize >= 10485760M);



                if (File.Exists(path))
                {
                    try
                    {

                        using (StreamWriter sw = File.AppendText(path))
                        {
                            //StreamWriter sw = new StreamWriter(path, true, System.Text.Encoding.Default);
                            sw.WriteLine("--------------------------开始：" + oldTime.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------" + "\r\n");
                            sw.WriteLine("推送服务:" + type + "\r\n");
                            sw.WriteLine("推送 Url:" + Url + "\r\n");
                            TimeSpan ts = DateTime.Now.Subtract(oldTime);
                            sw.WriteLine("推送耗时:" + ts.TotalSeconds.ToString() + "秒");
                            sw.WriteLine("推送JOSN:" + ConvertJsonString(content) + "\r\n");
                            sw.WriteLine("出错位置:" + StackTrace + "\r\n");
                            sw.WriteLine("返回结果:" + ConvertJsonString(result) + "\r\n");
                            sw.WriteLine("--------------------------结束：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------" + "\r\n");
                            sw.Flush();
                            sw.Close();
                            sw.Dispose();
                        }
                    }
                    catch (IOException e)
                    {
                        using (StreamWriter sw = File.AppendText(path))
                        {
                            sw.WriteLine("异常：" + e.Message);
                            sw.WriteLine("时间：" + DateTime.Now.ToString("yyy-MM-dd HH:mm:ss"));
                            sw.WriteLine("--------------------------开始：" + oldTime.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------" + "\r\n");
                            sw.WriteLine("推送服务:" + type + "\r\n");
                            sw.WriteLine("推送 Url:" + Url + "\r\n");
                            TimeSpan ts = DateTime.Now.Subtract(oldTime);
                            sw.WriteLine("推送耗时:" + ts.TotalSeconds.ToString() + "秒");
                            sw.WriteLine("推送JOSN:" + ConvertJsonString(content) + "\r\n");
                            sw.WriteLine("出错位置:" + StackTrace + "\r\n");
                            sw.WriteLine("返回结果:" + ConvertJsonString(result) + "\r\n");
                            sw.WriteLine("--------------------------结束：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------" + "\r\n");
                            sw.WriteLine();
                            sw.Flush();
                            sw.Close();
                            sw.Dispose();
                        }
                    }
                }
            }
        }
        public static string Transferred(string Meaning)
        {
            if (Meaning != null)
            {
                if (Meaning != "")
                {
                    //普通字符变换成转义字符 
                    //Meaning = Meaning.Replace("&", "&amp;");
                    //Meaning = Meaning.Replace("<", "&lt;");
                    //Meaning = Meaning.Replace(">", "&gt;");
                    //Meaning = Meaning.Replace("'", "&apos;");
                    //Meaning = Meaning.Replace("\"", "&quot;");
                    //Meaning = Meaning.Replace("\\", "\\\\");
                    //Meaning = Meaning.Replace("\n", "&#10;");
                    //Meaning = Meaning.Replace("\r", "&#13;");
                    Meaning = Meaning.Replace("'", "''");
                    //半方大的空白
                    Meaning = Meaning.Replace("	", " ");
                    Meaning = Meaning.Replace("　", " ");
                    //全方大的空白
                    //Meaning = Meaning.Replace("　", "&emsp;");
                    //乘号
                    //Meaning = Meaning.Replace("×", "&times;");
                    //除号
                    //Meaning = Meaning.Replace("÷", "&divide;");
                }
            }
            return Meaning;
        }
        public static void SetLog(string info, string type)
        {
            //info = string.Format("");
            ILogger logger = LoggerManager.GetLogger(type);
            if (logger.IsDebugEnabled)
                logger.Debug(info);
            else if (logger.IsErrorEnabled)
                logger.Error(info);
            else if (logger.IsInfoEnabled)
                logger.Info(info);
            else if (logger.IsFatalEnabled)
                logger.Fatal(info);
        }
         

        /// <summary>
        /// 日志部分
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="type"></param>
        /// <param name="content"></param>
        public static void WriteLogs1(DateTime oldTime, string fileName, string type, string Url, string content, string StackTrace, string result)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            if (!string.IsNullOrEmpty(path))
            {
                path = AppDomain.CurrentDomain.BaseDirectory + "log\\" + fileName;
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                //path = path + "\\" + DateTime.Now.ToString("yyyyMMdd");
                //if (!Directory.Exists(path))
                //{
                //    Directory.CreateDirectory(path);
                //}
                path = path + "\\" + type + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                if (!File.Exists(path))
                {
                    FileStream fs = File.Create(path);
                    fs.Close();
                }
                if (File.Exists(path))
                {
                    StreamWriter sw = new StreamWriter(path, true, System.Text.Encoding.Default);
                    sw.WriteLine("--------------------------开始：" + oldTime.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------" + "\r\n");
                    sw.WriteLine("推送服务:" + type + "\r\n");
                    sw.WriteLine("推送 Url:" + Url + "\r\n");
                    //sw.WriteLine("推送耗时:" + sec + "\r\n");
                    sw.WriteLine("推送JOSN:" + ConvertJsonString(content) + "\r\n");
                    sw.WriteLine("出错位置:" + StackTrace + "\r\n");
                    sw.WriteLine("返回结果:" + ConvertJsonString(result) + "\r\n");
                    sw.WriteLine("--------------------------结束：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------" + "\r\n");
                    sw.Close();
                }
            }
        }

        /// <summary>
        /// 格式化json字符串
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private static string ConvertJsonString(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return str;
            }
            //格式化json字符串
            JsonSerializer serializer = new JsonSerializer();
            TextReader tr = new StringReader(str);
            JsonTextReader jtr = new JsonTextReader(tr);
            object obj = serializer.Deserialize(jtr);
            if (obj != null)
            {
                StringWriter textWriter = new StringWriter();
                JsonTextWriter jsonWriter = new JsonTextWriter(textWriter)
                {
                    Formatting = Formatting.Indented,
                    Indentation = 4,
                    IndentChar = ' '
                };
                serializer.Serialize(jsonWriter, obj);
                return textWriter.ToString();
            }
            else
            {
                return str;
            }
        }
        #endregion 日志

        #region 公共方法

        public static string uShortDate(object obj)
        {
            DateTime rs = DateTime.Now;
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                {
                    rs = DateTime.Parse(obj.ToString());
                    if (rs == DateTime.MinValue || rs == DateTime.MaxValue)
                    {
                        rs = DateTime.Now;
                    }
                }
            }
            catch (Exception)
            {
            }

            return rs.ToShortDateString();
        }


        public static string uDoubleF4(object obj)
        {
            string rs = "0";
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                {
                    rs = double.Parse(obj.ToString()).ToString("F4");
                }
            }
            catch (Exception)
            {
            }
            return rs;
        }
        public static string uDouble(object obj)
        {
            string rs = "0";
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                {
                    rs = double.Parse(obj.ToString()).ToString();
                }
            }
            catch (Exception)
            {
            }
            return rs;
        }


        /// <summary>
        /// 空
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public static bool uIsNull(object o)
        {
            if (o == DBNull.Value)
                return true;
            if (o == null)
                return true;
            if (o.ToString().Trim().Length == 0)
                return true;
            return false;
        }
        /// <summary>
        /// 空ID
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public static bool uIsNullID(object o)
        {
            if (o == DBNull.Value)
                return true;
            if (o == null)
                return true;
            String s = o.ToString().Trim();
            if (s.Length == 0)
                return true;
            return false;
        }

        /// <summary>
        /// 数量空或者0
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static bool uIsNullOrZero(object obj)
        {
            if (obj == null) return true;
            if (obj.ToString().Length <= 0) return true;
            if (Convert.ToDecimal(obj) == 0) return true;
            return false;
        }

        #region 类型转换
        public static string uStr(object obj)
        {
            string rs = "";
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                    rs = obj.ToString();
            }
            catch (Exception)
            {
            }
            return rs;
        }

        public static int uInt(object obj)
        {
            int rs = 0;
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Length > 0)
                    rs = Convert.ToInt32(obj.ToString());
            }
            catch (Exception)
            {
            }

            return rs;
        }

        public static long uLong(object obj)
        {
            long rs = 0;
            if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                rs = long.Parse(obj.ToString());

            return rs;
        }

        public static decimal uDecimal(object obj)
        {
            decimal rs = 0;
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                    rs = Convert.ToDecimal(obj.ToString());

            }
            catch (Exception)
            {
            }
            return rs;
        }

        public static bool uBool(object obj)
        {
            bool rs = false;
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                {
                    if (obj.ToString().Trim().ToLower().Equals("true") || obj.ToString().Trim().ToLower().Equals("1") || obj.ToString().Trim().ToLower().Equals("y"))
                    {
                        rs = true;
                    }
                    else if (obj.ToString().Trim().ToLower().Equals("false") || obj.ToString().Trim().ToLower().Equals("0") || obj.ToString().Trim().ToLower().Equals("n"))
                    {
                        rs = false;
                    }
                    else
                    {
                        rs = bool.Parse(obj.ToString());
                    }
                }

            }
            catch (Exception)
            {
            }
            return rs;
        }

        public static DateTime uDateTime(object obj)
        {
            DateTime rs = DateTime.Now;
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                    rs = DateTime.Parse(obj.ToString());
                if (rs == DateTime.MinValue || rs == DateTime.MaxValue)
                {
                    rs = DateTime.Now;
                }

            }
            catch (Exception)
            {
            }
            return rs;
        }
        public static DateTime uMinDateTime(object obj)
        {
            DateTime rs = DateTime.MinValue;
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                    rs = DateTime.Parse(obj.ToString());

            }
            catch (Exception)
            {
                rs = DateTime.MinValue;
            }
            return rs;
        }
        public static DateTime uMaxDateTime(object obj)
        {
            DateTime rs = DateTime.MaxValue;
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                    rs = DateTime.Parse(obj.ToString());

            }
            catch (Exception)
            {
            }
            return rs;
        }

        public static string uInc(object obj)
        {
            string rs = "1";
            if (obj != null && obj != DBNull.Value)
                rs = Convert.ToString(Convert.ToInt32(obj.ToString()) + 1);
            return rs;
        }

        public static string uInc(object obj, int len)
        {
            string rs = "1";
            if (obj != null && obj != DBNull.Value)
                rs = Convert.ToString(Convert.ToInt32(obj.ToString()) + 1);

            return uStrN("0", rs.Trim().Length) + rs.Trim();
        }

        public static string uStrN(string str, int n)
        {
            string temp = str;
            for (int i = 1; i < n; i++)
            {
                temp = temp + str;
            }
            return temp;
        }

        public static object uIIF(bool isTrue, object v1, object v2)
        {
            return isTrue ? v1 : v2;
        }

        public static String uMinStr(String s1, String s2)
        {
            String result = "";
            int len = Math.Min(s1.Length, s2.Length);
            if (len > 0)
            {
                for (int i = 0; i < len; i++)
                {
                    if (s1[i] > s2[i])
                    {
                        result = s2;
                        break;
                    }
                    else if (s1[i] < s2[i])
                    {
                        result = s1;
                        break;
                    }
                }
            }
            else
            {
                if (s1.Length == 0)
                    result = s1;
                else
                    result = s2;
            }
            return result;
        }

        public static String uMaxStr(String s1, String s2)
        {
            String result = "";
            int len = Math.Min(s1.Length, s2.Length);
            if (len > 0)
            {
                for (int i = 0; i < len; i++)
                {
                    if (s1[i] > s2[i])
                    {
                        result = s1;
                        break;
                    }
                    else if (s1[i] < s2[i])
                    {
                        result = s2;
                        break;
                    }
                }
            }
            else
            {
                if (s1.Length == 0)
                    result = s2;
                else
                    result = s1;
            }
            return result;
        }

        public static String uLeft(String s1, int len)
        {
            return s1.Substring(0, len);
        }

        public static String uRight(String s1, int len)
        {
            return s1.Substring(s1.Length - len, len);
        }

        public static String uMid(String s1, int start, int len)
        {
            return s1.Substring(start - 1, len);
        }

        #endregion

        public static bool uIsNotEmpty(DataSet ds)
        {
            bool r = false;
            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                r = true;
            return r;
        }

        public static bool uIsNotEmpty(DataTable dt)
        {
            bool r = false;
            if (dt != null && dt != null && dt.Rows.Count > 0)
                r = true;
            return r;
        }

        #endregion  公共方法



    }
}
