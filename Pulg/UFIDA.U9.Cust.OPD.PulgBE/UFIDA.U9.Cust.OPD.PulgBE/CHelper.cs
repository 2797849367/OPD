using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.Base.Doc;
using UFIDA.U9.Base.FlexField.ValueSet;
using UFIDA.U9.Base.UOM;
using UFSoft.UBF.PL;
using UFSoft.UBF.Util.DataAccess;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    public class CHelper
    {
        public static string GetWMSUrl()
        {
            string WMS = System.Configuration.ConfigurationManager.AppSettings["WMSUrl"];
            if (string.IsNullOrEmpty(WMS))
            {
                //http://test.topwms.cn:18086
                //http://wms.topwms.cn
                WMS = "http://wms.topwms.cn";
            }
            return WMS;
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
        public static string GetDefineValueName(string sDCode, string sValue)
        {
            string result = "";
            string strSql = string.Format("SELECT [dbo].[Cust_GetDefineValueName]('{0}', '{1}')", sDCode, sValue);
            object obj = new object();
            DataAccessor.RunSQL(DataAccessor.GetConn(), strSql, null, out obj);
            if (obj != null)
            {
                result = CHelper.ConvertToStr(obj);
            }
            return result;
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
                result = Tools.uStr(obj);
            }
            return result;
        }

        public static string GetUOMCode(string UOMValue)
        {
            string result = "";
            UOM uom = UOM.Finder.FindByID(UOMValue);
            if (uom != null)
            {
                result = uom.Code;
            }
            return result;
        }
        public static string GetsegmentNanme(string UOMValue)
        {
            string result = "";
            UOM uom = UOM.Finder.FindByID(UOMValue);
            if (uom != null)
            {
                result = uom.Code;
            }
            return result;
        }
        /// <summary>
        /// 回写目的单据类型
        /// </summary>
        /// <param name="DocTypeID"></param>
        /// <returns></returns>
        public static string GetTargetDocType(long DocTypeID)
        {
            string result = "";

            string strSql = string.Format("select Top 1 TargetDocTypeCode from Base_PushToDocTypeRuleLine where EntityFieldValue3 = '{0}'", DocTypeID);

            DataSet ds1 = new DataSet();
            DataAccessor.RunSQL(DataAccessor.GetConn(), strSql, null, out ds1);
            if (ds1 != null && ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds1.Tables[0].Rows)
                {
                    return row["TargetDocTypeCode"].ToString();
                }
            } 
            //
            //PushToDocTypeRuleLine Push = PushToDocTypeRuleLine.Finder.Find("EntityFieldValue3 = '{0}' ", new OqlParam(DocTypeID));
            //if (Push != null)
            //{
            //    result = Push.TargetDocTypeCode;
            //}

            return result;
        }
        public static bool GetMMSProduct(string Code)
        {
            string strSql = string.Format("SELECT Top 1 * FROM [dbo].[CV_MMS_Product] WHERE F_CODE = '{0}'", Code);

            DataSet ds1 = new DataSet();
            DataAccessor.RunSQL(DataAccessor.GetConn(), strSql, null, out ds1);
            if (ds1 != null && ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #region 数据转换
        /// <summary>
        /// 时间戳
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static long TimestampTOLong()
        {
            DateTime dt = DateTime.Now;
            System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1)); // 当地时区
            long timeStamp = (long)(dt - startTime).TotalMilliseconds; // 相差毫秒数
            return timeStamp;
        }
        /// <summary>
        ///  
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static string ConvertDataTimeLong(DateTime dt)
        {
            dt = ((dt == null) || (dt.ToString().Length <= 0)) ? DateTime.Now : Convert.ToDateTime(dt);
            System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1)); // 当地时区
            long timeStamp = (long)(dt - startTime).TotalMilliseconds; // 相差毫秒数
            return timeStamp.ToString();
        }
        /// <summary>
        ///  
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static DateTime ConvertLongDateTime(long d)
        {
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(d + "0000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime dtResult = dtStart.Add(toNow);
            return dtResult;
        }

        public static string ConvertToStr(object obj)
        {
            string rs = "";
            if (obj != null && obj != DBNull.Value && obj.ToString().Trim().Length > 0)
                rs = Transferred(obj.ToString());

            return rs;
        }



        public static string Transferred(string Meaning)
        {
            if (Meaning != "")
            {
                if (Meaning != null)
                {
                    //普通字符变换成转义字符 
                    Meaning = Meaning.Replace("&", "&amp;");
                    Meaning = Meaning.Replace("<", "&lt;");
                    Meaning = Meaning.Replace(">", "&gt;");
                    Meaning = Meaning.Replace("'", "&apos;");
                    Meaning = Meaning.Replace("\"", "&quot;");
                    Meaning = Meaning.Replace("\\", "\\\\");
                    Meaning = Meaning.Replace("\n", "&#10;");
                    Meaning = Meaning.Replace("\r", "&#13;");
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
        public static DateTime ConvertToDateTime(object value)
        {
            return ((value == null) || (value.ToString().Length <= 0)) ? DateTime.MinValue : Convert.ToDateTime(value);
        }
        public static long ConvertToInt64(object value, bool isReference)
        {
            if ((value != null) && (value.ToString().Length > 0))
            {
                return Convert.ToInt64(value);
            }
            return (isReference ? -1L : 0L);
        }

        public static long ConvertToInt64(object value)
        {
            if ((value != null) && (value.ToString().Length > 0))
            {
                return Convert.ToInt64(value);
            }
            return 0L;
        }
        public static int ConvertToInt32(object value)
        {
            if ((value != null) && (value.ToString().Length > 0))
            {
                return Convert.ToInt32(value);
            }
            return 0;
        }
        public static int ConvertToInt32(object value, bool isEnum)
        {
            return ((value == null) || (value.ToString().Length <= 0)) ? 0 : Convert.ToInt32(value);
        }
        public static bool ConvertToBoolean(object value)
        {
            if (value.ToString().Length == 1)
            {
                return ((value != null) && (value.ToString().Length > 0)) && (Convert.ToBoolean(value.ToString().Equals("1") ? true : false));
            }
            else
            {
                return ((value != null) && (value.ToString().Length > 0)) && Convert.ToBoolean(value.ToString().ToLower().Equals("true") ? true : false);
            }
        }
        public static Decimal ConvertToDecimal(object value)
        {
            if ((value != null) && (value.ToString().Length > 0))
            {
                return Convert.ToDecimal(value);
            }
            return 0M;
        }

        public static double ConvertToDouble(object value)
        {
            if ((value != null) && (value.ToString().Length > 0))
            {
                return Convert.ToDouble(value);
            }
            return 0d;
        }
        #endregion

    }
}