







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
    ///  ICreateAPBillHead Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateAPBillHead
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String docNo, System.String businessDate, System.String supplierCode, System.String supplierSiteCode, System.String invoiceNum, System.String invoiceDate, System.String receiveInvoiceDate, System.String aCCode, System.String accrueDate, System.String accrueTerm, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String status, List<UFIDA.U9.Cust.HanYu.InterfaceSV.APBillLineMDOTData> lines, System.String taxFreeLicense, System.String bizOrg, System.String settleOrg, System.String matchLayer);
    }

    /// <summary>
    ///  CreateAPBillHeadStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateAPBillHeadStub : ISVStubBase, ICreateAPBillHead
    {
        #region ICreateAPBillHead Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String docTypeCode, System.String docNo, System.String businessDate, System.String supplierCode, System.String supplierSiteCode, System.String invoiceNum, System.String invoiceDate, System.String receiveInvoiceDate, System.String aCCode, System.String accrueDate, System.String accrueTerm, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String status, List<UFIDA.U9.Cust.HanYu.InterfaceSV.APBillLineMDOTData> lines, System.String taxFreeLicense, System.String bizOrg, System.String settleOrg, System.String matchLayer)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, docTypeCode, docNo, businessDate, supplierCode, supplierSiteCode, invoiceNum, invoiceDate, receiveInvoiceDate, aCCode, accrueDate, accrueTerm, memo, srcID, descFlexFieldInfo, status, lines, taxFreeLicense, bizOrg, settleOrg, matchLayer);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String docTypeCode, System.String docNo, System.String businessDate, System.String supplierCode, System.String supplierSiteCode, System.String invoiceNum, System.String invoiceDate, System.String receiveInvoiceDate, System.String aCCode, System.String accrueDate, System.String accrueTerm, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String status, List<UFIDA.U9.Cust.HanYu.InterfaceSV.APBillLineMDOTData> lines, System.String taxFreeLicense, System.String bizOrg, System.String settleOrg, System.String matchLayer)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateAPBillHead");                
                CreateAPBillHead objectRef = new CreateAPBillHead();
				objectRef.DocTypeCode = docTypeCode;
				objectRef.DocNo = docNo;
				objectRef.BusinessDate = businessDate;
				objectRef.SupplierCode = supplierCode;
				objectRef.SupplierSiteCode = supplierSiteCode;
				objectRef.InvoiceNum = invoiceNum;
				objectRef.InvoiceDate = invoiceDate;
				objectRef.ReceiveInvoiceDate = receiveInvoiceDate;
				objectRef.ACCode = aCCode;
				objectRef.AccrueDate = accrueDate;
				objectRef.AccrueTerm = accrueTerm;
				objectRef.Memo = memo;
				objectRef.SrcID = srcID;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.Status = status;
				objectRef.Lines = lines;
				objectRef.TaxFreeLicense = taxFreeLicense;
				objectRef.BizOrg = bizOrg;
				objectRef.SettleOrg = settleOrg;
				objectRef.MatchLayer = matchLayer;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateAPBillHead");
            }
        }
	#endregion
    }
}
