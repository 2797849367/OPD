namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateLotMaster partial 
	/// </summary>	
	public partial class CreateLotMaster 
	{	
		internal BaseStrategy Select()
		{
			return new CreateLotMasterImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateLotMasterImpementStrategy : BaseStrategy
	{
		public CreateLotMasterImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateLotMaster bpObj = (CreateLotMaster)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}