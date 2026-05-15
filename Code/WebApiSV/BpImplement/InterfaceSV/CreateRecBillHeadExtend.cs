namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using AR.Receival;
    using AR.Receival.Proxy;
    using Base.Organization;
    using Base.SOB;
    using CBO.FI.CashAccount;
    using CBO.HR.Department;
    using CBO.HR.Operator;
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
    /// CreateRecBillHead partial 
    /// </summary>	
    public partial class CreateRecBillHead
    {
        internal BaseStrategy Select()
        {
            return new CreateRecBillHeadImpementStrategy();
        }
    }

    #region  implement strategy	
    /// <summary>
    /// Impement Implement
    /// 
    /// </summary>	
    internal partial class CreateRecBillHeadImpementStrategy : BaseStrategy
    {
        public CreateRecBillHeadImpementStrategy() { }

        public override object Do(object obj)
        {
            CreateRecBillHead bpObj = (CreateRecBillHead)obj;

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
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[创建收款单],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());

            #region 创建收款单服务

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<CreateRecBillHead>(bpObj);

                    if (!FunSV.uIsNullOrEmpty(chkFields))
                    {
                        throw new Exception(chkFields);
                    }
                    #endregion 检查字段缺

                    #region 检查单据

                    RecBillHead doc = RecBillHead.Finder.Find("DocNo=@DocNo", new OqlParam(FunSV.uStr(bpObj.DocNo)));
                    result.SrcID = bpObj.DescFlexFieldInfo != null ? bpObj.DescFlexFieldInfo.U9PrivateDescSeg1 : "";
                    if (doc == null && bpObj.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1))
                    {
                        doc = RecBillHead.Finder.Find
                            ("Org.ID=@Org and DescFlexField.PrivateDescSeg1=@DocNo", new OqlParam(org.ID), new OqlParam(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1));
                    }
                    if (doc != null)
                    {
                        result.Status = "1"; //1.成功 .0.失败
                        result.Msg = "";
                        result.DocNo = string.Format(doc.DocNo);
                        result.ID = string.Format(FunSV.uStr(doc.ID));
                    }
                    else
                    #endregion 检查单据
                    {

                        #region 创建收款单

                        #region 创建收款单数据
                        List<ISV.AR.ImportRecBillHeadDTOData> dtoList = new List<ISV.AR.ImportRecBillHeadDTOData>();
                        ISV.AR.ImportRecBillHeadDTOData dto = new ISV.AR.ImportRecBillHeadDTOData();

                        #region 收款单表头 
                        //业务组织
                        dto.BizOrg = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                        dto.BizOrg.Code = org.Code;
                        dto.BizOrg.ID = org.ID;
                        //单据类型 
                        RecDocType docType = QueryEntity.GetRecDocType(org, FunSV.uStr(bpObj.DocTypeCode));
                        dto.DocumentType = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                        dto.DocumentType.ID = docType.ID;
                        dto.DocumentType.Code = docType.Code;

                        //单号
                        if (!string.IsNullOrEmpty(bpObj.DocNo))
                        {
                            dto.DocNo = bpObj.DocNo;
                        }
                        //币种
                        if (!string.IsNullOrEmpty(bpObj.RC))
                        {
                            dto.RC = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.RC.Code = bpObj.RC;
                            dto.ERType = 2;
                        }
                        //备注
                        if (!string.IsNullOrEmpty(bpObj.Memo))
                        {
                            dto.Note = bpObj.Memo;
                        }

                        if (!string.IsNullOrWhiteSpace(bpObj.Receiver))
                        {
                            Operators op = QueryEntity.GetOperators(org, FunSV.uStr(bpObj.Receiver));
                            dto.Receiver = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.Receiver.ID = op.ID;
                            dto.Receiver.Code = op.Code;
                            dto.Receiver.Name = op.Name;
                        }
                        #region 业务员 
                        if (!string.IsNullOrWhiteSpace(bpObj.Transactor))
                        {
                            Operators op = QueryEntity.GetOperators(org, FunSV.uStr(bpObj.Transactor));
                            dto.Transactor = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.Transactor.ID = op.ID;
                            dto.Transactor.Code = op.Code;
                            dto.Transactor.Name = op.Name;
                            dto.Dept = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.Dept.ID = op.Dept.ID;
                            dto.Dept.Code = op.Dept.Code;
                            dto.Dept.Name = op.Dept.Name;
                        }
                        else  //部门
                        if (!string.IsNullOrWhiteSpace(bpObj.Dept))
                        {
                            Department Dept = QueryEntity.GetDepartment(org, FunSV.uStr(bpObj.Dept));
                            dto.Dept = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.Dept.ID = Dept.ID;
                            dto.Dept.Code = Dept.Code;
                            dto.Dept.Name = Dept.Name;
                        }
                        #endregion
                        if (string.IsNullOrWhiteSpace(bpObj.PostPeriod))
                        {
                            //收款日期
                            dto.RecDate = FunSV.uDateTime(bpObj.RecDate);
                        }
                        else
                        {
                            dto.RecDate = FunSV.uDateTime(bpObj.PostPeriod);
                        }
                        //PostPeriod 记账期间 
                        //收款对象
                        if (!string.IsNullOrEmpty(bpObj.RecObjType))
                        {
                            //客户  0 供应商 1 部门  2 员工  3 其它  4 
                            dto.RecObjType = FunSV.uInt(bpObj.RecObjType);
                        }
                        else
                        {
                            dto.RecObjType = 0;
                            bpObj.RecObjType = "0";
                        }
                        #region 收款对象类型
                        UFIDA.U9.CBO.SCM.Customer.Customer cust = null;
                        CBO.SCM.Customer.CustomerSite custSite = null;
                        UFIDA.U9.CBO.SCM.Supplier.Supplier supp = null;
                        CBO.SCM.Supplier.SupplierSite suppSite = null;
                        //PayObjType 收款对象类型  客户 0,供应商 1,部门 2,员工 3,其它 4 
                        if (FunSV.uInt(bpObj.RecObjType) == 0)
                        {
                            #region 0 客户
                            cust = QueryEntity.GetCustomer(org, FunSV.uStr(bpObj.Cust));
                            dto.Cust = new CBO.SCM.Customer.CustomerMISCInfoData();
                            dto.Cust.Customer = cust.ID;
                            dto.Cust.Code = cust.Code;
                            //CustomerSite 客户位置
                            if (!string.IsNullOrWhiteSpace(bpObj.CustSite))
                            {
                                custSite = QueryEntity.GetCustomerSite(cust, FunSV.uStr(bpObj.CustSite));
                                dto.CustSite = new CBO.SCM.Customer.CustomerSiteMISCInfoData();
                                dto.CustSite.CustomerSite = custSite.ID;
                                dto.CustSite.Code = custSite.Code;
                            }
                            else
                            {
                                custSite = cust.CustomerSites[0];
                                dto.CustSite = new CBO.SCM.Customer.CustomerSiteMISCInfoData();
                                dto.CustSite.CustomerSite = custSite.ID;
                                dto.CustSite.Code = custSite.Code;
                            }
                            #endregion
                        }
                        else if (FunSV.uInt(bpObj.RecObjType) == 1)
                        {
                            #region 1 供应商
                            supp = QueryEntity.GetSupplier(org, FunSV.uStr(bpObj.Supp));
                            dto.Supp = new CBO.SCM.Supplier.SupplierMISCInfoData();
                            dto.Supp.Code = supp.Code;
                            dto.Supp.Supplier = supp.ID;
                            //SupplierSite 供应商位置 
                            if (!string.IsNullOrWhiteSpace(bpObj.SuppSite))
                            {
                                suppSite = QueryEntity.GetSupplierSite(supp, FunSV.uStr(bpObj.SuppSite));
                                dto.SuppSite = new CBO.SCM.Supplier.SupplierSiteMISCInfoData();
                                dto.SuppSite.SupplierSite = suppSite.ID;
                                dto.SuppSite.Code = suppSite.Code;
                            }
                            else
                            {
                                suppSite = supp.SupplierSites[0];
                                dto.SuppSite = new CBO.SCM.Supplier.SupplierSiteMISCInfoData();
                                dto.SuppSite.SupplierSite = suppSite.ID;
                                dto.SuppSite.Code = suppSite.Code;
                            }
                            #endregion
                        }
                        else if (FunSV.uInt(bpObj.RecObjType) == 2)
                        {
                            //部门 
                        }
                        else if (FunSV.uInt(bpObj.RecObjType) == 3)
                        {
                            //员工 
                        }
                        else if (FunSV.uInt(bpObj.RecObjType) == 4)
                        {
                            //其它 4 
                        }
                        #endregion 收款对象类型 

                        //Status 状态 
                        //SrcID SrcID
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
                        //Lines 收款单表行  
                        #endregion 	收款单表头

                        #region 创建收款单行

                        dto.RecBillLines = new List<ISV.AR.ImportRecBillLineDTOData>();
                        int LineNum = 10;
                        foreach (RecBillLineMDTOData line in bpObj.Lines)
                        {
                            ISV.AR.ImportRecBillLineDTOData dtoDataL = new ISV.AR.ImportRecBillLineDTOData();
                            if (string.IsNullOrWhiteSpace(line.DocLineNo))
                            {
                                line.DocLineNo = LineNum.ToString();
                                LineNum += 10;
                            }
                            //行号
                            dtoDataL.LineNum = FunSV.uInt(line.DocLineNo);
                            //回单日期
                            dtoDataL.TradeDate = FunSV.uDateTime(line.TradeDate);
                            #region 结算方式
                            UFIDA.U9.CBO.FI.SettlementMethod.SettlementMethod method = QueryEntity.GetSettlementMethod(org, FunSV.uStr(line.SettlementMethod));
                            dtoDataL.SettlementMethod = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dtoDataL.SettlementMethod.ID = method.ID;
                            dtoDataL.SettlementMethod.Code = method.Code;
                            //业务属性
                            if (method.CashBankAttribute.Value == 0)
                            {
                                //银行业务 0    
                                //收款账户账号 PayBkAcc
                                if (!string.IsNullOrEmpty(line.RecBkAccount))
                                {
                                    UFIDA.U9.CBO.FI.BankAccount.BankAccount payAcc = UFIDA.U9.CBO.FI.BankAccount.BankAccount.Finder.Find("Org=@Org and Code=@Code", new OqlParam(orgID), new OqlParam(line.RecBkAccount));
                                    if (payAcc == null)
                                    {
                                        throw new Exception(line.DocLineNo + "行,传入收款账户" + line.RecBkAccount + "在当前组织中不存在！");
                                    }
                                    dtoDataL.RecBkAccount = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                    dtoDataL.RecBkAccount.Code = payAcc.Code;
                                    dtoDataL.RecBkAccount.ID = payAcc.ID;
                                    //PayBkSubAccount 子账号 
                                    dtoDataL.RecBkSubAccount = FunSV.uStr(line.RecBkSubAccount);
                                }
                                else
                                {
                                    throw new Exception(line.DocLineNo + "行,传入结算方式:" + line.SettlementMethod + ",业务属性为:银行业务，所以收款账户:[PayBkAcc]不能为空！");
                                }
                            }
                            else if (method.CashBankAttribute.Value == 2)
                            {
                                //票据业务 2
                                //票据号
                                if (!string.IsNullOrEmpty(line.NoteNo))
                                {
                                    UFIDA.U9.NM.NMRec.RecNoteMain NMRec = UFIDA.U9.NM.NMRec.RecNoteMain.Finder.Find("Org=@Org and DocNo=@DocNo", new OqlParam(orgID), new OqlParam(line.NoteNo));
                                    if (NMRec == null)
                                    {
                                        throw new Exception(line.DocLineNo + "行,传入票据号" + line.NoteNo + "在当前组织中不存在！");
                                    }
                                    dtoDataL.NoteNo = NMRec.DocNo;
                                }
                                else
                                {
                                    throw new Exception(line.DocLineNo + "行,传入结算方式:" + line.SettlementMethod + ",业务属性为:票据业务，所以票据号:[NoteNo]不能为空！");
                                }
                            }
                            else
                            {
                                //现金业务    1 
                            }
                            #endregion

                            #region 现金账号 
                            if (!string.IsNullOrEmpty(line.CashAccount))
                            {
                                CashAccount cashAcc = QueryEntity.GetCashAccount(org, FunSV.uStr(line.CashAccount));
                                dtoDataL.CashAccount = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                dtoDataL.CashAccount.ID = cashAcc.ID;
                                dtoDataL.CashAccount.Code = cashAcc.Code;
                                dtoDataL.CashAccount.Name = cashAcc.Name;
                            }
                            #endregion 现金账号 

                            #region 用途行
                            List<ISV.AR.ImportRecBillUseLineDTOData> useLineDtoL = new List<ISV.AR.ImportRecBillUseLineDTOData>();
                            ISV.AR.ImportRecBillUseLineDTOData useLineDto = new ISV.AR.ImportRecBillUseLineDTOData();
                            //用途行号
                            useLineDto.LineNum = 10;
                            useLineDto.ISVSysState = 0;
                            //业务员
                            if (dto.Transactor != null)
                            {
                                useLineDto.Transactor = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                useLineDto.Transactor = dto.Transactor;
                            }
                            //部门 
                            if (dto.Dept != null)
                            {
                                useLineDto.Dept = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                useLineDto.Dept = dto.Dept;
                            }
                            //用途
                            useLineDto.RecProperty = FunSV.uInt(line.RecProperty);
                            if (supp != null)
                            {
                                //供应商
                                useLineDto.Supp = new CBO.SCM.Supplier.SupplierMISCInfoData();
                                useLineDto.Supp.Code = supp.Code;
                                useLineDto.Supp.Supplier = supp.ID;
                            }
                            if (suppSite != null)
                            {
                                //供应商位置
                                useLineDto.SuppSite = new CBO.SCM.Supplier.SupplierSiteMISCInfoData();
                                useLineDto.SuppSite.Code = suppSite.Code;
                                useLineDto.SuppSite.SupplierSite = suppSite.ID;
                            }
                            if (cust != null)
                            {
                                //供应商
                                useLineDto.Cust = new CBO.SCM.Customer.CustomerMISCInfoData();
                                useLineDto.Cust.Code = cust.Code;
                                useLineDto.Cust.Customer = cust.ID;
                            }
                            if (custSite != null)
                            {
                                //供应商位置
                                useLineDto.CustSite = new CBO.SCM.Customer.CustomerSiteMISCInfoData();
                                useLineDto.CustSite.Code = custSite.Code;
                                useLineDto.CustSite.CustomerSite = custSite.ID;
                            }
                            //金额
                            useLineDto.Money = FunSV.uDecimal(line.Money);
                            //手续费
                            useLineDto.SettlementFee = FunSV.uDecimal(line.SettlementFee);
                            //PayProperty 用途
                            //料品
                            //useLineDto.ItemMaster = new CBO.SCM.Item.ItemInfoData();
                            //料品分类体系 ，默认财务分类
                            //useLineDto.ItemCategoryType = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            //物料分类
                            //if (payDto.ItemSort == null)
                            //   throw new Exception("物料分类不能为空！");
                            //UFIDA.U9.CBO.SCM.Item.ItemCategory itemCategory = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code='" + payDto.ItemSort + "'");
                            //if (itemCategory == null)
                            //   throw new Exception("物料分类输入有误！");
                            //useLineDto.ItemSort = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            //useLineDto.ItemSort.Code = payDto.ItemSort;

                            //项目
                            if (!string.IsNullOrWhiteSpace(line.Project))
                            {
                                UFIDA.U9.CBO.SCM.ProjectTask.Project project = QueryEntity.GetProject(org, line.Project);
                                useLineDto.Project = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                useLineDto.Project.Code = project.Code;
                                useLineDto.Project.ID = project.ID;
                            }
                            #endregion 用途行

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
                            useLineDto.DescFlexField = dtoDataL.DescFlexField;
                            #endregion 扩展字段

                            useLineDtoL.Add(useLineDto);
                            dtoDataL.RecBillUseLines = useLineDtoL;
                            dto.RecBillLines.Add(dtoDataL);
                        }

                        dtoList.Add(dto);
                        #endregion 创建收款单行
                        #endregion 创建收款单数据

                        #endregion 创建收款单

                        #region 调用创建收款单的服务 
                        using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                        {
                            List<UFIDA.U9.ISV.AR.ImportRecBillResultDTOData> ResultList = null;

                            UFIDA.U9.ISV.AR.Proxy.CreateImportRecBillSVProxy proxy = new ISV.AR.Proxy.CreateImportRecBillSVProxy();// 创建收款单 
                            proxy.CreateRecBillHeadDTOs = dtoList;
                            ResultList = proxy.Do();

                            foreach (UFIDA.U9.ISV.AR.ImportRecBillResultDTOData T in ResultList)
                            {
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                                doc = RecBillHead.Finder.FindByID(T.ID);
                                if (doc == null)
                                {
                                    throw new Exception("单号" + T.DocNO + "生成失败，无法捕捉异常信息,请重试");
                                }
                                //ApproveDoc.ApprovePayBillHead(doc, FunSV.uInt(bpObj.Status));

                                #region 来源单据类别
                                using (ISession session = Session.Open())
                                {
                                    //收款日期
                                    dto.RecDate = FunSV.uDateTime(bpObj.RecDate);
                                    doc.BusinessDate = FunSV.uDateTime(bpObj.BusinessDate);
                                    if (!string.IsNullOrWhiteSpace(bpObj.PostPeriod))
                                    {
                                        //SOBAccountingPeriod period = SOBAccountingPeriod.Finder.Find("SetofBooks.Code=@Org and DisplayName=@DisplayName", new OqlParam(org.Code), new OqlParam(FunSV.uDateTime(bpObj.PostPeriod).ToString("yyyy-MM")));

                                        //if (period != null)
                                        //{
                                        //    doc.PostPeriod = period;
                                        //}
                                        //doc.BusinessDate = FunSV.uDateTime(bpObj.BusinessDate);
                                    }
                                    session.Modify(doc);
                                    session.Commit();

                                    foreach (RecBillLine payL in doc.RecBillLines)
                                    {
                                        #region 票据号 
                                        if (!string.IsNullOrWhiteSpace(payL.NoteNo))
                                        {
                                            UFIDA.U9.NM.NMRec.RecNoteMain NMRec = UFIDA.U9.NM.NMRec.RecNoteMain.Finder.Find("Org=@Org and DocNo=@DocNo", new OqlParam(orgID), new OqlParam(payL.NoteNo));
                                            if (NMRec == null)
                                            {
                                                throw new Exception(payL.LineNum + "行,传入票据号" + NMRec.DocNo + "在当前组织中不存在！");
                                            }
                                            else if (NMRec.Status == UFIDA.U9.NM.NMEnum.RecNoteStatusEnum.Endorse)
                                            {
                                                throw new Exception(payL.LineNum + "行,传入票据号" + NMRec.DocNo + ",收票据已经背书！");
                                            }
                                            payL.NoteNo = payL.NoteNo;
                                            payL.NoteSort = CBO.FI.Enums.RecNoteSortEnum.NoteForRecEndorseReturn;//收票据背书退回   
                                                                                                                 //票据类型
                                            if (NMRec.NoteType != null)
                                            {
                                                payL.NoteType = NMRec.NoteType.ID;
                                                payL.NoteTypeCode = NMRec.NoteType.Code;
                                                payL.NoteTypeName = NMRec.NoteType.Name;
                                            }
                                            payL.RecNoteTag = -1;

                                            //	结算方式
                                            payL.SettlementMethod = NMRec.BalanceMode;
                                            //	结算方式
                                            payL.SettlementMethodClass = NMRec.BalanceMode.SettlementClass;
                                            //票据标识
                                            payL.NoteTag = NMRec.ID;
                                            //承兑人
                                            payL.Acceptor = NMRec.AcceptMan;
                                            ////保证金银行账号组合
                                            //payL.DepositAccCombine = NMRec.RecBkAccountCom;
                                            ////保证金账户
                                            //payL.DepositAccount = NMRec.RecBkAccount;
                                            ////保证金金额
                                            //payL.DepositMoney = NMRec.EndorseMoneyFC;
                                            ////保证金比率
                                            //// payL.DepositRate = NMRec.NoteInterestRate;
                                            ////保证金子账号
                                            //payL.DepositSubAccount = NMRec.RecBkSubAccount;
                                            ////付票据结算方式
                                            //payL.NoteSettleMethod = NMRec.BalanceMode;
                                            //在线录票据
                                            payL.IsCreateNote = false;
                                            //到期日期
                                            payL.Maturity = NMRec.NoteEndDate;
                                            //票据面值本币
                                            payL.NoteFCMoney = NMRec.NoteMoneyFC;
                                            //票据面值
                                            payL.NoteMoney = NMRec.NoteMoney;
                                            //票面利率
                                            payL.NoteInterestRate = NMRec.NoteInterestRate;
                                            session.Modify(payL);
                                        }
                                        #endregion 票据号
                                    }
                                    session.Commit();
                                }
                                #endregion 来源单据类别

                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                                if (!string.IsNullOrWhiteSpace(bpObj.RecDate))
                                {
                                    System.Data.DataSet ds1 = new System.Data.DataSet();
                                    string sql = string.Format(@"UPDATE A SET A.RecDate='{0}' FROM AR_RecBillHead AS A Where A.ID = {1}", FunSV.uDateTime(bpObj.RecDate), doc.ID);
                                    UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                                }
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                doc = RecBillHead.Finder.FindByID(doc.ID);
                                result.Status = "1"; //1.成功 .0.失败
                                result.Msg = "";
                                result.DocNo = string.Format(doc.DocNo);
                                result.ID = string.Format(FunSV.uStr(doc.ID));
                            }
                            scope.Commit();
                        }
                        #region 审核收款单
                        if (doc != null)
                        {
                            #region 提交
                            if (FunSV.uInt(bpObj.Status) > 0)
                            {
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                doc = RecBillHead.Finder.FindByID(doc.ID);
                                if (doc.DocStatus == UFIDA.U9.CBO.FI.Enums.BillStatusEnum.Opened)
                                {

                                    new RecBillChangeStatusBPProxy
                                    {
                                        RecBillHead = doc.ID,
                                        DocStatus = 1,
                                        CurrentSysVersion = doc.SysVersion
                                    }.Do();
                                    //using (ISession session = Session.Open())
                                    //{
                                    //    doc.DocStatus = UFIDA.U9.CBO.FI.Enums.BillStatusEnum.Approving;
                                    //    session.Commit();
                                    //}
                                }
                            }
                            #endregion

                            #region 审核
                            if (FunSV.uInt(bpObj.Status) > 1)
                            {
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                doc = RecBillHead.Finder.FindByID(doc.ID);
                                if (doc.DocStatus == UFIDA.U9.CBO.FI.Enums.BillStatusEnum.Approving)
                                {
                                    new RecBillApprovingBPProxy
                                    {
                                        RecBillHead = doc.ID,
                                        CurrentSysVersion = doc.SysVersion
                                    }.Do();
                                }
                            }
                            #endregion 审核
                        }
                        #endregion 审核收款单
                        #endregion
                    }


                }
            }
            catch (System.Exception ex)
            {
                RecBillHead doc = RecBillHead.Finder.FindByID(result.ID);
                if (doc != null)
                {
                    new DeleteRecBillBPProxy
                    {
                        RecBillHead = doc.ID,
                        CurrentSysVersion = doc.SysVersion
                    }.Do();
                }
                result.Status = "0";
                result.Msg = "U9服务错误: " + ex.Message;
                result.DocNo = "";
                result.ID = "0";
                StackTrace = ex.StackTrace;

            }
            #endregion 创建收款单服务

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            string sec = "\r\n【耗时】:" + ts.TotalSeconds.ToString() + "秒";
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + sec, this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            Tools.WriteLogs("接收日志\\收款单", timeB, "创建收款单", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));
            //Tools.InsertU9Log(orgCode, "", "创建收款单", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace+sec, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return result;
        }
    }

    #endregion


}