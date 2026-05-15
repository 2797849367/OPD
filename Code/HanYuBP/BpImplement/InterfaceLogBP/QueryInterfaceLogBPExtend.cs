namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP
{
	using System;
	using System.Collections.Generic;
	using System.Text; 
	using UFSoft.UBF.AopFrame;	
	using UFSoft.UBF.Util.Context;

	/// <summary>
	/// QueryInterfaceLogBP partial 
	/// </summary>	
	public partial class QueryInterfaceLogBP 
	{	
		internal BaseStrategy Select()
		{
			return new QueryInterfaceLogBPImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class QueryInterfaceLogBPImpementStrategy : BaseStrategy
	{
		public QueryInterfaceLogBPImpementStrategy() { }

		public override object Do(object obj)
		{						
			QueryInterfaceLogBP bpObj = (QueryInterfaceLogBP)obj;
            List<InterfaceLogData> DataList = new List<InterfaceLogData>(); 
            UFIDA.U9.Cust.HanYu.InterfaceLogBE.InterfaceLog.EntityList logEL = UFIDA.U9.Cust.HanYu.InterfaceLogBE.InterfaceLog.Finder.FindAll("1=1 ");
            if (logEL != null && logEL.Count > 0)
            { 
                foreach (UFIDA.U9.Cust.HanYu.InterfaceLogBE.InterfaceLog log in logEL)
                {
                    InterfaceLogData Data = new InterfaceLogData();
                    Data.ID = log.ID;
                    Data.EntCode = log.EntCode; 
                    Data.CultureName = log.CultureName;
                    Data.OrgCode = log.OrgCode;
                    Data.UserCode = log.UserCode;
                    Data.InterfaceType = log.InterfaceType;
                    Data.SourceSystem = log.SourceSystem;
                    Data.TargetSystem = log.TargetSystem; 
                    Data.QueueName = log.QueueName;
                    Data.InterfaceCode = log.InterfaceCode;
                    Data.InterfaceName = log.InterfaceName;
                    Data.InterfaceUrl = log.InterfaceUrl;
                    Data.InterfaceDesc = log.InterfaceDesc;
                    Data.DataJson = log.DataJson; 
                    Data.IsDeal = log.IsDeal; 
                    Data.DealTime = log.DealTime; 
                    Data.DealCount = log.DealCount;
                    Data.DealMsg = log.DealMsg;
                    Data.FailMsg = log.FailMsg; 
                    DataList.Add(Data); 
                }
            }
            return DataList;
        }		
	}

	#endregion
	
	
}