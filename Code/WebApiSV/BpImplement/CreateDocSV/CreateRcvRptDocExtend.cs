namespace UFIDA.U9.Cust.HanYu.CreateDocSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateRcvRptDoc partial 
	/// </summary>	
	public partial class CreateRcvRptDoc 
	{	
		internal BaseStrategy Select()
		{
			return new CreateRcvRptDocImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateRcvRptDocImpementStrategy : BaseStrategy
	{
		public CreateRcvRptDocImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateRcvRptDoc bpObj = (CreateRcvRptDoc)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}