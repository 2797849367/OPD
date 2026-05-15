namespace UFIDA.U9.Cust.HanYu.CreateDocSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreatePMRCV partial 
	/// </summary>	
	public partial class CreatePMRCV 
	{	
		internal BaseStrategy Select()
		{
			return new CreatePMRCVImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreatePMRCVImpementStrategy : BaseStrategy
	{
		public CreatePMRCVImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreatePMRCV bpObj = (CreatePMRCV)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}