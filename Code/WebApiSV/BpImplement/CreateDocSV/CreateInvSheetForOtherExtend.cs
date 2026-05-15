namespace UFIDA.U9.Cust.HanYu.CreateDocSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateInvSheetForOther partial 
	/// </summary>	
	public partial class CreateInvSheetForOther 
	{	
		internal BaseStrategy Select()
		{
			return new CreateInvSheetForOtherImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateInvSheetForOtherImpementStrategy : BaseStrategy
	{
		public CreateInvSheetForOtherImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateInvSheetForOther bpObj = (CreateInvSheetForOther)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}