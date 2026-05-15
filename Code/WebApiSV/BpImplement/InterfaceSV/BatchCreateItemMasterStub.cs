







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
    ///  IBatchCreateItemMaster Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface IBatchCreateItemMaster
    {
	[OperationContract()]
        List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> Do(UFSoft.UBF.Service.ISVContext context ,List<UFIDA.U9.Cust.HanYu.InterfaceSV.ItemMasterMDTOData> data, System.String isSendObj);
    }

    /// <summary>
    ///  BatchCreateItemMasterStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class BatchCreateItemMasterStub : ISVStubBase, IBatchCreateItemMaster
    {
        #region IBatchCreateItemMaster Members

        //[OperationBehavior]
        public List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> Do(UFSoft.UBF.Service.ISVContext context , List<UFIDA.U9.Cust.HanYu.InterfaceSV.ItemMasterMDTOData> data, System.String isSendObj)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, data, isSendObj);
        }
        
        //[OperationBehavior]
        public List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> DoEx(ICommonDataContract commonData, List<UFIDA.U9.Cust.HanYu.InterfaceSV.ItemMasterMDTOData> data, System.String isSendObj)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.BatchCreateItemMaster");                
                BatchCreateItemMaster objectRef = new BatchCreateItemMaster();
				objectRef.Data = data;
				objectRef.IsSendObj = isSendObj;

				//处理返回类型.
				List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> result = objectRef.Do();
				return result ;

	        }
			catch (System.Exception e)
            {
				DealException(e);
				throw;
            }
            finally
            {
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.BatchCreateItemMaster");
            }
        }
	#endregion
    }
}
