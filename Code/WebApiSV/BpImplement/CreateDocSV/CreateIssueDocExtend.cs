namespace UFIDA.U9.Cust.HanYu.CreateDocSV
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// CreateIssueDoc partial 
	/// </summary>	
	public partial class CreateIssueDoc 
	{	
		internal BaseStrategy Select()
		{
			return new CreateIssueDocImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateIssueDocImpementStrategy : BaseStrategy
	{
		public CreateIssueDocImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateIssueDoc bpObj = (CreateIssueDoc)obj;
			
			//get business operation context is as follows
			//IContext context = ContextManager.Context	
			
			//auto generating code end,underside is user custom code
			//and if you Implement replace this Exception Code...
			throw new NotImplementedException();
		}		
	}

	#endregion
	
	
}