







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
    ///  ICreateRcv Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateRcv
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String businessDate, System.String supplierCode, System.String tCCode, System.String purOperCode, System.String purDeptCode, System.String srcDocType, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.RcvLineMDTOData> lines, System.String memo, System.String srcID, System.String status, System.String docNo, System.String aCCode, System.String confirmDate, System.String deliverBillNo, System.String rtnCustomerCode, System.String isTaxPrice);
    }

    /// <summary>
    ///  CreateRcvStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateRcvStub : ISVStubBase, ICreateRcv
    {
        #region ICreateRcv Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String docTypeCode, System.String businessDate, System.String supplierCode, System.String tCCode, System.String purOperCode, System.String purDeptCode, System.String srcDocType, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.RcvLineMDTOData> lines, System.String memo, System.String srcID, System.String status, System.String docNo, System.String aCCode, System.String confirmDate, System.String deliverBillNo, System.String rtnCustomerCode, System.String isTaxPrice)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, docTypeCode, businessDate, supplierCode, tCCode, purOperCode, purDeptCode, srcDocType, descFlexFieldInfo, lines, memo, srcID, status, docNo, aCCode, confirmDate, deliverBillNo, rtnCustomerCode, isTaxPrice);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String docTypeCode, System.String businessDate, System.String supplierCode, System.String tCCode, System.String purOperCode, System.String purDeptCode, System.String srcDocType, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.RcvLineMDTOData> lines, System.String memo, System.String srcID, System.String status, System.String docNo, System.String aCCode, System.String confirmDate, System.String deliverBillNo, System.String rtnCustomerCode, System.String isTaxPrice)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateRcv");                
                CreateRcv objectRef = new CreateRcv();
				objectRef.DocTypeCode = docTypeCode;
				objectRef.BusinessDate = businessDate;
				objectRef.SupplierCode = supplierCode;
				objectRef.TCCode = tCCode;
				objectRef.PurOperCode = purOperCode;
				objectRef.PurDeptCode = purDeptCode;
				objectRef.SrcDocType = srcDocType;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.Lines = lines;
				objectRef.Memo = memo;
				objectRef.SrcID = srcID;
				objectRef.Status = status;
				objectRef.DocNo = docNo;
				objectRef.ACCode = aCCode;
				objectRef.ConfirmDate = confirmDate;
				objectRef.DeliverBillNo = deliverBillNo;
				objectRef.RtnCustomerCode = rtnCustomerCode;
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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateRcv");
            }
        }
	#endregion
    }
}
