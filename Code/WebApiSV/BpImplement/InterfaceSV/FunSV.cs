using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UFSoft.UBF.Util.Log;

namespace UFIDA.U9.Cust.HanYu.WebApiSV.InterfaceSV
{
    /// <summary>
    /// 
    /// </summary>
    public class FunSV
    {
        #region 反射遍历对象属性
        /// <summary>
        /// C#反射遍历对象属性
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="model">对象</param>
        public static string ForeachClassProperties<T>(T model)
        {
            string r = "";
            Type t = model.GetType();
            PropertyInfo[] PropertyList = t.GetProperties();
            foreach (PropertyInfo item in PropertyList)
            {
                string name = item.Name;
                object value = item.GetValue(model, null);
                bool IsNeed = false;
                bool.TryParse(((DescriptionAttribute)Attribute.GetCustomAttribute(item, typeof(DescriptionAttribute))) == null ? "false" : ((DescriptionAttribute)Attribute.GetCustomAttribute(item, typeof(DescriptionAttribute))).Description, out IsNeed);
                if (IsNeed)
                {
                    if (value == null)
                    {
                        if (!r.Equals(""))
                            r += "、";
                        r += item.Name;
                    }
                }
            }

            //var name = p.GetType().GetProperty("Name").GetValue(p, null);  


            if (!r.Equals(""))
                r = string.Format("传递的json中未能找到字段: '{0}'", r);
            return r;
        }
        #endregion 反射遍历对象属性

        #region 日志
        /// <summary>
        /// 日志
        /// </summary>
        /// <param name="info"></param>
        /// <param name="type"></param>
        public static void SetLog(string info, Type type)
        {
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
        #endregion 日志

        #region 公共方法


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
        /// 空
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public static bool strIsNull(object o)
        {
            if (o == DBNull.Value)
                return true;
            if (o == null)
                return true;
            //if (o.ToString().Trim().Length == 0)
            //    return true;
            return false;
        }



        public static bool uIsNullOrEmpty(object o)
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
        public static decimal uDoubleF4s(object obj)
        {
            decimal rs = 0.0M;
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                {
                    rs = Math.Round(Convert.ToDecimal(obj.ToString()), 4, MidpointRounding.AwayFromZero);
                }
            }
            catch (Exception)
            {
            }
            return rs;
        }
        public static decimal uDecimalF2(object obj)
        {
            decimal rs = 0.0M;
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                {
                    rs = Math.Round(Convert.ToDecimal(obj.ToString()), 2, MidpointRounding.AwayFromZero);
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
        public static long uLong(object obj)
        {
            long rs = 0;
            if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                rs = long.Parse(obj.ToString());

            return rs;
        }


        public static decimal uMetals(object obj, int MoneyRound)
        {
            decimal rs = 0.00M;
            try
            {
                if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                    rs = Math.Round(Convert.ToDecimal(obj.ToString()), MoneyRound, MidpointRounding.AwayFromZero);
            }
            catch (Exception)
            {
            }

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
                    if (obj.Equals("1"))
                    {
                        rs = true;
                    }
                    else
                    if (obj.Equals("0"))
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
                {
                    rs = DateTime.Parse(obj.ToString());
                }
            }
            catch (Exception)
            {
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

        #region 取取汇率的方法
        /// <summary>
        /// 取汇率
        /// </summary>
        /// <param name="fromCurrency">原始币种</param>
        /// <param name="toCurrency">目标币种</param>
        /// <returns></returns>
        //public static decimal uExchangeRate(long fromCurrency, long toCurrency)
        //{
        //    //IUFFldDatePicker date = (IUFFldDatePicker)orderDocPart.GetUFControlByName(orderDocPart.TopLevelContainer, "BusinessDate47");
        //    GetDateExchangeRateProxy proxy = new GetDateExchangeRateProxy();
        //    proxy.FromCurrency = fromCurrency;
        //    proxy.ToCurrency = toCurrency;
        //    proxy.Date = DateTime.Now;
        //    return proxy.Do();
        //}
        #endregion

        /// <summary>
        /// 获取参数值
        /// </summary>
        /// <param name="ProfileCode">参数编码</param>
        /// <returns>参数值</returns>
        //public static string uGetProfileValue(string ProfileCode)
        //{
        //    long orgID = UFIDA.U9.Base.Context.LoginOrg.ID;
        //    return uGetProfileValue(ProfileCode, orgID);
        //}

        //public static string uGetProfileValue(string ProfileCode, long orgID)
        //{
        //    string retStr = "";
        //    GetProfileValueProxy getProfileValueProxy = new GetProfileValueProxy();
        //    getProfileValueProxy.ProfileCode = ProfileCode;
        //    getProfileValueProxy.ProfileOrg = orgID;

        //    PVDTOData pVDTOData = new PVDTOData();
        //    pVDTOData = getProfileValueProxy.Do();
        //    if (pVDTOData != null && pVDTOData.ProfileValue != null && pVDTOData.ProfileValue.Trim().Length != 0)
        //    {
        //        retStr = pVDTOData.ProfileValue.Trim();
        //    }
        //    return retStr;
        //}

        /// <summary>
        /// 由业务员取得部门
        /// </summary>
        /// <param name="ProfileCode">参数编码</param>
        /// <returns>参数值</returns>
        //        public static void uDeptByOperator(string OperatorID, ref long deptKey, ref string deptValue, ref string deptText)
        //        {
        //            //string deptKey = "-1";
        //            //string deptValue = "";
        //            //string deptText = "";
        //            if (!uIsNullID(OperatorID))
        //            {

        //                DataSet ds = new DataSet();
        //                string sql = string.Format(@"select a.Dept,b.Code,c.Name
        //                    from CBO_Operators a
        //                    left join CBO_Department b on b.ID = a.Dept
        //                    left join CBO_Department_Trl c on c.ID = b.ID and c.SysMLFlag = 'zh-CN'
        //                    where a.ID = {0}", OperatorID);
        //                DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds);
        //                if (uIsNotEmpty(ds))
        //                {
        //                    DataRow row = ds.Tables[0].Rows[0];
        //                    deptKey = long.Parse(row["Dept"].ToString());
        //                    deptValue = row["Code"].ToString();
        //                    deptText = row["Name"].ToString();
        //                }
        //            }
        //        }

        /// <summary>
        /// 由业务员取得部门
        /// </summary>
        /// <param name="ProfileCode">参数编码</param>
        /// <returns>参数值</returns>
        //        public static void uContactInfoByOperator(string OperatorID, ref string PhoneNum, ref string MobilNum, ref string FaxNum, ref string Email)
        //        {
        //            if (!uIsNullID(OperatorID))
        //            {
        //                DataSet ds = new DataSet();
        //                string sql = string.Format(@"select B.DefaultPhoneNum, B.DefaultMobilNum, B.DefaultFaxNum, B.DefaultEmail 
        //                    from CBO_Operators as A
        //                    left join Base_Contact B On B.ID = A.Contact
        //                    where A.ID = {0}", OperatorID);
        //                DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds);
        //                if (uIsNotEmpty(ds))
        //                {
        //                    DataRow row = ds.Tables[0].Rows[0];
        //                    PhoneNum = row["DefaultPhoneNum"].ToString();
        //                    MobilNum = row["DefaultMobilNum"].ToString();
        //                    FaxNum = row["DefaultFaxNum"].ToString();
        //                    Email = row["DefaultEmail"].ToString();
        //                }
        //            }
        //        }
        #endregion  公共方法
    }
}
