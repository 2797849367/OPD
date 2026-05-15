namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateCompleteRpts partial 
	/// </summary>	
	public partial class CreateCompleteRpts 
	{	
		internal BaseStrategy Select()
		{
			return new CreateCompleteRptsImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateCompleteRptsImpementStrategy : BaseStrategy
	{
		public CreateCompleteRptsImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateCompleteRpts bpObj = (CreateCompleteRpts)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}