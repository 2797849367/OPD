namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Base.Organization;
    using CBO.HR.Department;
    using CBO.HR.Operator;
    using CBO.Pub.Controller;
    using CBO.SCM.Item;
    using ISV.SM;
    using ISV.SM.Proxy;
    using Lot;
    using Newtonsoft.Json;
    using PM.PO;
    using SM.SO;
    using SM.SOModify.Proxy;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using UFIDA.U9.CBO.SCM.Customer;
    using UFIDA.U9.SM.ForecastOrder;
    using UFSoft.UBF.AopFrame;
    using UFSoft.UBF.Business;
    using UFSoft.UBF.PL;
    using UFSoft.UBF.Transactions;
    using UFSoft.UBF.Util.Context;
    using WebApiSV.InterfaceSV;

    /// <summary>
    /// CreateSO partial 
    /// </summary>	
    public partial class CreateSO 
	{	
		internal BaseStrategy Select()
		{
			return new CreateSOImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateSOImpementStrategy : BaseStrategy
	{
		public CreateSOImpementStrategy() { }

		public override object Do(object obj)
        {
            CreateSO bpObj = (CreateSO)obj;
            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            result.Status = "0";
            result.Msg = "";
            result.DocNo = "";
            result.ID = "0";
            result.SrcID = bpObj.SrcID;
            long orgID = UFIDA.U9.Base.Context.LoginOrg.ID;
            string orgCode = UFIDA.U9.Base.Context.LoginOrg.Code;
            string userCode = UFIDA.U9.Base.Context.LoginUser;
            Organization org = Organization.Finder.FindByID(FunSV.uLong(orgID));


            string guid1 = Guid.NewGuid().ToString();
            DateTime timeB = DateTime.Now;
            string StackTrace = "";
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[新增销售订单],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());
            #region 新增销售订单

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<CreateSO>(bpObj);

                    if (!FunSV.uIsNullOrEmpty(chkFields))
                    {
                        throw new Exception(chkFields);
                    }
                    if (bpObj.Lines == null)
                    {
                        throw new Exception("行数据为null");
                    }
                    if (bpObj.Lines.Count > 0)
                    {
                        chkFields = FunSV.ForeachClassProperties<SOLineMDTOData>(bpObj.Lines[0]);

                        if (!FunSV.uIsNullOrEmpty(chkFields))
                        {
                            throw new Exception(chkFields);
                        }
                    }
                    #endregion 检查字段缺


                    #region 检查单据

                    UFIDA.U9.SM.SO.SO doc = UFIDA.U9.SM.SO.SO.Finder.Find("DocNo=@DocNo", new OqlParam(FunSV.uStr(bpObj.DocNo)));
                    result.SrcID = bpObj.DescFlexFieldInfo != null ? bpObj.DescFlexFieldInfo.U9PrivateDescSeg1 : "";
                    if (doc == null && bpObj.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1))
                    {
                        doc = UFIDA.U9.SM.SO.SO.Finder.Find
                            ("Org.ID=@Org and DescFlexField.PrivateDescSeg1=@DocNo", new OqlParam(org.ID), new OqlParam(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1));
                    }
                    #endregion 检查单据

                    if (doc == null)
                    {
                        #region 创建销售订单头

                        List<ISV.SM.SaleOrderDTOData> dtoList = new List<ISV.SM.SaleOrderDTOData>();
                        ISV.SM.SaleOrderDTOData dto = new ISV.SM.SaleOrderDTOData();
                        dto.AccountOrg = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                        dto.AccountOrg.ID = FunSV.uLong(orgID);

                        #region 销售—核算 
                        UFIDA.U9.CBO.SCM.Organization.OrgBusinessRelation orgBR = UFIDA.U9.CBO.SCM.Organization.OrgBusinessRelation.Finder.Find("BusinessRelationType=15 and FromOrg.Code=@FromOrgCode", new OqlParam("FromOrgCode", org.Code));
                        if (orgBR != null)
                        {
                            //SettlementOrg	结算组织
                            dto.BalanceOrg = new CommonArchiveDataDTOData();
                            dto.BalanceOrg.ID = orgBR.ToOrg.ID;
                            dto.BalanceOrg.Code = orgBR.ToOrg.Code;
                            //AccountOrg 核算组织
                            dto.AccountOrg = new CommonArchiveDataDTOData();
                            dto.AccountOrg.ID = orgBR.ToOrg.ID;
                            dto.AccountOrg.Code = orgBR.ToOrg.Code;
                            //InvoiceOrg	开票组织
                            dto.InvoiceOrg = new CommonArchiveDataDTOData();
                            dto.InvoiceOrg.ID = orgBR.ToOrg.ID;
                            dto.InvoiceOrg.Code = orgBR.ToOrg.Code;
                        }
                        else
                        {

                            //SettlementOrg	结算组织
                            dto.BalanceOrg = new CommonArchiveDataDTOData();
                            dto.BalanceOrg.ID = org.ID;
                            dto.BalanceOrg.Code = org.Code;
                            //AccountOrg 核算组织
                            dto.AccountOrg = new CommonArchiveDataDTOData();
                            dto.AccountOrg.ID = org.ID;
                            dto.AccountOrg.Code = org.Code;
                            //InvoiceOrg	开票组织
                            dto.InvoiceOrg = new CommonArchiveDataDTOData();
                            dto.InvoiceOrg.ID = org.ID;
                            dto.InvoiceOrg.Code = org.Code;
                        }
                        #endregion 销售—核算


                        //单据类型 
                        dto.DocumentType = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                        dto.DocumentType.ID = QueryEntity.GetSODocType(org, FunSV.uStr(bpObj.DocTypeCode)).ID;
                        dto.DocumentType.Code = FunSV.uStr(bpObj.DocTypeCode);
                        //单号
                        if (!string.IsNullOrWhiteSpace(bpObj.DocNo))
                        {
                            dto.DocNo = FunSV.uStr(bpObj.DocNo);
                        }
                        //单据日期
                        dto.BusinessDate = FunSV.uDateTime(bpObj.BusinessDate);

                        //	客户编码 
                        Customer customer = QueryEntity.GetCustomer(org, FunSV.uStr(bpObj.CustomerCode));
                        dto.OrderBy = new CBO.SCM.Customer.CustomerMISCInfoData();
                        dto.OrderBy.Customer = customer.ID;
                        dto.OrderBy.Code = FunSV.uStr(bpObj.CustomerCode);
                        //交易币编码
                        if (!string.IsNullOrWhiteSpace(bpObj.TCCode))
                        {
                            dto.TC = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.TC.Code = bpObj.TCCode;
                        }
                        //核币编码
                        if (!string.IsNullOrWhiteSpace(bpObj.ACCode))
                        {
                            dto.AC = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.AC.Code = bpObj.ACCode;
                        }
                        //业务员
                        if (!string.IsNullOrWhiteSpace(bpObj.OperCode))
                        {
                            Operators op = QueryEntity.GetOperators(org, FunSV.uStr(bpObj.OperCode));

                            dto.Seller = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.Seller.ID = op.ID;
                            dto.Seller.Code = op.Code;
                            dto.Seller.Name = op.Name;

                            dto.SaleDepartment = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.SaleDepartment.ID = op.Dept.ID;
                            dto.SaleDepartment.Code = op.Dept.Code;
                            dto.SaleDepartment.Name = op.Dept.Name;
                        }
                        else  //部门
                        if (!string.IsNullOrWhiteSpace(bpObj.DeptCode))
                        {
                            Department Dept = QueryEntity.GetDepartment(org, FunSV.uStr(bpObj.DeptCode));
                            dto.SaleDepartment = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.SaleDepartment.ID = Dept.ID;
                            dto.SaleDepartment.Code = Dept.Code;
                            dto.SaleDepartment.Name = Dept.Name;
                        }
                        //客户采购订单号 
                        if (!string.IsNullOrWhiteSpace(bpObj.CustomerPONo))
                        {
                            dto.CustomerPONo = bpObj.CustomerPONo;
                        }
                        //贸易路径			TradePathCode	
                        if (!string.IsNullOrWhiteSpace(bpObj.TradePathCode))
                        {
                            dto.TradePath = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.TradePath.Code = bpObj.TradePathCode;
                        }
                        //价格含税
                        if (!string.IsNullOrWhiteSpace(bpObj.IsTaxPrice))
                        {
                            dto.IsPriceIncludeTax = FunSV.uBool(bpObj.IsTaxPrice);
                        }
                        else
                        {
                            dto.IsPriceIncludeTax = customer.IsTaxPrice;
                        }
                        //SrcDocType 来源类别 
                        //Memo 备注
                        //dto.SOMemoes = new List<SOMemoDTOData>();
                        //SOMemoDTOData soMemo = new SOMemoDTOData();
                        //soMemo.

                        #region 扩展字段
                        if (bpObj.DescFlexFieldInfo != null)
                        {
                            dto.DescFlexField = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                            #region 公共扩展字段
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg1))
                                dto.DescFlexField.PubDescSeg1 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg1);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg2))
                                dto.DescFlexField.PubDescSeg2 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg2);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg3))
                                dto.DescFlexField.PubDescSeg3 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg3);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg4))
                                dto.DescFlexField.PubDescSeg4 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg4);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg5))
                                dto.DescFlexField.PubDescSeg5 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg5);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg6))
                                dto.DescFlexField.PubDescSeg6 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg6);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg7))
                                dto.DescFlexField.PubDescSeg7 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg7);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg8))
                                dto.DescFlexField.PubDescSeg8 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg8);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg9))
                                dto.DescFlexField.PubDescSeg9 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg9);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg10))
                                dto.DescFlexField.PubDescSeg10 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg10);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg11))
                                dto.DescFlexField.PubDescSeg11 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg11);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg12))
                                dto.DescFlexField.PubDescSeg12 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg12);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg13))
                                dto.DescFlexField.PubDescSeg13 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg13);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg14))
                                dto.DescFlexField.PubDescSeg14 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg14);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg15))
                                dto.DescFlexField.PubDescSeg15 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg15);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg16))
                                dto.DescFlexField.PubDescSeg16 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg16);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg17))
                                dto.DescFlexField.PubDescSeg17 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg17);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg18))
                                dto.DescFlexField.PubDescSeg18 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg18);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg19))
                                dto.DescFlexField.PubDescSeg19 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg19);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg20))
                                dto.DescFlexField.PubDescSeg20 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg20);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg21))
                                dto.DescFlexField.PubDescSeg21 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg21);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg22))
                                dto.DescFlexField.PubDescSeg22 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg22);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg23))
                                dto.DescFlexField.PubDescSeg23 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg23);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg24))
                                dto.DescFlexField.PubDescSeg24 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg24);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg25))
                                dto.DescFlexField.PubDescSeg25 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg25);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg26))
                                dto.DescFlexField.PubDescSeg26 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg26);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg27))
                                dto.DescFlexField.PubDescSeg27 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg27);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg28))
                                dto.DescFlexField.PubDescSeg28 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg28);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg29))
                                dto.DescFlexField.PubDescSeg29 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg29);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg30))
                                dto.DescFlexField.PubDescSeg30 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg30);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg31))
                                dto.DescFlexField.PubDescSeg31 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg31);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg32))
                                dto.DescFlexField.PubDescSeg32 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg32);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg33))
                                dto.DescFlexField.PubDescSeg33 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg33);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg34))
                                dto.DescFlexField.PubDescSeg34 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg34);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg35))
                                dto.DescFlexField.PubDescSeg35 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg35);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg36))
                                dto.DescFlexField.PubDescSeg36 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg36);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg37))
                                dto.DescFlexField.PubDescSeg37 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg37);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg38))
                                dto.DescFlexField.PubDescSeg38 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg38);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg39))
                                dto.DescFlexField.PubDescSeg39 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg39);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg40))
                                dto.DescFlexField.PubDescSeg40 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg40);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg41))
                                dto.DescFlexField.PubDescSeg41 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg41);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg42))
                                dto.DescFlexField.PubDescSeg42 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg42);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg43))
                                dto.DescFlexField.PubDescSeg43 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg43);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg44))
                                dto.DescFlexField.PubDescSeg44 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg44);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg45))
                                dto.DescFlexField.PubDescSeg45 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg45);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg46))
                                dto.DescFlexField.PubDescSeg46 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg46);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg47))
                                dto.DescFlexField.PubDescSeg47 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg47);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg48))
                                dto.DescFlexField.PubDescSeg48 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg48);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg49))
                                dto.DescFlexField.PubDescSeg49 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg49);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg50))
                                dto.DescFlexField.PubDescSeg50 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg50);
                            #endregion 公共扩展字段

                            #region 私有段
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1))
                                dto.DescFlexField.PrivateDescSeg1 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg2))
                                dto.DescFlexField.PrivateDescSeg2 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg2);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg3))
                                dto.DescFlexField.PrivateDescSeg3 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg3);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4))
                                dto.DescFlexField.PrivateDescSeg4 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg5))
                                dto.DescFlexField.PrivateDescSeg5 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg5);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg6))
                                dto.DescFlexField.PrivateDescSeg6 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg6);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg7))
                                dto.DescFlexField.PrivateDescSeg7 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg7);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg8))
                                dto.DescFlexField.PrivateDescSeg8 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg8);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg9))
                                dto.DescFlexField.PrivateDescSeg9 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg9);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg10))
                                dto.DescFlexField.PrivateDescSeg10 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg10);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg11))
                                dto.DescFlexField.PrivateDescSeg11 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg11);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg12))
                                dto.DescFlexField.PrivateDescSeg12 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg12);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg13))
                                dto.DescFlexField.PrivateDescSeg13 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg13);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg14))
                                dto.DescFlexField.PrivateDescSeg14 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg14);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg15))
                                dto.DescFlexField.PrivateDescSeg15 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg15);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg16))
                                dto.DescFlexField.PrivateDescSeg16 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg16);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg17))
                                dto.DescFlexField.PrivateDescSeg17 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg17);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg18))
                                dto.DescFlexField.PrivateDescSeg18 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg18);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg19))
                                dto.DescFlexField.PrivateDescSeg19 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg19);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg20))
                                dto.DescFlexField.PrivateDescSeg20 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg20);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg21))
                                dto.DescFlexField.PrivateDescSeg21 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg21);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg22))
                                dto.DescFlexField.PrivateDescSeg22 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg22);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg23))
                                dto.DescFlexField.PrivateDescSeg23 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg23);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg24))
                                dto.DescFlexField.PrivateDescSeg24 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg24);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg25))
                                dto.DescFlexField.PrivateDescSeg25 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg25);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg26))
                                dto.DescFlexField.PrivateDescSeg26 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg26);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg27))
                                dto.DescFlexField.PrivateDescSeg27 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg27);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg28))
                                dto.DescFlexField.PrivateDescSeg28 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg28);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg29))
                                dto.DescFlexField.PrivateDescSeg29 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg29);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg30))
                                dto.DescFlexField.PrivateDescSeg30 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg30);
                            #endregion 私有段
                        }
                        #endregion 扩展字段
                        #endregion 创建销售订单头

                        #region 创建销售订单行

                        dto.SOLines = new List<ISV.SM.SOLineDTOData>();
                        int DocLineNo = 10;
                        foreach (SOLineMDTOData line in bpObj.Lines)
                        {
                            ISV.SM.SOLineDTOData dtoDataL = new ISV.SM.SOLineDTOData();
                            if (string.IsNullOrWhiteSpace(line.DocLineNo))
                            {
                                line.DocLineNo = DocLineNo.ToString();
                                DocLineNo += 10;
                            }
                            //行号
                            dtoDataL.DocLineNo = FunSV.uInt(line.DocLineNo);
                            //OrderByQtyTU 数量
                            dtoDataL.OrderByQtyTU = FunSV.uDecimal(line.OrderByQtyTU);
                            if (!FunSV.uIsNull(line.OrderPriceTC))
                            {
                                //OrderPriceTC 定价
                                dtoDataL.OrderPriceTC = FunSV.uDecimal(line.OrderPriceTC);
                            }
                            //FinallyPriceTC 最终价
                            dtoDataL.FinallyPriceTC = FunSV.uDecimal(line.FinallyPriceTC);
                            //CustomerItemNo 客户料号
                            if (!FunSV.uIsNull(line.CustomerItemNo))
                            {
                                dtoDataL.CustomerItemNo = line.CustomerItemNo;
                            }
                            //CustomerItemName 客户品名
                            if (!FunSV.uIsNull(line.CustomerItemName))
                            {
                                dtoDataL.CustomerItemName = line.CustomerItemName;
                            }
                            #region 料品信息 
                            ItemMaster item1 = QueryEntity.GetItemMaster(org, line.ItemCode);
                            //料品信息 
                            CBO.SCM.Item.ItemInfoData itemInfo = new CBO.SCM.Item.ItemInfoData();
                            itemInfo.ItemID = item1.ID;
                            itemInfo.ItemCode = item1.Code;
                            itemInfo.ItemName = item1.Name;
                            itemInfo.ItemVersion = item1.Version;
                            itemInfo.ItemGrade = -1;  //等级
                            itemInfo.ItemPotency = -1;  //成分 
                            dtoDataL.ItemInfo = itemInfo;

                            #endregion

                            //免费品类型枚举		FreeType	0:赠品 1.备损品
                            if (!FunSV.uIsNullOrEmpty(line.FreeType))
                            {
                                dtoDataL.PriceSource = 1;
                                dtoDataL.FreeType = FunSV.uInt(line.FreeType);
                                //dtoDataL.FinallyPriceTC = 0;
                                //dtoDataL.TaxMoneyTC = 0;
                                //dtoDataL.NetMoneyTC = 0;
                                //dtoDataL.TotalMoneyTC = 0;
                            }
                            //贸易路径			TradePathCode	
                            if (!string.IsNullOrWhiteSpace(bpObj.TradePathCode))
                            {
                                dtoDataL.TradePath = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                dtoDataL.TradePath.Code = bpObj.TradePathCode;
                            }

                            List<UFIDA.U9.ISV.SM.SOShipLineDTOData> soShipLineDs = new List<UFIDA.U9.ISV.SM.SOShipLineDTOData>();
                            UFIDA.U9.ISV.SM.SOShipLineDTOData soShipLineD = new UFIDA.U9.ISV.SM.SOShipLineDTOData();
                            soShipLineD.DocSubLineNo = FunSV.uInt(line.DocLineNo);
                            soShipLineD.ItemInfo = itemInfo;
                            //交期	
                            soShipLineD.RequireDate = FunSV.uDateTime(line.RequireDate);
                            //4.当前组织出货
                            soShipLineD.DemandTransformType = 4;

                            //贸易路径			TradePathCode	
                            if (!string.IsNullOrWhiteSpace(bpObj.TradePathCode))
                            {
                                soShipLineD.TradPath = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                soShipLineD.TradPath.Code = bpObj.TradePathCode;
                                soShipLineD.SupplySource = 4;
                            }
                            //存储地点
                            //LotCode 批号
                            LotMaster LotM = null;
                            if (!string.IsNullOrEmpty(line.WhCode))
                            {
                                UFIDA.U9.CBO.SCM.Warehouse.Warehouse wh = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(org, FunSV.uStr(line.WhCode));
                                soShipLineD.WH = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                soShipLineD.WH.Code = line.WhCode;
                                if (item1.InventoryInfo.LotParam != null && wh != null && wh.IsLot && !string.IsNullOrWhiteSpace(line.LotCode))
                                {
                                    LotM = QueryEntity.GetLotMaster(dtoDataL.ItemInfo.ItemCode, line.LotCode);
                                    soShipLineD.Lot = new LotMasterInfoData();
                                    soShipLineD.Lot.LotMaster = LotM.ID;
                                    soShipLineD.Lot.LotCode = line.LotCode;
                                }
                            }

                            //来源类别  	手工创建	0
                            if (FunSV.uInt(bpObj.SrcDocType) == 0)
                            {
                                #region 来源手工 

                                dtoDataL.OriginalPriceIncludeTax = dto.IsPriceIncludeTax ? 1 : 0;
                                soShipLineD.SrcDocType = SOSourceTypeEnum.Manual.Value; ;//来源单据类别   
                                dtoDataL.SrcDocType = SOSourceTypeEnum.Manual.Value; ;//来源单据类别   
                                dto.SOSrcType = SOSourceTypeEnum.Manual.Value; ;//来源单据类别
                                #endregion 来源手工
                            }//ForecastOrder	预测订单
                            else if (FunSV.uInt(bpObj.SrcDocType) == 10)
                            {
                                #region 预测订单 

                                //ForecastOrderLine SrcDocL = ForecastOrderLine.Finder.Find("ForecastOrder.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(line.SrcDocNo)), new OqlParam(FunSV.uStr(line.SrcDocLineNo)));
                                //if (SrcDocL == null)
                                //{
                                //    throw new Exception("当前组织没找不到单号为:" + FunSV.uStr(line.SrcDocNo) + ",行为:" + FunSV.uStr(line.SrcDocLineNo) + "的预测订单行！");
                                //}
                                //if (!SrcDocL.ItemInfo.ItemCode.Equals(line.ItemCode))
                                //{
                                //    throw new Exception(" 单号为:" + FunSV.uStr(line.SrcDocNo) + ",行为:" + FunSV.uStr(line.SrcDocLineNo) + "的预测订单行的料号为：" + SrcDocL.ItemInfo.ItemCode + ",请检查！");
                                //}
                                ////预测订单
                                //dto.SOSrcType = SOSourceTypeEnum.ForecastOrder.Value; ;//来源单据类别   
                                ////预测订单
                                //dtoDataL.SrcDocType = SOSourceTypeEnum.ForecastOrder.Value; ;//来源单据类别   
                                ////dtoDataL.SrcDocVer = SrcDocL.ForecastOrder.SysVersion.ToString();
                                //dtoDataL.SrcOrg = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                //dtoDataL.SrcOrg.ID = SrcDocL.ForecastOrder.Org.ID;
                                //dtoDataL.SrcOrg.Code = SrcDocL.ForecastOrder.Org.Code;
                                //dtoDataL.SrcOrg.Name = SrcDocL.ForecastOrder.Org.Name;
                                //dtoDataL.SrcDoc = SrcDocL.ForecastOrder.ID;
                                //dtoDataL.SrcDocDate = SrcDocL.ForecastOrder.BusinessDate;
                                //dtoDataL.SrcDocLine = SrcDocL.ID;
                                //dtoDataL.SrcDocLineNo = SrcDocL.DocLineNo;
                                //dtoDataL.SrcDocNo = SrcDocL.ForecastOrder.DocNo;
                                ////dtoDataL.SrcDocSubLineNo = 0;
                                ////dtoDataL.SrcDocVer = 0; 
                                ////dtoDataL.SrcDocPrice = 0;
                                ////dtoDataL.SrcDocSubLine = 0;
                                ////dtoDataL.SrcDocSubLineNo = 0;
                                ////dtoDataL.SrcDocTransType = 0;
                                ////销售订单子行
                                //soShipLineD.SrcDocType = SOSourceTypeEnum.ForecastOrder.Value; ;//来源单据类别   
                                ////soShipLineD.SrcDocVer = SrcDocL.SysVersion.ToString();
                                //soShipLineD.SrcOrg = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                //soShipLineD.SrcOrg.ID = SrcDocL.ForecastOrder.Org.ID;
                                //soShipLineD.SrcOrg.Code = SrcDocL.ForecastOrder.Org.Code;
                                //soShipLineD.SrcOrg.Name = SrcDocL.ForecastOrder.Org.Name;
                                //soShipLineD.SrcDoc = SrcDocL.ForecastOrder.ID;
                                //soShipLineD.SrcDocDate = SrcDocL.ForecastOrder.BusinessDate;
                                //soShipLineD.SrcDocLine = SrcDocL.ID;
                                //soShipLineD.SrcDocLineNo = SrcDocL.DocLineNo;
                                //soShipLineD.SrcDocNo = SrcDocL.ForecastOrder.DocNo;
                                ////soShipLineD.SrcDocSubLine = 0;
                                ////soShipLineD.SrcDocSubLineNo = 0;
                                #endregion 预测订单
                            }

                            #region 扩展字段
                            if (line.DescFlexFieldInfo != null)
                            {
                                dtoDataL.DescFlexField = new Base.FlexField.DescFlexField.DescFlexSegmentsData();
                                #region 公共扩展字段
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg1))
                                    dtoDataL.DescFlexField.PubDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg1);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg2))
                                    dtoDataL.DescFlexField.PubDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg2);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg3))
                                    dtoDataL.DescFlexField.PubDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg3);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg4))
                                    dtoDataL.DescFlexField.PubDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg4);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg5))
                                    dtoDataL.DescFlexField.PubDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg5);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg6))
                                    dtoDataL.DescFlexField.PubDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg6);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg7))
                                    dtoDataL.DescFlexField.PubDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg7);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg8))
                                    dtoDataL.DescFlexField.PubDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg8);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg9))
                                    dtoDataL.DescFlexField.PubDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg9);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg10))
                                    dtoDataL.DescFlexField.PubDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg10);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg11))
                                    dtoDataL.DescFlexField.PubDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg11);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg12))
                                    dtoDataL.DescFlexField.PubDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg12);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg13))
                                    dtoDataL.DescFlexField.PubDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg13);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg14))
                                    dtoDataL.DescFlexField.PubDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg14);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg15))
                                    dtoDataL.DescFlexField.PubDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg15);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg16))
                                    dtoDataL.DescFlexField.PubDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg16);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg17))
                                    dtoDataL.DescFlexField.PubDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg17);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg18))
                                    dtoDataL.DescFlexField.PubDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg18);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg19))
                                    dtoDataL.DescFlexField.PubDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg19);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg20))
                                    dtoDataL.DescFlexField.PubDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg20);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg21))
                                    dtoDataL.DescFlexField.PubDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg21);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg22))
                                    dtoDataL.DescFlexField.PubDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg22);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg23))
                                    dtoDataL.DescFlexField.PubDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg23);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg24))
                                    dtoDataL.DescFlexField.PubDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg24);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg25))
                                    dtoDataL.DescFlexField.PubDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg25);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg26))
                                    dtoDataL.DescFlexField.PubDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg26);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg27))
                                    dtoDataL.DescFlexField.PubDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg27);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg28))
                                    dtoDataL.DescFlexField.PubDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg28);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg29))
                                    dtoDataL.DescFlexField.PubDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg29);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg30))
                                    dtoDataL.DescFlexField.PubDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg30);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg31))
                                    dtoDataL.DescFlexField.PubDescSeg31 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg31);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg32))
                                    dtoDataL.DescFlexField.PubDescSeg32 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg32);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg33))
                                    dtoDataL.DescFlexField.PubDescSeg33 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg33);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg34))
                                    dtoDataL.DescFlexField.PubDescSeg34 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg34);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg35))
                                    dtoDataL.DescFlexField.PubDescSeg35 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg35);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg36))
                                    dtoDataL.DescFlexField.PubDescSeg36 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg36);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg37))
                                    dtoDataL.DescFlexField.PubDescSeg37 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg37);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg38))
                                    dtoDataL.DescFlexField.PubDescSeg38 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg38);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg39))
                                    dtoDataL.DescFlexField.PubDescSeg39 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg39);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg40))
                                    dtoDataL.DescFlexField.PubDescSeg40 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg40);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg41))
                                    dtoDataL.DescFlexField.PubDescSeg41 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg41);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg42))
                                    dtoDataL.DescFlexField.PubDescSeg42 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg42);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg43))
                                    dtoDataL.DescFlexField.PubDescSeg43 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg43);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg44))
                                    dtoDataL.DescFlexField.PubDescSeg44 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg44);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg45))
                                    dtoDataL.DescFlexField.PubDescSeg45 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg45);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg46))
                                    dtoDataL.DescFlexField.PubDescSeg46 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg46);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg47))
                                    dtoDataL.DescFlexField.PubDescSeg47 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg47);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg48))
                                    dtoDataL.DescFlexField.PubDescSeg48 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg48);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg49))
                                    dtoDataL.DescFlexField.PubDescSeg49 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg49);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg50))
                                    dtoDataL.DescFlexField.PubDescSeg50 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg50);
                                #endregion 公共扩展字段

                                #region 私有段
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg1))
                                    dtoDataL.DescFlexField.PrivateDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg2))
                                    dtoDataL.DescFlexField.PrivateDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg2);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg3))
                                    dtoDataL.DescFlexField.PrivateDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg3);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg4))
                                    dtoDataL.DescFlexField.PrivateDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg4);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg5))
                                    dtoDataL.DescFlexField.PrivateDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg5);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg6))
                                    dtoDataL.DescFlexField.PrivateDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg6);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg7))
                                    dtoDataL.DescFlexField.PrivateDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg7);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg8))
                                    dtoDataL.DescFlexField.PrivateDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg8);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg9))
                                    dtoDataL.DescFlexField.PrivateDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg9);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg10))
                                    dtoDataL.DescFlexField.PrivateDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg10);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg11))
                                    dtoDataL.DescFlexField.PrivateDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg11);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg12))
                                    dtoDataL.DescFlexField.PrivateDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg12);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg13))
                                    dtoDataL.DescFlexField.PrivateDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg13);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg14))
                                    dtoDataL.DescFlexField.PrivateDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg14);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg15))
                                    dtoDataL.DescFlexField.PrivateDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg15);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg16))
                                    dtoDataL.DescFlexField.PrivateDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg16);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg17))
                                    dtoDataL.DescFlexField.PrivateDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg17);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg18))
                                    dtoDataL.DescFlexField.PrivateDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg18);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg19))
                                    dtoDataL.DescFlexField.PrivateDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg19);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg20))
                                    dtoDataL.DescFlexField.PrivateDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg20);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg21))
                                    dtoDataL.DescFlexField.PrivateDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg21);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg22))
                                    dtoDataL.DescFlexField.PrivateDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg22);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg23))
                                    dtoDataL.DescFlexField.PrivateDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg23);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg24))
                                    dtoDataL.DescFlexField.PrivateDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg24);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg25))
                                    dtoDataL.DescFlexField.PrivateDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg25);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg26))
                                    dtoDataL.DescFlexField.PrivateDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg26);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg27))
                                    dtoDataL.DescFlexField.PrivateDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg27);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg28))
                                    dtoDataL.DescFlexField.PrivateDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg28);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg29))
                                    dtoDataL.DescFlexField.PrivateDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg29);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg30))
                                    dtoDataL.DescFlexField.PrivateDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg30);
                                #endregion 私有段
                            }
                            soShipLineD.DescFlexField = dtoDataL.DescFlexField;
                            #endregion 扩展字段
                            soShipLineDs.Add(soShipLineD);
                            dtoDataL.SOShiplines = soShipLineDs;
                            dto.SOLines.Add(dtoDataL);
                        }
                        dtoList.Add(dto);
                        #endregion 创建销售订单行

                        #region 唯一性校验
                        //string StrCheck = string.Empty;
                        //foreach (SOLineMDTOData rcv in bpObj.Lines)
                        //{
                        //    if (rcv.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(rcv.DescFlexFieldInfo.U9PrivateDescSeg2))
                        //    {
                        //        SOLine rcvL = SOLine.Finder.Find("DescFlexField.PrivateDescSeg2=@PrivateDescSeg2", new OqlParam(rcv.DescFlexFieldInfo.U9PrivateDescSeg2));
                        //        if (rcvL != null)
                        //        {
                        //            StrCheck = StrCheck + "OA明细ID:【" + rcv.DescFlexFieldInfo.U9PrivateDescSeg2
                        //    + "】 与单号:【" + FunSV.uStr(rcvL.SO.DocNo) + "】行号:" + FunSV.uStr(rcvL.DocLineNo) + "的销售单行私有段2（OA明细ID）重复！";
                        //        }
                        //        foreach (SOLineMDTOData soL in bpObj.Lines)
                        //        {
                        //            if (soL.DocLineNo != rcv.DocLineNo && soL.DescFlexFieldInfo != null && rcv.DescFlexFieldInfo.U9PrivateDescSeg2.Equals(soL.DescFlexFieldInfo.U9PrivateDescSeg2))
                        //            {
                        //                StrCheck = StrCheck + "行号:" + FunSV.uStr(rcv.DocLineNo) + "的销售单行私有段2(OA明细ID):【" + rcv.DescFlexFieldInfo.U9PrivateDescSeg2 + "】 存在重复了！";
                        //            }
                        //        }
                        //    }
                        //    else
                        //    {

                        //        StrCheck = StrCheck + "行号:" + FunSV.uStr(rcv.DocLineNo) + "的销售单行私有段2（OA明细ID）不能为空！";
                        //    }

                        //}
                        //if (!string.IsNullOrWhiteSpace(StrCheck))
                        //{
                        //    throw new Exception(StrCheck);
                        //}
                        #endregion 唯一性校验

                        #region 调用创建销售订单的服务 
                        using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                        {
                            string IsTaxPrice = string.Empty;
                            string PriceListID = string.Empty;
                            string PriceListCode = string.Empty;
                            string PriceListName = string.Empty;
                            if (FunSV.uInt(bpObj.SrcDocType) == 0 && !string.IsNullOrWhiteSpace(bpObj.IsTaxPrice) && customer != null && customer.IsTaxPrice != FunSV.uBool(bpObj.IsTaxPrice))
                            {
                                IsTaxPrice = FunSV.uStr(customer.IsTaxPrice);
                                PriceListID = FunSV.uStr(customer.PriceListID);
                                PriceListCode = FunSV.uStr(customer.PriceListCode);
                                PriceListName = FunSV.uStr(customer.PriceListName);
                                //价格含税
                                //customer.IsTaxPrice = FunSV.uBool(bpObj.IsTaxPrice);

                                System.Data.DataSet ds1 = new System.Data.DataSet();
                                string sql = string.Format(@"UPDATE A SET A.IsTaxPrice='{0}',A.PriceListID='{1}',A.PriceListCode='{2}',A.PriceListName='{3}' FROM CBO_Customer AS A Where A.ID = {4}",
                                 FunSV.uBool(bpObj.IsTaxPrice) ? "1" : "0", 0, "", "", customer.ID);
                                UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                            }
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            ISV.SM.Proxy.CommonCreateSOSRVProxy proxy = new ISV.SM.Proxy.CommonCreateSOSRVProxy();
                            proxy.SOs = dtoList;
                            List<CommonArchiveDataDTOData> retDataC = proxy.Do();

                            foreach (CommonArchiveDataDTOData T in retDataC)
                            {
                                doc = SO.Finder.FindByID(FunSV.uLong(T.ID));
                                if (doc == null)
                                {
                                    throw new Exception("单号" + T.Code + "生成失败，无法捕捉异常信息,请重试");
                                }
                                result.DocNo = string.Format(doc.DocNo);
                                result.ID = string.Format(FunSV.uStr(doc.ID));
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                //ApproveDoc.ApproveSO(doc, FunSV.uInt(bpObj.Status));

                                #region 预测订单 10
                                if (FunSV.uInt(bpObj.SrcDocType) == 10)
                                {
                                    using (ISession session = Session.Open())
                                    {
                                        foreach (SOLine soLine2 in doc.SOLines)
                                        {
                                            foreach (SOLineMDTOData line in bpObj.Lines)
                                            {
                                                ForecastOrderLine SrcDocL = ForecastOrderLine.Finder.Find("ForecastOrder.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(line.SrcDocNo)), new OqlParam(FunSV.uStr(line.SrcDocLineNo)));
                                                if (SrcDocL == null)
                                                {
                                                    throw new Exception("当前组织没找不到单号为:" + FunSV.uStr(line.SrcDocNo) + ",行为:" + FunSV.uStr(line.SrcDocLineNo) + "的预测订单行！");
                                                }
                                                if (!SrcDocL.ItemInfo.ItemCode.Equals(line.ItemCode))
                                                {
                                                    throw new Exception(" 单号为:" + FunSV.uStr(line.SrcDocNo) + ",行为:" + FunSV.uStr(line.SrcDocLineNo) + "的预测订单行的料号为：" + SrcDocL.ItemInfo.ItemCode + ",请检查！");
                                                }
                                                if (line.DescFlexFieldInfo != null && soLine2.DescFlexField.PrivateDescSeg2.Equals(line.DescFlexFieldInfo.U9PrivateDescSeg2))
                                                {
                                                    //预测订单
                                                    doc.SOSrcType = SOSourceTypeEnum.ForecastOrder;
                                                    doc.SrcOrg = SrcDocL.ForecastOrder.Org;
                                                    //预测订单行
                                                    soLine2.SrcDocType = SOSourceTypeEnum.ForecastOrder;
                                                    // soLine2.SrcDocVer = "0";
                                                    soLine2.SrcOrg = SrcDocL.ForecastOrder.Org;
                                                    soLine2.SrcDoc = SrcDocL.ForecastOrder.ID;
                                                    soLine2.SrcDocDate = SrcDocL.ForecastOrder.BusinessDate;
                                                    soLine2.SrcDocLine = SrcDocL.ID;
                                                    soLine2.SrcDocLineNo = SrcDocL.DocLineNo;
                                                    soLine2.SrcDocNo = SrcDocL.ForecastOrder.DocNo;
                                                    //soLine2.SrcDocPrice = 0;
                                                    //soLine2.SrcDocSubLine = 0;
                                                    //soLine2.SrcDocSubLineNo = 0;
                                                    //soLine2.SrcDocTransType = 0;
                                                    foreach (SOShipline soShipLine2 in soLine2.SOShiplines)
                                                    {
                                                        //预测订单行 
                                                        soShipLine2.SrcDocType = SOSourceTypeEnum.ForecastOrder;
                                                        //soShipLine2.SrcDocVer = "0";
                                                        soShipLine2.SrcOrg = SrcDocL.ForecastOrder.Org;
                                                        soShipLine2.SrcDoc = SrcDocL.ForecastOrder.ID;
                                                        soShipLine2.SrcDocDate = SrcDocL.ForecastOrder.BusinessDate;
                                                        soShipLine2.SrcDocLine = SrcDocL.ID;
                                                        soShipLine2.SrcDocLineNo = SrcDocL.DocLineNo;
                                                        soShipLine2.SrcDocNo = SrcDocL.ForecastOrder.DocNo;
                                                        //soShipLine2.SrcDocSubLine = 0;
                                                        //soShipLine2.SrcDocSubLineNo = 0;
                                                        session.InList(soShipLine2);
                                                    }
                                                    session.InList(soLine2);
                                                }
                                            }
                                        }
                                    }
                                }
                                #endregion 预测订单  
                                if (FunSV.uInt(bpObj.Status) >= 1)
                                {
                                    #region 提交
                                    using (ISession session = Session.Open())
                                    {
                                        doc.Status = UFIDA.U9.SM.SO.SODocStatusEnum.Approving;
                                        session.Commit();
                                    }
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                    #endregion
                                }
                                if (FunSV.uInt(bpObj.Status) >= 2)
                                {
                                    #region 审核
                                    using (ISession session = Session.Open())
                                    {
                                        UFIDA.U9.SM.SO.SO so3 = UFIDA.U9.SM.SO.SO.Finder.FindByID(doc.ID);
                                        if (so3 != null)
                                        {
                                            so3.Status = UFIDA.U9.SM.SO.SODocStatusEnum.Approved;
                                        }
                                        session.Commit();
                                    }
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                    doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
                                    if (doc.Status != SODocStatusEnum.Approved)
                                    {
                                        throw new Exception("单号" + doc.DocNo + "销售订单，审核未通过,请重试");
                                    }
                                    #endregion
                                }

                            }


                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            if (!string.IsNullOrWhiteSpace(IsTaxPrice))
                            {
                                System.Data.DataSet ds1 = new System.Data.DataSet();
                                string sql = string.Format(@"UPDATE A SET A.IsTaxPrice='{0}',A.PriceListID='{1}',A.PriceListCode='{2}',A.PriceListName='{3}' FROM CBO_Customer AS A Where A.ID = {4}",
                                 FunSV.uBool(IsTaxPrice) ? "1" : "0", PriceListID, PriceListCode, PriceListName, customer.ID);
                                UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                            }
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            scope.Commit();
                        }
                        #endregion

                        #region 内推
                        SO SrcDoc = SO.Finder.FindByID(FunSV.uLong(result.ID));
                        doc = SO.Finder.FindByID(FunSV.uLong(result.ID));
                        CommonArchiveDataDTOData DataD = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                        if (doc != null && doc.Status == UFIDA.U9.SM.SO.SODocStatusEnum.Approved && doc.TradePath != null)
                        {
                            List<long> SOToPOlineID = new List<long>();
                            DataD.SysState = doc.SysState;
                            DataD.Code = doc.DocNo;
                            DataD.ID = doc.ID;
                            foreach (SOLine soLine in doc.SOLines)
                            {
                                foreach (SOShipline soshipLine in soLine.SOShiplines)
                                {
                                    SOToPOlineID.Add(soshipLine.ID);
                                }
                            }
                            try
                            {
                                SM.SO.Proxy.SOToPOCreatedProxy SOToPOProxy = new SM.SO.Proxy.SOToPOCreatedProxy();
                                SOToPOProxy.Org = doc.Org.ID;
                                SOToPOProxy.SOShiplineID = new List<long>();
                                SOToPOProxy.PODatetime = doc.BusinessDate;
                                SOToPOProxy.ThrowType = 1;
                                SOToPOProxy.SplitStringList = new List<string>();
                                SOToPOProxy.SOShiplineID = SOToPOlineID;
                                SOToPOCreatedResultDTOData SOToPO = SOToPOProxy.Do();
                                if (SOToPO != null && !string.IsNullOrWhiteSpace(SOToPO.ErrorMsg))
                                {
                                    throw new Exception("[抛转服务失败]:" + SOToPO.ErrorMsg);
                                }

                            }
                            catch (Exception Ex)
                            {
                                #region 删除销售
                                string Message = "";
                                doc = SO.Finder.FindByID(result.ID);
                                if (doc != null)
                                {
                                    try
                                    {

                                        if (doc.Status.Value >= 3)
                                        {
                                            SM.SOModify.Proxy.SOModifyStatusModifyBPProxy Proxy1 = new SM.SOModify.Proxy.SOModifyStatusModifyBPProxy();
                                            Proxy1.SOModifyDtos = new List<SM.SOModify.SOModifyDTOData>();
                                            SM.SOModify.SOModifyDTOData sODTO = new SM.SOModify.SOModifyDTOData();
                                            sODTO.ID = doc.ID;
                                            sODTO.Status = 1;
                                            sODTO.SysVersion = doc.SysVersion;
                                            Proxy1.SOModifyDtos.Add(sODTO);
                                            Proxy1.Do();
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                        }
                                        if (doc.Status.Value >= 3)
                                        {
                                            using (ISession session = Session.Open())
                                            {
                                                doc = UFIDA.U9.SM.SO.SO.Finder.FindByID(doc.ID);
                                                if (doc != null)
                                                {
                                                    doc.Status = UFIDA.U9.SM.SO.SODocStatusEnum.Open;
                                                }
                                                session.Commit();
                                            }
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                        }
                                        if (doc.Status.Value > 1)
                                        {
                                            Message = Message + "[弃审状失败]";
                                        }
                                        ISV.SM.Proxy.CommonDeleteSOSRVProxy DeleteSO = new ISV.SM.Proxy.CommonDeleteSOSRVProxy();
                                        DeleteSO.SOs = new List<CommonArchiveDataDTOData>();
                                        DeleteSO.SOs.Add(DataD);
                                        DeleteSO.Do();
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                    }
                                    catch (Exception Ex1)
                                    {
                                        Message = Message + "[删除失败]:" + Ex1.Message;
                                    }
                                }
                                #endregion
                                throw new Exception("[抛转失败]:" + Ex.Message + Message);

                            }
                        }
                        #endregion

                    }
                    else
                    {
                        #region 修改销售订单
                        List<ISV.SM.SaleOrderDTOData> dtoList = new List<ISV.SM.SaleOrderDTOData>();

                        UFIDA.U9.ISV.SM.Proxy.CommonQuerySOSRVProxy QueryProxy = new ISV.SM.Proxy.CommonQuerySOSRVProxy();
                        QueryProxy.SOs = new List<CommonArchiveDataDTOData>();
                        CommonArchiveDataDTOData dto = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                        dto.ID = doc.ID;
                        dto.Code = doc.DocNo;
                        QueryProxy.SOs.Add(dto);
                        dtoList = QueryProxy.Do();
                        if (dtoList != null && dtoList.Count > 0 && dtoList[0].SOLines.Count > 0)
                        {
                            //业务员
                            if (!string.IsNullOrWhiteSpace(bpObj.OperCode))
                            {
                                Operators op = QueryEntity.GetOperators(org, FunSV.uStr(bpObj.OperCode));

                                dtoList[0].Seller = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                dtoList[0].Seller.ID = op.ID;
                                dtoList[0].Seller.Code = op.Code;
                                dtoList[0].Seller.Name = op.Name;

                                dtoList[0].SaleDepartment = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                dtoList[0].SaleDepartment.ID = op.Dept.ID;
                                dtoList[0].SaleDepartment.Code = op.Dept.Code;
                                dtoList[0].SaleDepartment.Name = op.Dept.Name;
                            }
                            else  //部门
                            if (!string.IsNullOrWhiteSpace(bpObj.DeptCode))
                            {
                                Department Dept = QueryEntity.GetDepartment(org, FunSV.uStr(bpObj.DeptCode));
                                dtoList[0].SaleDepartment = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                dtoList[0].SaleDepartment.ID = Dept.ID;
                                dtoList[0].SaleDepartment.Code = Dept.Code;
                                dtoList[0].SaleDepartment.Name = Dept.Name;
                            }
                            foreach (UFIDA.U9.ISV.SM.SOLineDTOData dtoDataL in dtoList[0].SOLines)
                            {
                                foreach (SOLineMDTOData line in bpObj.Lines)
                                {
                                    if (dtoDataL.DocLineNo.Equals(FunSV.uInt(line.DocLineNo)))
                                    {
                                        if (!FunSV.uIsNull(line.OrderByQtyTU))
                                        {
                                            //OrderByQtyTU 数量
                                            dtoDataL.OrderByQtyTU = FunSV.uDecimal(line.OrderByQtyTU);
                                        }
                                        if (!FunSV.uIsNull(line.OrderPriceTC))
                                        {
                                            //OrderPriceTC 定价
                                            dtoDataL.OrderPriceTC = FunSV.uDecimal(line.OrderPriceTC);
                                        }
                                        if (!FunSV.uIsNull(line.FinallyPriceTC))
                                        {
                                            //FinallyPriceTC 最终价
                                            dtoDataL.FinallyPriceTC = FunSV.uDecimal(line.FinallyPriceTC);
                                        }
                                        //CustomerItemNo 客户料号
                                        if (!FunSV.uIsNull(line.CustomerItemNo))
                                        {
                                            dtoDataL.CustomerItemNo = line.CustomerItemNo;
                                        }
                                        //CustomerItemName 客户品名
                                        if (!FunSV.uIsNull(line.CustomerItemName))
                                        {
                                            dtoDataL.CustomerItemName = line.CustomerItemName;
                                        }
                                    }
                                    //else if (FunSV.uInt(line.DocLineNo) <= 0)
                                    //{
                                    //    throw new Exception("修改销售订单行数据时，行号不可为为空null");
                                    //}
                                }
                            }
                        }
                        if (dtoList.Count > 0)
                        {
                            UFIDA.U9.ISV.SM.Proxy.CommonModifySOSRVProxy proxy = new ISV.SM.Proxy.CommonModifySOSRVProxy();

                            proxy.SOs = dtoList;
                            bool frog = proxy.Do();
                        }
                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                        doc = SO.Finder.FindByID(doc.ID);
                        result.DocNo = string.Format(doc.DocNo);
                        result.ID = string.Format(FunSV.uStr(doc.ID));
                        foreach (SOLine dtoDataL in doc.SOLines)
                        {
                            foreach (SOLineMDTOData line in bpObj.Lines)
                            {
                                if (dtoDataL.DocLineNo.Equals(FunSV.uInt(line.DocLineNo)))
                                {
                                    #region 提交  
                                    if (FunSV.uInt(line.Status) >= 1 && dtoDataL.Status == UFIDA.U9.SM.SO.SODocStatusEnum.Open)
                                    {
                                        using (ISession session = Session.Open())
                                        {
                                            dtoDataL.Status = UFIDA.U9.SM.SO.SODocStatusEnum.Approving;
                                            foreach (UFIDA.U9.SM.SO.SOShipline soShipLine2 in dtoDataL.SOShiplines)
                                            {
                                                soShipLine2.Status = UFIDA.U9.SM.SO.SODocStatusEnum.Approving;
                                                session.InList(soShipLine2);
                                            }
                                            session.InList(dtoDataL);
                                            session.Commit();
                                        }
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                    }
                                    #endregion 提交

                                    #region 审核  
                                    if (FunSV.uInt(line.Status) >= 2 && dtoDataL.Status == UFIDA.U9.SM.SO.SODocStatusEnum.Approving)
                                    {
                                        using (ISession session = Session.Open())
                                        {
                                            dtoDataL.Status = UFIDA.U9.SM.SO.SODocStatusEnum.Approved;
                                            foreach (UFIDA.U9.SM.SO.SOShipline soShipLine2 in dtoDataL.SOShiplines)
                                            {
                                                soShipLine2.Status = UFIDA.U9.SM.SO.SODocStatusEnum.Approved;
                                                session.InList(soShipLine2);
                                            }
                                            session.InList(dtoDataL);
                                            session.Commit();
                                        }
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                    }
                                    #endregion 审核

                                    #region 关闭  
                                    if (FunSV.uInt(line.Status) >= 3 && dtoDataL.Status == UFIDA.U9.SM.SO.SODocStatusEnum.Approved)
                                    {
                                        using (ISession session = Session.Open())
                                        {
                                            dtoDataL.Status = UFIDA.U9.SM.SO.SODocStatusEnum.CloseShort;
                                            foreach (UFIDA.U9.SM.SO.SOShipline soShipLine2 in dtoDataL.SOShiplines)
                                            {
                                                soShipLine2.Status = UFIDA.U9.SM.SO.SODocStatusEnum.CloseShort;
                                                session.InList(soShipLine2);
                                            }
                                            session.InList(dtoDataL);
                                            session.Commit();
                                        }
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                    }
                                    #endregion 关闭
                                }
                            }
                        }
                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                        if (doc != null && doc.Status == UFIDA.U9.SM.SO.SODocStatusEnum.Approved && doc.TradePath != null)
                        {
                            ApproveDoc.ApproveSO(doc, 3);
                        }
                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                        doc = SO.Finder.FindByID(doc.ID);
                        #endregion 修改销售订单
                    }

                    #region 组合返回数据

                    if (doc != null && doc.Status == SODocStatusEnum.Approved && doc.TradePath != null)
                    {
                        #region 贸易路径 
                        SO SrcDoc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
                        doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));

                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                        POLine poline = POLine.Finder.Find("SrcDocInfo.SrcDocNo=@SrcDocNo", new OqlParam(doc.DocNo));
                        if (poline != null)
                        {
                            SOShipline soshipline = SOShipline.Finder.Find("SrcDocNo=@SrcDocNo", new OqlParam(poline.PurchaseOrder.DocNo));
                            if (soshipline != null)
                            {
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                doc = SO.Finder.FindByID(soshipline.SOLine.SO.ID);

                                poline = POLine.Finder.Find("SrcDocInfo.SrcDocNo=@SrcDocNo", new OqlParam(doc.DocNo));
                                if (poline != null)
                                {
                                    soshipline = SOShipline.Finder.Find("SrcDocNo=@SrcDocNo", new OqlParam(poline.PurchaseOrder.DocNo));
                                    if (soshipline != null)
                                    {
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                        doc = SO.Finder.FindByID(soshipline.SOLine.SO.ID);
                                    }
                                }

                                result.Status = "1"; //1.成功 .0.失败
                                result.Msg = "";
                                result.DocNo = string.Format(doc.DocNo);
                                result.ID = string.Format(FunSV.uStr(doc.ID));

                                List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                                foreach (SOLine lin in doc.SOLines)
                                {
                                    IDictionary<string, string> Lines = new Dictionary<string, string>();
                                    Lines.Add("SrcDocNo", SrcDoc.DocNo);
                                    Lines.Add("SrcDocLineNo", lin.DescFlexField.PubDescSeg3);
                                    Lines.Add("SrcCustomerCode", SrcDoc.OrderBy.Customer.Code);
                                    Lines.Add("OrgCode", lin.SO.Org.Code);
                                    Lines.Add("CustomerCode", lin.SO.OrderBy.Customer.Code);
                                    Lines.Add("DocNo", lin.SO.DocNo);
                                    Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                                    Lines.Add("Amount", lin.OrderByQtyTU.ToString());
                                    Lines.Add("outBizCode", lin.DescFlexField.PrivateDescSeg2);
                                    Lines.Add("ItemCode", lin.ItemInfo.ItemCode);
                                    RetList.Add(Lines);
                                }
                                result.Data = JsonConvert.SerializeObject(RetList);
                            }
                        }
                        #endregion 贸易路径
                    }
                    else
                    if (doc != null)
                    {
                        result.Status = "1"; //1.成功 .0.失败
                        result.Msg = "";
                        result.DocNo = string.Format(doc.DocNo);
                        result.ID = string.Format(FunSV.uStr(doc.ID));

                        List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                        foreach (SOLine lin in doc.SOLines)
                        {
                            IDictionary<string, string> Lines = new Dictionary<string, string>();
                            //Lines.Add("DocNo", lin.SO.DocNo);
                            //Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                            //Lines.Add("Amount", lin.OrderByQtyTU.ToString());
                            //Lines.Add("outBizCode", lin.DescFlexField.PrivateDescSeg2);
                            //Lines.Add("ItemCode", lin.ItemInfo.ItemCode);

                            Lines.Add("SrcDocNo", lin.SO.DocNo);
                            Lines.Add("SrcDocLineNo", lin.DocLineNo.ToString());
                            Lines.Add("SrcCustomerCode", doc.OrderBy.Customer.Code);
                            Lines.Add("OrgCode", lin.SO.Org.Code);
                            Lines.Add("DocNo", lin.SO.DocNo);
                            Lines.Add("CustomerCode", doc.OrderBy.Customer.Code);
                            Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                            Lines.Add("Amount", lin.OrderByQtyTU.ToString());
                            Lines.Add("outBizCode", lin.DescFlexField.PrivateDescSeg2);
                            Lines.Add("ItemCode", lin.ItemInfo.ItemCode);
                            RetList.Add(Lines);
                        }
                        result.Data = JsonConvert.SerializeObject(RetList);
                    }
                    if (result.Status == "0" && string.IsNullOrWhiteSpace(result.Msg) && !string.IsNullOrWhiteSpace(result.DocNo) && !string.IsNullOrWhiteSpace(bpObj.TradePathCode))
                    {
                        if (doc != null)
                        {
                            try
                            {
                                ApproveDoc.ApproveSO(doc, -1);
                            }
                            catch (Exception)
                            {
                            }
                        }
                        result.Msg = "U9服务错误: 销售单号:[" + result.DocNo + "]贸易路径内抛失败！";
                    }
                    #endregion 组合返回数据 
                }
            }
            catch (System.Exception ex)
            {
                SO doc = SO.Finder.FindByID(FunSV.uLong(result.ID));
                if (doc != null)
                {
                    //ApproveDoc.ApproveSO(doc, -1);
                }
                result.Status = "0";
                result.Msg = "U9服务错误: " + ex.Message;
                result.DocNo = "";
                result.ID = "0";
                StackTrace = ex.StackTrace;

            }
            #endregion 新增销售订单

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            string sec = "\r\n【耗时】:" + ts.TotalSeconds.ToString() + "秒";
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + sec, this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            Tools.WriteLogs("接收日志\\销售订单", timeB, "新增销售订单", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));
            //Tools.InsertU9Log(orgCode, "", "新增销售订单", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace+sec, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return result;
        }		
	}

	#endregion
	
	
}