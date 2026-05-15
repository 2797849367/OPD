namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Base.Organization;
    using CBO.HR.Department;
    using CBO.HR.Operator;
    using CBO.Pub.Controller;
    using CBO.SCM.Bin;
    using CBO.SCM.Item;
    using ISV.SM;
    using Lot;
    using Newtonsoft.Json;
    using SM.Ship;
    using SM.SO;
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
    /// CreateShip partial 
    /// </summary>	
    public partial class CreateShip
    {
        internal BaseStrategy Select()
        {
            return new CreateShipImpementStrategy();
        }
    }

    #region  implement strategy	
    /// <summary>
    /// Impement Implement
    /// 
    /// </summary>	
    internal partial class CreateShipImpementStrategy : BaseStrategy
    {
        public CreateShipImpementStrategy() { }

        public override object Do(object obj)
        {
            CreateShip bpObj = (CreateShip)obj;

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
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[新增出货单],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());
            #region 新增出货单

            Ship doc = null;
            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<CreateShip>(bpObj);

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
                        chkFields = FunSV.ForeachClassProperties<ShipLineMDTOData>(bpObj.Lines[0]);
                        if (!FunSV.uIsNullOrEmpty(chkFields))
                        {
                            throw new Exception(chkFields);
                        }
                    }
                    if (string.IsNullOrWhiteSpace(bpObj.SrcID))
                    {
                        //throw new Exception("来源单SrcID数据不可为空!");
                    }
                    #endregion 检查字段缺

                    #region 检查单据

                    result.SrcID = bpObj.DescFlexFieldInfo != null ? bpObj.DescFlexFieldInfo.U9PrivateDescSeg4 : "";
                    if (!string.IsNullOrWhiteSpace(bpObj.DocNo))
                    {
                        doc = Ship.Finder.Find
                            ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(bpObj.DocNo));
                    }
                    else if (bpObj.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4))
                    {
                        doc = Ship.Finder.Find
                            ("Org.ID=@Org and DescFlexField.PrivateDescSeg4=@DocNo", new OqlParam(org.ID), new OqlParam(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4));
                        #region 组合返回数据
                        if (doc != null)
                        {
                            result.Status = "1"; //1.成功 .0.失败
                            result.Msg = "";
                            result.DocNo = string.Format(doc.DocNo);
                            result.ID = string.Format(FunSV.uStr(doc.ID));
                            List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                            foreach (ShipLine lin in doc.ShipLines)
                            {
                                IDictionary<string, string> Lines = new Dictionary<string, string>();

                                Lines.Add("SrcDocNo", lin.SrcDocNo);
                                Lines.Add("SrcDocLineNo", lin.SrcDocLineNo.ToString());
                                Lines.Add("OrgCode", lin.Ship.Org.Code);
                                Lines.Add("DocNo", lin.Ship.DocNo);
                                Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                                Lines.Add("Amount", lin.ShipQtyTUAmount.ToString());
                                Lines.Add("outBizCode", lin.DescFlexField.PrivateDescSeg5);
                                Lines.Add("ItemCode", lin.ItemInfo.ItemCode);
                                RetList.Add(Lines);
                            }
                            result.Data = JsonConvert.SerializeObject(RetList);
                        }
                        #endregion 组合返回数据
                    }
                    else
                    {
                        throw new Exception("出货单私有段4（来源单ID）不能为空！");
                    }
                    #endregion 检查单据

                    if (doc == null)
                    {
                        #region 创建出货单数据单头

                        List<ShipDTOForIndustryChainData> ShipDTOs = new List<ShipDTOForIndustryChainData>();
                        ShipDTOForIndustryChainData dto = new ShipDTOForIndustryChainData();
                        dto.Org = new CommonArchiveDataDTOData();
                        dto.Org.ID = FunSV.uLong(org.ID);

                        #region 销售—核算 
                        UFIDA.U9.CBO.SCM.Organization.OrgBusinessRelation orgBR = UFIDA.U9.CBO.SCM.Organization.OrgBusinessRelation.Finder.Find("BusinessRelationType=15 and FromOrg.Code=@FromOrgCode", new OqlParam("FromOrgCode", org.Code));
                        if (orgBR != null)
                        {
                            //SettlementOrg	结算组织
                            dto.SettlementOrg = new CommonArchiveDataDTOData();
                            dto.SettlementOrg.ID = orgBR.ToOrg.ID;
                            dto.SettlementOrg.Code = orgBR.ToOrg.Code;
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
                            dto.SettlementOrg = new CommonArchiveDataDTOData();
                            dto.SettlementOrg.ID = org.ID;
                            dto.SettlementOrg.Code = org.Code;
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
                        dto.DocumentType = new CommonArchiveDataDTOData();
                        dto.DocumentType.ID = QueryEntity.GetShipDocType(org, FunSV.uStr(bpObj.DocTypeCode)).ID;
                        dto.DocumentType.Code = FunSV.uStr(bpObj.DocTypeCode);
                        //	客户 
                        CBO.SCM.Customer.Customer customer = null;
                        if (!string.IsNullOrWhiteSpace(bpObj.CustomerCode))
                        {
                            customer = QueryEntity.GetCustomer(org, FunSV.uStr(bpObj.CustomerCode));
                            dto.OrderBy = new CommonArchiveDataDTOData();
                            dto.OrderBy.ID = customer.ID;
                            dto.OrderBy.Code = FunSV.uStr(bpObj.CustomerCode);
                        }
                        //单号
                        if (!string.IsNullOrWhiteSpace(bpObj.DocNo))
                        {
                            dto.DocNo = FunSV.uStr(bpObj.DocNo);
                        }
                        //单据日期
                        dto.BusinessDate = FunSV.uDateTime(bpObj.BusinessDate);
                        //交易币编码
                        if (!string.IsNullOrWhiteSpace(bpObj.TCCode))
                        {
                            dto.TC = new CommonArchiveDataDTOData();
                            dto.TC.Code = FunSV.uStr(bpObj.TCCode);
                        }
                        //核币编码
                        if (!string.IsNullOrWhiteSpace(bpObj.ACCode))
                        {
                            dto.AC = new CommonArchiveDataDTOData();
                            dto.AC.Code = FunSV.uStr(bpObj.ACCode);
                        }
                        //业务员
                        if (!string.IsNullOrWhiteSpace(bpObj.OperCode))
                        {
                            Operators op = QueryEntity.GetOperators(org, FunSV.uStr(bpObj.OperCode));

                            dto.Seller = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.Seller.ID = op.ID;
                            dto.Seller.Code = op.Code;
                            dto.Seller.Name = op.Name;

                            dto.SaleDept = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.SaleDept.ID = op.Dept.ID;
                            dto.SaleDept.Code = op.Dept.Code;
                            dto.SaleDept.Name = op.Dept.Name;
                        }
                        else  //部门
                        if (!string.IsNullOrWhiteSpace(bpObj.DeptCode))
                        {
                            Department Dept = QueryEntity.GetDepartment(org, FunSV.uStr(bpObj.DeptCode));
                            dto.SaleDept = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.SaleDept.ID = Dept.ID;
                            dto.SaleDept.Code = Dept.Code;
                            dto.SaleDept.Name = Dept.Name;
                        }

                        //来源类别       手工创建:	0   采购订单:	1 	销售退回处理单	8
                        dto.SrcDocType = FunSV.uInt(bpObj.SrcDocType);
                        //备注
                        dto.ShipMemo = FunSV.uStr(bpObj.Memo);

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
                        #endregion 创建出货单数据单头

                        #region 创建出货单数据行

                        dto.ShipLines = new List<ShipLineDTOForIndustryChainData>();
                        int DocLineNo = 10;
                        foreach (ShipLineMDTOData line in bpObj.Lines)
                        {
                            ShipLineDTOForIndustryChainData shipL = new ShipLineDTOForIndustryChainData();

                            UFIDA.U9.CBO.SCM.Item.ItemMaster Im = UFIDA.U9.CBO.SCM.Item.ItemMaster.Finder.Find("Org=@Org and Code=@Code", new OqlParam(orgID), new OqlParam(FunSV.uStr(line.ItemCode)));

                            //来源类别 	手工创建 0,销售订单 1,出货计划 2
                            if (FunSV.uInt(bpObj.SrcDocType) == 1)
                            {
                                #region 销售订单
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                SOLine SrcDocL = SOLine.Finder.Find("SO.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(line.SrcDocNo)), new OqlParam(FunSV.uStr(line.SrcDocLineNo)));
                                if (SrcDocL == null)
                                {
                                    throw new Exception("当前组织没找不到单号为:" + FunSV.uStr(line.SrcDocNo) + ",行为:" + FunSV.uStr(line.SrcDocLineNo) + "的销售订单行！");
                                }

                                SO SrcDoc = SrcDocL.SO;
                                customer = SrcDoc.OrderBy.Customer;

                                //交易币编码 
                                dto.TC = new CommonArchiveDataDTOData();
                                dto.TC.Code = SrcDoc.TC.Code;
                                //核币编码 
                                dto.AC = new CommonArchiveDataDTOData();
                                dto.AC.Code = SrcDoc.AC.Code;
                                dto.OrderBy = new CommonArchiveDataDTOData();
                                dto.OrderBy.ID = SrcDoc.OrderBy.Customer.ID;
                                dto.OrderBy.Code = SrcDoc.OrderBy.Code;

                                dto.SettlementOrg = new CommonArchiveDataDTOData();
                                dto.SettlementOrg.ID = SrcDoc.BalanceOrg.ID;
                                dto.SettlementOrg.Code = SrcDoc.BalanceOrg.Code;
                                dto.InvoiceOrg = new CommonArchiveDataDTOData();
                                dto.InvoiceOrg.ID = SrcDoc.InvoiceOrg.ID;
                                dto.InvoiceOrg.Code = SrcDoc.InvoiceOrg.Code;
                                dto.AccountOrg = new CommonArchiveDataDTOData();
                                dto.AccountOrg.ID = SrcDoc.AccountOrg.ID;
                                dto.AccountOrg.Code = SrcDoc.AccountOrg.Code;
                                shipL.AccountOrg = new CommonArchiveDataDTOData();
                                shipL.AccountOrg.ID = SrcDoc.AccountOrg.ID;
                                shipL.AccountOrg.Code = SrcDoc.AccountOrg.Code;
                                #region 来源单据类别
                                shipL.SrcDocType = 1;
                                dto.SrcDocType = 1;
                                shipL.SrcDocDate = SrcDoc.BusinessDate;
                                shipL.SrcDocKey = SrcDoc.ID;
                                shipL.SrcDocLineKey = SrcDocL.ID;
                                shipL.SrcDocLineNo = SrcDocL.DocLineNo;
                                shipL.SrcDocNo = SrcDoc.DocNo;
                                shipL.SrcDocOwnedOrg = new CommonArchiveDataDTOData();
                                shipL.SrcDocOwnedOrg.Code = SrcDoc.Org.Code;
                                shipL.SrcDocOwnedOrg.ID = SrcDoc.Org.ID;
                                shipL.SrcDocPriceTC = SrcDocL.OrderPriceTC;
                                shipL.SrcDocSubLineKey = SrcDocL.SOShiplines.Count == 0 ? 0 : SrcDocL.SOShiplines[0].ID;
                                shipL.SrcDocSubLineNo = SrcDocL.SOShiplines.Count == 0 ? 0 : SrcDocL.SOShiplines[0].DocSubLineNo;
                                shipL.SrcDocTransType = SrcDoc.DocumentType.ID;
                                //shipL.SrcKitLineNo = "";

                                shipL.SONo = SrcDoc.DocNo;
                                shipL.SODate = SrcDoc.BusinessDate;
                                shipL.SOVer = SrcDoc.Version;
                                shipL.SOLineNo = SrcDocL.DocLineNo;
                                shipL.SOKey = SrcDoc.ID;
                                shipL.SOLineKey = SrcDocL.ID;
                                shipL.SOOwnedOrg = new CommonArchiveDataDTOData();
                                shipL.SOOwnedOrg.Code = SrcDoc.Org.Code;
                                shipL.SOOwnedOrg.ID = SrcDoc.Org.ID;
                                shipL.SOTDocType = SrcDoc.DocumentType.ID;
                                shipL.SOSubLineNo = SrcDocL.SOShiplines.Count == 0 ? 0 : SrcDocL.SOShiplines[0].DocSubLineNo;
                                shipL.SOSubLineKey = SrcDocL.SOShiplines.Count == 0 ? 0 : SrcDocL.SOShiplines[0].ID;
                                shipL.SrcDocVer = SrcDoc.Version;
                                shipL.SrcSysVersion = SrcDocL.SOShiplines.Count == 0 ? 0 : SrcDocL.SOShiplines[0].SysVersion;

                                dto.IsPriceIncludeTax = SrcDoc.IsPriceIncludeTax;
                                shipL.IsPriceIncludeTax = SrcDoc.IsPriceIncludeTax;
                                #endregion

                                #region 行参数  

                                //TradePath 贸易路径 

                                shipL.ItemInfo = new CBO.SCM.Item.ItemInfoData();
                                shipL.ItemInfo.ItemID = SrcDocL.ItemInfo.ItemID.ID;
                                shipL.ItemInfo.ItemCode = SrcDocL.ItemInfo.ItemCode;
                                shipL.ItemInfo.ItemName = SrcDocL.ItemInfo.ItemName;
                                shipL.ItemInfo.ItemVersion = SrcDocL.ItemInfo.ItemVersion;
                                shipL.ItemInfo.ItemGrade = -1;  //等级
                                shipL.ItemInfo.ItemPotency = -1;  //成分

                                shipL.ShipQtyTUAmount = FunSV.uDecimal(line.ShipQty);
                                shipL.OrderPriceTC = SrcDocL.OrderPriceTC; //定价	 
                                shipL.FinallyPriceTC = SrcDocL.FinallyPriceTC; //最终价 
                                                                               //价格来源	来源单据	3 
                                shipL.PriceSource = 3;
                                //信用免检
                                dto.IsNoCreditCheck = SrcDoc.IsCreditCheck;

                                if (SrcDocL.FreeType != null && SrcDocL.FreeType.Value >= 0)
                                {//免费品类型枚举		FreeType	0:赠品 1.备损品
                                    shipL.DonationType = SrcDocL.FreeType.Value;
                                }
                                if (SrcDocL.TaxSchedule != null)
                                {
                                    shipL.TaxSchedule = new CommonArchiveDataDTOData();
                                    shipL.TaxSchedule.Code = SrcDocL.TaxSchedule.Code;
                                    shipL.TaxSchedule.Name = SrcDocL.TaxSchedule.Name;
                                    shipL.TaxSchedule.ID = SrcDocL.TaxSchedule.ID;
                                    dto.TaxSchedule = new CommonArchiveDataDTOData();
                                    dto.TaxSchedule.Code = SrcDocL.TaxSchedule.Code;
                                    dto.TaxSchedule.Name = SrcDocL.TaxSchedule.Name;
                                    dto.TaxSchedule.ID = SrcDocL.TaxSchedule.ID;
                                }
                                //立账依据
                                if (SrcDoc.ConfirmAccording != null)
                                {
                                    shipL.ConfirmAccording = new CommonArchiveDataDTOData();
                                    shipL.ConfirmAccording.Code = SrcDoc.ConfirmAccording.Code;
                                    shipL.ConfirmAccording.Name = SrcDoc.ConfirmAccording.Name;
                                    shipL.ConfirmAccording.ID = SrcDoc.ConfirmAccording.ID;
                                    dto.ConfirmAccording = new CommonArchiveDataDTOData();
                                    dto.ConfirmAccording.Code = SrcDoc.ConfirmAccording.Code;
                                    dto.ConfirmAccording.Name = SrcDoc.ConfirmAccording.Name;
                                    dto.ConfirmAccording.ID = SrcDoc.ConfirmAccording.ID;
                                }
                                //立账方式
                                if (SrcDoc.ConfirmMode.Value >= 0)
                                {
                                    shipL.ConfirmMode = SrcDoc.ConfirmMode.Value;
                                }
                                //立账条件
                                if (SrcDoc.ConfirmTerm != null)
                                {
                                    shipL.ConfirmTerm = new CommonArchiveDataDTOData();
                                    shipL.ConfirmTerm.Code = SrcDoc.ConfirmTerm.Code;
                                    shipL.ConfirmTerm.Name = SrcDoc.ConfirmTerm.Name;
                                    shipL.ConfirmTerm.ID = SrcDoc.ConfirmTerm.ID;
                                    dto.ConfirmTerm = new CommonArchiveDataDTOData();
                                    dto.ConfirmTerm.Code = SrcDoc.ConfirmTerm.Code;
                                    dto.ConfirmTerm.Name = SrcDoc.ConfirmTerm.Name;
                                    dto.ConfirmTerm.ID = SrcDoc.ConfirmTerm.ID;
                                }
                                //收入规则 
                                if (SrcDoc.IncomeConfirmRule.Value > 0)
                                {
                                    shipL.IncomeConfirmRule = SrcDoc.IncomeConfirmRule.Value;
                                }
                                //收入条件
                                if (SrcDoc.IncomeConfirmConditionMain != null)
                                {
                                    dto.IncomeConfirmTerm = new CommonArchiveDataDTOData();
                                    dto.IncomeConfirmTerm.ID = SrcDoc.IncomeConfirmConditionMain.ID;
                                    shipL.IncomeConfirmTermKey = SrcDoc.IncomeConfirmConditionMain.ID;
                                }
                                //出货原则
                                if (SrcDoc.ShipRule != null)
                                {
                                    shipL.ShipmentRule = new CommonArchiveDataDTOData();
                                    shipL.ShipmentRule.Code = SrcDoc.ShipRule.Code;
                                    shipL.ShipmentRule.Name = SrcDoc.ShipRule.Name;
                                    shipL.ShipmentRule.ID = SrcDoc.ShipRule.ID;
                                    dto.ShipmentRule = new CommonArchiveDataDTOData();
                                    dto.ShipmentRule.Code = SrcDoc.ShipRule.Code;
                                    dto.ShipmentRule.Name = SrcDoc.ShipRule.Name;
                                    dto.ShipmentRule.ID = SrcDoc.ShipRule.ID;
                                }
                                // 开票
                                shipL.IsMakeOutInvoice = SrcDocL.IsInvoice;
                                //开票依据
                                if (SrcDoc.InvoiceAccording != null)
                                {
                                    shipL.InvoiceAccording = new CommonArchiveDataDTOData();
                                    shipL.InvoiceAccording.Code = SrcDoc.InvoiceAccording.Code;
                                    shipL.InvoiceAccording.Name = SrcDoc.InvoiceAccording.Name;
                                    shipL.InvoiceAccording.ID = SrcDoc.InvoiceAccording.ID;
                                    dto.InvoiceAccording = new CommonArchiveDataDTOData();
                                    dto.InvoiceAccording.Code = SrcDoc.InvoiceAccording.Code;
                                    dto.InvoiceAccording.Name = SrcDoc.InvoiceAccording.Name;
                                    dto.InvoiceAccording.ID = SrcDoc.InvoiceAccording.ID;
                                }

                                #endregion 行参数 
                                #endregion 销售订单
                            }
                            else if (FunSV.uInt(bpObj.SrcDocType) == 2)
                            {
                                #region 出货计划  
                                #endregion 出货计划
                            }
                            else
                            {
                                #region 来源手工 
                                //料品
                                Im = UFIDA.U9.CBO.SCM.Item.ItemMaster.Finder.Find("Org=@Org and Code=@Code", new OqlParam(orgID), new OqlParam(FunSV.uStr(line.ItemCode)));
                                if (Im == null)
                                {
                                    throw new Exception("当前组织没找不到料号为:" + FunSV.uStr(line.ItemCode) + "的料品！");
                                }
                                else
                                {
                                    shipL.ItemInfo = new CBO.SCM.Item.ItemInfoData();
                                    shipL.ItemInfo.ItemID = Im.ID;
                                    shipL.ItemInfo.ItemCode = Im.Code;
                                    shipL.ItemInfo.ItemName = FunSV.uStr(Im.Name);
                                }
                                //无订单出货   
                                shipL.IsNoSOShipment = true;

                                //价格含税
                                if (!string.IsNullOrWhiteSpace(bpObj.IsTaxPrice))
                                {
                                    dto.IsPriceIncludeTax = FunSV.uBool(bpObj.IsTaxPrice);
                                    shipL.IsPriceIncludeTax = FunSV.uBool(bpObj.IsTaxPrice);
                                }

                                shipL.ShipQtyTUAmount = FunSV.uDecimal(line.ShipQty);// soShipLine1.ShipPlanQtyTU; //数量	

                                //最终价
                                if (FunSV.uDecimal(line.FinallyPriceTC) > 0)
                                {
                                    shipL.FinallyPriceTC = FunSV.uDecimal(line.FinallyPriceTC);
                                }
                                //免费类型	0:赠品 1.备损品
                                if (!FunSV.uIsNull(line.DonationType))
                                {
                                    shipL.PriceSource = 1;
                                    shipL.DonationType = FunSV.uInt(line.DonationType);
                                    shipL.FinallyPriceTC = 0;
                                    shipL.OrderPriceTC = 0;
                                    shipL.TotalNetMoneyTC = 0;
                                    shipL.TotalMoneyTC = 0;
                                }
                                #endregion 来源手工
                            }
                            if (string.IsNullOrWhiteSpace(line.DocLineNo))
                            {
                                line.DocLineNo = DocLineNo.ToString();
                                DocLineNo += 10;
                            }
                            //行号
                            shipL.DocLineNo = FunSV.uInt(line.DocLineNo);
                            //数量 
                            shipL.ShipQtyTUAmount = FunSV.uDecimal(line.ShipQty);
                            LotMaster LotM = null;
                            if (Im.ItemFormAttribute != ItemTypeAttributeEnum.Service && Im.IsInventoryEnable)
                            {
                                //存储地点
                                UFIDA.U9.CBO.SCM.Warehouse.Warehouse wh = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(org, FunSV.uStr(line.WhCode));
                                if (wh == null)
                                {
                                    throw new Exception("编号:" + org.Code + "组织找不到编码为：" + FunSV.uStr(line.WhCode) + "的存储地点");
                                }
                                else
                                {
                                    shipL.WH = new CommonArchiveDataDTOData();
                                    shipL.WH.ID = wh.ID;
                                    shipL.WH.Code = wh.Code;
                                }
                                if (Im.InventoryInfo.LotParam != null && wh.IsLot && !string.IsNullOrWhiteSpace(line.LotCode))
                                {
                                    LotM = QueryEntity.GetLotMaster(shipL.ItemInfo.ItemCode, line.LotCode);
                                    shipL.LotInfo = new CBO.SCM.PropertyTypes.LotInfoData();
                                    shipL.LotInfo.LotMaster = new Base.PropertyTypes.BizEntityKeyData();
                                    shipL.LotInfo.LotMaster.EntityID = LotM.ID;
                                    shipL.LotInfo.LotCode = line.LotCode;
                                    //shipL.LotInfo.Wh = wh.ID;
                                    shipL.LotInfo.LotValidDate = LotM.ValidDate;
                                    shipL.LotInfo.DisabledDatetime = LotM.InvalidTime;
                                }
                                //库位编码
                                if (!string.IsNullOrWhiteSpace(line.BinCode))
                                {
                                    Bin bin = QueryEntity.GetBin(wh, line.BinCode);
                                    shipL.ShipLineLocations = new List<ShipLineLocationDTOForIndustryChainData>();
                                    ShipLineLocationDTOForIndustryChainData Locat = new ShipLineLocationDTOForIndustryChainData();
                                    Locat.LocationNo = 1;

                                    Locat.LocationQtyTBUAmount = shipL.ShipQtyTBUAmount;     //实到数量2 
                                    Locat.LocationQtyTUAmount = shipL.ShipQtyTUAmount;

                                    if (LotM != null)
                                    {
                                        Locat.Location = new CommonArchiveDataDTOData();
                                        Locat.Location.ID = LotM.ID;
                                        Locat.Location.Code = LotM.Code;
                                        Locat.LocationCode = LotM.LotCode;
                                    }
                                    shipL.ShipLineLocations.Add(Locat);
                                }
                            }
                            //库管员	 
                            if (!string.IsNullOrWhiteSpace(line.WhManCode))
                            {
                                Operators op = QueryEntity.GetOperators(org, FunSV.uStr(line.WhManCode));
                                shipL.WhMan = new CommonArchiveDataDTOData();
                                shipL.WhMan.ID = op.ID;
                                shipL.WhMan.Code = op.Code;
                            }

                            //业务员
                            if (!string.IsNullOrWhiteSpace(bpObj.OperCode))
                            {
                                Operators op = QueryEntity.GetOperators(org, FunSV.uStr(bpObj.OperCode));

                                shipL.Seller = new CommonArchiveDataDTOData();
                                shipL.Seller.ID = op.ID;
                                shipL.Seller.Code = op.Code;

                                shipL.SaleDept = new CommonArchiveDataDTOData();
                                shipL.SaleDept.ID = op.Dept.ID;
                                shipL.SaleDept.Code = op.Dept.Code;
                                shipL.SaleDept.Name = op.Dept.Name;
                            }
                            else  //部门
                            if (!string.IsNullOrWhiteSpace(bpObj.DeptCode))
                            {
                                Department Dept = QueryEntity.GetDepartment(org, FunSV.uStr(bpObj.DeptCode));
                                shipL.SaleDept = new CommonArchiveDataDTOData();
                                shipL.SaleDept.ID = Dept.ID;
                                shipL.SaleDept.Code = Dept.Code;
                                shipL.SaleDept.Name = Dept.Name;
                            }
                            shipL.ShipLineMemo = line.Memo;

                            #region 扩展字段
                            if (line.DescFlexFieldInfo != null)
                            {
                                shipL.DescFlexField = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                                #region 公共扩展字段
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg1))
                                    shipL.DescFlexField.PubDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg1);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg2))
                                    shipL.DescFlexField.PubDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg2);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg3))
                                    shipL.DescFlexField.PubDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg3);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg4))
                                    shipL.DescFlexField.PubDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg4);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg5))
                                    shipL.DescFlexField.PubDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg5);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg6))
                                    shipL.DescFlexField.PubDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg6);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg7))
                                    shipL.DescFlexField.PubDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg7);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg8))
                                    shipL.DescFlexField.PubDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg8);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg9))
                                    shipL.DescFlexField.PubDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg9);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg10))
                                    shipL.DescFlexField.PubDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg10);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg11))
                                    shipL.DescFlexField.PubDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg11);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg12))
                                    shipL.DescFlexField.PubDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg12);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg13))
                                    shipL.DescFlexField.PubDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg13);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg14))
                                    shipL.DescFlexField.PubDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg14);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg15))
                                    shipL.DescFlexField.PubDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg15);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg16))
                                    shipL.DescFlexField.PubDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg16);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg17))
                                    shipL.DescFlexField.PubDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg17);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg18))
                                    shipL.DescFlexField.PubDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg18);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg19))
                                    shipL.DescFlexField.PubDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg19);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg20))
                                    shipL.DescFlexField.PubDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg20);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg21))
                                    shipL.DescFlexField.PubDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg21);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg22))
                                    shipL.DescFlexField.PubDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg22);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg23))
                                    shipL.DescFlexField.PubDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg23);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg24))
                                    shipL.DescFlexField.PubDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg24);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg25))
                                    shipL.DescFlexField.PubDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg25);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg26))
                                    shipL.DescFlexField.PubDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg26);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg27))
                                    shipL.DescFlexField.PubDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg27);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg28))
                                    shipL.DescFlexField.PubDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg28);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg29))
                                    shipL.DescFlexField.PubDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg29);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg30))
                                    shipL.DescFlexField.PubDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg30);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg31))
                                    shipL.DescFlexField.PubDescSeg31 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg31);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg32))
                                    shipL.DescFlexField.PubDescSeg32 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg32);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg33))
                                    shipL.DescFlexField.PubDescSeg33 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg33);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg34))
                                    shipL.DescFlexField.PubDescSeg34 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg34);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg35))
                                    shipL.DescFlexField.PubDescSeg35 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg35);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg36))
                                    shipL.DescFlexField.PubDescSeg36 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg36);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg37))
                                    shipL.DescFlexField.PubDescSeg37 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg37);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg38))
                                    shipL.DescFlexField.PubDescSeg38 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg38);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg39))
                                    shipL.DescFlexField.PubDescSeg39 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg39);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg40))
                                    shipL.DescFlexField.PubDescSeg40 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg40);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg41))
                                    shipL.DescFlexField.PubDescSeg41 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg41);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg42))
                                    shipL.DescFlexField.PubDescSeg42 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg42);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg43))
                                    shipL.DescFlexField.PubDescSeg43 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg43);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg44))
                                    shipL.DescFlexField.PubDescSeg44 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg44);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg45))
                                    shipL.DescFlexField.PubDescSeg45 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg45);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg46))
                                    shipL.DescFlexField.PubDescSeg46 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg46);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg47))
                                    shipL.DescFlexField.PubDescSeg47 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg47);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg48))
                                    shipL.DescFlexField.PubDescSeg48 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg48);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg49))
                                    shipL.DescFlexField.PubDescSeg49 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg49);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg50))
                                    shipL.DescFlexField.PubDescSeg50 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg50);
                                #endregion 公共扩展字段

                                #region 私有段
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg1))
                                    shipL.DescFlexField.PrivateDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg2))
                                    shipL.DescFlexField.PrivateDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg2);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg3))
                                    shipL.DescFlexField.PrivateDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg3);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg4))
                                    shipL.DescFlexField.PrivateDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg4);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg5))
                                    shipL.DescFlexField.PrivateDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg5);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg6))
                                    shipL.DescFlexField.PrivateDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg6);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg7))
                                    shipL.DescFlexField.PrivateDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg7);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg8))
                                    shipL.DescFlexField.PrivateDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg8);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg9))
                                    shipL.DescFlexField.PrivateDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg9);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg10))
                                    shipL.DescFlexField.PrivateDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg10);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg11))
                                    shipL.DescFlexField.PrivateDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg11);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg12))
                                    shipL.DescFlexField.PrivateDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg12);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg13))
                                    shipL.DescFlexField.PrivateDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg13);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg14))
                                    shipL.DescFlexField.PrivateDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg14);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg15))
                                    shipL.DescFlexField.PrivateDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg15);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg16))
                                    shipL.DescFlexField.PrivateDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg16);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg17))
                                    shipL.DescFlexField.PrivateDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg17);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg18))
                                    shipL.DescFlexField.PrivateDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg18);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg19))
                                    shipL.DescFlexField.PrivateDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg19);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg20))
                                    shipL.DescFlexField.PrivateDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg20);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg21))
                                    shipL.DescFlexField.PrivateDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg21);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg22))
                                    shipL.DescFlexField.PrivateDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg22);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg23))
                                    shipL.DescFlexField.PrivateDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg23);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg24))
                                    shipL.DescFlexField.PrivateDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg24);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg25))
                                    shipL.DescFlexField.PrivateDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg25);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg26))
                                    shipL.DescFlexField.PrivateDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg26);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg27))
                                    shipL.DescFlexField.PrivateDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg27);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg28))
                                    shipL.DescFlexField.PrivateDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg28);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg29))
                                    shipL.DescFlexField.PrivateDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg29);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg30))
                                    shipL.DescFlexField.PrivateDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg30);
                                #endregion 私有段
                            }
                            #endregion 扩展字段

                            dto.ShipLines.Add(shipL);
                        }
                        ShipDTOs.Add(dto);
                        #endregion 创建出货单数据行

                        #region 唯一性校验
                        //string StrCheck = string.Empty;
                        //foreach (ShipLineMDTOData rcv in bpObj.Lines)
                        //{
                        //    if (rcv.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(rcv.DescFlexFieldInfo.U9PrivateDescSeg1))
                        //    {
                        //        ShipLine rcvL = ShipLine.Finder.Find("DescFlexField.PrivateDescSeg1=@PrivateDescSeg1", new OqlParam(rcv.DescFlexFieldInfo.U9PrivateDescSeg1));
                        //        if (rcvL != null)
                        //        {
                        //            StrCheck = StrCheck + "OA明细ID:【" + rcv.DescFlexFieldInfo.U9PrivateDescSeg1
                        //    + "】 与单号:【" + FunSV.uStr(rcvL.Ship.DocNo) + "】行号:" + FunSV.uStr(rcvL.DocLineNo) + "的出货单行私有段1（OA明细ID）重复！";
                        //        }
                        //        foreach (ShipLineMDTOData soL in bpObj.Lines)
                        //        {
                        //            if (soL.DocLineNo != rcv.DocLineNo && soL.DescFlexFieldInfo != null && rcv.DescFlexFieldInfo.U9PrivateDescSeg1.Equals(soL.DescFlexFieldInfo.U9PrivateDescSeg1))
                        //            {
                        //                StrCheck = StrCheck + "行号:" + FunSV.uStr(rcv.DocLineNo) + "的出货单行私有段1(OA明细ID):【" + rcv.DescFlexFieldInfo.U9PrivateDescSeg1 + "】 存在重复了！";
                        //            }
                        //        }
                        //    }
                        //    else
                        //    {

                        //        StrCheck = StrCheck + "行号:" + FunSV.uStr(rcv.DocLineNo) + "的出货单行私有段1（OA明细ID）不能为空！";
                        //    }

                        //}
                        //if (!string.IsNullOrWhiteSpace(StrCheck))
                        //{
                        //    throw new Exception(StrCheck);
                        //}
                        if (dto.OrderBy == null || string.IsNullOrWhiteSpace(dto.OrderBy.Code))
                        {
                            throw new Exception("编号:" + org.Code + "组织找不到编号: 的客户!");
                        }
                        #endregion 唯一性校验

                        #region 调用创建出货单的服务
                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                        using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                        {

                            string IsTaxPrice = string.Empty;
                            string PriceListID = string.Empty;
                            string PriceListCode = string.Empty;
                            string PriceListName = string.Empty;
                            if (!string.IsNullOrWhiteSpace(bpObj.IsTaxPrice) && customer != null && customer.IsTaxPrice != FunSV.uBool(bpObj.IsTaxPrice))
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

                            UFIDA.U9.ISV.SM.Proxy.CreateShipSVProxy Proxy1 = new UFIDA.U9.ISV.SM.Proxy.CreateShipSVProxy();
                            Proxy1.ShipDTOs = ShipDTOs;
                            List<DocKeyDTOData> IDList = Proxy1.Do();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            foreach (DocKeyDTOData T in IDList)
                            {
                                using (UFSoft.UBF.Business.ISession session = Session.Open())
                                {
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                    doc = Ship.Finder.FindByID(FunSV.uLong(T.DocID));
                                    #region 来源单据类别
                                    if (doc != null)
                                    {
                                        //来源类别 	手工创建 0,销售订单 1,出货计划 2
                                        if (FunSV.uInt(bpObj.SrcDocType) == 1)
                                        {
                                            doc.SrcDocType = ShipSrcDocTypeEnum.SO;
                                            foreach (ShipLine shipL in doc.ShipLines)
                                            {
                                                SOLine SrcDocL = SOLine.Finder.Find("SO.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(shipL.SrcDocNo)), new OqlParam(FunSV.uStr(shipL.SrcDocLineNo)));
                                                if (SrcDocL != null && SrcDocL.TradePath != null)
                                                {
                                                    shipL.TradPath = SrcDocL.TradePath;
                                                }
                                                shipL.SOSubLineNo = SrcDocL.SOShiplines.Count == 0 ? 0 : SrcDocL.SOShiplines[0].DocSubLineNo;
                                                shipL.SOSubLineKey = SrcDocL.SOShiplines.Count == 0 ? 0 : SrcDocL.SOShiplines[0].ID;
                                                shipL.SrcDocType = ShipSrcDocTypeEnum.SO;
                                                session.InList(shipL);
                                            }
                                            session.InList(doc);
                                        }
                                        else if (FunSV.uInt(bpObj.SrcDocType) == 2)
                                        {
                                            doc.SrcDocType = ShipSrcDocTypeEnum.ShipmentPlan;
                                            foreach (ShipLine shipL in doc.ShipLines)
                                            {
                                                shipL.SrcDocType = ShipSrcDocTypeEnum.ShipmentPlan;
                                                session.InList(shipL);
                                            }
                                            session.InList(doc);
                                        }
                                        else
                                        {
                                            doc.SrcDocType = ShipSrcDocTypeEnum.CreateManual;
                                            foreach (ShipLine shipL in doc.ShipLines)
                                            {
                                                shipL.SrcDocType = ShipSrcDocTypeEnum.CreateManual; ;
                                                session.InList(shipL);
                                            }
                                            session.InList(doc);
                                        }
                                        session.Commit();
                                    }
                                    else
                                    {
                                        throw new Exception("单号" + T.DocNO + "生成失败，无法捕捉异常信息,请重试");
                                    }

                                    #endregion
                                    ApproveDoc.ApproveShip(doc, FunSV.uInt(bpObj.Status));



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
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = string.Format(doc.DocNo);
                                    result.ID = string.Format(FunSV.uStr(doc.ID));
                                    List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                                    foreach (ShipLine lin in doc.ShipLines)
                                    {
                                        IDictionary<string, string> Lines = new Dictionary<string, string>();

                                        Lines.Add("SrcDocNo", lin.SrcDocNo);
                                        Lines.Add("SrcDocLineNo", lin.SrcDocLineNo.ToString());
                                        Lines.Add("OrgCode", lin.Ship.Org.Code);
                                        Lines.Add("DocNo", lin.Ship.DocNo);
                                        Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                                        Lines.Add("Amount", lin.ShipQtyTUAmount.ToString());
                                        Lines.Add("outBizCode", lin.DescFlexField.PrivateDescSeg5);
                                        Lines.Add("ItemCode", lin.ItemInfo.ItemCode);
                                        RetList.Add(Lines);
                                    }
                                    result.Data = JsonConvert.SerializeObject(RetList);
                                }
                            }
                            scope.Commit();
                        }
                        #endregion
                    }
                    else
                    {
                        #region 调用修改出货单行 
                        using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                        {
                            #region 修改单行 
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            doc = Ship.Finder.FindByID(doc.ID);
                            foreach (ShipLineMDTOData line in bpObj.Lines)
                            {
                                ShipLine docLine = ShipLine.Finder.Find("Ship.DocNo=@DocNo and DocLineNo=@DocLineNo"
                                    , new OqlParam(FunSV.uStr(bpObj.DocNo)), new OqlParam(FunSV.uInt(line.DocLineNo)));
                                if (docLine != null)
                                {
                                    using (ISession session = Session.Open())
                                    {
                                        if (docLine.ItemInfo.ItemID.ItemFormAttribute != ItemTypeAttributeEnum.Service && docLine.ItemInfo.ItemID.IsInventoryEnable)
                                        {
                                            if (!string.IsNullOrWhiteSpace(line.WhCode))
                                            {
                                                //存储地点
                                                UFIDA.U9.CBO.SCM.Warehouse.Warehouse wh = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(org, FunSV.uStr(line.WhCode));
                                                if (wh == null)
                                                {
                                                    throw new Exception("编号:" + org.Code + "组织找不到编码为：" + FunSV.uStr(line.WhCode) + "的存储地点");
                                                }
                                                else
                                                {
                                                    docLine.WH = wh;
                                                }
                                            }
                                        }
                                        if (docLine.WH != null && docLine.WH.IsLot && docLine.ItemInfo.ItemID.InventoryInfo.LotParam != null)
                                        {
                                            if (!string.IsNullOrWhiteSpace(line.LotCode) && !line.LotCode.Equals(docLine.LotInfo.LotCode))
                                            {
                                                LotMaster LotM = QueryEntity.GetLotMaster(docLine.ItemInfo.ItemCode, line.LotCode);
                                                docLine.LotInfo.LotMaster = LotM;
                                                docLine.LotInfo.DisabledDatetime = LotM.InvalidTime;
                                                docLine.LotInfo.LotValidDate = LotM.ValidDate;
                                                docLine.LotInfo.LotCode = line.LotCode;
                                            }
                                        }
                                        else
                                        {
                                            docLine.LotInfo.LotMaster = null;
                                            docLine.LotInfo.DisabledDatetime = DateTime.MinValue;
                                            docLine.LotInfo.LotValidDate = 0;
                                            docLine.LotInfo.LotCode = string.Empty;
                                        }
                                        if (!string.IsNullOrWhiteSpace(line.Memo))
                                            docLine.ShipLineMemo = line.Memo;
                                        #region 扩展字段
                                        if (line.DescFlexFieldInfo != null)
                                        {
                                            #region 公共扩展字段
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg1))
                                                docLine.DescFlexField.PubDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg1);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg2))
                                                docLine.DescFlexField.PubDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg2);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg3))
                                                docLine.DescFlexField.PubDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg3);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg4))
                                                docLine.DescFlexField.PubDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg4);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg5))
                                                docLine.DescFlexField.PubDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg5);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg6))
                                                docLine.DescFlexField.PubDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg6);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg7))
                                                docLine.DescFlexField.PubDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg7);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg8))
                                                docLine.DescFlexField.PubDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg8);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg9))
                                                docLine.DescFlexField.PubDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg9);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg10))
                                                docLine.DescFlexField.PubDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg10);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg11))
                                                docLine.DescFlexField.PubDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg11);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg12))
                                                docLine.DescFlexField.PubDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg12);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg13))
                                                docLine.DescFlexField.PubDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg13);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg14))
                                                docLine.DescFlexField.PubDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg14);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg15))
                                                docLine.DescFlexField.PubDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg15);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg16))
                                                docLine.DescFlexField.PubDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg16);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg17))
                                                docLine.DescFlexField.PubDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg17);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg18))
                                                docLine.DescFlexField.PubDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg18);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg19))
                                                docLine.DescFlexField.PubDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg19);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg20))
                                                docLine.DescFlexField.PubDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg20);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg21))
                                                docLine.DescFlexField.PubDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg21);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg22))
                                                docLine.DescFlexField.PubDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg22);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg23))
                                                docLine.DescFlexField.PubDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg23);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg24))
                                                docLine.DescFlexField.PubDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg24);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg25))
                                                docLine.DescFlexField.PubDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg25);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg26))
                                                docLine.DescFlexField.PubDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg26);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg27))
                                                docLine.DescFlexField.PubDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg27);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg28))
                                                docLine.DescFlexField.PubDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg28);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg29))
                                                docLine.DescFlexField.PubDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg29);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg30))
                                                docLine.DescFlexField.PubDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg30);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg31))
                                                docLine.DescFlexField.PubDescSeg31 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg31);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg32))
                                                docLine.DescFlexField.PubDescSeg32 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg32);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg33))
                                                docLine.DescFlexField.PubDescSeg33 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg33);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg34))
                                                docLine.DescFlexField.PubDescSeg34 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg34);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg35))
                                                docLine.DescFlexField.PubDescSeg35 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg35);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg36))
                                                docLine.DescFlexField.PubDescSeg36 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg36);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg37))
                                                docLine.DescFlexField.PubDescSeg37 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg37);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg38))
                                                docLine.DescFlexField.PubDescSeg38 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg38);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg39))
                                                docLine.DescFlexField.PubDescSeg39 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg39);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg40))
                                                docLine.DescFlexField.PubDescSeg40 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg40);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg41))
                                                docLine.DescFlexField.PubDescSeg41 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg41);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg42))
                                                docLine.DescFlexField.PubDescSeg42 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg42);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg43))
                                                docLine.DescFlexField.PubDescSeg43 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg43);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg44))
                                                docLine.DescFlexField.PubDescSeg44 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg44);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg45))
                                                docLine.DescFlexField.PubDescSeg45 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg45);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg46))
                                                docLine.DescFlexField.PubDescSeg46 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg46);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg47))
                                                docLine.DescFlexField.PubDescSeg47 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg47);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg48))
                                                docLine.DescFlexField.PubDescSeg48 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg48);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg49))
                                                docLine.DescFlexField.PubDescSeg49 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg49);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg50))
                                                docLine.DescFlexField.PubDescSeg50 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg50);
                                            #endregion 公共扩展字段

                                            #region 私有段
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg1))
                                                docLine.DescFlexField.PrivateDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg2))
                                                docLine.DescFlexField.PrivateDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg2);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg3))
                                                docLine.DescFlexField.PrivateDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg3);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg4))
                                                docLine.DescFlexField.PrivateDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg4);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg5))
                                                docLine.DescFlexField.PrivateDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg5);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg6))
                                                docLine.DescFlexField.PrivateDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg6);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg7))
                                                docLine.DescFlexField.PrivateDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg7);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg8))
                                                docLine.DescFlexField.PrivateDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg8);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg9))
                                                docLine.DescFlexField.PrivateDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg9);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg10))
                                                docLine.DescFlexField.PrivateDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg10);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg11))
                                                docLine.DescFlexField.PrivateDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg11);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg12))
                                                docLine.DescFlexField.PrivateDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg12);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg13))
                                                docLine.DescFlexField.PrivateDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg13);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg14))
                                                docLine.DescFlexField.PrivateDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg14);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg15))
                                                docLine.DescFlexField.PrivateDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg15);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg16))
                                                docLine.DescFlexField.PrivateDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg16);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg17))
                                                docLine.DescFlexField.PrivateDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg17);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg18))
                                                docLine.DescFlexField.PrivateDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg18);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg19))
                                                docLine.DescFlexField.PrivateDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg19);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg20))
                                                docLine.DescFlexField.PrivateDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg20);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg21))
                                                docLine.DescFlexField.PrivateDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg21);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg22))
                                                docLine.DescFlexField.PrivateDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg22);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg23))
                                                docLine.DescFlexField.PrivateDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg23);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg24))
                                                docLine.DescFlexField.PrivateDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg24);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg25))
                                                docLine.DescFlexField.PrivateDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg25);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg26))
                                                docLine.DescFlexField.PrivateDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg26);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg27))
                                                docLine.DescFlexField.PrivateDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg27);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg28))
                                                docLine.DescFlexField.PrivateDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg28);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg29))
                                                docLine.DescFlexField.PrivateDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg29);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg30))
                                                docLine.DescFlexField.PrivateDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg30);
                                            #endregion 私有段
                                        }
                                        #endregion 扩展字段
                                        session.Commit();
                                    }
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                }
                                else if (FunSV.uInt(line.DocLineNo) > 0)
                                {
                                    throw new Exception("编号:" + org.Code + "组织找不到单号:" + FunSV.uStr(bpObj.DocNo) + ",行号:" + FunSV.uInt(line.DocLineNo) + "的出货单行!");
                                }
                            }

                            #endregion 修改单行

                            #region 修改单头 
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            doc = Ship.Finder.FindByID(doc.ID);
                            using (ISession session = Session.Open())
                            {
                                if (!string.IsNullOrWhiteSpace(bpObj.Memo))
                                    doc.ShipMemo = bpObj.Memo;
                                #region 扩展字段
                                if (bpObj.DescFlexFieldInfo != null)
                                {
                                    #region 公共扩展字段
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg1))
                                        doc.DescFlexField.PubDescSeg1 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg1);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg2))
                                        doc.DescFlexField.PubDescSeg2 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg2);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg3))
                                        doc.DescFlexField.PubDescSeg3 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg3);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg4))
                                        doc.DescFlexField.PubDescSeg4 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg4);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg5))
                                        doc.DescFlexField.PubDescSeg5 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg5);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg6))
                                        doc.DescFlexField.PubDescSeg6 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg6);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg7))
                                        doc.DescFlexField.PubDescSeg7 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg7);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg8))
                                        doc.DescFlexField.PubDescSeg8 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg8);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg9))
                                        doc.DescFlexField.PubDescSeg9 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg9);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg10))
                                        doc.DescFlexField.PubDescSeg10 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg10);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg11))
                                        doc.DescFlexField.PubDescSeg11 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg11);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg12))
                                        doc.DescFlexField.PubDescSeg12 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg12);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg13))
                                        doc.DescFlexField.PubDescSeg13 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg13);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg14))
                                        doc.DescFlexField.PubDescSeg14 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg14);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg15))
                                        doc.DescFlexField.PubDescSeg15 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg15);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg16))
                                        doc.DescFlexField.PubDescSeg16 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg16);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg17))
                                        doc.DescFlexField.PubDescSeg17 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg17);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg18))
                                        doc.DescFlexField.PubDescSeg18 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg18);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg19))
                                        doc.DescFlexField.PubDescSeg19 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg19);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg20))
                                        doc.DescFlexField.PubDescSeg20 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg20);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg21))
                                        doc.DescFlexField.PubDescSeg21 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg21);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg22))
                                        doc.DescFlexField.PubDescSeg22 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg22);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg23))
                                        doc.DescFlexField.PubDescSeg23 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg23);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg24))
                                        doc.DescFlexField.PubDescSeg24 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg24);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg25))
                                        doc.DescFlexField.PubDescSeg25 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg25);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg26))
                                        doc.DescFlexField.PubDescSeg26 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg26);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg27))
                                        doc.DescFlexField.PubDescSeg27 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg27);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg28))
                                        doc.DescFlexField.PubDescSeg28 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg28);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg29))
                                        doc.DescFlexField.PubDescSeg29 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg29);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg30))
                                        doc.DescFlexField.PubDescSeg30 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg30);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg31))
                                        doc.DescFlexField.PubDescSeg31 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg31);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg32))
                                        doc.DescFlexField.PubDescSeg32 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg32);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg33))
                                        doc.DescFlexField.PubDescSeg33 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg33);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg34))
                                        doc.DescFlexField.PubDescSeg34 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg34);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg35))
                                        doc.DescFlexField.PubDescSeg35 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg35);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg36))
                                        doc.DescFlexField.PubDescSeg36 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg36);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg37))
                                        doc.DescFlexField.PubDescSeg37 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg37);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg38))
                                        doc.DescFlexField.PubDescSeg38 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg38);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg39))
                                        doc.DescFlexField.PubDescSeg39 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg39);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg40))
                                        doc.DescFlexField.PubDescSeg40 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg40);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg41))
                                        doc.DescFlexField.PubDescSeg41 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg41);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg42))
                                        doc.DescFlexField.PubDescSeg42 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg42);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg43))
                                        doc.DescFlexField.PubDescSeg43 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg43);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg44))
                                        doc.DescFlexField.PubDescSeg44 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg44);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg45))
                                        doc.DescFlexField.PubDescSeg45 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg45);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg46))
                                        doc.DescFlexField.PubDescSeg46 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg46);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg47))
                                        doc.DescFlexField.PubDescSeg47 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg47);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg48))
                                        doc.DescFlexField.PubDescSeg48 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg48);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg49))
                                        doc.DescFlexField.PubDescSeg49 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg49);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg50))
                                        doc.DescFlexField.PubDescSeg50 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg50);
                                    #endregion 公共扩展字段

                                    #region 私有段
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1))
                                        doc.DescFlexField.PrivateDescSeg1 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg2))
                                        doc.DescFlexField.PrivateDescSeg2 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg2);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg3))
                                        doc.DescFlexField.PrivateDescSeg3 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg3);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4))
                                        doc.DescFlexField.PrivateDescSeg4 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg5))
                                        doc.DescFlexField.PrivateDescSeg5 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg5);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg6))
                                        doc.DescFlexField.PrivateDescSeg6 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg6);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg7))
                                        doc.DescFlexField.PrivateDescSeg7 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg7);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg8))
                                        doc.DescFlexField.PrivateDescSeg8 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg8);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg9))
                                        doc.DescFlexField.PrivateDescSeg9 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg9);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg10))
                                        doc.DescFlexField.PrivateDescSeg10 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg10);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg11))
                                        doc.DescFlexField.PrivateDescSeg11 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg11);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg12))
                                        doc.DescFlexField.PrivateDescSeg12 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg12);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg13))
                                        doc.DescFlexField.PrivateDescSeg13 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg13);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg14))
                                        doc.DescFlexField.PrivateDescSeg14 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg14);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg15))
                                        doc.DescFlexField.PrivateDescSeg15 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg15);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg16))
                                        doc.DescFlexField.PrivateDescSeg16 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg16);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg17))
                                        doc.DescFlexField.PrivateDescSeg17 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg17);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg18))
                                        doc.DescFlexField.PrivateDescSeg18 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg18);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg19))
                                        doc.DescFlexField.PrivateDescSeg19 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg19);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg20))
                                        doc.DescFlexField.PrivateDescSeg20 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg20);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg21))
                                        doc.DescFlexField.PrivateDescSeg21 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg21);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg22))
                                        doc.DescFlexField.PrivateDescSeg22 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg22);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg23))
                                        doc.DescFlexField.PrivateDescSeg23 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg23);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg24))
                                        doc.DescFlexField.PrivateDescSeg24 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg24);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg25))
                                        doc.DescFlexField.PrivateDescSeg25 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg25);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg26))
                                        doc.DescFlexField.PrivateDescSeg26 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg26);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg27))
                                        doc.DescFlexField.PrivateDescSeg27 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg27);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg28))
                                        doc.DescFlexField.PrivateDescSeg28 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg28);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg29))
                                        doc.DescFlexField.PrivateDescSeg29 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg29);
                                    if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg30))
                                        doc.DescFlexField.PrivateDescSeg30 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg30);
                                    #endregion 私有段
                                }
                                #endregion 扩展字段
                                session.Commit();
                            }
                            #endregion 修改单头

                            #region 审核与组合返回数据
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            doc = Ship.Finder.FindByID(doc.ID);
                            ApproveDoc.ApproveShip(doc, FunSV.uInt(bpObj.Status));

                            result.Status = "1"; //1.成功 .0.失败
                            result.Msg = "";
                            result.DocNo = string.Format(doc.DocNo);
                            result.ID = string.Format(FunSV.uStr(doc.ID));
                            List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                            foreach (ShipLine lin in doc.ShipLines)
                            {
                                IDictionary<string, string> Lines = new Dictionary<string, string>();

                                Lines.Add("SrcDocNo", lin.SrcDocNo);
                                Lines.Add("SrcDocLineNo", lin.SrcDocLineNo.ToString());
                                Lines.Add("OrgCode", lin.Ship.Org.Code);
                                Lines.Add("DocNo", lin.Ship.DocNo);
                                Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                                Lines.Add("Amount", lin.ShipQtyTUAmount.ToString());
                                Lines.Add("outBizCode", lin.DescFlexField.PrivateDescSeg5);
                                Lines.Add("ItemCode", lin.ItemInfo.ItemCode);
                                RetList.Add(Lines);
                            }
                            result.Data = JsonConvert.SerializeObject(RetList);
                            #endregion 审核与组合返回数据
                            scope.Commit();
                        }
                        #endregion
                    }

                }
            }
            catch (System.Exception ex)
            {
                result.Status = "0";
                result.Msg = "U9服务错误: " + ex.Message;
                if (doc != null)
                {
                    result.DocNo = doc.DocNo;
                    result.ID = doc.ID.ToString();
                }
                else
                {
                    result.DocNo = "";
                    result.ID = "0";
                }
                StackTrace = ex.StackTrace;

            }
            #endregion 新增出货单

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            string sec = "\r\n【耗时】:" + ts.TotalSeconds.ToString() + "秒";
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + sec, this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            Tools.WriteLogs("接收日志\\出货单", timeB, "新增出货单", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));
            // Tools.InsertU9Log(orgCode, "", "新增出货单", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace+sec, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return result;
        }
    }

    #endregion


}