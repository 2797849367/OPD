namespace UFIDA.U9.Cust.HanYu.CreateDocSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateImportPayBill partial 
	/// </summary>	
	public partial class CreateImportPayBill 
	{	
		internal BaseStrategy Select()
		{
			return new CreateImportPayBillImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateImportPayBillImpementStrategy : BaseStrategy
	{
		public CreateImportPayBillImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateImportPayBill bpObj = (CreateImportPayBill)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}