namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateAssetCard partial 
	/// </summary>	
	public partial class CreateAssetCard 
	{	
		internal BaseStrategy Select()
		{
			return new CreateAssetCardImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateAssetCardImpementStrategy : BaseStrategy
	{
		public CreateAssetCardImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateAssetCard bpObj = (CreateAssetCard)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}