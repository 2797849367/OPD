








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
    public interface ICreateStdWorkingHours
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String fromDate, System.String toDate, System.String dept, System.String itemCode, System.String productionLine, System.String uOMCode, System.String runLaborHours, System.String runMachineHours, System.String setupLaborHours, System.String setupMachineHours, System.String idleHours, System.String srcID);
    }

    [Serializable]    
    public class CreateStdWorkingHoursProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateStdWorkingHours
    {
	#region Fields	
				private System.String fromDate ;
						private System.String toDate ;
						private System.String dept ;
						private System.String itemCode ;
						private System.String productionLine ;
						private System.String uOMCode ;
						private System.String runLaborHours ;
						private System.String runMachineHours ;
						private System.String setupLaborHours ;
						private System.String setupMachineHours ;
						private System.String idleHours ;
						private System.String srcID ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 从日期 (该属性可为空,且无默认值)
		/// 创建定额工时服务.Misc.从日期
		/// </summary>
		/// <value>System.String</value>
		public System.String FromDate
		{
			get	
			{	
				return this.fromDate;
			}

			set	
			{	
				this.fromDate = value;	
			}
		}		
						

		/// <summary>
		/// 到日期 (该属性可为空,且无默认值)
		/// 创建定额工时服务.Misc.到日期
		/// </summary>
		/// <value>System.String</value>
		public System.String ToDate
		{
			get	
			{	
				return this.toDate;
			}

			set	
			{	
				this.toDate = value;	
			}
		}		
						

		/// <summary>
		/// 部门 (该属性可为空,且无默认值)
		/// 创建定额工时服务.Misc.部门
		/// </summary>
		/// <value>System.String</value>
		public System.String Dept
		{
			get	
			{	
				return this.dept;
			}

			set	
			{	
				this.dept = value;	
			}
		}		
						

		/// <summary>
		/// 料品编号 (该属性可为空,且无默认值)
		/// 创建定额工时服务.Misc.料品编号
		/// </summary>
		/// <value>System.String</value>
		public System.String ItemCode
		{
			get	
			{	
				return this.itemCode;
			}

			set	
			{	
				this.itemCode = value;	
			}
		}		
						

		/// <summary>
		/// 生产线编号 (该属性可为空,且无默认值)
		/// 创建定额工时服务.Misc.生产线编号
		/// </summary>
		/// <value>System.String</value>
		public System.String ProductionLine
		{
			get	
			{	
				return this.productionLine;
			}

			set	
			{	
				this.productionLine = value;	
			}
		}		
						

		/// <summary>
		/// 时间单位编号 (该属性可为空,且无默认值)
		/// 创建定额工时服务.Misc.时间单位编号
		/// </summary>
		/// <value>System.String</value>
		public System.String UOMCode
		{
			get	
			{	
				return this.uOMCode;
			}

			set	
			{	
				this.uOMCode = value;	
			}
		}		
						

		/// <summary>
		/// 加工工时 (该属性可为空,且无默认值)
		/// 创建定额工时服务.Misc.加工工时
		/// </summary>
		/// <value>System.String</value>
		public System.String RunLaborHours
		{
			get	
			{	
				return this.runLaborHours;
			}

			set	
			{	
				this.runLaborHours = value;	
			}
		}		
						

		/// <summary>
		/// 加工机时 (该属性可为空,且无默认值)
		/// 创建定额工时服务.Misc.加工机时
		/// </summary>
		/// <value>System.String</value>
		public System.String RunMachineHours
		{
			get	
			{	
				return this.runMachineHours;
			}

			set	
			{	
				this.runMachineHours = value;	
			}
		}		
						

		/// <summary>
		/// 准备工时 (该属性可为空,且无默认值)
		/// 创建定额工时服务.Misc.准备工时
		/// </summary>
		/// <value>System.String</value>
		public System.String SetupLaborHours
		{
			get	
			{	
				return this.setupLaborHours;
			}

			set	
			{	
				this.setupLaborHours = value;	
			}
		}		
						

		/// <summary>
		/// 准备机时 (该属性可为空,且无默认值)
		/// 创建定额工时服务.Misc.准备机时
		/// </summary>
		/// <value>System.String</value>
		public System.String SetupMachineHours
		{
			get	
			{	
				return this.setupMachineHours;
			}

			set	
			{	
				this.setupMachineHours = value;	
			}
		}		
						

		/// <summary>
		/// 空闲时间 (该属性可为空,且无默认值)
		/// 创建定额工时服务.Misc.空闲时间
		/// </summary>
		/// <value>System.String</value>
		public System.String IdleHours
		{
			get	
			{	
				return this.idleHours;
			}

			set	
			{	
				this.idleHours = value;	
			}
		}		
						

		/// <summary>
		/// SrcID (该属性可为空,且无默认值)
		/// 创建定额工时服务.Misc.SrcID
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
			
	#endregion	


	#region Constructors
        public CreateStdWorkingHoursProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateStdWorkingHours>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateStdWorkingHours>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateStdWorkingHours>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateStdWorkingHours channel = oChannel as ICreateStdWorkingHours;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , fromDate, toDate, dept, itemCode, productionLine, uOMCode, runLaborHours, runMachineHours, setupLaborHours, setupMachineHours, idleHours, srcID);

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

