namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreatecInterfaceLogBP partial 
	/// </summary>	
	public partial class CreatecInterfaceLogBP 
	{	
		internal BaseStrategy Select()
		{
			return new CreatecInterfaceLogBPImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreatecInterfaceLogBPImpementStrategy : BaseStrategy
	{
		public CreatecInterfaceLogBPImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreatecInterfaceLogBP bpObj = (CreatecInterfaceLogBP)obj;
            if (bpObj.Date == null)
            {

            }
            else
            {
                using (UFSoft.UBF.Business.ISession session = UFSoft.UBF.Business.Session.Open())
                {
                    UFIDA.U9.Cust.HanYu.InterfaceLogBE.InterfaceLog log = UFIDA.U9.Cust.HanYu.InterfaceLogBE.InterfaceLog.Create();
                    //EntCode 企业编号 
                    log.EntCode = FunSV.uStr(log.EntCode);
                    //CultureName 系统语言
                    log.CultureName = FunSV.uStr(log.CultureName);
                    //OrgCode 组织编号
                    log.OrgCode = FunSV.uStr(log.OrgCode);
                    //UserCode U9用户编号
                    log.UserCode = FunSV.uStr(log.UserCode);
                    //InterfaceType 接口操作类型
                    log.InterfaceType = bpObj.Date.InterfaceType;
                    //SourceSystem 来源系统
                    log.SourceSystem = FunSV.uStr(log.SourceSystem);
                    //TargetSystem 目标系统
                    log.TargetSystem = FunSV.uStr(log.TargetSystem);
                    //QueueName 队列名称
                    log.QueueName = FunSV.uStr(log.QueueName);
                    //InterfaceCode 接口编码
                    log.InterfaceCode = FunSV.uStr(log.InterfaceCode);
                    //InterfaceName 接口名称
                    log.InterfaceName = FunSV.uStr(log.InterfaceName);
                    //InterfaceUrl 接口URL
                    log.InterfaceUrl = FunSV.uStr(log.InterfaceUrl);
                    //InterfaceDesc 接口描述
                    log.InterfaceDesc = FunSV.uStr(log.InterfaceDesc);
                    //DataJson 接口JSON数据串
                    log.DataJson = FunSV.uStr(log.DataJson);
                    //IsDeal 是否已处理
                    log.IsDeal = FunSV.uStr(log.IsDeal);
                    //DealTime 处理时间
                    log.DealTime = FunSV.uDateTime(log.DealTime);
                    //DealCount 处理次数
                    log.DealCount = FunSV.uInt(log.DealCount);
                    //DealMsg 处理结果
                    log.DealMsg = FunSV.uStr(log.DealMsg);
                    //FailMsg 失败原因
                    log.FailMsg = FunSV.uStr(log.FailMsg);
                    session.Commit();
                }
            }
            return 0;
		}		
	}

	#endregion
	
	
}