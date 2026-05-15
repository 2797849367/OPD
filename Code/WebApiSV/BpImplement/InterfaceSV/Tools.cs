using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.Base.FlexField.ValueSet;
using UFSoft.UBF.Business;
using UFSoft.UBF.PL;
using UFSoft.UBF.Util.DataAccess;
using UFSoft.UBF.Util.Log;

namespace UFIDA.U9.Cust.HanYu.WebApiSV.InterfaceSV
{
    /// <summary>
    /// 日志
    /// </summary>
    public class Tools
    {
        #region 接口地址 
        /// <summary>
        /// 接口地址
        /// </summary>
        /// <returns></returns>
        public static string[] getU9MMSURLANDCode(string ZJCode, string Code)
        {
            string[] ret = new string[2];
            DefineValue dv = DefineValue.Finder.Find("ValueSetDef.Code=@ZJCode and Code=@Code",
                                                new OqlParam("ZJCode", ZJCode),
                                                new OqlParam("Code", Code)
                                                );
            if (dv == null && Code.Equals("WMSURLSM"))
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


        /// <summary>
        /// 获取枚举名
        /// </summary>
        /// <param name="sDCode"></param>
        /// <param name="sValue"></param>
        /// <returns></returns>
        public static string GetGetEnumName(string sDCode, string sValue)
        {
            string result = "";
            string strSql = string.Format("SELECT [dbo].[SN_FN_GetEnumName](1002006072100009,'{0}', '{1}')", sDCode, sValue);
            object obj = new object();
            DataAccessor.RunSQL(DataAccessor.GetConn(), strSql, null, out obj);
            if (obj != null)
            {
                result = FunSV.uStr(obj);
            }
            return result;
        }
        /// <summary>
        /// 获取值集值名称 
        /// </summary>
        /// <param name="sDCode">值集定义</param>
        /// <param name="sValue">值集</param>
        /// <returns></returns>
        public static string GetDefineValueName(string sDCode, string sValue)
        {
            string result = "";
            string strSql = string.Format("SELECT [dbo].[Cust_Fun_GetDefineValueName]('{0}', '{1}','zh-CN')", sDCode, sValue);
            object obj = new object();
            DataAccessor.RunSQL(DataAccessor.GetConn(), strSql, null, out obj);
            if (obj != null)
            {
                result = FunSV.uStr(obj);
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

            DefineValue dv = DefineValue.Finder.Find("ValueSetDef.Code=@VSDCode and Code=@Code",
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

        public static bool GetDocType(string VSDCode, string DocTypeCode)
        {
            bool result = false;

            DefineValue dv = DefineValue.Finder.Find("ValueSetDef.Code=@VSDCode and Code=@Code",
                                                new OqlParam("VSDCode", VSDCode), new OqlParam("Code", DocTypeCode));
            if (dv != null)
            {
                result = true;
            }
            return result;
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
                string sms = System.Configuration.ConfigurationManager.AppSettings["sms"];
                if (string.IsNullOrEmpty(sms))
                {
                    sms = "https://wec.idearhanyu.com/sms";
                }
                Meaning = Meaning.Replace("[sms]", sms);
            }
            return Meaning;
        }
        #endregion 接口地址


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


        public static System.Data.DataSet GetDataSet(string sql, ref string errorMessage)
        {
            errorMessage = "";
            System.Data.DataSet ds = new System.Data.DataSet();
            UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds);
            return ds;
        }


        #region 日志 
        /// <summary>
        /// 转义字符
        /// </summary>
        /// <param name="Meaning"></param>
        /// <returns></returns>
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

                    //// 判断原字符串是否大于最大长度
                    //if (Meaning.Length > 2000)
                    //{
                    //    // 截取原字符串 +  后缀
                    //    Meaning = Meaning.Substring(0, 2000) + "......";
                    //}
                }
            }
            return Meaning;
        }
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
            WriteLogs(oldTime, "推送日志", FunNo, Url, Data, StackTrace, ResultDoc);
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
                        sw.AppendLine("推送context:\r\n" + ConvertJsonString(context));
                        sw.AppendLine("推送 Url:" + Url + "\r\n");
                        TimeSpan ts = DateTime.Now.Subtract(oldTime);
                        sw.AppendLine("推送耗时:" + ts.TotalSeconds.ToString() + "秒");
                        sw.AppendLine("推送JOSN:\r\n" + ConvertJsonString(content) + "\r\n");
                        sw.AppendLine("出错位置:" + StackTrace + "\r\n");
                        sw.AppendLine("返回结果:\r\n" + ConvertJsonString(result) + "\r\n");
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

