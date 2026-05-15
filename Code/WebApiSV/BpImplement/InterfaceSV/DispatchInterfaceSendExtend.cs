namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// DispatchInterfaceSend partial 
	/// </summary>	
	public partial class DispatchInterfaceSend 
	{	
		internal BaseStrategy Select()
		{
			return new DispatchInterfaceSendImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class DispatchInterfaceSendImpementStrategy : BaseStrategy
	{
		public DispatchInterfaceSendImpementStrategy() { }

		public override object Do(object obj)
		{						
			DispatchInterfaceSend bpObj = (DispatchInterfaceSend)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}