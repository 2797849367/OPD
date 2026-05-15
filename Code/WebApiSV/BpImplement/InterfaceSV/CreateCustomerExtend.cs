namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Base.Organization;
    using CBO.HR.Operator;
    using CBO.Pub.Controller;
    using CBO.SCM.Customer;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using UFSoft.UBF.AopFrame;
    using UFSoft.UBF.Business;
    using UFSoft.UBF.PL;
    using UFSoft.UBF.Transactions;
    using UFSoft.UBF.Util.Context;
    using WebApiSV.InterfaceSV;

    /// <summary>
    /// CreateCustomer partial 
    /// </summary>	
    public partial class CreateCustomer 
	{	
		internal BaseStrategy Select()
		{
			return new CreateCustomerImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateCustomerImpementStrategy : BaseStrategy
	{
		public CreateCustomerImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateCustomer bpObj = (CreateCustomer)obj;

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
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[创建客户档案],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());
            #region 创建客户档案服务

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<CreateCustomer>(bpObj);

                    if (!FunSV.uIsNull(chkFields))
                    {
                        throw new Exception(chkFields);
                    }
                    #endregion 检查字段缺

                    #region 创建客户档案

                    #region 创建客户数据
                    List<UFIDA.U9.ISV.Customer.CustomerDTOData> custDTOs = new List<UFIDA.U9.ISV.Customer.CustomerDTOData>();
                    UFIDA.U9.ISV.Customer.CustomerDTOData custDTO = new UFIDA.U9.ISV.Customer.CustomerDTOData();

                    #region 客户基本信息

                    UFIDA.U9.CBO.SCM.Customer.Customer cust0 = null;
                    if (!string.IsNullOrWhiteSpace(bpObj.Code))
                    {
                        cust0 = UFIDA.U9.CBO.SCM.Customer.Customer.Finder.Find("Org = @Org and Code = @Code", new OqlParam(orgID), new OqlParam(bpObj.Code));
                    }
                    if (cust0 != null)
                    {
                        custDTO.ID = cust0.ID;
                        custDTO.SysState = UFSoft.UBF.PL.Engine.ObjectState.Updated;
                    }
                    else
                    {
                        custDTO.SysState = UFSoft.UBF.PL.Engine.ObjectState.Inserted;
                    }

                    bool isAdd = (cust0 == null);  //是否新增

                    custDTO.Org = new CommonArchiveDataDTOData();
                    custDTO.Org.ID = FunSV.uLong(orgID);

                    if (string.IsNullOrWhiteSpace(bpObj.Code))
                    {
                        custDTO.Code = bpObj.CustomerCategory + "-自动编号";//客户编码
                    }
                    else
                    {
                        custDTO.Code = bpObj.Code;   //客户编码	
                    }

                    if (!string.IsNullOrWhiteSpace(bpObj.Status))
                    {
                        custDTO.State = FunSV.uInt(bpObj.Status);                    //State  0.潜在客户  1.核准客户  2.拒绝往来客户   3.目标客户  4.核准中
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.Name))
                    {
                        custDTO.Name = bpObj.Name;   //客户名称
                    }

                    if (!string.IsNullOrWhiteSpace(bpObj.ShortName))
                    {
                        custDTO.ShortName = bpObj.ShortName;   //客户简称
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.StateTaxNo))
                    {
                        custDTO.StateTaxNo = bpObj.StateTaxNo;   //	纳税人识别号
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.CustomerCategory))
                    {
                        custDTO.CustomerCategory = new CommonArchiveDataDTOData();
                        custDTO.CustomerCategory.Code = bpObj.CustomerCategory;   //客户分类	
                    }
                    //if (!string.IsNullOrWhiteSpace(bpObj.DepartmentCode))
                    //{
                    //    custDTO.Department = new CommonArchiveDataDTOData();
                    //    custDTO.Department.Code = bpObj.DepartmentCode;   //部门	
                    //}
                    //if (!string.IsNullOrWhiteSpace(bpObj.SaleserCode))
                    //{
                    //    custDTO.Saleser = new CommonArchiveDataDTOData();
                    //    custDTO.Saleser.Code = bpObj.SaleserCode;   //业务员	
                    //}
                    if (!string.IsNullOrWhiteSpace(bpObj.Saleser))
                    {
                        Operators oper = Operators.Finder.Find("Org = @Org and Code = @Code", new OqlParam(orgID), new OqlParam(bpObj.Saleser));
                        if (oper != null)
                        {
                            custDTO.Saleser = new CommonArchiveDataDTOData();
                            custDTO.Saleser.Code = bpObj.Saleser;
                            custDTO.Department = new CommonArchiveDataDTOData();
                            custDTO.Department.Code = oper.Dept.Code;
                        }
                        else
                        {
                            //throw new Exception("当前组织找不到编号:" + bpObj.SaleserCode + "的业务员!");
                        }
                    }
                    else
                    {
                        //throw new Exception("业务员不能为空!");
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.SearchCode))
                    {
                        custDTO.SearchCode = bpObj.SearchCode;   //搜索码
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.IsCreditCheck))
                    {
                        custDTO.IsCreditCheck = bpObj.IsCreditCheck == "1" ? true : false; ;   //信用检查
                    }
                    //	价目表编码
                    if (!string.IsNullOrWhiteSpace(bpObj.PriceListCode))
                    {
                        custDTO.PriceListCode = bpObj.PriceListCode;
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.WhCode))
                    {
                        //存储地点
                        custDTO.WH = new CommonArchiveDataDTOData();
                        custDTO.WH.Code = bpObj.WhCode;   
                    }

                    if (!string.IsNullOrWhiteSpace(bpObj.IsEffective))
                    {
                        custDTO.Effective = new Base.PropertyTypes.EffectiveData();
                        custDTO.Effective.IsEffective = bpObj.IsEffective == "1" ? true : false; ;   //是否生效
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.EffectiveDate))
                    {
                        custDTO.Effective.EffectiveDate = FunSV.uDateTime(bpObj.EffectiveDate);   //生效时间
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.DisableDate))
                    {
                        custDTO.Effective.DisableDate = FunSV.uDateTime(bpObj.DisableDate);   //失效时间
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.TradeCurrency))
                    {
                        custDTO.TradeCurrency = new CommonArchiveDataDTOData();
                        custDTO.TradeCurrency.Code = bpObj.TradeCurrency;   //交易币种	
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.PayCurrency))
                    {
                        custDTO.PayCurrency = new CommonArchiveDataDTOData();
                        custDTO.PayCurrency.Code = bpObj.PayCurrency;   //收款币种	
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.TaxSchedule))
                    {
                        custDTO.TaxSchedule = new CommonArchiveDataDTOData();
                        custDTO.TaxSchedule.Code = bpObj.TaxSchedule;   //税组合	
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.ShippmentRule))
                    {
                        custDTO.ShippmentRule = new CommonArchiveDataDTOData();
                        custDTO.ShippmentRule.Code = bpObj.ShippmentRule;   //出货原则	
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.RecervalTerm))
                    {
                        custDTO.RecervalTerm = new CommonArchiveDataDTOData();
                        custDTO.RecervalTerm.Code = bpObj.RecervalTerm;   //收款条件	
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.ARConfirmTerm))
                    {
                        custDTO.ARConfirmTerm = new CommonArchiveDataDTOData();
                        custDTO.ARConfirmTerm.Code = bpObj.ARConfirmTerm;   //立账条件	
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.SupplySource))
                    {
                        custDTO.SupplySource = FunSV.uInt(bpObj.SupplySource);  //供应来源	当前组织：3	SupplySource  0.供应商   1.内部组织   2.转生产制造    3.当前组织
                    }
                    if (!string.IsNullOrWhiteSpace(bpObj.DefaultContact))
                    {
                        custDTO.DefaultContact = new CommonArchiveDataDTOData();
                        custDTO.DefaultContact.Code = bpObj.DefaultContact;   //联系对象	
                    }

                    #region 扩展字段
                    if (!isAdd)
                    {
                        if (bpObj.DescFlexFieldInfo != null)
                        {
                            custDTO.DescFlexField = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                            #region 公共扩展字段
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg1))
                                custDTO.DescFlexField.PubDescSeg1 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg1);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg2))
                                custDTO.DescFlexField.PubDescSeg2 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg2);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg3))
                                custDTO.DescFlexField.PubDescSeg3 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg3);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg4))
                                custDTO.DescFlexField.PubDescSeg4 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg4);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg5))
                                custDTO.DescFlexField.PubDescSeg5 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg5);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg6))
                                custDTO.DescFlexField.PubDescSeg6 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg6);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg7))
                                custDTO.DescFlexField.PubDescSeg7 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg7);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg8))
                                custDTO.DescFlexField.PubDescSeg8 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg8);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg9))
                                custDTO.DescFlexField.PubDescSeg9 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg9);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg10))
                                custDTO.DescFlexField.PubDescSeg10 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg10);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg11))
                                custDTO.DescFlexField.PubDescSeg11 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg11);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg12))
                                custDTO.DescFlexField.PubDescSeg12 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg12);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg13))
                                custDTO.DescFlexField.PubDescSeg13 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg13);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg14))
                                custDTO.DescFlexField.PubDescSeg14 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg14);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg15))
                                custDTO.DescFlexField.PubDescSeg15 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg15);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg16))
                                custDTO.DescFlexField.PubDescSeg16 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg16);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg17))
                                custDTO.DescFlexField.PubDescSeg17 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg17);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg18))
                                custDTO.DescFlexField.PubDescSeg18 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg18);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg19))
                                custDTO.DescFlexField.PubDescSeg19 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg19);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg20))
                                custDTO.DescFlexField.PubDescSeg20 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg20);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg21))
                                custDTO.DescFlexField.PubDescSeg21 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg21);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg22))
                                custDTO.DescFlexField.PubDescSeg22 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg22);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg23))
                                custDTO.DescFlexField.PubDescSeg23 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg23);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg24))
                                custDTO.DescFlexField.PubDescSeg24 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg24);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg25))
                                custDTO.DescFlexField.PubDescSeg25 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg25);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg26))
                                custDTO.DescFlexField.PubDescSeg26 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg26);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg27))
                                custDTO.DescFlexField.PubDescSeg27 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg27);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg28))
                                custDTO.DescFlexField.PubDescSeg28 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg28);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg29))
                                custDTO.DescFlexField.PubDescSeg29 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg29);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg30))
                                custDTO.DescFlexField.PubDescSeg30 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg30);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg31))
                                custDTO.DescFlexField.PubDescSeg31 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg31);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg32))
                                custDTO.DescFlexField.PubDescSeg32 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg32);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg33))
                                custDTO.DescFlexField.PubDescSeg33 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg33);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg34))
                                custDTO.DescFlexField.PubDescSeg34 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg34);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg35))
                                custDTO.DescFlexField.PubDescSeg35 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg35);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg36))
                                custDTO.DescFlexField.PubDescSeg36 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg36);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg37))
                                custDTO.DescFlexField.PubDescSeg37 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg37);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg38))
                                custDTO.DescFlexField.PubDescSeg38 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg38);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg39))
                                custDTO.DescFlexField.PubDescSeg39 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg39);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg40))
                                custDTO.DescFlexField.PubDescSeg40 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg40);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg41))
                                custDTO.DescFlexField.PubDescSeg41 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg41);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg42))
                                custDTO.DescFlexField.PubDescSeg42 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg42);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg43))
                                custDTO.DescFlexField.PubDescSeg43 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg43);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg44))
                                custDTO.DescFlexField.PubDescSeg44 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg44);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg45))
                                custDTO.DescFlexField.PubDescSeg45 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg45);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg46))
                                custDTO.DescFlexField.PubDescSeg46 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg46);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg47))
                                custDTO.DescFlexField.PubDescSeg47 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg47);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg48))
                                custDTO.DescFlexField.PubDescSeg48 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg48);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg49))
                                custDTO.DescFlexField.PubDescSeg49 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg49);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg50))
                                custDTO.DescFlexField.PubDescSeg50 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg50);
                            #endregion 公共扩展字段

                            #region 私有段
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1))
                                custDTO.DescFlexField.PrivateDescSeg1 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg2))
                                custDTO.DescFlexField.PrivateDescSeg2 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg2);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg3))
                                custDTO.DescFlexField.PrivateDescSeg3 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg3);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4))
                                custDTO.DescFlexField.PrivateDescSeg4 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg5))
                                custDTO.DescFlexField.PrivateDescSeg5 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg5);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg6))
                                custDTO.DescFlexField.PrivateDescSeg6 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg6);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg7))
                                custDTO.DescFlexField.PrivateDescSeg7 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg7);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg8))
                                custDTO.DescFlexField.PrivateDescSeg8 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg8);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg9))
                                custDTO.DescFlexField.PrivateDescSeg9 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg9);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg10))
                                custDTO.DescFlexField.PrivateDescSeg10 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg10);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg11))
                                custDTO.DescFlexField.PrivateDescSeg11 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg11);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg12))
                                custDTO.DescFlexField.PrivateDescSeg12 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg12);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg13))
                                custDTO.DescFlexField.PrivateDescSeg13 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg13);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg14))
                                custDTO.DescFlexField.PrivateDescSeg14 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg14);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg15))
                                custDTO.DescFlexField.PrivateDescSeg15 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg15);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg16))
                                custDTO.DescFlexField.PrivateDescSeg16 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg16);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg17))
                                custDTO.DescFlexField.PrivateDescSeg17 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg17);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg18))
                                custDTO.DescFlexField.PrivateDescSeg18 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg18);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg19))
                                custDTO.DescFlexField.PrivateDescSeg19 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg19);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg20))
                                custDTO.DescFlexField.PrivateDescSeg20 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg20);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg21))
                                custDTO.DescFlexField.PrivateDescSeg21 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg21);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg22))
                                custDTO.DescFlexField.PrivateDescSeg22 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg22);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg23))
                                custDTO.DescFlexField.PrivateDescSeg23 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg23);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg24))
                                custDTO.DescFlexField.PrivateDescSeg24 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg24);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg25))
                                custDTO.DescFlexField.PrivateDescSeg25 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg25);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg26))
                                custDTO.DescFlexField.PrivateDescSeg26 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg26);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg27))
                                custDTO.DescFlexField.PrivateDescSeg27 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg27);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg28))
                                custDTO.DescFlexField.PrivateDescSeg28 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg28);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg29))
                                custDTO.DescFlexField.PrivateDescSeg29 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg29);
                            if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg30))
                                custDTO.DescFlexField.PrivateDescSeg30 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg30);
                            #endregion 私有段
                        }
                    }
                    #endregion 扩展字段 
                    #endregion 客户基本信息

                    #region 客户位置
                    List<ISV.Customer.CustomerSiteDTOData> sites = new List<ISV.Customer.CustomerSiteDTOData>();
                     
                    foreach (CustomerSitesMDTOData siteM in bpObj.Lines)
                    {
                        ISV.Customer.CustomerSiteDTOData site = new ISV.Customer.CustomerSiteDTOData();


                        CBO.SCM.Customer.CustomerSite site1 = null;
                        if (!string.IsNullOrEmpty(siteM.Code))
                        {
                            site.Code = siteM.Code;
                            site1 = CBO.SCM.Customer.CustomerSite.Finder.Find("Customer = @Customer and Code = @Code", new OqlParam(cust0.ID), new OqlParam(siteM.Code));
                        }else
                        {
                            site.Code = custDTO.Code;//客户位置编码
                        }
                        if (site1 != null)
                        {
                            site.ID = site1.ID;
                            site.OperateType = 1;
                        }

                        if (!string.IsNullOrEmpty(bpObj.SupplySource))
                        {
                            site.SupplySource = FunSV.uInt(bpObj.SupplySource);  //供应来源	当前组织：3	SupplySource  0.供应商   1.内部组织   2.转生产制造    3.当前组织
                        }
                        else
                        {
                            site.SupplySource = 3;
                        }
                        site.DemandTransType = 3;
                        site.IsShipTo = siteM.IsShipTo.Equals("1") ? true : false;        //是否收货位置  1.是, 0.否
                        site.IsBillTo = siteM.IsBillTo.Equals("1") ? true : false;       //是否开票位置  1.是, 0.否
                        site.IsClaim = siteM.IsClaim.Equals("1") ? true : false;         //是否索赔位置  1.是, 0.否
                        site.IsPayment = siteM.IsPayment.Equals("1") ? true : false;     //是否付款位置  1.是, 0.否
                        site.IsContrast = siteM.IsContrast.Equals("1") ? true : false;   //是否对账单位置1.是, 0.否
                        if (!string.IsNullOrEmpty(siteM.TradeCurrencyCode))
                        {
                            site.TradeCurrency = new CommonArchiveDataDTOData();
                            site.TradeCurrency.Code = siteM.TradeCurrencyCode;//交易币种
                        }
                        if (!string.IsNullOrEmpty(siteM.PayCurrencyCode))
                        {
                            site.PaymentCurrency = new CommonArchiveDataDTOData();
                            site.PaymentCurrency.Code = siteM.PayCurrencyCode;//交易币种
                        }
                        if (!string.IsNullOrEmpty(siteM.TaxScheduleCode))
                        {
                            site.TaxSchedule = new CommonArchiveDataDTOData();
                            site.TaxSchedule.Code = siteM.TaxScheduleCode;//交易币种
                        }
                        if (!string.IsNullOrEmpty(siteM.ARConfirmTermCode))
                        {
                            site.ARConfirmTerm = new CommonArchiveDataDTOData();
                            site.ARConfirmTerm.Code = siteM.ARConfirmTermCode;//交易币种
                        }
                        if (!string.IsNullOrEmpty(siteM.RecervalTermCode))
                        {
                            site.PaymentTerm = new CommonArchiveDataDTOData();
                            site.PaymentTerm.Code = siteM.RecervalTermCode;//交易币种

                        }
                        if (bpObj.Code == siteM.Code || (string.IsNullOrEmpty(siteM.Code) && string.IsNullOrEmpty(bpObj.Code)))
                        {
                            site.IsDefaultShipTo = true;     //IsDefaultShipTo System.Boolean false 1 默认收货位置  √   
                            site.IsDefaultBillTo = true;     //IsDefaultBillTo System.Boolean false 1 默认开票位置  √   
                            site.IsDefaultClaim = true;      //IsDefaultClaim System.Boolean false 1 默认索赔位置  √   
                            site.IsDefaultPayment = true;    //IsDefaultPayment System.Boolean false 1 默认付款位置  √   
                            site.IsDefaultContrast = true;   //IsDefaultContrast System.Boolean false 1 默认对账单位置 
                        }
                        site.SupplyOrg = new CommonArchiveDataDTOData();
                        site.SupplyOrg.ID = orgID;
                        site.Name = siteM.Name;
                        sites.Add(site);
                    }  

                    custDTO.CustomerSiteDTOs = sites;

                    custDTOs.Add(custDTO);


                    #endregion 客户位置

                    #endregion 创建客户数据
                    #endregion 创建客户档案
                     
                    #region 调用创建客户档案的服务
                    using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                    { 
                        List<UFIDA.U9.CBO.SCM.Customer.CustomerData> custRets = null;
                        if (isAdd)
                        {
                            UFIDA.U9.ISV.Customer.Proxy.BatchCreateCustomerByDTOSVProxy proxy1 = new UFIDA.U9.ISV.Customer.Proxy.BatchCreateCustomerByDTOSVProxy();
                            proxy1.CustomerDTOs = custDTOs;
                            custRets = proxy1.Do(orgID);
                        }
                        else
                        {
                            UFIDA.U9.ISV.Customer.Proxy.BatchModifyCustomerByDTOSVProxy proxy2 = new UFIDA.U9.ISV.Customer.Proxy.BatchModifyCustomerByDTOSVProxy();
                            proxy2.CustomerDTOs = custDTOs;
                            custRets = proxy2.Do(orgID);
                        }
                        foreach (UFIDA.U9.CBO.SCM.Customer.CustomerData T in custRets)
                        {
                            using (UFSoft.UBF.Business.ISession session = Session.Open())
                            {
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                Customer doc = Customer.Finder.FindByID(FunSV.uLong(T.ID));
                                if (doc == null)
                                {
                                    throw new Exception("单号" + T.Code + "生成失败，无法捕捉异常信息,请重试");
                                }
                                else if (!string.IsNullOrWhiteSpace(bpObj.IsSendObj))
                                { 
                                    if (FunSV.uInt(bpObj.IsSendObj) == 1)
                                    {
                                        List<long> ItemList = new List<long>();
                                        ItemList.Add(doc.ID);

                                        List<CBO.Pub.Controller.OrgRefData> orglist;
                                        CBO.Pub.Controller.Proxy.GetSendOrglistProxy getSendOrglistProxy = new CBO.Pub.Controller.Proxy.GetSendOrglistProxy();
                                        getSendOrglistProxy.FromOrg = doc.Org.ID;
                                        getSendOrglistProxy.EntityType = "UFIDA.U9.CBO.SCM.Customer.Customer";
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
                                                FullName = "UFIDA.U9.CBO.SCM.Customer.Customer",
                                                IDs = ItemList,
                                                FromOrg = doc.Org.ID,
                                                ToOrgList = list
                                            }.Do();
                                        } 
                                    }
                                    else
                                    {
                                        SendPath.EntityList sendPEL = SendPath.Finder.FindAll("FromEntity=@ID", new OqlParam(doc.ID));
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
                                            }.Do();
                                        }
                                    }
                                }
                                //ApproveDoc.ApproveRcv(Rvc1, FunSV.uInt(bpObj.Status));
                                result.Status = "1"; //1.成功 .0.失败
                                result.Msg = "";
                                result.DocNo = string.Format(doc.Code);
                                result.ID = string.Format(FunSV.uStr(doc.ID));
                            }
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
            #endregion 创建客户档案服务

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            int sec = (int)ts.TotalSeconds;
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + " ,耗时:" + sec.ToString() + "秒", this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            //Tools.WriteLogs("接口日志", "创建客户档案", guid1, JsonConvert.SerializeObject(bpObj), StackTrace, JsonConvert.SerializeObject(result));
            Tools.WriteLogs("接收日志\\客户档案", timeB, "创建客户档案", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));
            //Tools.InsertU9Log(orgCode, "", "创建客户档案", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return result;
        }		
	}

	#endregion
	
	
}