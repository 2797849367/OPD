namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreatePO partial 
	/// </summary>	
	public partial class CreatePO 
	{	
		internal BaseStrategy Select()
		{
			return new CreatePOImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreatePOImpementStrategy : BaseStrategy
	{
		public CreatePOImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreatePO bpObj = (CreatePO)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}