        public static void JSONWriteLogs(string fileName, string content)
        {
            string SrcPath = AppDomain.CurrentDomain.BaseDirectory + "log\\" + fileName;
            if (!Directory.Exists(SrcPath))
            {
                Directory.CreateDirectory(SrcPath);
            }

            string path = SrcPath + "\\" + fileName + DateTime.Now.ToString("yyyyMMdd") + ".txt";
            long lSize = 0;
            int i = 0;
            do
            {
                if (i > 0)
                {
                    path = SrcPath + "\\" + fileName + DateTime.Now.ToString("yyyyMMdd") + "-" + i.ToString() + ".txt";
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
                    sw.AppendLine("--------------------------开始：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------" + "\r\n");

                    IDictionary<string, object> Context = new Dictionary<string, object>();
                    //语言
                    Context.Add("CultureName", "zh-CN");
                    //企业编号
                    Context.Add("EntCode", UFSoft.UBF.Util.Context.PlatformContext.Current.EnterpriseID);
                    //组织编号
                    Context.Add("OrgCode", UFSoft.UBF.Util.Context.PlatformContext.Current.OrgCode);
                    //U9用户Code
                    Context.Add("UserCode", UFSoft.UBF.Util.Context.PlatformContext.Current.UserCode);

                    sw.AppendLine("推送context:\r\n" + ConvertJsonString(JsonConvert.SerializeObject(Context)));
                    sw.AppendLine("推送JSON:\r\n" + ConvertJsonString(JsonConvert.SerializeObject(content)) + "\r\n");
                    sw.AppendLine("--------------------------结束：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------" + "\r\n");


                    WriteLog(path, sw.ToString());
                    sw.Clear();
                }
                catch (IOException e)
                {
                }
            }
        }
        /// <summary>
        /// U9日志
        /// </summary>
        /// <param name="info"></param>
        /// <param name="type"></param>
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
                    request.Timeout = 100000;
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
                throw new Exception(string.Format("OA接口请求抛错【{0}】", ex.Message));
                //string err = ex.Message;
                //return string.Empty;
            }
        }

        /// <summary>
        /// 日志部分
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="type"></param>
        /// <param name="content"></param>
        public static void WriteLogs(string fileName, DateTime startDate, string type, string Url, string content, string StackTrace, string result)
        {
            try
            {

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

                StringBuilder sw = new StringBuilder();
                sw.AppendLine("--------------------------开始：" + startDate.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------");
                sw.AppendLine("推送服务:" + type);
                sw.AppendLine("推送\"context\":\r\n" + ConvertJsonString(context));
                TimeSpan ts = DateTime.Now.Subtract(startDate);
                sw.AppendLine("推送耗时:" + ts.TotalSeconds.ToString() + "秒");
                sw.AppendLine("推送JOSN:\r\n" + ConvertJsonString(content));
                sw.AppendLine("出错位置:" + StackTrace);
                sw.AppendLine("返回结果:\r\n" + ConvertJsonString(result));
                sw.AppendLine("--------------------------结束：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------" + "\r\n");


                string SrcPath = AppDomain.CurrentDomain.BaseDirectory;
                if (!string.IsNullOrEmpty(SrcPath))
                {
                    SrcPath = AppDomain.CurrentDomain.BaseDirectory + "log\\" + fileName;
                    if (!Directory.Exists(SrcPath))
                    {
                        Directory.CreateDirectory(SrcPath);
                    }
                    LogWriteLock.EnterWriteLock();
                    string path = SrcPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                    long lSize = 0;
                    int i = 0;
                    do
                    {
                        if (i > 0)
                        {
                            path = SrcPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + i.ToString() + ".txt";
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
                            File.AppendAllText(path, sw.ToString());
                            WritedCount++;
                            sw.Clear();

                        }
                        catch (IOException e)
                        {
                            //File.AppendAllText(path, sw.ToString());
                            //WritedCount++;
                            //sw.Clear();
                        }
                    }
                }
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
        public static void WriteLog(string fileName, DateTime startDate, string type, string Url, string content, string StackTrace, string result)
        {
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
                path = path + "\\" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                if (!File.Exists(path))
                {
                    FileStream fs = File.Create(path);
                    fs.Close();
                }
                if (File.Exists(path))
                {
                    StreamWriter sw = new StreamWriter(path, true, System.Text.Encoding.Default);
                    sw.WriteLine("--------------------------开始：" + startDate.ToString("yyyy-MM-dd HH:mm:ss.fff") + "--------------------------");
                    sw.WriteLine("推送服务:" + type);
                    sw.WriteLine("推送context:" + ConvertJsonString(context));
                    TimeSpan ts = DateTime.Now.Subtract(startDate);
                    sw.WriteLine("推送耗时:" + ts.TotalSeconds.ToString() + "秒");
                    sw.WriteLine("推送JOSN:" + ConvertJsonString(content));
                    sw.WriteLine("出错位置:" + StackTrace);
                    sw.WriteLine("返回结果:" + ConvertJsonString(result));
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
            try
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
            catch (Exception)
            {

                return str;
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




        #endregion 日志



    }

    #region 接口参数
    /// <summary>
    /// 接口参数
    /// </summary>
    public class APIPackModel
    {
        /// <summary>
        /// path
        /// </summary>
        public object path { get; set; }
        /// <summary>
        /// message
        /// </summary>
        public object message { get; set; }
        /// <summary>
        /// error
        /// </summary>
        public object error { get; set; }
        /// <summary>
        /// status
        /// </summary>
        public object status { get; set; }
        /// <summary>
        /// timestamp
        /// </summary>
        public object timestamp { get; set; }
        /// <summary>
        /// 返回码。1：成功，-1：失败
        /// </summary>
        public object success { get; set; }
        /// <summary>
        /// 返回信息
        /// </summary>
        public object data { get; set; }
        /// <summary>
        /// 子对象message定义
        /// </summary>
        public object code { get; set; }
    }
    #endregion 接口参数
}
