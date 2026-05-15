using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFIDA.U9.Cust.HanYu.HanYuBP.InterfaceLogBP
{
    /// <summary>
    /// 接口参数
    /// </summary>
    public class APIPackModel
    {
        /// <summary>
        /// 返回码。1：成功，-1：失败
        /// </summary>
        public bool success { get; set; }
        /// <summary>
        /// 返回信息
        /// </summary>
        public object data { get; set; }
        /// <summary>
        /// 子对象message定义
        /// </summary>
        public object code { get; set; }
    }

    /// <summary>
    /// 接口返回参数
    /// </summary>
    public class RtnMessage
    {
        /// <summary>
        /// 返回码。0：成功，1：失败
        /// </summary>
        public int code { get; set; }
        /// <summary>
        /// 返回数据
        /// </summary>
        public string content { get; set; }
    }

}