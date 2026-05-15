namespace UFIDA.U9.Cust.HanYu.CreateBaseSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateSupplier partial 
	/// </summary>	
	public partial class CreateSupplier 
	{	
		internal BaseStrategy Select()
		{
			return new CreateSupplierImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateSupplierImpementStrategy : BaseStrategy
	{
		public CreateSupplierImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateSupplier bpObj = (CreateSupplier)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}