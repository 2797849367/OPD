







namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections;
	using System.Collections.Generic;
	using System.ServiceModel;
	using System.Runtime.Serialization;
	using System.IO;
	using UFSoft.UBF.Util.Context;
	using UFSoft.UBF;
	using UFSoft.UBF.Exceptions;
	using UFSoft.UBF.Service.Base ;

    /// <summary>
    ///  IInterfaceSend Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface IInterfaceSend
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String srcSystem, System.String targetSystem, System.String queueName, System.String interfaceCode, System.String interfaceName, System.String interfaceUrl, System.String interfaceDesc, System.String dataJson, System.String srcID, System.String isSend, System.String sendTime, System.Int32 sendCount, System.String successMsg, System.String failMsg);
    }

    /// <summary>
    ///  InterfaceSendStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class InterfaceSendStub : ISVStubBase, IInterfaceSend
    {
        #region IInterfaceSend Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String srcSystem, System.String targetSystem, System.String queueName, System.String interfaceCode, System.String interfaceName, System.String interfaceUrl, System.String interfaceDesc, System.String dataJson, System.String srcID, System.String isSend, System.String sendTime, System.Int32 sendCount, System.String successMsg, System.String failMsg)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, srcSystem, targetSystem, queueName, interfaceCode, interfaceName, interfaceUrl, interfaceDesc, dataJson, srcID, isSend, sendTime, sendCount, successMsg, failMsg);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String srcSystem, System.String targetSystem, System.String queueName, System.String interfaceCode, System.String interfaceName, System.String interfaceUrl, System.String interfaceDesc, System.String dataJson, System.String srcID, System.String isSend, System.String sendTime, System.Int32 sendCount, System.String successMsg, System.String failMsg)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.InterfaceSend");                
                InterfaceSend objectRef = new InterfaceSend();
				objectRef.SrcSystem = srcSystem;
				objectRef.TargetSystem = targetSystem;
				objectRef.QueueName = queueName;
				objectRef.InterfaceCode = interfaceCode;
				objectRef.InterfaceName = interfaceName;
				objectRef.InterfaceUrl = interfaceUrl;
				objectRef.InterfaceDesc = interfaceDesc;
				objectRef.DataJson = dataJson;
				objectRef.SrcID = srcID;
				objectRef.IsSend = isSend;
				objectRef.SendTime = sendTime;
				objectRef.SendCount = sendCount;
				objectRef.SuccessMsg = successMsg;
				objectRef.FailMsg = failMsg;

				//处理返回类型.
				UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = objectRef.Do();
				return result ;

	        }
			catch (System.Exception e)
            {
				DealException(e);
				throw;
            }
            finally
            {
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.InterfaceSend");
            }
        }
	#endregion
    }
}
