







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
    ///  ICreateCompleteRpts Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateCompleteRpts
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String businessDate, System.String handleDeptCode, System.String handlePersonCode, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String status, System.String docNo, System.String mO, System.String lotCode, System.String completeDate, System.String completeQty, System.String whCode, System.String binCode);
    }

    /// <summary>
    ///  CreateCompleteRptsStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateCompleteRptsStub : ISVStubBase, ICreateCompleteRpts
    {
        #region ICreateCompleteRpts Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String docTypeCode, System.String businessDate, System.String handleDeptCode, System.String handlePersonCode, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String status, System.String docNo, System.String mO, System.String lotCode, System.String completeDate, System.String completeQty, System.String whCode, System.String binCode)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, docTypeCode, businessDate, handleDeptCode, handlePersonCode, memo, srcID, descFlexFieldInfo, status, docNo, mO, lotCode, completeDate, completeQty, whCode, binCode);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String docTypeCode, System.String businessDate, System.String handleDeptCode, System.String handlePersonCode, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String status, System.String docNo, System.String mO, System.String lotCode, System.String completeDate, System.String completeQty, System.String whCode, System.String binCode)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateCompleteRpts");                
                CreateCompleteRpts objectRef = new CreateCompleteRpts();
				objectRef.DocTypeCode = docTypeCode;
				objectRef.BusinessDate = businessDate;
				objectRef.HandleDeptCode = handleDeptCode;
				objectRef.HandlePersonCode = handlePersonCode;
				objectRef.Memo = memo;
				objectRef.SrcID = srcID;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.Status = status;
				objectRef.DocNo = docNo;
				objectRef.MO = mO;
				objectRef.LotCode = lotCode;
				objectRef.CompleteDate = completeDate;
				objectRef.CompleteQty = completeQty;
				objectRef.WhCode = whCode;
				objectRef.BinCode = binCode;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateCompleteRpts");
            }
        }
	#endregion
    }
}
