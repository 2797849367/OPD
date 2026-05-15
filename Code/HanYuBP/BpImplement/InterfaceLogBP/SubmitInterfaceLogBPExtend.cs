namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// SubmitInterfaceLogBP partial 
	/// </summary>	
	public partial class SubmitInterfaceLogBP 
	{	
		internal BaseStrategy Select()
		{
			return new SubmitInterfaceLogBPImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class SubmitInterfaceLogBPImpementStrategy : BaseStrategy
	{
		public SubmitInterfaceLogBPImpementStrategy() { }

		public override object Do(object obj)
		{						
			SubmitInterfaceLogBP bpObj = (SubmitInterfaceLogBP)obj; 
            return ""; 
		}		
	}

	#endregion
	
	
}