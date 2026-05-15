namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// TestInterface partial 
	/// </summary>	
	public partial class TestInterface 
	{	
		internal BaseStrategy Select()
		{
			return new TestInterfaceImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class TestInterfaceImpementStrategy : BaseStrategy
	{
		public TestInterfaceImpementStrategy() { }

		public override object Do(object obj)
		{						
			TestInterface bpObj = (TestInterface)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}