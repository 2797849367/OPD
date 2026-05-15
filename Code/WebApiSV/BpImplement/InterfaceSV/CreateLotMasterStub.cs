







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
    ///  ICreateLotMaster Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateLotMaster
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String usingOrg, System.String itemCode, System.String lotCode, System.String lotCodingRule, System.String wHCode, System.String supplierCode, System.String validDate, System.String effectiveDatetime, System.String invalidTime, System.String customerCode, System.String description, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String srcID);
    }

    /// <summary>
    ///  CreateLotMasterStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateLotMasterStub : ISVStubBase, ICreateLotMaster
    {
        #region ICreateLotMaster Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String usingOrg, System.String itemCode, System.String lotCode, System.String lotCodingRule, System.String wHCode, System.String supplierCode, System.String validDate, System.String effectiveDatetime, System.String invalidTime, System.String customerCode, System.String description, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String srcID)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, usingOrg, itemCode, lotCode, lotCodingRule, wHCode, supplierCode, validDate, effectiveDatetime, invalidTime, customerCode, description, descFlexFieldInfo, srcID);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String usingOrg, System.String itemCode, System.String lotCode, System.String lotCodingRule, System.String wHCode, System.String supplierCode, System.String validDate, System.String effectiveDatetime, System.String invalidTime, System.String customerCode, System.String description, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String srcID)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateLotMaster");                
                CreateLotMaster objectRef = new CreateLotMaster();
				objectRef.UsingOrg = usingOrg;
				objectRef.ItemCode = itemCode;
				objectRef.LotCode = lotCode;
				objectRef.LotCodingRule = lotCodingRule;
				objectRef.WHCode = wHCode;
				objectRef.SupplierCode = supplierCode;
				objectRef.ValidDate = validDate;
				objectRef.EffectiveDatetime = effectiveDatetime;
				objectRef.InvalidTime = invalidTime;
				objectRef.CustomerCode = customerCode;
				objectRef.Description = description;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.SrcID = srcID;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateLotMaster");
            }
        }
	#endregion
    }
}
