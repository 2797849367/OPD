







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
    ///  ICreatePR Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreatePR
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String businessDate, System.String tCCode, System.String purOperCode, System.String purDeptCode, System.String srcDocType, List<UFIDA.U9.Cust.HanYu.InterfaceSV.PRLineMDTOData> lines, System.String memo, System.String srcID, System.String status, System.String docNo, System.String aCCode, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo);
    }

    /// <summary>
    ///  CreatePRStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreatePRStub : ISVStubBase, ICreatePR
    {
        #region ICreatePR Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String docTypeCode, System.String businessDate, System.String tCCode, System.String purOperCode, System.String purDeptCode, System.String srcDocType, List<UFIDA.U9.Cust.HanYu.InterfaceSV.PRLineMDTOData> lines, System.String memo, System.String srcID, System.String status, System.String docNo, System.String aCCode, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, docTypeCode, businessDate, tCCode, purOperCode, purDeptCode, srcDocType, lines, memo, srcID, status, docNo, aCCode, descFlexFieldInfo);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String docTypeCode, System.String businessDate, System.String tCCode, System.String purOperCode, System.String purDeptCode, System.String srcDocType, List<UFIDA.U9.Cust.HanYu.InterfaceSV.PRLineMDTOData> lines, System.String memo, System.String srcID, System.String status, System.String docNo, System.String aCCode, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreatePR");                
                CreatePR objectRef = new CreatePR();
				objectRef.DocTypeCode = docTypeCode;
				objectRef.BusinessDate = businessDate;
				objectRef.TCCode = tCCode;
				objectRef.PurOperCode = purOperCode;
				objectRef.PurDeptCode = purDeptCode;
				objectRef.SrcDocType = srcDocType;
				objectRef.Lines = lines;
				objectRef.Memo = memo;
				objectRef.SrcID = srcID;
				objectRef.Status = status;
				objectRef.DocNo = docNo;
				objectRef.ACCode = aCCode;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreatePR");
            }
        }
	#endregion
    }
}
