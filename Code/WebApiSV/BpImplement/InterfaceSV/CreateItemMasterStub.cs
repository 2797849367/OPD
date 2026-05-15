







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
    ///  ICreateItemMaster Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateItemMaster
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String code, System.String mainItemCategory, System.String name, System.String sPECS, System.String code1, System.String inventoryUOM, System.String isEffective, System.String disableDate, System.String effectiveDate, System.String description, System.String status, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String itemFormAttribute, System.String isSendObj, System.String assetCategory, System.String costCategory, System.String creditCategory, System.String mRPCategory, System.String priceCategory, System.String productionCategory, System.String purchaseCategory, System.String saleCategory);
    }

    /// <summary>
    ///  CreateItemMasterStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateItemMasterStub : ISVStubBase, ICreateItemMaster
    {
        #region ICreateItemMaster Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String code, System.String mainItemCategory, System.String name, System.String sPECS, System.String code1, System.String inventoryUOM, System.String isEffective, System.String disableDate, System.String effectiveDate, System.String description, System.String status, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String itemFormAttribute, System.String isSendObj, System.String assetCategory, System.String costCategory, System.String creditCategory, System.String mRPCategory, System.String priceCategory, System.String productionCategory, System.String purchaseCategory, System.String saleCategory)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, code, mainItemCategory, name, sPECS, code1, inventoryUOM, isEffective, disableDate, effectiveDate, description, status, srcID, descFlexFieldInfo, itemFormAttribute, isSendObj, assetCategory, costCategory, creditCategory, mRPCategory, priceCategory, productionCategory, purchaseCategory, saleCategory);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String code, System.String mainItemCategory, System.String name, System.String sPECS, System.String code1, System.String inventoryUOM, System.String isEffective, System.String disableDate, System.String effectiveDate, System.String description, System.String status, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String itemFormAttribute, System.String isSendObj, System.String assetCategory, System.String costCategory, System.String creditCategory, System.String mRPCategory, System.String priceCategory, System.String productionCategory, System.String purchaseCategory, System.String saleCategory)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateItemMaster");                
                CreateItemMaster objectRef = new CreateItemMaster();
				objectRef.Code = code;
				objectRef.MainItemCategory = mainItemCategory;
				objectRef.Name = name;
				objectRef.SPECS = sPECS;
				objectRef.Code1 = code1;
				objectRef.InventoryUOM = inventoryUOM;
				objectRef.IsEffective = isEffective;
				objectRef.DisableDate = disableDate;
				objectRef.EffectiveDate = effectiveDate;
				objectRef.Description = description;
				objectRef.Status = status;
				objectRef.SrcID = srcID;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.ItemFormAttribute = itemFormAttribute;
				objectRef.IsSendObj = isSendObj;
				objectRef.AssetCategory = assetCategory;
				objectRef.CostCategory = costCategory;
				objectRef.CreditCategory = creditCategory;
				objectRef.MRPCategory = mRPCategory;
				objectRef.PriceCategory = priceCategory;
				objectRef.ProductionCategory = productionCategory;
				objectRef.PurchaseCategory = purchaseCategory;
				objectRef.SaleCategory = saleCategory;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateItemMaster");
            }
        }
	#endregion
    }
}
