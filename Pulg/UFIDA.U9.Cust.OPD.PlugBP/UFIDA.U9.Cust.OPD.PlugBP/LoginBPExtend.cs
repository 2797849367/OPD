using System;
using System.Collections.Generic;
using System.Text;
using UFIDA.U9.Base.Doc;
using UFSoft.UBF.Util.DataAccess;
using UFSoft.UBF.PL;

namespace UFIDA.U9.Cust.OPD.PlugBP
{
    class LoginBPExtend : UFSoft.UBF.Service.BPSVExtendBase
    {
        //配置节点手工拷贝到portal/UBFConfig/UFIDA.UBF.BPSVExtend.config下，
        //dll文件放置到portal/ApplicationServer/Libs下

        //AfterDo中可以修改BP返回参数值
        public override void AfterDo(object bp, ref object result)
        {
            #region 获取相关强类型数据
            //参数BP为传入的参数
            UFIDA.U9.Base.UserRole.LoginBP strongBP = bp as UFIDA.U9.Base.UserRole.LoginBP;
            if (strongBP == null)
                return;
            //参数result为接口返回的参数
            #endregion

        }
        //配置节点配置的是登录的BP插件，BeforeDo中参数可以转成成BP的传入参数，修改参数的值
        public override void BeforeDo(object bp)
        {
            #region 获取相关强类型数据

            UFIDA.U9.Base.UserRole.LoginBP strongBP = bp as UFIDA.U9.Base.UserRole.LoginBP;
            if (strongBP == null)
                return;
            //这里可以获取到当前登录的用户编码，或者修改掉当前登录的用户编码
            string userCode = strongBP.UserCode;
            string password = strongBP.Password;
            string ip = strongBP.IP;
            #endregion
        }

  
    }
}
