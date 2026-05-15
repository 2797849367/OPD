using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.Base.Contact;
using UFIDA.U9.Base.FlexField.ValueSet;
using UFIDA.U9.Base.UserRole;
using UFIDA.U9.CBO.HR.Operator;
using UFSoft.UBF.Business;
using UFSoft.UBF.Lock;
using UFSoft.UBF.PL;
using UFSoft.UBF.Util.DataAccess;
using UFSoft.UBF.Util.Log;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    public class Tools
    {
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
        /// 获取枚举名
        /// </summary>
        /// <param name="sDCode"></param>
        /// <param name="sValue"></param>
        /// <returns></returns>
        public static string GetGetEnumName(string sDCode, int sValue)
        {
            string result = "";
            string strSql = string.Format("SELECT [dbo].[SN_FN_GetEnumName](1002006072100009,'{0}', '{1}')", sDCode, sValue);
            object obj = new object();
            DataAccessor.RunSQL(DataAccessor.GetConn(), strSql, null, out obj);
            if (obj != null)
            {
                result = Tools.uStr(obj);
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
        /// 获取值集名
        /// </summary>
        /// <param name="VSDCode"></param>
        /// <param name="DocTypeCode"></param>
        /// <returns></returns>
        public static string GetDefineValueName(string VSDCode, string DocTypeCode)
        {

            DefineValue dv = DefineValue.Finder.Find("ValueSetDef.Code = @VSDCode and Code = @Code",
                                                new OqlParam("VSDCode", VSDCode), new OqlParam("Code", DocTypeCode));
            if (dv != null)
            {
                return dv.Name;
            }
            else
            {
                return "";
            }
        }

        /// <summary>
        /// 用户编号获取业务员
        /// </summary>
        /// <param name="VSDCode"></param>
        /// <param name="DocTypeCode"></param>
        /// <returns></returns>
        public static Operators UserCodeGetOperators(string UserCode)
        {
            User user = User.FindByCode(UserCode);
            Operators Seller = null;
            if (user!=null  )
            {

                Seller = Operators.Finder.Find("Contact.Code = @VSDCode",
                                                    new OqlParam("VSDCode", user.Contact != null? user.Contact.Code: user.Code));
                if (Seller != null)
                { 
                    return Seller;
                }
            }
            return Seller;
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
                string plm = System.Configuration.ConfigurationManager.AppSettings["FldUrl"];
                if (string.IsNullOrEmpty(plm))
                {
                    plm = "http://10.1.69.225:9997/fld";
                }
                Meaning = Meaning.Replace("[FldUrl]", plm);
                string erpMq = System.Configuration.ConfigurationManager.AppSettings["OpdUrl"];
                if (string.IsNullOrEmpty(erpMq))
                {
                    erpMq = "http://10.1.69.225:9998/opd";
                }
                Meaning = Meaning.Replace("[OpdUrl]", erpMq);

                 
                string erpApi = System.Configuration.ConfigurationManager.AppSettings["erpApi"];
                if (string.IsNullOrEmpty(erpApi))
                {
                    erpApi = "https://10.1.13.240:9998/opd";
                }
                Meaning = Meaning.Replace("[erpApi]", erpApi);
            }
            return Meaning;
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
                throw new Exception(string.Format("OA接口请求抛错【{0}】", ex.Message));
                //string err = ex.Message;
                //return string.Empty;
            }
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
        public static bool getValueSetDef(string ItemCode, string Code)
        {
            bool ret = false;

            DefineValue.EntityList dvEL = DefineValue.Finder.FindAll
                ("ValueSetDef.Code = @ZJCode and Effective.IsEffective = 1", new OqlParam("ZJCode", Code));
            foreach (DefineValue dv in dvEL)
            {
                if(ItemCode.StartsWith(dv.Code))
                { 
                    ret = true;
                } 
            }
            return ret;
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
            catch (Exception  )
            {
                //Tools.SetLog("sign用MD5加密请求错误：" + ex.Message, data.GetType().FullName);
                return null;
                throw;
            }
        }

        #region 公共方法

        public static string uShortDate(object obj)
        {
            DateTime rs = DateTime.Now;
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0 && DateTime.Parse(obj.ToString()) > DateTime.MinValue)
                    rs = DateTime.Parse(obj.ToString());

            }
            catch (Exception)
            {
                rs = DateTime.Now;
            }
            return rs.ToShortDateString();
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
                    rs = bool.Parse(obj.ToString());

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
                throw new Exception(string.Format("WMS接口请求抛错【{0}】", ex.Message));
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
            DefineValue dv = DefineValue.Finder.Find("ValueSetDef.Code = @ZJCode and Code = '@Code'",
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


        static int WritedCount = 0;
        static int FailedCount = 0;
        //读写锁，当资源处于写入模式时，其他线程写入需要等待本次写入结束之后才能继续写入
        static System.Threading.ReaderWriterLockSlim LogWriteLock = new System.Threading.ReaderWriterLockSlim();
        /// <summary>
        /// 日志部分
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="type"></param>
        /// <param name="content"></param>
        public static void WriteLogs(DateTime oldTime, string fileName, string type, string Url, string content, string StackTrace, string result)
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
                    LogWriteLock.EnterWriteLock();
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
                        File.AppendAllText(path, sw.ToString());
                        WritedCount++;
                        //WriteLog(path, sw.ToString());
                        //sw.Clear(); 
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
            try
            {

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
        #endregion 日志


    }
}