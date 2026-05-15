namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateAPBillHead partial 
	/// </summary>	
	public partial class CreateAPBillHead 
	{	
		internal BaseStrategy Select()
		{
			return new CreateAPBillHeadImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateAPBillHeadImpementStrategy : BaseStrategy
	{
		public CreateAPBillHeadImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateAPBillHead bpObj = (CreateAPBillHead)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}