








namespace UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.IO;
	using System.ServiceModel;
	using System.Runtime.Serialization;
	using UFSoft.UBF;
	using UFSoft.UBF.Exceptions;
	using UFSoft.UBF.Util.Context;
	using UFSoft.UBF.Service;
	using UFSoft.UBF.Service.Base ;

    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface IInterfaceSend
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String srcSystem, System.String targetSystem, System.String queueName, System.String interfaceCode, System.String interfaceName, System.String interfaceUrl, System.String interfaceDesc, System.String dataJson, System.String srcID, System.String isSend, System.String sendTime, System.Int32 sendCount, System.String successMsg, System.String failMsg);
    }

    [Serializable]    
    public class InterfaceSendProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IInterfaceSend
    {
	#region Fields	
				private System.String srcSystem ;
						private System.String targetSystem ;
						private System.String queueName ;
						private System.String interfaceCode ;
						private System.String interfaceName ;
						private System.String interfaceUrl ;
						private System.String interfaceDesc ;
						private System.String dataJson ;
						private System.String srcID ;
						private System.String isSend ;
						private System.String sendTime ;
						private System.Int32 sendCount ;
						private System.String successMsg ;
						private System.String failMsg ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 来源系统 (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.来源系统
		/// </summary>
		/// <value>System.String</value>
		public System.String SrcSystem
		{
			get	
			{	
				return this.srcSystem;
			}

			set	
			{	
				this.srcSystem = value;	
			}
		}		
						

		/// <summary>
		/// 目标系统 (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.目标系统
		/// </summary>
		/// <value>System.String</value>
		public System.String TargetSystem
		{
			get	
			{	
				return this.targetSystem;
			}

			set	
			{	
				this.targetSystem = value;	
			}
		}		
						

		/// <summary>
		/// 队列名称 (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.队列名称
		/// </summary>
		/// <value>System.String</value>
		public System.String QueueName
		{
			get	
			{	
				return this.queueName;
			}

			set	
			{	
				this.queueName = value;	
			}
		}		
						

		/// <summary>
		/// 接口编码 (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.接口编码
		/// </summary>
		/// <value>System.String</value>
		public System.String InterfaceCode
		{
			get	
			{	
				return this.interfaceCode;
			}

			set	
			{	
				this.interfaceCode = value;	
			}
		}		
						

		/// <summary>
		/// 接口名称 (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.接口名称
		/// </summary>
		/// <value>System.String</value>
		public System.String InterfaceName
		{
			get	
			{	
				return this.interfaceName;
			}

			set	
			{	
				this.interfaceName = value;	
			}
		}		
						

		/// <summary>
		/// 接口URL (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.接口URL
		/// </summary>
		/// <value>System.String</value>
		public System.String InterfaceUrl
		{
			get	
			{	
				return this.interfaceUrl;
			}

			set	
			{	
				this.interfaceUrl = value;	
			}
		}		
						

		/// <summary>
		/// 接口描述 (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.接口描述
		/// </summary>
		/// <value>System.String</value>
		public System.String InterfaceDesc
		{
			get	
			{	
				return this.interfaceDesc;
			}

			set	
			{	
				this.interfaceDesc = value;	
			}
		}		
						

		/// <summary>
		/// 接口JSON数据串 (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.接口JSON数据串
		/// </summary>
		/// <value>System.String</value>
		public System.String DataJson
		{
			get	
			{	
				return this.dataJson;
			}

			set	
			{	
				this.dataJson = value;	
			}
		}		
						

		/// <summary>
		/// SrcID (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.SrcID
		/// </summary>
		/// <value>System.String</value>
		public System.String SrcID
		{
			get	
			{	
				return this.srcID;
			}

			set	
			{	
				this.srcID = value;	
			}
		}		
						

		/// <summary>
		/// 是否已发送 (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.是否已发送
		/// </summary>
		/// <value>System.String</value>
		public System.String IsSend
		{
			get	
			{	
				return this.isSend;
			}

			set	
			{	
				this.isSend = value;	
			}
		}		
						

		/// <summary>
		/// 发送时间 (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.发送时间
		/// </summary>
		/// <value>System.String</value>
		public System.String SendTime
		{
			get	
			{	
				return this.sendTime;
			}

			set	
			{	
				this.sendTime = value;	
			}
		}		
						

		/// <summary>
		/// 发送次数 (该属性可为空,但有默认值)
		/// U9接口发送服务.Misc.发送次数
		/// </summary>
		/// <value>System.Int32</value>
		public System.Int32 SendCount
		{
			get	
			{	
				return this.sendCount;
			}

			set	
			{	
				this.sendCount = value;	
			}
		}		
						

		/// <summary>
		/// 发送结果 (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.发送结果
		/// </summary>
		/// <value>System.String</value>
		public System.String SuccessMsg
		{
			get	
			{	
				return this.successMsg;
			}

			set	
			{	
				this.successMsg = value;	
			}
		}		
						

		/// <summary>
		/// 失败原因 (该属性可为空,且无默认值)
		/// U9接口发送服务.Misc.失败原因
		/// </summary>
		/// <value>System.String</value>
		public System.String FailMsg
		{
			get	
			{	
				return this.failMsg;
			}

			set	
			{	
				this.failMsg = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public InterfaceSendProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IInterfaceSend>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IInterfaceSend>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IInterfaceSend>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            IInterfaceSend channel = oChannel as IInterfaceSend;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , srcSystem, targetSystem, queueName, interfaceCode, interfaceName, interfaceUrl, interfaceDesc, dataJson, srcID, isSend, sendTime, sendCount, successMsg, failMsg);

	    }
            return  null;
        }
		#endregion
		
		//处理由于序列化导致的返回值接口变化，而进行返回值的实际类型转换处理．
		private UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData GetRealResult(UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result)
		{

				return result ;
		}
		#region  Init KeyList 
		//初始化SKey集合--由于接口不一样.BP.SV都要处理
		private void InitKeyList()
		{
			System.Collections.Hashtable dict = new System.Collections.Hashtable() ;
																																																																						
		}
		#endregion 

    }
}

