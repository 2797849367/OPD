namespace UFIDA.U9.Cust.HanYu.CreateBaseSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateItemMaster partial 
	/// </summary>	
	public partial class CreateItemMaster 
	{	
		internal BaseStrategy Select()
		{
			return new CreateItemMasterImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateItemMasterImpementStrategy : BaseStrategy
	{
		public CreateItemMasterImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateItemMaster bpObj = (CreateItemMaster)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}