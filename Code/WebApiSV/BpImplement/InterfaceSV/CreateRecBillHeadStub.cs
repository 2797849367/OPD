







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
    ///  ICreateRecBillHead Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateRecBillHead
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String docNo, System.String businessDate, System.String status, System.String receiver, System.String rC, System.String recObjType, System.String cust, System.String supp, System.String dept, System.String transactor, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.RecBillLineMDTOData> lines, System.String postPeriod, System.String suppSite, System.String custSite, System.String recDate);
    }

    /// <summary>
    ///  CreateRecBillHeadStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateRecBillHeadStub : ISVStubBase, ICreateRecBillHead
    {
        #region ICreateRecBillHead Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String docTypeCode, System.String docNo, System.String businessDate, System.String status, System.String receiver, System.String rC, System.String recObjType, System.String cust, System.String supp, System.String dept, System.String transactor, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.RecBillLineMDTOData> lines, System.String postPeriod, System.String suppSite, System.String custSite, System.String recDate)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, docTypeCode, docNo, businessDate, status, receiver, rC, recObjType, cust, supp, dept, transactor, memo, srcID, descFlexFieldInfo, lines, postPeriod, suppSite, custSite, recDate);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String docTypeCode, System.String docNo, System.String businessDate, System.String status, System.String receiver, System.String rC, System.String recObjType, System.String cust, System.String supp, System.String dept, System.String transactor, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.RecBillLineMDTOData> lines, System.String postPeriod, System.String suppSite, System.String custSite, System.String recDate)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateRecBillHead");                
                CreateRecBillHead objectRef = new CreateRecBillHead();
				objectRef.DocTypeCode = docTypeCode;
				objectRef.DocNo = docNo;
				objectRef.BusinessDate = businessDate;
				objectRef.Status = status;
				objectRef.Receiver = receiver;
				objectRef.RC = rC;
				objectRef.RecObjType = recObjType;
				objectRef.Cust = cust;
				objectRef.Supp = supp;
				objectRef.Dept = dept;
				objectRef.Transactor = transactor;
				objectRef.Memo = memo;
				objectRef.SrcID = srcID;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.Lines = lines;
				objectRef.PostPeriod = postPeriod;
				objectRef.SuppSite = suppSite;
				objectRef.CustSite = custSite;
				objectRef.RecDate = recDate;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateRecBillHead");
            }
        }
	#endregion
    }
}
