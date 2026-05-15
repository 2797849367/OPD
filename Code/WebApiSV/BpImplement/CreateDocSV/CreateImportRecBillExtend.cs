namespace UFIDA.U9.Cust.HanYu.CreateDocSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateImportRecBill partial 
	/// </summary>	
	public partial class CreateImportRecBill 
	{	
		internal BaseStrategy Select()
		{
			return new CreateImportRecBillImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateImportRecBillImpementStrategy : BaseStrategy
	{
		public CreateImportRecBillImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateImportRecBill bpObj = (CreateImportRecBill)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}