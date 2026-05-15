namespace UFIDA.U9.Cust.HanYu.CreateDocSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreatePMRecedeIssueDoc partial 
	/// </summary>	
	public partial class CreatePMRecedeIssueDoc 
	{	
		internal BaseStrategy Select()
		{
			return new CreatePMRecedeIssueDocImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreatePMRecedeIssueDocImpementStrategy : BaseStrategy
	{
		public CreatePMRecedeIssueDocImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreatePMRecedeIssueDoc bpObj = (CreatePMRecedeIssueDoc)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}