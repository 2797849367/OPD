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
                    //itemDTO.InventoryUOM.Code = bpObj.InventoryUOM_Code;  //库存单位
                    itemDTO.Description = FunSV.uStr(bpObj.Description);//描述
                    //if (bpObj.IsDualUOM == "1")
                    //{ 
                    #region 单位
                    if (!string.IsNullOrEmpty(bpObj.InventoryUOM))
                    {
                        itemDTO.InventoryUOM = new CommonArchiveDataDTOData();
                        itemDTO.InventoryUOM.Code = bpObj.InventoryUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.SalesUOM))
                    {
                        itemDTO.SalesUOM = new CommonArchiveDataDTOData();
                        itemDTO.SalesUOM.Code = bpObj.SalesUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.InventorySecondUOM))
                    {
                        itemDTO.InventorySecondUOM = new CommonArchiveDataDTOData();
                        itemDTO.InventorySecondUOM.Code = bpObj.InventorySecondUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.PurchaseUOM))
                    {
                        itemDTO.PurchaseUOM = new CommonArchiveDataDTOData();
                        itemDTO.PurchaseUOM.Code = bpObj.PurchaseUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.PriceUOM))
                    {
                        itemDTO.PriceUOM = new CommonArchiveDataDTOData();
                        itemDTO.PriceUOM.Code = bpObj.PriceUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.ManufactureUOM))
                    {
                        itemDTO.ManufactureUOM = new CommonArchiveDataDTOData();
                        itemDTO.ManufactureUOM.Code = bpObj.ManufactureUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.MaterialOutUOM))
                    {
                        itemDTO.MaterialOutUOM = new CommonArchiveDataDTOData();
                        itemDTO.MaterialOutUOM.Code = bpObj.MaterialOutUOM;
                    }

                    if (!string.IsNullOrEmpty(bpObj.CostUOM))
                    {
                        itemDTO.CostUOM = new CommonArchiveDataDTOData();
                        itemDTO.CostUOM.Code = bpObj.CostUOM;
                    }
                    if (item0 != null)
                    {
                        itemDTO.IsDualUOM = item0.IsDualUOM;
                        itemDTO.IsMultyUOM = item0.IsMultyUOM;

                    }
                    #endregion 单位 
                    //}
                    itemDTO.Effective = new Base.PropertyTypes.EffectiveData();
                    itemDTO.Effective.IsEffective = bpObj.IsEffective == "1" ? true : false;
                    itemDTO.Effective.DisableDate = FunSV.uDateTime(bpObj.DisableDate);
                    itemDTO.Effective.EffectiveDate = FunSV.uDateTime(bpObj.EffectiveDate);
                    //料品形态属性  4.委外件 6.虚拟件 9.采购件 10.制造件 18.资产
                    itemDTO.ItemFormAttribute = FunSV.uInt(bpObj.ItemFormAttribute);

                    #region 品号属性
                    // 可BOM
                    if (!isAdd)
                        itemDTO.IsBOMEnable = item0.IsBOMEnable;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.IsBOMEnable))
                        itemDTO.IsBOMEnable = (bpObj.IsBOMEnable.Equals("1")) ? true : false;

                    // 可生产
                    if (!isAdd)
                        itemDTO.IsBuildEnable = item0.IsBuildEnable;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.IsBuildEnable))
                        itemDTO.IsBuildEnable = (bpObj.IsBuildEnable.Equals("1")) ? true : false;

                    // 可库存交易
                    if (!isAdd)
                        itemDTO.IsInventoryEnable = item0.IsInventoryEnable;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.IsInventoryEnable))
                        itemDTO.IsInventoryEnable = (bpObj.IsInventoryEnable.Equals("1")) ? true : false;

                    // 可MRP   
                    if (!isAdd)
                        itemDTO.IsMRPEnable = item0.IsMRPEnable;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.IsMRPEnable))
                        itemDTO.IsMRPEnable = (bpObj.IsMRPEnable.Equals("1")) ? true : false;

                    // 可委外
                    if (!isAdd)
                        itemDTO.IsOutsideOperationEnable = item0.IsOutsideOperationEnable;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.IsOutsideOperationEnable))
                        itemDTO.IsOutsideOperationEnable = (bpObj.IsOutsideOperationEnable.Equals("1")) ? true : false;

                    // 可采购
                    if (!isAdd)
                        itemDTO.IsPurchaseEnable = item0.IsPurchaseEnable;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.IsPurchaseEnable))
                        itemDTO.IsPurchaseEnable = (bpObj.IsPurchaseEnable.Equals("1")) ? true : false;

                    // 可销售
                    if (!isAdd)
                        itemDTO.IsSalesEnable = item0.IsSalesEnable;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.IsSalesEnable))
                        itemDTO.IsSalesEnable = (bpObj.IsSalesEnable.Equals("1")) ? true : false;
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
                    if (!isAdd)
                        itemDTO.InventoryInfo.InventoryPlanningMethod = item0.InventoryInfo.InventoryPlanningMethod.Value;
                    else if (isAdd && !string.IsNullOrEmpty(bpObj.InventoryPlanningMethod))
                    {
                        itemDTO.InventoryInfo.InventoryPlanningMethod = int.Parse(bpObj.InventoryPlanningMethod);
                    }

                    if (!isAdd)
                        itemDTO.InventoryInfo.SafetyStockQty = item0.InventoryInfo.SafetyStockQty;
                    else if (isAdd && !string.IsNullOrEmpty(bpObj.SafetyStockQty))
                    {
                        itemDTO.InventoryInfo.SafetyStockQty = decimal.Parse(bpObj.SafetyStockQty);
                    }

                    if (!isAdd)
                        itemDTO.InventoryInfo.InventoryMaxLimitQty = item0.InventoryInfo.InventoryMaxLimitQty;
                    else if (isAdd && !string.IsNullOrEmpty(bpObj.InventoryMaxLimitQty))
                    {
                        itemDTO.InventoryInfo.InventoryMaxLimitQty = decimal.Parse(bpObj.InventoryMaxLimitQty);
                    }

                    if (!isAdd)
                        itemDTO.InventoryInfo.InventoryMinLimitQty = item0.InventoryInfo.InventoryMinLimitQty;
                    else if (isAdd && !string.IsNullOrEmpty(bpObj.InventoryMinLimitQty))
                    {
                        itemDTO.InventoryInfo.InventoryMinLimitQty = decimal.Parse(bpObj.InventoryMinLimitQty);
                    }

                    if (!isAdd)
                        itemDTO.InventoryInfo.IsInvCalculateBySeiban = item0.InventoryInfo.IsInvCalculateBySeiban;

                    //itemDTO.InventoryInfo.IsInvCalculateBySeiban = true;
                    itemDTO.InventoryInfo.PurchaseControlMode = 1;
                    //itemDTO.InventoryInfo.FixPeriod = 0;

                    // InventoryInfo 
                    //dto.m_inventoryInfo = new UFIDAU9ISVItemItemInvInfoDTOData();
                    //dto.m_inventoryInfo.m_inventoryPlanningMethod = 4;
                    //dto.m_inventoryInfo.m_inventoryPlanTime = -1;
                    //dto.m_inventoryInfo.m_turnOverRate = 1;
                    //dto.m_inventoryInfo.m_reserveMode = -1;
                    //dto.m_inventoryInfo.m_supplyMethod = -1;

                    #endregion

                    #region 料品采购信息
                    itemDTO.PurchaseInfo = new ISV.Item.ItemPurchaseInfoDTOData();
                    if (!isAdd)
                    {
                        itemDTO.PurchaseInfo.IsNeedRequest = item0.PurchaseInfo.IsNeedRequest;
                    }
                    else if (isAdd && !string.IsNullOrEmpty(bpObj.IsNeedRequest))
                    {
                        itemDTO.PurchaseInfo.IsNeedRequest = bpObj.IsNeedRequest == "1" ? true : false;
                    }

                    itemDTO.PurchaseInfo.PriceSource = 2;//	手工录入	2

                    //Regex regex = new Regex(@"^[1]");
                    //if (regex.IsMatch(bpObj.Code) && org != null && org.Code.Equals("1"))
                    //{
                    //    itemDTO.PurchaseInfo.IsNeedRequest = false;
                    //    Supplier sup = Supplier.Finder.Find("Org.Code = @OrgCode and Code = @Code", new OqlParam("1"), new OqlParam("SN-0406"));
                    //    CommonArchiveDataDTOData comm = new CommonArchiveDataDTOData();
                    //    if (sup != null)
                    //    {
                    //        comm.ID = sup.ID;
                    //        comm.Code = sup.Code;
                    //        comm.Name = sup.Name;
                    //    }
                    //    itemDTO.PurchaseInfo.Supplier = comm;
                    //}
                    if (!isAdd)
                        itemDTO.PurchaseInfo.PurchaseBatchQty = item0.PurchaseInfo.PurchaseBatchQty;
                    else if (isAdd && !string.IsNullOrEmpty(bpObj.PurchaseBatchQty))
                    {
                        itemDTO.PurchaseInfo.PurchaseBatchQty = decimal.Parse(bpObj.PurchaseBatchQty);
                    }

                    if (!isAdd)
                        itemDTO.PurchaseInfo.MinRcvQty = item0.PurchaseInfo.MinRcvQty;
                    else if (isAdd && !string.IsNullOrEmpty(bpObj.MinRcvQty))
                    {
                        itemDTO.PurchaseInfo.MinRcvQty = decimal.Parse(bpObj.MinRcvQty);
                    }
                    #endregion

                    #region 料品销售信息
                    itemDTO.SaleInfo = new ISV.Item.ItemSaleInfoDTOData();
                    if (!isAdd)
                        itemDTO.SaleInfo.MaxLimitPrice = item0.SaleInfo.MaxLimitPrice;
                    else if (isAdd && !string.IsNullOrEmpty(bpObj.MaxLimitPrice))
                    {
                        itemDTO.SaleInfo.MaxLimitPrice = decimal.Parse(bpObj.MaxLimitPrice);
                    }

                    if (!isAdd)
                        itemDTO.SaleInfo.MinLimitPrice = item0.SaleInfo.MinLimitPrice;
                    else if (isAdd && !string.IsNullOrEmpty(bpObj.MinLimitPrice))
                    {
                        itemDTO.SaleInfo.MinLimitPrice = decimal.Parse(bpObj.MinLimitPrice);
                    }

                    itemDTO.SaleInfo.SaleLimitCurrency = new CommonArchiveDataDTOData();
                    itemDTO.SaleInfo.SaleLimitCurrency.Code = "CNY";

                    #endregion

                    #region 料品生产信息
                    if (!string.IsNullOrWhiteSpace(bpObj.OverRate) || !string.IsNullOrWhiteSpace(bpObj.ProductDepartment) ||
                        !string.IsNullOrWhiteSpace(bpObj.OverFinishType))
                    {
                        itemDTO.MfgInfo = new ISV.Item.ItemMFGInfoDTOData();
                        //if (isAdd && !string.IsNullOrEmpty(bpObj.IssueMaterialBatchQty))
                        //{
                        //    itemDTO.MfgInfo.IssueMaterialBatchQty = decimal.Parse(bpObj.IssueMaterialBatchQty);
                        //}
                        //if (isAdd && !string.IsNullOrEmpty(bpObj.MinSupplyMaterialQty))
                        //{
                        //    itemDTO.MfgInfo.MinSupplyMaterialQty = decimal.Parse(bpObj.MinSupplyMaterialQty);
                        //}
                        //itemDTO.MfgInfo.IsSueOverType = 0;
                        //itemDTO.MfgInfo.BuildQuanSelectType=0;

                        if (item0 != null && item0.MfgInfo.IsAllowExcessMaterial)
                        {
                            //ID	
                            itemDTO.MfgInfo.ID = item0.MfgInfo.ID;
                            //BomControlMode	BOM控制方式
                            itemDTO.MfgInfo.BomControlMode = item0.MfgInfo.BomControlMode.Value;
                            //BuildQuanSelectType	生产数量选择
                            itemDTO.MfgInfo.BuildQuanSelectType = item0.MfgInfo.BuildQuanSelectType.Value;
                            //IsAllowExcessMaterial 允许超额领料
                            itemDTO.MfgInfo.IsAllowExcessMaterial = item0.MfgInfo.IsAllowExcessMaterial;
                            //IsSueOverType	备料超额类型
                            if (item0.MfgInfo.IsSueOverType != null && item0.MfgInfo.IsSueOverType.Value >= 0)
                            {
                                itemDTO.MfgInfo.IsSueOverType = FunSV.uInt(item0.MfgInfo.IsSueOverType.Value);
                            }
                            else
                            {
                                itemDTO.MfgInfo.IsSueOverType = -1;
                            }
                            //StandardMaterialScale	标准备料超额比例
                            itemDTO.MfgInfo.StandardMaterialScale = item0.MfgInfo.StandardMaterialScale;
                            //StandardMaterialQty	备料标准超额量
                            itemDTO.MfgInfo.StandardMaterialQty = item0.MfgInfo.StandardMaterialQty;
                            //IsMixLotControl	混批控制
                            itemDTO.MfgInfo.IsMixLotControl = item0.MfgInfo.IsMixLotControl;
                            //BuildShrinkageRate	产出率
                            itemDTO.MfgInfo.BuildShrinkageRate = item0.MfgInfo.BuildShrinkageRate;
                        }
                        else
                        {
                            //IsAllowExcessMaterial 允许超额领料
                            itemDTO.MfgInfo.IsAllowExcessMaterial = false;
                            //IsSueOverType	备料超额类型 
                            itemDTO.MfgInfo.IsSueOverType = -1;
                            //StandardMaterialScale	标准备料超额比例
                            itemDTO.MfgInfo.StandardMaterialScale = 0;
                            //StandardMaterialQty	备料标准超额量
                            itemDTO.MfgInfo.StandardMaterialQty = 0;
                            //IsMixLotControl	混批控制
                            itemDTO.MfgInfo.IsMixLotControl = false;
                            //BuildShrinkageRate	产出率
                            itemDTO.MfgInfo.BuildShrinkageRate = 1;
                        }

                        //OverFinishType 可超量完工类型
                        if (!string.IsNullOrWhiteSpace(bpObj.OverFinishType))
                        {
                            //不可超量    0, 固定数量	1, 比例  2
                            itemDTO.MfgInfo.OverFinishType = FunSV.uInt(bpObj.OverFinishType);

                            //OverRate 完工超额比例
                            if (FunSV.uInt(bpObj.OverFinishType) == 2)
                            {
                                if (!string.IsNullOrWhiteSpace(bpObj.OverRate))
                                {
                                    itemDTO.MfgInfo.OverRate = FunSV.uDecimal(bpObj.OverRate);
                                }
                                else
                                {

                                }
                            }
                            else
                            {
                                itemDTO.MfgInfo.OverRate = 0;
                            }
                        }
                        //ProductDepartment 生产部门
                        if (!string.IsNullOrWhiteSpace(bpObj.ProductDepartment))
                        {
                            UFIDA.U9.CBO.HR.Department.Department Dep = UFIDA.U9.CBO.HR.Department.Department.Finder.Find("Code='" + bpObj.ProductDepartment + "' and Org.ID=" + orgID + "");
                            if (Dep != null)
                            {
                                itemDTO.MfgInfo.ProductDepartment = new CommonArchiveDataDTOData();
                                itemDTO.MfgInfo.ProductDepartment.Code = bpObj.ProductDepartment;
                                itemDTO.MfgInfo.ProductDepartment.ID = Dep.ID;
                            }
                        }
                    }

                    #endregion

                    #region 料品计划信息
                    itemDTO.MrpInfo = new ISV.Item.ItemMRPInfoDTOData();

                    if (!isAdd)
                        itemDTO.MrpInfo.MRPPlanningType = item0.MrpInfo.MRPPlanningType.Value;
                    else if (isAdd && !string.IsNullOrEmpty(bpObj.MRPPlanningType))
                    {
                        itemDTO.MrpInfo.MRPPlanningType = int.Parse(bpObj.MRPPlanningType);//1.MRP 
                    }

                    if (!isAdd)
                        itemDTO.MrpInfo.FixedLT = item0.MrpInfo.FixedLT;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.FixedLT))
                        itemDTO.MrpInfo.FixedLT = FunSV.uDecimal(bpObj.FixedLT);                            //固定提前期(天

                    if (!isAdd)
                        itemDTO.MrpInfo.LTBatch = item0.MrpInfo.LTBatch;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.LTBatch))
                        itemDTO.MrpInfo.LTBatch = FunSV.uDecimal(bpObj.LTBatch);                            // 提前期批量

                    if (!isAdd)
                        itemDTO.MrpInfo.PurBackwardProcessLT = item0.MrpInfo.PurBackwardProcessLT;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.PurBackwardProcessLT))
                        itemDTO.MrpInfo.PurBackwardProcessLT = FunSV.uDecimal(bpObj.PurBackwardProcessLT);  //采购后提前期(天)

                    if (!isAdd)
                        itemDTO.MrpInfo.PurForwardProcessLT = item0.MrpInfo.PurForwardProcessLT;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.PurForwardProcessLT))
                        itemDTO.MrpInfo.PurForwardProcessLT = FunSV.uDecimal(bpObj.PurForwardProcessLT);    //采购预提前期(天)

                    if (!isAdd)
                        itemDTO.MrpInfo.PurProcessLT = item0.MrpInfo.PurProcessLT;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.PurProcessLT))
                        itemDTO.MrpInfo.PurProcessLT = FunSV.uDecimal(bpObj.PurProcessLT);                  //购处理提前期(天)

                    if (!isAdd)
                        itemDTO.MrpInfo.SaleBackwardProcessLT = item0.MrpInfo.SaleBackwardProcessLT;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.SaleBackwardProcessLT))
                        itemDTO.MrpInfo.SaleBackwardProcessLT = FunSV.uDecimal(bpObj.SaleBackwardProcessLT);//销售后提前期(天)

                    if (!isAdd)
                        itemDTO.MrpInfo.SaleForwardProcessLT = item0.MrpInfo.SaleForwardProcessLT;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.SaleForwardProcessLT))
                        itemDTO.MrpInfo.SaleForwardProcessLT = FunSV.uDecimal(bpObj.SaleForwardProcessLT);  //销售预提前期(天)


                    if (!isAdd)
                        itemDTO.MrpInfo.SaleProcessLT = item0.MrpInfo.SaleProcessLT;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.SaleProcessLT))
                        itemDTO.MrpInfo.SaleProcessLT = FunSV.uDecimal(bpObj.SaleProcessLT);                //销售预提前期(天)

                    if (!isAdd)
                        itemDTO.MrpInfo.SumLT = item0.MrpInfo.SumLT;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.SumLT))
                        itemDTO.MrpInfo.SumLT = FunSV.uDecimal(bpObj.SumLT);                                // 汇总提前期(天)

                    if (!isAdd)
                        itemDTO.MrpInfo.SumManufactureLT = item0.MrpInfo.SumManufactureLT;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.SumManufactureLT))
                        itemDTO.MrpInfo.SumManufactureLT = FunSV.uDecimal(bpObj.SumManufactureLT);          //制造提前期(天)  0

                    if (!isAdd)
                        itemDTO.MrpInfo.VarietyLT = item0.MrpInfo.VarietyLT;
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.VarietyLT))
                        itemDTO.MrpInfo.VarietyLT = FunSV.uDecimal(bpObj.VarietyLT);                        //变动提前期(天) 
                    #endregion

                    #region 料品分类
                    //料品主分类
                    itemDTO.MainItemCategory = new CommonArchiveDataDTOData();
                    itemDTO.MainItemCategory.Code = FunSV.uStr(bpObj.MainItemCategory);
                    //库存分类
                    if (!string.IsNullOrWhiteSpace(bpObj.StockCategory))
                    {
                        UFIDA.U9.CBO.SCM.Item.ItemCategory StockCategory = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.StockCategory + "' and CategorySystem.IsStock=1 and Org=" + orgID + "");
                        if (StockCategory != null)
                        {
                            //throw new Exception("库存分类不存在");
                            itemDTO.StockCategory = new CommonArchiveDataDTOData();
                            itemDTO.StockCategory.ID = StockCategory.ID;
                            itemDTO.StockCategory.Code = StockCategory.Code;
                        }
                    }
                    //生产分类编码
                    if (!string.IsNullOrWhiteSpace(bpObj.ProductionCategory))
                    {
                        UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.ProductionCategory + "' and CategorySystem.IsMFG=1 and Org=" + orgID + "");
                        if (Category != null)
                        {
                            itemDTO.ProductionCategory = new CommonArchiveDataDTOData();
                            itemDTO.ProductionCategory.ID = Category.ID;
                            itemDTO.ProductionCategory.Code = Category.Code;
                        }
                    }
                    //销售分类编码
                    if (!string.IsNullOrWhiteSpace(bpObj.SaleCategory))
                    {
                        UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.SaleCategory + "' and CategorySystem.IsSale=1 and Org=" + orgID + "");
                        if (Category != null)
                        {
                            itemDTO.SaleCategory = new CommonArchiveDataDTOData();
                            itemDTO.SaleCategory.ID = Category.ID;
                            itemDTO.SaleCategory.Code = Category.Code;
                        }
                    }
                    //采购分类编码
                    if (!string.IsNullOrWhiteSpace(bpObj.PurchaseCategory))
                    {
                        UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.PurchaseCategory + "' and CategorySystem.IsPurchase=1 and Org=" + orgID + "");
                        if (Category != null)
                        {
                            itemDTO.PurchaseCategory = new CommonArchiveDataDTOData();
                            itemDTO.PurchaseCategory.ID = Category.ID;
                            itemDTO.PurchaseCategory.Code = Category.Code;
                        }
                    }
                    //MRP分类
                    if (!isAdd && item0.MRPCategory != null)
                    {
                        itemDTO.MRPCategory = new CommonArchiveDataDTOData();
                        itemDTO.MRPCategory.ID = item0.MRPCategory.ID;
                    }
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.MRPCategory))
                    {
                        itemDTO.MRPCategory = new CommonArchiveDataDTOData();
                        UFIDA.U9.CBO.SCM.Item.ItemCategory MRPCategory = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.MRPCategory + "' and CategorySystem.IsMRP=1 and Org=" + orgID + "");
                        if (MRPCategory != null)
                        {
                            //throw new Exception("MRP分类不存在");
                            itemDTO.MRPCategory.ID = MRPCategory.ID;
                            itemDTO.MRPCategory.Code = MRPCategory.Code;
                        }
                    }
                    //成本分类编码
                    if (!string.IsNullOrWhiteSpace(bpObj.CostCategory))
                    {
                        UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.CostCategory + "' and CategorySystem.IsCost=1 and Org=" + orgID + "");
                        if (Category != null)
                        {
                            itemDTO.CostCategory = new CommonArchiveDataDTOData();
                            itemDTO.CostCategory.ID = Category.ID;
                            itemDTO.CostCategory.Code = Category.Code;
                        }
                    }
                    //价格分类编码
                    if (!string.IsNullOrWhiteSpace(bpObj.PriceCategory))
                    {
                        UFIDA.U9.CBO.SCM.Item.ItemCategory Category = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.PriceCategory + "' and CategorySystem.IsPrice=1 and Org=" + orgID + "");
                        if (Category != null)
                        {
                            itemDTO.PriceCategory = new CommonArchiveDataDTOData();
                            itemDTO.PriceCategory.ID = Category.ID;
                            itemDTO.PriceCategory.Code = Category.Code;
                        }
                    }

                    //财务分类
                    if (!string.IsNullOrWhiteSpace(bpObj.AssetCategory))
                    {
                        UFIDA.U9.CBO.SCM.Item.ItemCategory AssetCategory = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.AssetCategory + "' and CategorySystem.IsFI=1 and Org=" + orgID + "");
                        if (AssetCategory != null)
                        {
                            //throw new Exception("财务分类不存在");
                            itemDTO.AssetCategory = new CommonArchiveDataDTOData();
                            itemDTO.AssetCategory.ID = AssetCategory.ID;
                            itemDTO.AssetCategory.Code = AssetCategory.Code;
                        }
                    }



                    //信用分类
                    if (!isAdd && item0.CreditCategory != null)
                    {
                        itemDTO.CreditCategory = new CommonArchiveDataDTOData();
                        itemDTO.CreditCategory.ID = item0.CreditCategory.ID;
                    }
                    else if (isAdd && !string.IsNullOrWhiteSpace(bpObj.CreditCategory))
                    {
                        UFIDA.U9.CBO.SCM.Item.ItemCategory CreditCategory = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + bpObj.CreditCategory + "' and CategorySystem.IsCredit=1 and Org=" + orgID + "");
                        if (CreditCategory != null)
                        {
                            //throw new Exception("信用分类不存在");
                            itemDTO.CreditCategory = new CommonArchiveDataDTOData();
                            itemDTO.CreditCategory.ID = CreditCategory.ID;
                            itemDTO.CreditCategory.Code = CreditCategory.Code;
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
                    if (!isAdd)
                    {
                        if (bpObj.DescFlexFieldInfo != null)
                        {
                            itemDTO.DescFlexField = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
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
                            else
                            {
                                //SV: 档案下发SV服务 UFIDA::U9::ISV::ControlObjSendSV::ControlObjSendSV UFIDA.U9.ISV.CBO.PubSV.dll
                                //传入参数ContextDTO下的EntCode企业编码；UserCode用户编码；OrgCode组织编码；传入FromOrg来源组织编码；
                                //ToOrgList为目标组织编码集合；FullName实体名称，如料品实体名称为：UFIDA.U9.CBO.SCM.Item.ItemMaster.传入IDs为下发的料品Code集合。
                                Organization.EntityList orgEL = Organization.Finder.FindAll("IsPortalOrg = 0 and ID!=@ID", new OqlParam(Item.Org.ID));
                                List<long> list = new List<long>();
                                foreach (Organization orgE in orgEL)
                                {
                                    list.Add(orgE.ID);
                                }

                                List<long> ItemList = new List<long>();
                                ItemList.Add(Item.ID);

                                List<CBO.Pub.Controller.OrgRefData> orglist;
                                CBO.Pub.Controller.Proxy.GetSendOrglistProxy getSendOrglistProxy = new CBO.Pub.Controller.Proxy.GetSendOrglistProxy();
                                getSendOrglistProxy.FromOrg = Item.Org.ID;
                                getSendOrglistProxy.EntityType = "UFIDA.U9.CBO.SCM.Item.ItemMaster";
                                if ( 1!=1)
                                {
                                    getSendOrglistProxy.OrgHierachyType = 1;
                                }
                                orglist = getSendOrglistProxy.Do();

                                //ISV.ControlObjSendSV.Proxy.ControlObjSendSVProxy Proxy3 = new ISV.ControlObjSendSV.Proxy.ControlObjSendSVProxy();
                                //Proxy3.ContextDTO = new ContextDTOData();
                                //Proxy3.ContextDTO.EntCode = UFSoft.UBF.Util.Context.PlatformContext.Current.EnterpriseID;//企业编码;必须填写正确。
                                //Proxy3.ContextDTO.UserCode = UFSoft.UBF.Util.Context.PlatformContext.Current.UserCode;
                                //Proxy3.ContextDTO.OrgCode = Item.Org.Code;
                                //Proxy3.FromOrg = Item.Org.Code;
                                //Proxy3.ToOrgList = ToOrgList;
                                //Proxy3.FullName = "UFIDA.U9.CBO.SCM.Item.ItemMaster";
                                //Proxy3.IDs = ItemList;
                                //Proxy3.TargetOrgCode = Item.Org.Code;
                                //List<ISV.ControlObjSendSV.EntityBatchDeleteResultData> ResultData = Proxy3.Do();
                                //if(ResultData!=null)
                                //{
                                //    foreach (ISV.ControlObjSendSV.EntityBatchDeleteResultData lis in ResultData)
                                //    {
                                //        if (!string.IsNullOrWhiteSpace(lis.ErrorMessage))
                                //        {
                                //            throw new Exception(lis.ErrorMessage);
                                //        }
                                //    }
                                //}


                                new CBO.Pub.Controller.Proxy.OnlineSendObjProxy
                                {
                                    EntitySent = new BusinessEntity.EntityKey(Item.ID, "UFIDA.U9.CBO.SCM.Item.ItemMaster"),
                                    FromOrg = Item.Org.ID,
                                    ToOrgList = list
                                }.Do();




                                List<Base.Util.EntityBatchDeleteResultData> list2 = new CBO.Pub.Controller.Proxy.OnlineSendObjsProxy
                                {
                                    FullName = "UFIDA.U9.CBO.SCM.Item.ItemMaster",
                                    IDs = ItemList,
                                    FromOrg = Item.Org.ID,
                                    ToOrgList = list
                                }.Do();
                            }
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
            Tools.InsertU9Log(orgCode, "", "创建料品档案", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return result;
        }
    }

	#endregion
	
	
}