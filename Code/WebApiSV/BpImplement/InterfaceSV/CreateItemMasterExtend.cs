namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using UFSoft.UBF.AopFrame;
    using UFSoft.UBF.Util.Context;
    using Base.Organization;
    using CBO.Pub.Controller;
    using CBO.SCM.Item;
    using CBO.SCM.Supplier;
    using ISV.Item.Proxy;
    using UFSoft.UBF.Business;
    using UFSoft.UBF.PL;
    using UFSoft.UBF.Transactions;
    using WebApiSV.InterfaceSV;

    /// <summary>
    /// CreateItemMaster partial 
    /// </summary>	
    public partial class CreateItemMaster 
	{	
		internal BaseStrategy Select()
		{
			return new CreateItemMasterImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateItemMasterImpementStrategy : BaseStrategy
	{
		public CreateItemMasterImpementStrategy() { }

        public override object Do(object obj)
        {
            CreateItemMaster bpObj = (CreateItemMaster)obj;

            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            result.Status = "";
            result.Msg = "";
            result.DocNo = "";
            result.ID = "0";
            long orgID = UFIDA.U9.Base.Context.LoginOrg.ID;
            string orgCode = UFIDA.U9.Base.Context.LoginOrg.Code;
            string userCode = UFIDA.U9.Base.Context.LoginUser;
            Organization org = Organization.Finder.FindByID(FunSV.uLong(orgID));
            string guid1 = Guid.NewGuid().ToString();
            DateTime timeB = DateTime.Now;
            string StackTrace = "";
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[创建料品档案],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());
            #region 创建料品档案服务

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<CreateItemMaster>(bpObj);

                    if (!FunSV.uIsNull(chkFields))
                    {
                        throw new Exception(chkFields);
                    }
                    #endregion 检查字段缺

                    #region 创建料品档案



                    #region 创建头数据
                    List<ISV.Item.ItemMasterDTOData> itemDTOs = new List<ISV.Item.ItemMasterDTOData>();

                    ISV.Item.ItemMasterDTOData itemDTO = new ISV.Item.ItemMasterDTOData();

                    #region 料品基本信息

                    ItemMaster item0 = ItemMaster.Finder.Find("Org = @Org and Code = @Code", new OqlParam(orgID), new OqlParam(FunSV.uStr(bpObj.Code)));

                    itemDTO.Org = new CommonArchiveDataDTOData();
                    if (item0 != null)
                        itemDTO.ID = item0.ID;

                    bool isAdd = (item0 == null);  //是否新增 

                    itemDTO.Org.ID = FunSV.uLong(orgID);
                    itemDTO.Code = FunSV.uStr(bpObj.Code);   //料品编号	
                    itemDTO.Name = FunSV.uStr(bpObj.Name);   //料品名称
                    itemDTO.SPECS = FunSV.uStr(bpObj.SPECS); //规格型号
                    itemDTO.Code1 = FunSV.uStr(bpObj.Code1);  //参考料号
                    itemDTO.State = FunSV.uInt(bpObj.Status);
                    //itemDTO.IsDualUOM = bpObj.IsDualUOM == "1" ? true : false;
                    //itemDTO.InventoryUOM = new CommonArchiveDataDTOData();
                    //itemDTO.InventoryUOM.Code = bpObj.InventoryUOMCode;  //库存单位
                    itemDTO.Description = FunSV.uStr(bpObj.Description);//描述 
                    #region 单位
                    itemDTO.IsDualUOM = false;
                    if (!string.IsNullOrEmpty(bpObj.InventoryUOM))
                    {
                        itemDTO.InventoryUOM = new CommonArchiveDataDTOData();
                        itemDTO.InventoryUOM.Code = bpObj.InventoryUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.InventoryUOM))
                    {
                        itemDTO.SalesUOM = new CommonArchiveDataDTOData();
                        itemDTO.SalesUOM.Code = bpObj.InventoryUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.InventoryUOM))
                    {
                        itemDTO.InventorySecondUOM = new CommonArchiveDataDTOData();
                        itemDTO.InventorySecondUOM.Code = bpObj.InventoryUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.InventoryUOM))
                    {
                        itemDTO.PurchaseUOM = new CommonArchiveDataDTOData();
                        itemDTO.PurchaseUOM.Code = bpObj.InventoryUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.InventoryUOM))
                    {
                        itemDTO.PriceUOM = new CommonArchiveDataDTOData();
                        itemDTO.PriceUOM.Code = bpObj.InventoryUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.InventoryUOM))
                    {
                        itemDTO.ManufactureUOM = new CommonArchiveDataDTOData();
                        itemDTO.ManufactureUOM.Code = bpObj.InventoryUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.InventoryUOM))
                    {
                        itemDTO.MaterialOutUOM = new CommonArchiveDataDTOData();
                        itemDTO.MaterialOutUOM.Code = bpObj.InventoryUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.InventoryUOM))
                    {
                        itemDTO.CostUOM = new CommonArchiveDataDTOData();
                        itemDTO.CostUOM.Code = bpObj.InventoryUOM;
                    }
                    if (item0 != null)
                    {
                        itemDTO.IsDualUOM = item0.IsDualUOM;
                        itemDTO.IsMultyUOM = item0.IsMultyUOM;

                    }
                    #endregion 单位  

                    #region 品号属性
                    itemDTO.Effective = new Base.PropertyTypes.EffectiveData();
                    itemDTO.Effective.IsEffective = bpObj.IsEffective == "1" ? true : false;
                    itemDTO.Effective.DisableDate = FunSV.uDateTime(bpObj.DisableDate);
                    itemDTO.Effective.EffectiveDate = FunSV.uDateTime(bpObj.EffectiveDate);
                    //料品形态属性  4.委外件 6.虚拟件 9.采购件 10.制造件 18.资产
                    itemDTO.ItemFormAttribute = FunSV.uInt(bpObj.ItemFormAttribute);

                    itemDTO.IsBOMEnable = true;// 可BOM
                    if (FunSV.uInt(bpObj.ItemFormAttribute) == 9)
                    {
                        itemDTO.IsBuildEnable = false; // 可生产
                    }
                    else
                    {
                        itemDTO.IsBuildEnable = true; // 可生产
                    }
                    itemDTO.IsInventoryEnable = true;// 可库存交易
                    itemDTO.IsMRPEnable = true;   // 可MRP   
                    itemDTO.IsOutsideOperationEnable = true;// 可委外
                    itemDTO.IsPurchaseEnable = true; // 可采购
                    itemDTO.IsSalesEnable = true;// 可销售

                    #endregion 品号属性 

                    //当库存规划方法不为 MRP 时，计划方法必须为空
                    //InventoryPlanningMethod  //规划方法   4.MRP规划 
                    //固定转换率
                    itemDTO.IsVarRatio = true;
                    //转换率策略:0:标准转换率,   1:特定转换率   2:先找特定再找标准
                    itemDTO.ConverRatioRule = 2;

                    #endregion 料品基本信息

                    #region 料品库存信息
                    itemDTO.InventoryInfo = new ISV.Item.ItemInvInfoDTOData();

                    //规划方法
                    itemDTO.InventoryInfo.InventoryPlanningMethod = 4; //4.MRP 
                    itemDTO.InventoryInfo.PurchaseControlMode = 1;

                    #endregion

                    #region 料品采购信息
                    itemDTO.PurchaseInfo = new ISV.Item.ItemPurchaseInfoDTOData();
                    itemDTO.PurchaseInfo.IsNeedRequest = false;
                    //itemDTO.PurchaseInfo.PurchaseBatchQty = item0.PurchaseInfo.PurchaseBatchQty;
                    //itemDTO.PurchaseInfo.MinRcvQty = item0.PurchaseInfo.MinRcvQty;
                    //// 收货程序 
                    //if (!string.IsNullOrWhiteSpace(itemM.ReceiptMode))
                    //{
                    //    itemDTO.PurchaseInfo.ReceiptMode = FunSV.uInt(itemM.ReceiptMode);
                    //}

                    #endregion

                    #region 料品销售信息
                    itemDTO.SaleInfo = new ISV.Item.ItemSaleInfoDTOData(); 

                    #endregion

                    #region 料品生产信息
                    //itemDTO.MfgInfo = new ISV.Item.ItemMFGInfoDTOData();
                    //itemDTO.MfgInfo.IsAllowExcessMaterial = true;// 允许超额领料
                    //itemDTO.MfgInfo.IsSueOverType = 2;    //备料超额类型
                    //itemDTO.MfgInfo.IsECNControl = true;    //ECN控制
                     
                    #endregion

                    #region 料品计划信息
                    itemDTO.MrpInfo = new ISV.Item.ItemMRPInfoDTOData();

                    itemDTO.MrpInfo.MRPPlanningType = 1;//1.MRP  
                    #endregion
                     
                    #region 料品分类
                    //料品主分类
                    itemDTO.MainItemCategory = new CommonArchiveDataDTOData();
                    itemDTO.MainItemCategory.Code = FunSV.uStr(bpObj.MainItemCategory);

                    if (!string.IsNullOrWhiteSpace(bpObj.MainItemCategory))
                    {
                        UFIDA.U9.CBO.SCM.Item.ItemCategory _MainItemCategory1 = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.MainItemCategory + "' and CategorySystem.IsMain=1 and Org=" + orgID + "");
                        if (_MainItemCategory1 != null)
                        {
                            //throw new Exception("库存分类不存在");
                            itemDTO.MainItemCategory = new CommonArchiveDataDTOData();
                            itemDTO.MainItemCategory.ID = _MainItemCategory1.ID;
                            itemDTO.MainItemCategory.Code = _MainItemCategory1.Code;
                        }
                    }
                    //库存分类
                    if (!string.IsNullOrWhiteSpace(bpObj.MainItemCategory))
                    {
                        UFIDA.U9.CBO.SCM.Item.ItemCategory StockCategory = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.MainItemCategory + "' and CategorySystem.IsStock=1 and Org=" + orgID + "");
                        if (StockCategory != null)
                        {
                            //throw new Exception("库存分类不存在");
                            itemDTO.StockCategory = new CommonArchiveDataDTOData();
                            itemDTO.StockCategory.ID = StockCategory.ID;
                            itemDTO.StockCategory.Code = StockCategory.Code;
                        }
                    }
                    ////生产分类编码
                    //if (!string.IsNullOrWhiteSpace(bpObj.ProductionCategory))
                    //{
                    //    UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.ProductionCategory + "' and CategorySystem.IsMFG=1 and Org=" + orgID + "");
                    //    if (Category != null)
                    //    {
                    //        itemDTO.ProductionCategory = new CommonArchiveDataDTOData();
                    //        itemDTO.ProductionCategory.ID = Category.ID;
                    //        itemDTO.ProductionCategory.Code = Category.Code;
                    //    }
                    //}
                    ////销售分类编码
                    //if (!string.IsNullOrWhiteSpace(bpObj.SaleCategory))
                    //{
                    //    UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.SaleCategory + "' and CategorySystem.IsSale=1 and Org=" + orgID + "");
                    //    if (Category != null)
                    //    {
                    //        itemDTO.SaleCategory = new CommonArchiveDataDTOData();
                    //        itemDTO.SaleCategory.ID = Category.ID;
                    //        itemDTO.SaleCategory.Code = Category.Code;
                    //    }
                    //}
                    ////采购分类编码
                    //if (!string.IsNullOrWhiteSpace(bpObj.PurchaseCategory))
                    //{
                    //    UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.PurchaseCategory + "' and CategorySystem.IsPurchase=1 and Org=" + orgID + "");
                    //    if (Category != null)
                    //    {
                    //        itemDTO.PurchaseCategory = new CommonArchiveDataDTOData();
                    //        itemDTO.PurchaseCategory.ID = Category.ID;
                    //        itemDTO.PurchaseCategory.Code = Category.Code;
                    //    }
                    //}
                    ////MRP分类
                    //if (!isAdd && item0.MRPCategory != null)
                    //{
                    //    itemDTO.MRPCategory = new CommonArchiveDataDTOData();
                    //    itemDTO.MRPCategory.ID = item0.MRPCategory.ID;
                    //}
                    //else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.MRPCategory))
                    //{
                    //    itemDTO.MRPCategory = new CommonArchiveDataDTOData();
                    //    UFIDA.U9.CBO.SCM.Item.ItemCategory MRPCategory = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.MRPCategory + "' and CategorySystem.IsMRP=1 and Org=" + orgID + "");
                    //    if (MRPCategory != null)
                    //    {
                    //        //throw new Exception("MRP分类不存在");
                    //        itemDTO.MRPCategory.ID = MRPCategory.ID;
                    //        itemDTO.MRPCategory.Code = MRPCategory.Code;
                    //    }
                    //}
                    ////成本分类编码
                    //if (!string.IsNullOrWhiteSpace(bpObj.CostCategory))
                    //{
                    //    UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.CostCategory + "' and CategorySystem.IsCost=1 and Org=" + orgID + "");
                    //    if (Category != null)
                    //    {
                    //        itemDTO.CostCategory = new CommonArchiveDataDTOData();
                    //        itemDTO.CostCategory.ID = Category.ID;
                    //        itemDTO.CostCategory.Code = Category.Code;
                    //    }
                    //}
                    ////价格分类编码
                    //if (!string.IsNullOrWhiteSpace(bpObj.PriceCategory))
                    //{
                    //    UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.PriceCategory + "' and CategorySystem.IsPrice=1 and Org=" + orgID + "");
                    //    if (Category != null)
                    //    {
                    //        itemDTO.PriceCategory = new CommonArchiveDataDTOData();
                    //        itemDTO.PriceCategory.ID = Category.ID;
                    //        itemDTO.PriceCategory.Code = Category.Code;
                    //    }
                    //}

                    ////财务分类
                    //if (!string.IsNullOrWhiteSpace(bpObj.AssetCategory))
                    //{
                    //    UFIDA.U9.CBO.SCM.Item.ItemCategory AssetCategory = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.AssetCategory + "' and CategorySystem.IsFI=1 and Org=" + orgID + "");
                    //    if (AssetCategory != null)
                    //    {
                    //        //throw new Exception("财务分类不存在");
                    //        itemDTO.AssetCategory = new CommonArchiveDataDTOData();
                    //        itemDTO.AssetCategory.ID = AssetCategory.ID;
                    //        itemDTO.AssetCategory.Code = AssetCategory.Code;
                    //    }
                    //}



                    ////信用分类
                    //if (!isAdd && item0.CreditCategory != null)
                    //{
                    //    itemDTO.CreditCategory = new CommonArchiveDataDTOData();
                    //    itemDTO.CreditCategory.ID = item0.CreditCategory.ID;
                    //}
                    //else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.CreditCategory))
                    //{
                    //    UFIDA.U9.CBO.SCM.Item.ItemCategory CreditCategory = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.CreditCategory + "' and CategorySystem.IsCredit=1 and Org=" + orgID + "");
                    //    if (CreditCategory != null)
                    //    {
                    //        //throw new Exception("信用分类不存在");
                    //        itemDTO.CreditCategory = new CommonArchiveDataDTOData();
                    //        itemDTO.CreditCategory.ID = CreditCategory.ID;
                    //        itemDTO.CreditCategory.Code = CreditCategory.Code;
                    //    }
                    //}

                    #endregion 料品分类

                    #region MyRegion
                    itemDTO.ItemForm = -1;
                    itemDTO.StandardPotency = -1;
                    itemDTO.StartPotency = -1;
                    itemDTO.EndPotency = -1;
                    itemDTO.StandardGrade = -1;
                    itemDTO.StartGrade = -1;
                    itemDTO.EndGrade = -1;
                    #endregion

                    #region 扩展字段
                    if (bpObj.DescFlexFieldInfo != null)
                    {
                        if (isAdd)
                        {
                            itemDTO.DescFlexField = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                        }
                        #region 公共扩展字段
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg1))
                            itemDTO.DescFlexField.PubDescSeg1 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg1);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg2))
                            itemDTO.DescFlexField.PubDescSeg2 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg2);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg3))
                            itemDTO.DescFlexField.PubDescSeg3 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg3);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg4))
                            itemDTO.DescFlexField.PubDescSeg4 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg4);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg5))
                            itemDTO.DescFlexField.PubDescSeg5 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg5);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg6))
                            itemDTO.DescFlexField.PubDescSeg6 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg6);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg7))
                            itemDTO.DescFlexField.PubDescSeg7 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg7);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg8))
                            itemDTO.DescFlexField.PubDescSeg8 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg8);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg9))
                            itemDTO.DescFlexField.PubDescSeg9 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg9);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg10))
                            itemDTO.DescFlexField.PubDescSeg10 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg10);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg11))
                            itemDTO.DescFlexField.PubDescSeg11 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg11);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg12))
                            itemDTO.DescFlexField.PubDescSeg12 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg12);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg13))
                            itemDTO.DescFlexField.PubDescSeg13 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg13);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg14))
                            itemDTO.DescFlexField.PubDescSeg14 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg14);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg15))
                            itemDTO.DescFlexField.PubDescSeg15 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg15);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg16))
                            itemDTO.DescFlexField.PubDescSeg16 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg16);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg17))
                            itemDTO.DescFlexField.PubDescSeg17 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg17);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg18))
                            itemDTO.DescFlexField.PubDescSeg18 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg18);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg19))
                            itemDTO.DescFlexField.PubDescSeg19 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg19);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg20))
                            itemDTO.DescFlexField.PubDescSeg20 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg20);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg21))
                            itemDTO.DescFlexField.PubDescSeg21 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg21);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg22))
                            itemDTO.DescFlexField.PubDescSeg22 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg22);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg23))
                            itemDTO.DescFlexField.PubDescSeg23 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg23);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg24))
                            itemDTO.DescFlexField.PubDescSeg24 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg24);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg25))
                            itemDTO.DescFlexField.PubDescSeg25 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg25);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg26))
                            itemDTO.DescFlexField.PubDescSeg26 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg26);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg27))
                            itemDTO.DescFlexField.PubDescSeg27 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg27);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg28))
                            itemDTO.DescFlexField.PubDescSeg28 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg28);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg29))
                            itemDTO.DescFlexField.PubDescSeg29 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg29);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg30))
                            itemDTO.DescFlexField.PubDescSeg30 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg30);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg31))
                            itemDTO.DescFlexField.PubDescSeg31 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg31);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg32))
                            itemDTO.DescFlexField.PubDescSeg32 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg32);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg33))
                            itemDTO.DescFlexField.PubDescSeg33 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg33);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg34))
                            itemDTO.DescFlexField.PubDescSeg34 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg34);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg35))
                            itemDTO.DescFlexField.PubDescSeg35 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg35);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg36))
                            itemDTO.DescFlexField.PubDescSeg36 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg36);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg37))
                            itemDTO.DescFlexField.PubDescSeg37 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg37);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg38))
                            itemDTO.DescFlexField.PubDescSeg38 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg38);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg39))
                            itemDTO.DescFlexField.PubDescSeg39 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg39);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg40))
                            itemDTO.DescFlexField.PubDescSeg40 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg40);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg41))
                            itemDTO.DescFlexField.PubDescSeg41 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg41);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg42))
                            itemDTO.DescFlexField.PubDescSeg42 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg42);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg43))
                            itemDTO.DescFlexField.PubDescSeg43 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg43);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg44))
                            itemDTO.DescFlexField.PubDescSeg44 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg44);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg45))
                            itemDTO.DescFlexField.PubDescSeg45 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg45);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg46))
                            itemDTO.DescFlexField.PubDescSeg46 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg46);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg47))
                            itemDTO.DescFlexField.PubDescSeg47 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg47);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg48))
                            itemDTO.DescFlexField.PubDescSeg48 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg48);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg49))
                            itemDTO.DescFlexField.PubDescSeg49 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg49);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg50))
                            itemDTO.DescFlexField.PubDescSeg50 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg50);
                        #endregion 公共扩展字段

                        #region 私有段
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1))
                            itemDTO.DescFlexField.PrivateDescSeg1 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg2))
                            itemDTO.DescFlexField.PrivateDescSeg2 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg2);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg3))
                            itemDTO.DescFlexField.PrivateDescSeg3 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg3);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4))
                            itemDTO.DescFlexField.PrivateDescSeg4 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg5))
                            itemDTO.DescFlexField.PrivateDescSeg5 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg5);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg6))
                            itemDTO.DescFlexField.PrivateDescSeg6 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg6);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg7))
                            itemDTO.DescFlexField.PrivateDescSeg7 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg7);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg8))
                            itemDTO.DescFlexField.PrivateDescSeg8 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg8);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg9))
                            itemDTO.DescFlexField.PrivateDescSeg9 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg9);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg10))
                            itemDTO.DescFlexField.PrivateDescSeg10 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg10);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg11))
                            itemDTO.DescFlexField.PrivateDescSeg11 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg11);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg12))
                            itemDTO.DescFlexField.PrivateDescSeg12 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg12);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg13))
                            itemDTO.DescFlexField.PrivateDescSeg13 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg13);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg14))
                            itemDTO.DescFlexField.PrivateDescSeg14 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg14);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg15))
                            itemDTO.DescFlexField.PrivateDescSeg15 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg15);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg16))
                            itemDTO.DescFlexField.PrivateDescSeg16 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg16);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg17))
                            itemDTO.DescFlexField.PrivateDescSeg17 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg17);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg18))
                            itemDTO.DescFlexField.PrivateDescSeg18 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg18);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg19))
                            itemDTO.DescFlexField.PrivateDescSeg19 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg19);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg20))
                            itemDTO.DescFlexField.PrivateDescSeg20 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg20);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg21))
                            itemDTO.DescFlexField.PrivateDescSeg21 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg21);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg22))
                            itemDTO.DescFlexField.PrivateDescSeg22 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg22);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg23))
                            itemDTO.DescFlexField.PrivateDescSeg23 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg23);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg24))
                            itemDTO.DescFlexField.PrivateDescSeg24 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg24);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg25))
                            itemDTO.DescFlexField.PrivateDescSeg25 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg25);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg26))
                            itemDTO.DescFlexField.PrivateDescSeg26 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg26);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg27))
                            itemDTO.DescFlexField.PrivateDescSeg27 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg27);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg28))
                            itemDTO.DescFlexField.PrivateDescSeg28 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg28);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg29))
                            itemDTO.DescFlexField.PrivateDescSeg29 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg29);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg30))
                            itemDTO.DescFlexField.PrivateDescSeg30 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg30);
                        #endregion 私有段
                    }
                    #endregion 扩展字段 

                    itemDTOs.Add(itemDTO);
                    #endregion
                    #endregion 创建料品档案


                    #region 调用创建料品档案的服务
                    using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                    {
                        List<ItemMasterData> itemRets = null;

                        if (isAdd)
                        {
                            BatchCreateItemByDTOSRVProxy proxy1 = new BatchCreateItemByDTOSRVProxy();
                            proxy1.ItemMasterDTOs = itemDTOs;
                            itemRets = proxy1.Do(orgID);

                        }
                        else
                        {
                            BatchModifyItemByDTOSRVProxy proxy2 = new BatchModifyItemByDTOSRVProxy();
                            proxy2.ItemMasterDTOs = itemDTOs;
                            itemRets = proxy2.Do(orgID);

                        }
                        foreach (ItemMasterData T in itemRets)
                        {

                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            ItemMaster Item = ItemMaster.Finder.FindByID(FunSV.uLong(T.ID));
                            if (Item == null)
                            {
                                throw new Exception("单号" + T.Code + "生成失败，无法捕捉异常信息,请重试");
                            }
                            else if(!string.IsNullOrWhiteSpace(bpObj.IsSendObj))
                            {
                                //SV: 档案下发SV服务 UFIDA::U9::ISV::ControlObjSendSV::ControlObjSendSV UFIDA.U9.ISV.CBO.PubSV.dll
                                //传入参数ContextDTO下的EntCode企业编码；UserCode用户编码；OrgCode组织编码；传入FromOrg来源组织编码；
                                //ToOrgList为目标组织编码集合；FullName实体名称，如料品实体名称为：UFIDA.U9.CBO.SCM.Item.ItemMaster.传入IDs为下发的料品Code集合。

                                if (FunSV.uInt(bpObj.IsSendObj) == 1)
                                {
                                    List<long> ItemList = new List<long>();
                                    ItemList.Add(Item.ID);

                                    List<CBO.Pub.Controller.OrgRefData> orglist;
                                    CBO.Pub.Controller.Proxy.GetSendOrglistProxy getSendOrglistProxy = new CBO.Pub.Controller.Proxy.GetSendOrglistProxy();
                                    getSendOrglistProxy.FromOrg = Item.Org.ID;
                                    getSendOrglistProxy.EntityType = "UFIDA.U9.CBO.SCM.Item.ItemMaster";
                                    if (1 != 1)
                                    {
                                        getSendOrglistProxy.OrgHierachyType = 1;
                                    }
                                    orglist = getSendOrglistProxy.Do();
                                    List<long> list = new List<long>();
                                    if (orglist != null)
                                    {
                                        foreach (CBO.Pub.Controller.OrgRefData orgE in orglist)
                                        {
                                            list.Add(orgE.ID);
                                        }

                                        List<Base.Util.EntityBatchDeleteResultData> list2 = new CBO.Pub.Controller.Proxy.OnlineSendObjsProxy
                                        {
                                            FullName = "UFIDA.U9.CBO.SCM.Item.ItemMaster",
                                            IDs = ItemList,
                                            FromOrg = Item.Org.ID,
                                            ToOrgList = list
                                        }.Do();
                                    }
                                    //Organization.EntityList orgEL = Organization.Finder.FindAll("IsPortalOrg = 0 and ID!=@ID", new OqlParam(Item.Org.ID));
                                    //
                                    //foreach (Organization orgE in orgEL)
                                    //{
                                    //    list.Add(orgE.ID);
                                    //}
                                    //new CBO.Pub.Controller.Proxy.OnlineSendObjProxy
                                    //{
                                    //    EntitySent = new BusinessEntity.EntityKey(Item.ID, "UFIDA.U9.CBO.SCM.Item.ItemMaster"),
                                    //    FromOrg = Item.Org.ID,
                                    //    ToOrgList = list
                                    //}.Do();
                                }
                                else
                                {
                                    SendPath.EntityList sendPEL = SendPath.Finder.FindAll("FromEntity=@ID", new OqlParam(Item.ID));
                                    List<long> SendPaths = new List<long>();
                                    List<long> EntityLists = new List<long>();
                                    List<long> OrgLists = new List<long>();
                                    if (sendPEL != null)
                                    {
                                        foreach (SendPath sendP in sendPEL)
                                        {
                                            SendPaths.Add(sendP.ID);
                                            OrgLists.Add(sendP.ToOrg.ID);
                                            EntityLists.Add(sendP.ToEntity);
                                        }
                                        new CBO.Pub.Controller.Proxy.CancelSendObjProxy
                                        {
                                            EntityList = EntityLists,
                                            OrgList = OrgLists
                                            // ,SendPath = SendPaths
                                        }.Do();
                                    }
                                }
                            }
                            //if (base.CurrentPart.NameValues["EntityType"].ToString() == "UFIDA.U9.CBO.MFG.BOM.BOMMaster" && base.CurrentState["BatchIssue_ChildEntityIDs"] != null)
                            //{
                            //    ObjSendCoverCompBPProxy objSendCoverCompBPProxy = new ObjSendCoverCompBPProxy();
                            //    objSendCoverCompBPProxy.EntitySent = new BusinessEntity.EntityKey(long.Parse(base.CurrentPart.NameValues["EntityID"].ToString()), base.CurrentPart.NameValues["EntityType"].ToString());
                            //    objSendCoverCompBPProxy.FromOrg = long.Parse(base.CurrentPart.NameValues["FromOrg"].ToString());
                            //    objSendCoverCompBPProxy.ToOrgList = list;
                            //    Dictionary<string, List<string>> compRecords = (Dictionary<string, List<string>>)base.CurrentState["BatchIssue_ChildEntityIDs"];
                            //    List<SendCompositionDTOData> compositionIDS = IssueUIModelAction.ProcessCompostionDTOS(compRecords);
                            //    objSendCoverCompBPProxy.CompositionIDS = compositionIDS;
                            //    objSendCoverCompBPProxy.Do();
                            //}
                            //ApproveDoc.ApproveRcv(Rvc1, FunSV.uInt(bpObj.Status));
                            result.Status = "1"; //1.成功 .0.失败
                            result.Msg = "";
                            result.DocNo = string.Format(Item.Code);

                            //using (UFSoft.UBF.Business.ISession session = Session.Open())
                            //{
                            //}
                        }
                        scope.Commit();
                    }
                    #endregion

                }
            }
            catch (System.Exception ex)
            {
                result.Status = "0";
                result.Msg = "U9服务错误: " + ex.Message;
                result.DocNo = "";
                result.ID = "0";
                StackTrace = ex.StackTrace;

            }
            #endregion 创建料品档案服务

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            int sec = (int)ts.TotalSeconds;
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + " ,耗时:" + sec.ToString() + "秒", this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            //Tools.WriteLogs("接口日志", "创建料品档案", guid1, JsonConvert.SerializeObject(bpObj), StackTrace, JsonConvert.SerializeObject(result));
            //Tools.InsertU9Log(orgCode, "", "创建料品档案", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace, JsonConvert.SerializeObject(result), result.DocNo, result.ID);
            Tools.WriteLogs("接收日志\\料品档案", timeB, "创建料品档案", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));

            return result;
        }
    }

	#endregion
	
	
}