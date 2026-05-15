



#region Using directives

using System;
using System.Collections.Generic;
using System.Text;

#endregion

namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP {

	public partial class InterfaceLogData{

		#region Constructor
		/// <summary>
		/// Constructor with Full Argument 
		/// </summary>
		public InterfaceLogData(  System.String entCode  , System.String cultureName  , System.String orgCode  , System.String userCode  , UFIDA.U9.Cust.HanYu.InterfaceLogBE.InterfaceTypeEnum interfaceType  , System.String sourceSystem  , System.String targetSystem  , System.String queueName  , System.String interfaceCode  , System.String interfaceName  , System.String interfaceUrl  , System.String interfaceDesc  , System.String dataJson  , System.String isDeal  , System.DateTime dealTime  , System.Int32 dealCount  , System.String dealMsg  , System.String failMsg  , System.Int64 iD  )
		{
			this.EntCode = entCode;
			this.CultureName = cultureName;
			this.OrgCode = orgCode;
			this.UserCode = userCode;
			this.InterfaceType = interfaceType;
			this.SourceSystem = sourceSystem;
			this.TargetSystem = targetSystem;
			this.QueueName = queueName;
			this.InterfaceCode = interfaceCode;
			this.InterfaceName = interfaceName;
			this.InterfaceUrl = interfaceUrl;
			this.InterfaceDesc = interfaceDesc;
			this.DataJson = dataJson;
			this.IsDeal = isDeal;
			this.DealTime = dealTime;
			this.DealCount = dealCount;
			this.DealMsg = dealMsg;
			this.FailMsg = failMsg;
			this.ID = iD;
		}
		#endregion	






		#region Model Methods
		#endregion

	}
}
