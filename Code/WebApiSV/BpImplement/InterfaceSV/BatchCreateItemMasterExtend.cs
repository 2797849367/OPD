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
    /// BatchCreateItemMaster partial 
    /// </summary>	
    public partial class BatchCreateItemMaster 
	{	
		internal BaseStrategy Select()
		{
			return new BatchCreateItemMasterImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class BatchCreateItemMasterImpementStrategy : BaseStrategy
	{
		public BatchCreateItemMasterImpementStrategy() { }

		public override object Do(object obj)
		{						
			BatchCreateItemMaster bpObj = (BatchCreateItemMaster)obj;

            List < UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> resultList = new List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData>();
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
                    string chkFields = FunSV.ForeachClassProperties<BatchCreateItemMaster>(bpObj);

                    if (!FunSV.uIsNull(chkFields))
                    {
                        throw new Exception(chkFields);
                    }
                    #endregion 检查字段缺

                    #region 创建料品档案  
                    foreach (UFIDA.U9.Cust.HanYu.InterfaceSV.ItemMasterMDTOData data in bpObj.Data)
                    {
                        #region 创建料品档案服务
                        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
                        result.Status = "";
                        result.Msg = "";
                        result.DocNo = "";
                        result.ID = "0";
                        result.SrcID = data.SrcID;

                        try
                        {
                            #region 检查字段缺
                            chkFields = FunSV.ForeachClassProperties<ItemMasterMDTOData>(data);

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

                            ItemMaster item0 = ItemMaster.Finder.Find("Org = @Org and Code = @Code", new OqlParam(orgID), new OqlParam(FunSV.uStr(data.Code)));

                            itemDTO.Org = new CommonArchiveDataDTOData();
                            if (item0 != null)
                            {
                                itemDTO.ID = item0.ID;
                                result.DocNo = FunSV.uStr(data.Code);
                                result.ID = item0.ID.ToString();
                            }
                            else
                            {
                                result.DocNo = FunSV.uStr(data.Code);
                                result.ID = "0";
                            }
                            bool isAdd = (item0 == null);  //是否新增 

                            itemDTO.Org.ID = FunSV.uLong(orgID);
                            itemDTO.Code = FunSV.uStr(data.Code);   //料品编号	
                            itemDTO.Name = FunSV.uStr(data.Name);   //料品名称
                            itemDTO.SPECS = FunSV.uStr(data.SPECS); //规格型号
                            itemDTO.Code1 = FunSV.uStr(data.Code1);  //参考料号
                            itemDTO.State = FunSV.uInt(data.Status);
                            //itemDTO.IsDualUOM = data.IsDualUOM == "1" ? true : false;
                            //itemDTO.InventoryUOM = new CommonArchiveDataDTOData();
                            //itemDTO.InventoryUOM.Code = data.InventoryUOMCode;  //库存单位
                            itemDTO.Description = FunSV.uStr(data.Description);//描述 
                            #region 单位
                            itemDTO.IsDualUOM = false;
                            if (!string.IsNullOrEmpty(data.InventoryUOM))
                            {
                                itemDTO.InventoryUOM = new CommonArchiveDataDTOData();
                                itemDTO.InventoryUOM.Code = data.InventoryUOM;
                            }
                            else
                            {
                            }

                            if (!string.IsNullOrEmpty(data.InventoryUOM))
                            {
                                itemDTO.SalesUOM = new CommonArchiveDataDTOData();
                                itemDTO.SalesUOM.Code = data.InventoryUOM;
                            }

                            if (!string.IsNullOrEmpty(data.InventoryUOM))
                            {
                                itemDTO.InventorySecondUOM = new CommonArchiveDataDTOData();
                                itemDTO.InventorySecondUOM.Code = data.InventoryUOM;
                            }

                            if (!string.IsNullOrEmpty(data.InventoryUOM))
                            {
                                itemDTO.PurchaseUOM = new CommonArchiveDataDTOData();
                                itemDTO.PurchaseUOM.Code = data.InventoryUOM;
                            }

                            if (!string.IsNullOrEmpty(data.InventoryUOM))
                            {
                                itemDTO.PriceUOM = new CommonArchiveDataDTOData();
                                itemDTO.PriceUOM.Code = data.InventoryUOM;
                            }

                            if (!string.IsNullOrEmpty(data.InventoryUOM))
                            {
                                itemDTO.ManufactureUOM = new CommonArchiveDataDTOData();
                                itemDTO.ManufactureUOM.Code = data.InventoryUOM;
                            }

                            if (!string.IsNullOrEmpty(data.InventoryUOM))
                            {
                                itemDTO.MaterialOutUOM = new CommonArchiveDataDTOData();
                                itemDTO.MaterialOutUOM.Code = data.InventoryUOM;
                            }

                            if (!string.IsNullOrEmpty(data.InventoryUOM))
                            {
                                itemDTO.CostUOM = new CommonArchiveDataDTOData();
                                itemDTO.CostUOM.Code = data.InventoryUOM;
                            }
                            if (item0 != null)
                            {
                                itemDTO.IsDualUOM = item0.IsDualUOM;
                                itemDTO.IsMultyUOM = item0.IsMultyUOM;

                            }
                            #endregion 单位  

                            #region 品号属性
                            itemDTO.Effective = new Base.PropertyTypes.EffectiveData();
                            itemDTO.Effective.IsEffective = data.IsEffective == "1" ? true : false;
                            itemDTO.Effective.DisableDate = FunSV.uDateTime(data.DisableDate);
                            itemDTO.Effective.EffectiveDate = FunSV.uDateTime(data.EffectiveDate);
                            //料品形态属性  4.委外件 6.虚拟件 9.采购件 10.制造件 18.资产
                            itemDTO.ItemFormAttribute = FunSV.uInt(data.ItemFormAttribute);

                            itemDTO.IsInventoryEnable = true;// 可库存交易
                            itemDTO.IsPurchaseEnable = true; // 可采购
                            itemDTO.IsSalesEnable = true;// 可销售
                            itemDTO.IsMRPEnable = true;   // 可MRP   
                            itemDTO.IsBOMEnable = true;// 可BOM
                            if (FunSV.uInt(data.ItemFormAttribute) == 9)
                            {
                                itemDTO.IsBuildEnable = false; // 可生产
                            }
                            else
                            {
                                itemDTO.IsBuildEnable = true; // 可生产
                            }
                            itemDTO.IsOutsideOperationEnable = true;// 可委外

                            //	虚拟	6
                            if (FunSV.uInt(data.ItemFormAttribute) == 6)
                            {
                                itemDTO.IsMRPEnable = true; // 可MRP   
                                itemDTO.IsBOMEnable = true; // 可BOM

                                itemDTO.IsInventoryEnable = false; // 可库存交易
                                itemDTO.IsPurchaseEnable = false; // 可采购
                                itemDTO.IsSalesEnable = false; // 可销售
                                itemDTO.IsBuildEnable = false; // 可生产
                                itemDTO.IsOutsideOperationEnable = false; // 可委外 
                            }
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
                            // 收货程序  
                            itemDTO.PurchaseInfo.ReceiptMode = 1;
                            itemDTO.PurchaseInfo.ReceiptModeAllowModify = true;
                            itemDTO.PurchaseInfo.ReceiptRule = new CommonArchiveDataDTOData();
                            itemDTO.PurchaseInfo.ReceiptRule.Code = "SHYZ";
                            //取价来源
                            itemDTO.PurchaseInfo.PriceSource = 2;
                            //退货取价来源
                            itemDTO.PurchaseInfo.ReturnPriceSource = 2;

                            #endregion

                            #region 料品销售信息
                            itemDTO.SaleInfo = new ISV.Item.ItemSaleInfoDTOData();

                            #endregion

                            #region 料品生产信息
                            //itemDTO.MfgInfo = new ISV.Item.ItemMFGInfoDTOData(); 

                            #endregion

                            #region 料品计划信息
                            itemDTO.MrpInfo = new ISV.Item.ItemMRPInfoDTOData();

                            itemDTO.MrpInfo.MRPPlanningType = 1;//1.MRP  
                            #endregion

                            #region 料品分类
                            //料品主分类
                            itemDTO.MainItemCategory = new CommonArchiveDataDTOData();
                            itemDTO.MainItemCategory.Code = FunSV.uStr(data.MainItemCategory);

                            if (!string.IsNullOrWhiteSpace(data.MainItemCategory))
                            {
                                UFIDA.U9.CBO.SCM.Item.ItemCategory _MainItemCategory1 = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + data.MainItemCategory + "' and CategorySystem.IsMain=1 and Org=" + orgID + "");
                                if (_MainItemCategory1 != null)
                                {
                                    //throw new Exception("库存分类不存在");
                                    itemDTO.MainItemCategory = new CommonArchiveDataDTOData();
                                    itemDTO.MainItemCategory.ID = _MainItemCategory1.ID;
                                    itemDTO.MainItemCategory.Code = _MainItemCategory1.Code;
                                }
                            }
                            //库存分类
                            if (!string.IsNullOrWhiteSpace(data.MainItemCategory))
                            {
                                UFIDA.U9.CBO.SCM.Item.ItemCategory StockCategory = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + data.MainItemCategory + "' and CategorySystem.IsStock=1 and Org=" + orgID + "");
                                if (StockCategory != null)
                                {
                                    //throw new Exception("库存分类不存在");
                                    itemDTO.StockCategory = new CommonArchiveDataDTOData();
                                    itemDTO.StockCategory.ID = StockCategory.ID;
                                    itemDTO.StockCategory.Code = StockCategory.Code;
                                }
                            }
                            //生产分类编码
                            if (!string.IsNullOrWhiteSpace(data.ProductionCategory))
                            {
                                UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + data.ProductionCategory + "' and CategorySystem.IsMFG=1 and Org=" + orgID + "");
                                if (Category != null)
                                {
                                    itemDTO.ProductionCategory = new CommonArchiveDataDTOData();
                                    itemDTO.ProductionCategory.ID = Category.ID;
                                    itemDTO.ProductionCategory.Code = Category.Code;
                                }
                            }
                            //销售分类编码
                            if (!string.IsNullOrWhiteSpace(data.SaleCategory))
                            {
                                UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + data.SaleCategory + "' and CategorySystem.IsSale=1 and Org=" + orgID + "");
                                if (Category != null)
                                {
                                    itemDTO.SaleCategory = new CommonArchiveDataDTOData();
                                    itemDTO.SaleCategory.ID = Category.ID;
                                    itemDTO.SaleCategory.Code = Category.Code;
                                }
                            }
                            //采购分类编码
                            if (!string.IsNullOrWhiteSpace(data.PurchaseCategory))
                            {
                                UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + data.PurchaseCategory + "' and CategorySystem.IsPurchase=1 and Org=" + orgID + "");
                                if (Category != null)
                                {
                                    itemDTO.PurchaseCategory = new CommonArchiveDataDTOData();
                                    itemDTO.PurchaseCategory.ID = Category.ID;
                                    itemDTO.PurchaseCategory.Code = Category.Code;
                                }
                            }

                            //财务分类编码
                            if (!string.IsNullOrWhiteSpace(data.AssetCategory))
                            {
                                UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + data.AssetCategory + "' and CategorySystem.IsFI=1 and Org=" + orgID + "");
                                if (Category != null)
                                {
                                    itemDTO.AssetCategory = new CommonArchiveDataDTOData();
                                    itemDTO.AssetCategory.ID = Category.ID;
                                    itemDTO.AssetCategory.Code = Category.Code;
                                }
                            }
                            //成本分类编码
                            if (!string.IsNullOrWhiteSpace(data.CostCategory))
                            {
                                UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + data.CostCategory + "' and CategorySystem.IsCost=1 and Org=" + orgID + "");
                                if (Category != null)
                                {
                                    itemDTO.CostCategory = new CommonArchiveDataDTOData();
                                    itemDTO.CostCategory.ID = Category.ID;
                                    itemDTO.CostCategory.Code = Category.Code;
                                }
                            }
                            //信用分类编码
                            if (!string.IsNullOrWhiteSpace(data.CreditCategory))
                            {
                                UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + data.CreditCategory + "' and CategorySystem.IsCredit=1 and Org=" + orgID + "");
                                if (Category != null)
                                {
                                    itemDTO.CreditCategory = new CommonArchiveDataDTOData();
                                    itemDTO.CreditCategory.ID = Category.ID;
                                    itemDTO.CreditCategory.Code = Category.Code;
                                }
                            }
                            //MRP分类编码
                            if (!string.IsNullOrWhiteSpace(data.MRPCategory))
                            {
                                UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + data.MRPCategory + "' and CategorySystem.IsMRP=1 and Org=" + orgID + "");
                                if (Category != null)
                                {
                                    itemDTO.MRPCategory = new CommonArchiveDataDTOData();
                                    itemDTO.MRPCategory.ID = Category.ID;
                                    itemDTO.MRPCategory.Code = Category.Code;
                                }
                            }
                            //价格分类编码
                            if (!string.IsNullOrWhiteSpace(data.PriceCategory))
                            {
                                UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + data.PriceCategory + "' and CategorySystem.IsPrice=1 and Org=" + orgID + "");
                                if (Category != null)
                                {
                                    itemDTO.PriceCategory = new CommonArchiveDataDTOData();
                                    itemDTO.PriceCategory.ID = Category.ID;
                                    itemDTO.PriceCategory.Code = Category.Code;
                                }
                            }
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
                            if (data.DescFlexFieldInfo != null)
                            {
                                itemDTO.DescFlexField = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                                #region 公共扩展字段
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg1))
                                    itemDTO.DescFlexField.PubDescSeg1 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg1);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg2))
                                    itemDTO.DescFlexField.PubDescSeg2 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg2);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg3))
                                    itemDTO.DescFlexField.PubDescSeg3 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg3);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg4))
                                    itemDTO.DescFlexField.PubDescSeg4 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg4);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg5))
                                    itemDTO.DescFlexField.PubDescSeg5 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg5);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg6))
                                    itemDTO.DescFlexField.PubDescSeg6 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg6);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg7))
                                    itemDTO.DescFlexField.PubDescSeg7 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg7);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg8))
                                    itemDTO.DescFlexField.PubDescSeg8 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg8);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg9))
                                    itemDTO.DescFlexField.PubDescSeg9 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg9);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg10))
                                    itemDTO.DescFlexField.PubDescSeg10 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg10);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg11))
                                    itemDTO.DescFlexField.PubDescSeg11 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg11);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg12))
                                    itemDTO.DescFlexField.PubDescSeg12 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg12);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg13))
                                    itemDTO.DescFlexField.PubDescSeg13 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg13);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg14))
                                    itemDTO.DescFlexField.PubDescSeg14 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg14);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg15))
                                    itemDTO.DescFlexField.PubDescSeg15 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg15);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg16))
                                    itemDTO.DescFlexField.PubDescSeg16 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg16);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg17))
                                    itemDTO.DescFlexField.PubDescSeg17 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg17);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg18))
                                    itemDTO.DescFlexField.PubDescSeg18 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg18);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg19))
                                    itemDTO.DescFlexField.PubDescSeg19 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg19);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg20))
                                    itemDTO.DescFlexField.PubDescSeg20 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg20);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg21))
                                    itemDTO.DescFlexField.PubDescSeg21 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg21);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg22))
                                    itemDTO.DescFlexField.PubDescSeg22 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg22);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg23))
                                    itemDTO.DescFlexField.PubDescSeg23 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg23);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg24))
                                    itemDTO.DescFlexField.PubDescSeg24 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg24);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg25))
                                    itemDTO.DescFlexField.PubDescSeg25 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg25);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg26))
                                    itemDTO.DescFlexField.PubDescSeg26 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg26);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg27))
                                    itemDTO.DescFlexField.PubDescSeg27 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg27);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg28))
                                    itemDTO.DescFlexField.PubDescSeg28 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg28);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg29))
                                    itemDTO.DescFlexField.PubDescSeg29 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg29);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg30))
                                    itemDTO.DescFlexField.PubDescSeg30 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg30);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg31))
                                    itemDTO.DescFlexField.PubDescSeg31 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg31);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg32))
                                    itemDTO.DescFlexField.PubDescSeg32 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg32);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg33))
                                    itemDTO.DescFlexField.PubDescSeg33 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg33);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg34))
                                    itemDTO.DescFlexField.PubDescSeg34 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg34);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg35))
                                    itemDTO.DescFlexField.PubDescSeg35 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg35);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg36))
                                    itemDTO.DescFlexField.PubDescSeg36 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg36);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg37))
                                    itemDTO.DescFlexField.PubDescSeg37 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg37);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg38))
                                    itemDTO.DescFlexField.PubDescSeg38 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg38);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg39))
                                    itemDTO.DescFlexField.PubDescSeg39 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg39);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg40))
                                    itemDTO.DescFlexField.PubDescSeg40 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg40);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg41))
                                    itemDTO.DescFlexField.PubDescSeg41 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg41);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg42))
                                    itemDTO.DescFlexField.PubDescSeg42 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg42);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg43))
                                    itemDTO.DescFlexField.PubDescSeg43 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg43);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg44))
                                    itemDTO.DescFlexField.PubDescSeg44 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg44);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg45))
                                    itemDTO.DescFlexField.PubDescSeg45 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg45);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg46))
                                    itemDTO.DescFlexField.PubDescSeg46 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg46);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg47))
                                    itemDTO.DescFlexField.PubDescSeg47 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg47);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg48))
                                    itemDTO.DescFlexField.PubDescSeg48 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg48);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg49))
                                    itemDTO.DescFlexField.PubDescSeg49 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg49);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg50))
                                    itemDTO.DescFlexField.PubDescSeg50 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg50);
                                #endregion 公共扩展字段

                                #region 私有段
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg1))
                                    itemDTO.DescFlexField.PrivateDescSeg1 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg2))
                                    itemDTO.DescFlexField.PrivateDescSeg2 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg2);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg3))
                                    itemDTO.DescFlexField.PrivateDescSeg3 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg3);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg4))
                                    itemDTO.DescFlexField.PrivateDescSeg4 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg4);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg5))
                                    itemDTO.DescFlexField.PrivateDescSeg5 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg5);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg6))
                                    itemDTO.DescFlexField.PrivateDescSeg6 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg6);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg7))
                                    itemDTO.DescFlexField.PrivateDescSeg7 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg7);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg8))
                                    itemDTO.DescFlexField.PrivateDescSeg8 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg8);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg9))
                                    itemDTO.DescFlexField.PrivateDescSeg9 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg9);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg10))
                                    itemDTO.DescFlexField.PrivateDescSeg10 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg10);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg11))
                                    itemDTO.DescFlexField.PrivateDescSeg11 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg11);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg12))
                                    itemDTO.DescFlexField.PrivateDescSeg12 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg12);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg13))
                                    itemDTO.DescFlexField.PrivateDescSeg13 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg13);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg14))
                                    itemDTO.DescFlexField.PrivateDescSeg14 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg14);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg15))
                                    itemDTO.DescFlexField.PrivateDescSeg15 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg15);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg16))
                                    itemDTO.DescFlexField.PrivateDescSeg16 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg16);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg17))
                                    itemDTO.DescFlexField.PrivateDescSeg17 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg17);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg18))
                                    itemDTO.DescFlexField.PrivateDescSeg18 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg18);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg19))
                                    itemDTO.DescFlexField.PrivateDescSeg19 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg19);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg20))
                                    itemDTO.DescFlexField.PrivateDescSeg20 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg20);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg21))
                                    itemDTO.DescFlexField.PrivateDescSeg21 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg21);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg22))
                                    itemDTO.DescFlexField.PrivateDescSeg22 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg22);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg23))
                                    itemDTO.DescFlexField.PrivateDescSeg23 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg23);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg24))
                                    itemDTO.DescFlexField.PrivateDescSeg24 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg24);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg25))
                                    itemDTO.DescFlexField.PrivateDescSeg25 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg25);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg26))
                                    itemDTO.DescFlexField.PrivateDescSeg26 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg26);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg27))
                                    itemDTO.DescFlexField.PrivateDescSeg27 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg27);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg28))
                                    itemDTO.DescFlexField.PrivateDescSeg28 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg28);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg29))
                                    itemDTO.DescFlexField.PrivateDescSeg29 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg29);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg30))
                                    itemDTO.DescFlexField.PrivateDescSeg30 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg30);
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
                                    else if (!string.IsNullOrWhiteSpace(data.IsSendObj))
                                    {
                                        #region 档案下发SV服务
                                        //SV: 档案下发SV服务 UFIDA::U9::ISV::ControlObjSendSV::ControlObjSendSV UFIDA.U9.ISV.CBO.PubSV.dll
                                        //传入参数ContextDTO下的EntCode企业编码；UserCode用户编码；OrgCode组织编码；传入FromOrg来源组织编码；
                                        //ToOrgList为目标组织编码集合；FullName实体名称，如料品实体名称为：UFIDA.U9.CBO.SCM.Item.ItemMaster.传入IDs为下发的料品Code集合。 
                                        if (FunSV.uInt(data.IsSendObj) == 1)
                                        {
                                            List<long> ItemList = new List<long>();
                                            ItemList.Add(Item.ID);

                                            List<long> list = new List<long>();
                                            if (Item.MainItemCategory != null && Item.MainItemCategory.Code.StartsWith("10"))
                                            {
                                                Organization Sendorg = Organization.Finder.Find("Code = @Code", new OqlParam("10"));
                                                if (Sendorg != null)
                                                {
                                                    list.Add(Sendorg.ID);
                                                }
                                            }
                                            else if (Item.MainItemCategory != null && Item.MainItemCategory.Code.StartsWith("20"))
                                            {

                                                Organization Sendorg = Organization.Finder.Find("Code = @Code", new OqlParam("20"));
                                                if (Sendorg != null)
                                                {
                                                    list.Add(Sendorg.ID);
                                                }
                                                 
                                                Organization Sendorg1 = Organization.Finder.Find("Code = @Code", new OqlParam("30"));
                                                if (Sendorg1 != null)
                                                {
                                                    list.Add(Sendorg1.ID);
                                                }
                                            }
                                            else if (Item.MainItemCategory != null && Item.MainItemCategory.Code.StartsWith("40"))
                                            {

                                                Organization Sendorg = Organization.Finder.Find("Code = @Code", new OqlParam("40"));
                                                if (Sendorg != null)
                                                {
                                                    list.Add(Sendorg.ID);
                                                }

                                                Organization Sendorg1 = Organization.Finder.Find("Code = @Code", new OqlParam("50"));
                                                if (Sendorg1 != null)
                                                {
                                                    list.Add(Sendorg1.ID);
                                                }
                                            }
                                            if (list.Count > 0)
                                            {

                                                List<Base.Util.EntityBatchDeleteResultData> list2 = new CBO.Pub.Controller.Proxy.OnlineSendObjsProxy
                                                {
                                                    FullName = "UFIDA.U9.CBO.SCM.Item.ItemMaster",
                                                    IDs = ItemList,
                                                    FromOrg = Item.Org.ID,
                                                    ToOrgList = list
                                                }.Do();
                                            }
                                        }
                                        else
                                        {
                                            //SendPath.EntityList sendPEL = SendPath.Finder.FindAll("FromEntity=@ID", new OqlParam(Item.ID));
                                            //List<long> SendPaths = new List<long>();
                                            //List<long> EntityLists = new List<long>();
                                            //List<long> OrgLists = new List<long>();
                                            //if (sendPEL != null)
                                            //{
                                            //    foreach (SendPath sendP in sendPEL)
                                            //    {
                                            //        SendPaths.Add(sendP.ID);
                                            //        OrgLists.Add(sendP.ToOrg.ID);
                                            //        EntityLists.Add(sendP.ToEntity);
                                            //    }
                                            //    new CBO.Pub.Controller.Proxy.CancelSendObjProxy
                                            //    {
                                            //        EntityList = EntityLists,
                                            //        OrgList = OrgLists
                                            //    }.Do();
                                            //}
                                        }
                                        #endregion 档案下发SV服务
                                    }
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = Item.Code;
                                    result.ID = Item.ID.ToString();

                                }
                                scope.Commit();
                            }
                            #endregion

                        }
                        catch (System.Exception ex)
                        {
                            result.Status = "0";
                            result.Msg = "U9服务错误: " + ex.Message; 
                            StackTrace = ex.StackTrace;

                        }
                        resultList.Add(result);
                        #endregion 创建料品档案服务

                    }
                    #endregion
                }
            }
            catch (System.Exception ex)
            {
                resultList.Clear();
                UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData(); 
                result.Status = "0";
                result.Msg = "U9服务错误: " + ex.Message; 
                StackTrace = ex.StackTrace;
                resultList.Add(result);
            }
            #endregion 创建料品档案服务

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            int sec = (int)ts.TotalSeconds;
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + JsonConvert.SerializeObject(resultList) + " ,耗时:" + sec.ToString() + "秒", this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(resultList), this.GetType());
            Tools.WriteLogs("接收日志\\料品档案", timeB, "创建料品档案", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(resultList));

            //Tools.WriteLogs("接口日志", "创建料品档案", guid1, JsonConvert.SerializeObject(bpObj), StackTrace, JsonConvert.SerializeObject(resultList));
            //Tools.InsertU9Log(orgCode, "", "创建料品档案", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return resultList;
        }		
	}

	#endregion
	
	
}