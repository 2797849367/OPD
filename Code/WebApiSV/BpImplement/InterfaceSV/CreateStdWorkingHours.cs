





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 创建定额工时服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreateStdWorkingHours
	{
	    #region Fields
		private System.String fromDate;
		private System.String toDate;
		private System.String dept;
		private System.String itemCode;
		private System.String productionLine;
		private System.String uOMCode;
		private System.String runLaborHours;
		private System.String runMachineHours;
		private System.String setupLaborHours;
		private System.String setupMachineHours;
		private System.String idleHours;
		private System.String srcID;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreateStdWorkingHours()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 从日期	
		/// 创建定额工时服务.Misc.从日期
		/// </summary>
		/// <value></value>
		public System.String FromDate
		{
			get
			{
				return this.fromDate;
			}
			set
			{
				fromDate = value;
			}
		}
		/// <summary>
		/// 到日期	
		/// 创建定额工时服务.Misc.到日期
		/// </summary>
		/// <value></value>
		public System.String ToDate
		{
			get
			{
				return this.toDate;
			}
			set
			{
				toDate = value;
			}
		}
		/// <summary>
		/// 部门	
		/// 创建定额工时服务.Misc.部门
		/// </summary>
		/// <value></value>
		public System.String Dept
		{
			get
			{
				return this.dept;
			}
			set
			{
				dept = value;
			}
		}
		/// <summary>
		/// 料品编号	
		/// 创建定额工时服务.Misc.料品编号
		/// </summary>
		/// <value></value>
		public System.String ItemCode
		{
			get
			{
				return this.itemCode;
			}
			set
			{
				itemCode = value;
			}
		}
		/// <summary>
		/// 生产线编号	
		/// 创建定额工时服务.Misc.生产线编号
		/// </summary>
		/// <value></value>
		public System.String ProductionLine
		{
			get
			{
				return this.productionLine;
			}
			set
			{
				productionLine = value;
			}
		}
		/// <summary>
		/// 时间单位编号	
		/// 创建定额工时服务.Misc.时间单位编号
		/// </summary>
		/// <value></value>
		public System.String UOMCode
		{
			get
			{
				return this.uOMCode;
			}
			set
			{
				uOMCode = value;
			}
		}
		/// <summary>
		/// 加工工时	
		/// 创建定额工时服务.Misc.加工工时
		/// </summary>
		/// <value></value>
		public System.String RunLaborHours
		{
			get
			{
				return this.runLaborHours;
			}
			set
			{
				runLaborHours = value;
			}
		}
		/// <summary>
		/// 加工机时	
		/// 创建定额工时服务.Misc.加工机时
		/// </summary>
		/// <value></value>
		public System.String RunMachineHours
		{
			get
			{
				return this.runMachineHours;
			}
			set
			{
				runMachineHours = value;
			}
		}
		/// <summary>
		/// 准备工时	
		/// 创建定额工时服务.Misc.准备工时
		/// </summary>
		/// <value></value>
		public System.String SetupLaborHours
		{
			get
			{
				return this.setupLaborHours;
			}
			set
			{
				setupLaborHours = value;
			}
		}
		/// <summary>
		/// 准备机时	
		/// 创建定额工时服务.Misc.准备机时
		/// </summary>
		/// <value></value>
		public System.String SetupMachineHours
		{
			get
			{
				return this.setupMachineHours;
			}
			set
			{
				setupMachineHours = value;
			}
		}
		/// <summary>
		/// 空闲时间	
		/// 创建定额工时服务.Misc.空闲时间
		/// </summary>
		/// <value></value>
		public System.String IdleHours
		{
			get
			{
				return this.idleHours;
			}
			set
			{
				idleHours = value;
			}
		}
		/// <summary>
		/// SrcID	
		/// 创建定额工时服务.Misc.SrcID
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
	    #endregion
		
	    #region do method 
		[Transaction(UFSoft.UBF.Transactions.TransactionOption.Supported)]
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
