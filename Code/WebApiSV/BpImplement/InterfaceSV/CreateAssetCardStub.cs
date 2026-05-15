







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
    ///  ICreateAssetCard Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateAssetCard
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String docNo, System.String status, System.String businessDate, System.String startDate, System.String assetCategoryCode, System.String auditDeptCode, System.String ownerDeptCode, System.String ownerCode, System.String qty, System.String uOMCode, System.String createDate, System.String costWithoutTax, System.String salvageType, System.String salvageRatio, System.String isDepreciate, System.String depreciationMethod, System.String useState, System.String usedLifeYear, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String ownerOrgCode, System.String dpBookCode, System.String accumulateImpairment, System.String assetLocation, System.String usedLifePeriod, System.String accumulateUsedPeriods, System.String accumulateDepreciatedPeriods, System.String itemCode, System.String assetName, System.String assetDescription, System.String project);
    }

    /// <summary>
    ///  CreateAssetCardStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateAssetCardStub : ISVStubBase, ICreateAssetCard
    {
        #region ICreateAssetCard Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String docTypeCode, System.String docNo, System.String status, System.String businessDate, System.String startDate, System.String assetCategoryCode, System.String auditDeptCode, System.String ownerDeptCode, System.String ownerCode, System.String qty, System.String uOMCode, System.String createDate, System.String costWithoutTax, System.String salvageType, System.String salvageRatio, System.String isDepreciate, System.String depreciationMethod, System.String useState, System.String usedLifeYear, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String ownerOrgCode, System.String dpBookCode, System.String accumulateImpairment, System.String assetLocation, System.String usedLifePeriod, System.String accumulateUsedPeriods, System.String accumulateDepreciatedPeriods, System.String itemCode, System.String assetName, System.String assetDescription, System.String project)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, docTypeCode, docNo, status, businessDate, startDate, assetCategoryCode, auditDeptCode, ownerDeptCode, ownerCode, qty, uOMCode, createDate, costWithoutTax, salvageType, salvageRatio, isDepreciate, depreciationMethod, useState, usedLifeYear, srcID, descFlexFieldInfo, ownerOrgCode, dpBookCode, accumulateImpairment, assetLocation, usedLifePeriod, accumulateUsedPeriods, accumulateDepreciatedPeriods, itemCode, assetName, assetDescription, project);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String docTypeCode, System.String docNo, System.String status, System.String businessDate, System.String startDate, System.String assetCategoryCode, System.String auditDeptCode, System.String ownerDeptCode, System.String ownerCode, System.String qty, System.String uOMCode, System.String createDate, System.String costWithoutTax, System.String salvageType, System.String salvageRatio, System.String isDepreciate, System.String depreciationMethod, System.String useState, System.String usedLifeYear, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String ownerOrgCode, System.String dpBookCode, System.String accumulateImpairment, System.String assetLocation, System.String usedLifePeriod, System.String accumulateUsedPeriods, System.String accumulateDepreciatedPeriods, System.String itemCode, System.String assetName, System.String assetDescription, System.String project)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateAssetCard");                
                CreateAssetCard objectRef = new CreateAssetCard();
				objectRef.DocTypeCode = docTypeCode;
				objectRef.DocNo = docNo;
				objectRef.Status = status;
				objectRef.BusinessDate = businessDate;
				objectRef.StartDate = startDate;
				objectRef.AssetCategoryCode = assetCategoryCode;
				objectRef.AuditDeptCode = auditDeptCode;
				objectRef.OwnerDeptCode = ownerDeptCode;
				objectRef.OwnerCode = ownerCode;
				objectRef.Qty = qty;
				objectRef.UOMCode = uOMCode;
				objectRef.CreateDate = createDate;
				objectRef.CostWithoutTax = costWithoutTax;
				objectRef.SalvageType = salvageType;
				objectRef.SalvageRatio = salvageRatio;
				objectRef.IsDepreciate = isDepreciate;
				objectRef.DepreciationMethod = depreciationMethod;
				objectRef.UseState = useState;
				objectRef.UsedLifeYear = usedLifeYear;
				objectRef.SrcID = srcID;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.OwnerOrgCode = ownerOrgCode;
				objectRef.DpBookCode = dpBookCode;
				objectRef.AccumulateImpairment = accumulateImpairment;
				objectRef.AssetLocation = assetLocation;
				objectRef.UsedLifePeriod = usedLifePeriod;
				objectRef.AccumulateUsedPeriods = accumulateUsedPeriods;
				objectRef.AccumulateDepreciatedPeriods = accumulateDepreciatedPeriods;
				objectRef.ItemCode = itemCode;
				objectRef.AssetName = assetName;
				objectRef.AssetDescription = assetDescription;
				objectRef.Project = project;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateAssetCard");
            }
        }
	#endregion
    }
}
