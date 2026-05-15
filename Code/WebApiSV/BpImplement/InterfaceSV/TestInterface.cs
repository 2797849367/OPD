





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 测试接口服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class TestInterface
	{
	    #region Fields
		private System.String data;
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData> descFlexField;
		private System.String sql;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public TestInterface()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 传递数据	
		/// 测试接口服务.Misc.传递数据
		/// </summary>
		/// <value></value>
		public System.String Data
		{
			get
			{
				return this.data;
			}
			set
			{
				data = value;
			}
		}
		/// <summary>
		/// 实体扩展字段数据集合	
		/// 测试接口服务.Misc.实体扩展字段数据集合
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData> DescFlexField
		{
			get
			{
				return this.descFlexField;
			}
			set
			{
				descFlexField = value;
			}
		}
		/// <summary>
		/// SQL	
		/// 测试接口服务.Misc.SQL
		/// </summary>
		/// <value></value>
		public System.String Sql
		{
			get
			{
				return this.sql;
			}
			set
			{
				sql = value;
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
