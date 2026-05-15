





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// U9接口发送服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class InterfaceSend
	{
	    #region Fields
		private System.String srcSystem;
		private System.String targetSystem;
		private System.String queueName;
		private System.String interfaceCode;
		private System.String interfaceName;
		private System.String interfaceUrl;
		private System.String interfaceDesc;
		private System.String dataJson;
		private System.String srcID;
		private System.String isSend;
		private System.String sendTime;
		private System.Int32 sendCount;
		private System.String successMsg;
		private System.String failMsg;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public InterfaceSend()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 来源系统	
		/// U9接口发送服务.Misc.来源系统
		/// </summary>
		/// <value></value>
		public System.String SrcSystem
		{
			get
			{
				return this.srcSystem;
			}
			set
			{
				srcSystem = value;
			}
		}
		/// <summary>
		/// 目标系统	
		/// U9接口发送服务.Misc.目标系统
		/// </summary>
		/// <value></value>
		public System.String TargetSystem
		{
			get
			{
				return this.targetSystem;
			}
			set
			{
				targetSystem = value;
			}
		}
		/// <summary>
		/// 队列名称	
		/// U9接口发送服务.Misc.队列名称
		/// </summary>
		/// <value></value>
		public System.String QueueName
		{
			get
			{
				return this.queueName;
			}
			set
			{
				queueName = value;
			}
		}
		/// <summary>
		/// 接口编码	
		/// U9接口发送服务.Misc.接口编码
		/// </summary>
		/// <value></value>
		public System.String InterfaceCode
		{
			get
			{
				return this.interfaceCode;
			}
			set
			{
				interfaceCode = value;
			}
		}
		/// <summary>
		/// 接口名称	
		/// U9接口发送服务.Misc.接口名称
		/// </summary>
		/// <value></value>
		public System.String InterfaceName
		{
			get
			{
				return this.interfaceName;
			}
			set
			{
				interfaceName = value;
			}
		}
		/// <summary>
		/// 接口URL	
		/// U9接口发送服务.Misc.接口URL
		/// </summary>
		/// <value></value>
		public System.String InterfaceUrl
		{
			get
			{
				return this.interfaceUrl;
			}
			set
			{
				interfaceUrl = value;
			}
		}
		/// <summary>
		/// 接口描述	
		/// U9接口发送服务.Misc.接口描述
		/// </summary>
		/// <value></value>
		public System.String InterfaceDesc
		{
			get
			{
				return this.interfaceDesc;
			}
			set
			{
				interfaceDesc = value;
			}
		}
		/// <summary>
		/// 接口JSON数据串	
		/// U9接口发送服务.Misc.接口JSON数据串
		/// </summary>
		/// <value></value>
		public System.String DataJson
		{
			get
			{
				return this.dataJson;
			}
			set
			{
				dataJson = value;
			}
		}
		/// <summary>
		/// SrcID	
		/// U9接口发送服务.Misc.SrcID
		/// </summary>
		/// <value></value>
		public System.String SrcID
		{
			get
			{
				return this.srcID;
			}
			set
			{
				srcID = value;
			}
		}
		/// <summary>
		/// 是否已发送	
		/// U9接口发送服务.Misc.是否已发送
		/// </summary>
		/// <value></value>
		public System.String IsSend
		{
			get
			{
				return this.isSend;
			}
			set
			{
				isSend = value;
			}
		}
		/// <summary>
		/// 发送时间	
		/// U9接口发送服务.Misc.发送时间
		/// </summary>
		/// <value></value>
		public System.String SendTime
		{
			get
			{
				return this.sendTime;
			}
			set
			{
				sendTime = value;
			}
		}
		/// <summary>
		/// 发送次数	
		/// U9接口发送服务.Misc.发送次数
		/// </summary>
		/// <value></value>
		public System.Int32 SendCount
		{
			get
			{
				return this.sendCount;
			}
			set
			{
				sendCount = value;
			}
		}
		/// <summary>
		/// 发送结果	
		/// U9接口发送服务.Misc.发送结果
		/// </summary>
		/// <value></value>
		public System.String SuccessMsg
		{
			get
			{
				return this.successMsg;
			}
			set
			{
				successMsg = value;
			}
		}
		/// <summary>
		/// 失败原因	
		/// U9接口发送服务.Misc.失败原因
		/// </summary>
		/// <value></value>
		public System.String FailMsg
		{
			get
			{
				return this.failMsg;
			}
			set
			{
				failMsg = value;
			}
		}
	    #endregion
		
	    #region do method 
		[Transaction(UFSoft.UBF.Transactions.TransactionOption.Required)]
		[Logger]
		[Authorize]
		public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
		{	
		    BaseStrategy selector = Select();	
				UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result =  (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)selector.Execute(this);	
		    
			return result ; 
		}			
	    #endregion 					
	} 		
}
