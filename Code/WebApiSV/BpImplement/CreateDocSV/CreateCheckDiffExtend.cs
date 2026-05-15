namespace UFIDA.U9.Cust.HanYu.CreateDocSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateCheckDiff partial 
	/// </summary>	
	public partial class CreateCheckDiff 
	{	
		internal BaseStrategy Select()
		{
			return new CreateCheckDiffImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateCheckDiffImpementStrategy : BaseStrategy
	{
		public CreateCheckDiffImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateCheckDiff bpObj = (CreateCheckDiff)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}