namespace UFIDA.U9.Cust.HanYu.CreateBaseSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateCustomer partial 
	/// </summary>	
	public partial class CreateCustomer 
	{	
		internal BaseStrategy Select()
		{
			return new CreateCustomerImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateCustomerImpementStrategy : BaseStrategy
	{
		public CreateCustomerImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateCustomer bpObj = (CreateCustomer)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}