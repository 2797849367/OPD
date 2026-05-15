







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
    ///  ICreateMiscShip Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateMiscShip
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String docNo, System.String businessDate, System.String memo, System.String srcDocType, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String srcID, List<UFIDA.U9.Cust.HanYu.InterfaceSV.MiscShipLDTOData> lines, System.String status);
    }

    /// <summary>
    ///  CreateMiscShipStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateMiscShipStub : ISVStubBase, ICreateMiscShip
    {
        #region ICreateMiscShip Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String docTypeCode, System.String docNo, System.String businessDate, System.String memo, System.String srcDocType, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String srcID, List<UFIDA.U9.Cust.HanYu.InterfaceSV.MiscShipLDTOData> lines, System.String status)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, docTypeCode, docNo, businessDate, memo, srcDocType, descFlexFieldInfo, srcID, lines, status);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String docTypeCode, System.String docNo, System.String businessDate, System.String memo, System.String srcDocType, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String srcID, List<UFIDA.U9.Cust.HanYu.InterfaceSV.MiscShipLDTOData> lines, System.String status)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateMiscShip");                
                CreateMiscShip objectRef = new CreateMiscShip();
				objectRef.DocTypeCode = docTypeCode;
				objectRef.DocNo = docNo;
				objectRef.BusinessDate = businessDate;
				objectRef.Memo = memo;
				objectRef.SrcDocType = srcDocType;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.SrcID = srcID;
				objectRef.Lines = lines;
				objectRef.Status = status;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateMiscShip");
            }
        }
	#endregion
    }
}
