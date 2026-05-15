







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
    ///  ICreateSO Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateSO
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String docNo, System.String businessDate, System.String status, System.String customerCode, System.String tCCode, System.String aCCode, System.String operCode, System.String deptCode, System.String srcDocType, System.String customerPONo, System.String tradePathCode, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.SOLineMDTOData> lines, System.String isTaxPrice);
    }

    /// <summary>
    ///  CreateSOStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateSOStub : ISVStubBase, ICreateSO
    {
        #region ICreateSO Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String docTypeCode, System.String docNo, System.String businessDate, System.String status, System.String customerCode, System.String tCCode, System.String aCCode, System.String operCode, System.String deptCode, System.String srcDocType, System.String customerPONo, System.String tradePathCode, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.SOLineMDTOData> lines, System.String isTaxPrice)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, docTypeCode, docNo, businessDate, status, customerCode, tCCode, aCCode, operCode, deptCode, srcDocType, customerPONo, tradePathCode, memo, srcID, descFlexFieldInfo, lines, isTaxPrice);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String docTypeCode, System.String docNo, System.String businessDate, System.String status, System.String customerCode, System.String tCCode, System.String aCCode, System.String operCode, System.String deptCode, System.String srcDocType, System.String customerPONo, System.String tradePathCode, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.SOLineMDTOData> lines, System.String isTaxPrice)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateSO");                
                CreateSO objectRef = new CreateSO();
				objectRef.DocTypeCode = docTypeCode;
				objectRef.DocNo = docNo;
				objectRef.BusinessDate = businessDate;
				objectRef.Status = status;
				objectRef.CustomerCode = customerCode;
				objectRef.TCCode = tCCode;
				objectRef.ACCode = aCCode;
				objectRef.OperCode = operCode;
				objectRef.DeptCode = deptCode;
				objectRef.SrcDocType = srcDocType;
				objectRef.CustomerPONo = customerPONo;
				objectRef.TradePathCode = tradePathCode;
				objectRef.Memo = memo;
				objectRef.SrcID = srcID;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.Lines = lines;
				objectRef.IsTaxPrice = isTaxPrice;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateSO");
            }
        }
	#endregion
    }
}
