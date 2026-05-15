namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Base.Organization;
    using CBO.HR.Department;
    using CBO.HR.Operator;
    using CBO.SCM.Bin;
    using CBO.SCM.Item;
    using CBO.SCM.Lot;
    using Complete.RCVRpt;
    using Complete.RcvRptBP;
    using ISV.MO.Proxy;
    using Lot;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using UFIDA.U9.ISV.MO;
    using UFIDA.U9.PM.PO;
    using UFSoft.UBF.AopFrame;
    using UFSoft.UBF.Business;
    using UFSoft.UBF.PL;
    using UFSoft.UBF.Transactions;
    using UFSoft.UBF.Util.Context;
    using WebApiSV.InterfaceSV;

    /// <summary>
    /// CreateRcvRptDoc partial 
    /// </summary>	
    public partial class CreateRcvRptDoc
    {
        internal BaseStrategy Select()
        {
            return new CreateRcvRptDocImpementStrategy();
        }
    }

    #region  implement strategy	
    /// <summary>
    /// Impement Implement
    /// 
    /// </summary>	
    internal partial class CreateRcvRptDocImpementStrategy : BaseStrategy
    {
        public CreateRcvRptDocImpementStrategy() { }

        public override object Do(object obj)
        {
            CreateRcvRptDoc bpObj = (CreateRcvRptDoc)obj;
            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            result.Status = "";
            result.Msg = "";
            result.DocNo = "";
            result.SrcID = bpObj.SrcID;
            result.ID = "0";
            long orgID = UFIDA.U9.Base.Context.LoginOrg.ID;
            string orgCode = UFIDA.U9.Base.Context.LoginOrg.Code;
            string userCode = UFIDA.U9.Base.Context.LoginUser;
            Organization org = Organization.Finder.FindByID(FunSV.uLong(orgID));
            string guid1 = Guid.NewGuid().ToString();
            DateTime timeB = DateTime.Now;
            string StackTrace = "";
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[创建入库单],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());

            #region 创建入库单服务

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<CreateRcvRptDoc>(bpObj);

                    if (!FunSV.uIsNullOrEmpty(chkFields))
                    {
                        throw new Exception(chkFields);
                    }

                    RcvRptDoc doc = RcvRptDoc.Finder.Find("DocNo=@DocNo", new OqlParam(FunSV.uStr(bpObj.DocNo)));
                    result.SrcID = bpObj.DescFlexFieldInfo != null ? bpObj.DescFlexFieldInfo.U9PrivateDescSeg4 : "";
                    if (doc == null)
                    {
                        if (bpObj.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4))
                        {
                            doc = RcvRptDoc.Finder.Find
                                ("Org.ID=@Org and DescFlexField.PrivateDescSeg1=@DocNo", new OqlParam(org.ID), new OqlParam(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4));
                        }
                        else
                        {

                            throw new Exception("入库单私有段4（来源单ID）不能为空！");
                        }
                    }
                    #endregion 检查字段缺
                    if (doc == null)
                    {

                        #region 创建入库单服务

                        List<ISV.MO.CompleteDocInfoDTOData> dtoList = new List<ISV.MO.CompleteDocInfoDTOData>();
                        ISV.MO.CompleteDocInfoDTOData dto = new ISV.MO.CompleteDocInfoDTOData();
                        dto.SysState = UFSoft.UBF.PL.Engine.ObjectState.Inserted;
                        //	单据类型编码
                        if (!string.IsNullOrWhiteSpace(bpObj.DocTypeCode))
                        {
                            UFIDA.U9.Complete.RCVRpt.RcvRptDocType rcvDT = null;
                            rcvDT = UFIDA.U9.Complete.RCVRpt.RcvRptDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(bpObj.DocTypeCode));
                            if (rcvDT == null)
                            {
                                throw new Exception("编号:" + org.Code + "组织找不到编号:" + FunSV.uStr(bpObj.DocTypeCode) + "的的成品入库单单单据类型!");
                            }
                            dto.DocType = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dto.DocType.ID = rcvDT.ID;
                            dto.DocType.Code = rcvDT.Code;
                        }
                        //单号
                        if (!string.IsNullOrWhiteSpace(bpObj.DocNo))
                        {
                            dto.DocNo = FunSV.uStr(bpObj.DocNo);
                        }
                        //单据日期
                        dto.BusinessDate = FunSV.uDateTime(bpObj.BusinessDate);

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

                        #endregion 创建入库单服务

                        #region 创建入库单单行
                        int DocLineNo = 10;
                        dto.CompleteList = new List<ISV.MO.WOInfoDTOData>();
                        foreach (RcvRptDocLineMDOTData line in bpObj.Lines)
                        {
                            #region 生产订单
                            UFIDA.U9.ISV.MO.WOInfoDTOData dtoDataL = new ISV.MO.WOInfoDTOData();
                            //SrcDocNo 来源单据号
                            //SrcDocLineNo 源单据行号
                            MO.MO.MO srcDoc = MO.MO.MO.Finder.Find("Org=@Org and DocNo=@Code", new OqlParam(org.ID), new OqlParam(FunSV.uStr(line.SrcDocNo))); ;
                            if (srcDoc != null)
                            {
                                dtoDataL.MOKey = new ISV.MO.WOKeyData();
                                dtoDataL.MOKey.ID = srcDoc.ID;
                                dtoDataL.MOKey.DocNo = srcDoc.DocNo;
                                dtoDataL.CUD = -1;
                            }
                            else
                            {
                                throw new Exception("MO字段在U9中找不到生成订单");
                            }
                            dtoDataL.SysState = UFSoft.UBF.PL.Engine.ObjectState.Inserted;
                            //行号     
                            line.DocLineNo = DocLineNo.ToString();
                            dtoDataL.LineNum = FunSV.uInt(line.DocLineNo);
                            DocLineNo = DocLineNo + 10;

                            //if (string.IsNullOrWhiteSpace(line.DocLineNo))
                            //{
                            //    line.DocLineNo = DocLineNo.ToString();
                            //    DocLineNo += 10;
                            //}
                            //dtoDataL.LineNum = FunSV.uInt(line.DocLineNo);
                            //库存入库数量
                            if (String.IsNullOrEmpty(line.RcvQty) || FunSV.uDecimal(line.RcvQty) <= 0)
                            {
                                throw new Exception("入库数量不能为0");
                            }

                            #region 存储地点
                            UFIDA.U9.CBO.SCM.Warehouse.Warehouse wh = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(org, FunSV.uStr(line.WhCode));
                            Bin bin = null;
                            if (wh == null)
                            {
                                throw new Exception("编号:" + org.Code + "组织找不到编码为：" + FunSV.uStr(line.WhCode) + "的存储地点");
                            }
                            else
                            {
                                dtoDataL.Wh = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                dtoDataL.Wh.ID = wh.ID;
                                dtoDataL.Wh.Code = wh.Code;
                                //库位编码
                                if (!string.IsNullOrWhiteSpace(line.BinCode))
                                {
                                    bin = QueryEntity.GetBin(wh, line.BinCode);
                                    dtoDataL.Bin = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                    dtoDataL.Bin.ID = bin.ID;
                                    dtoDataL.Bin.Code = bin.Code;
                                }
                            }
                            if (!string.IsNullOrWhiteSpace(line.StorageType))
                            {
                                dtoDataL.StorageType = FunSV.uInt(line.StorageType);
                            }
                            else
                            {
                                dtoDataL.StorageType = wh.StorageType.Value;
                            }
                            #endregion 存储地点
                            #region 料品 
                            UFIDA.U9.CBO.SCM.Item.ItemMaster Item = UFIDA.U9.CBO.SCM.Item.ItemMaster.Finder.Find("Org=@Org and Code=@Code", new OqlParam(orgID), new OqlParam(FunSV.uStr(line.ItemCode)));
                            if (Item == null)
                            {
                                throw new Exception("当前组织没找不到料号为:" + FunSV.uStr(line.ItemCode) + "的料品！");
                            }
                            dtoDataL.CompleteQty = FunSV.uDecimal(line.RcvQty);
                            if (Item.ManufactureUOM == Item.CostUOM)
                            {
                                dtoDataL.CompleteQtyByCostUOM = dtoDataL.CompleteQty; //入库数量(成本单位) 
                            }
                            if (Item.ManufactureUOM == Item.InventorySecondUOM)
                            {
                                dtoDataL.CompleteQtyByWhUOM = dtoDataL.CompleteQty;// 入库数量(库存单位)
                            }
                            dtoDataL.Item = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dtoDataL.Item.ID = Item.ID;
                            dtoDataL.Item.Code = Item.Code;
                            dtoDataL.Item.Name = Item.Name;
                            //ItemCode 料号
                            // 产出类型  
                            //ByProduct   副产品 2 
                            //CoProduct   联产品 1 
                            //MainProduct 主产品 0
                            dtoDataL.OutputType = FunSV.uInt(line.OutputType);
                            #endregion 料品

                            #region 批号   
                            LotMaster LotM = null;
                            if (Item.InventoryInfo.LotParam != null && wh.IsLot && !string.IsNullOrWhiteSpace(line.LotCode))
                            {
                                LotM = LotMaster.Finder.Find("ItemCode=@ItemCode and LotCode=@LotCode", new OqlParam(Item.Code), new OqlParam(line.LotCode));

                                if (LotM != null)
                                {
                                    dtoDataL.LotMaster = LotM.ID;
                                }
                                dtoDataL.LotNo = line.LotCode;
                            }
                            #endregion

                            //备注
                            //dtoDataL.Memo = FunSV.uStr(line.Memo);

                            #region 扩展字段
                            if (line.DescFlexFieldInfo != null)
                            {
                                dtoDataL.DescFlexField = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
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
                            #endregion 扩展字段

                            dto.CompleteList.Add(dtoDataL);
                            #endregion 生产订单

                            #region 联产品
                            UFIDA.U9.MO.MO.MOOutput Component = UFIDA.U9.MO.MO.MOOutput.Finder.Find("OutputType = 0 and Item.Code=@ItemCode and MO.ID=@MO",
                                new OqlParam(Item.Code), new OqlParam(srcDoc.ID));
                            if (Component != null)
                            {
                                foreach (UFIDA.U9.MO.MO.MOOutput moOutputs in srcDoc.MOOutputs)
                                {
                                    decimal ByQty = ((moOutputs.PlanOutputQty / Component.PlanOutputQty) * dtoDataL.CompleteQty);
                                    if (moOutputs.OutputType.Value != 0 && ByQty > 0)
                                    {
                                        #region 联产品入库
                                        UFIDA.U9.ISV.MO.WOInfoDTOData dtoDataLBy = new ISV.MO.WOInfoDTOData();
                                        //SrcDocNo 来源单据号
                                        //SrcDocLineNo 源单据行号 
                                        if (srcDoc != null)
                                        {
                                            dtoDataLBy.MOKey = new ISV.MO.WOKeyData();
                                            dtoDataLBy.MOKey.ID = srcDoc.ID;
                                            dtoDataLBy.MOKey.DocNo = srcDoc.DocNo;
                                            dtoDataLBy.CUD = -1;
                                        }
                                        else
                                        {
                                            throw new Exception("MO字段在U9中找不到生成订单");
                                        }
                                        dtoDataLBy.SysState = UFSoft.UBF.PL.Engine.ObjectState.Inserted;
                                        //行号  
                                        dtoDataLBy.LineNum = DocLineNo;
                                        DocLineNo = DocLineNo + 10;

                                        #region 料品  
                                        UFIDA.U9.CBO.SCM.Item.ItemMaster ByItem = UFIDA.U9.CBO.SCM.Item.ItemMaster.Finder.Find("Org=@Org and Code=@Code", new OqlParam(orgID), new OqlParam(FunSV.uStr(moOutputs.Item.Code)));
                                        if (ByItem == null)
                                        {
                                            throw new Exception("当前组织没找不到料号为:" + FunSV.uStr(moOutputs.Item.Code) + "的料品！");
                                        }
                                        //库存入库数量 
                                        dtoDataLBy.CompleteQty = ByQty;
                                        if (ByItem.ManufactureUOM == ByItem.CostUOM)
                                        {
                                            dtoDataLBy.CompleteQtyByCostUOM = ByQty; //入库数量(成本单位) 
                                        }
                                        if (ByItem.ManufactureUOM == ByItem.InventorySecondUOM)
                                        {
                                            dtoDataLBy.CompleteQtyByWhUOM = ByQty;// 入库数量(库存单位)
                                        }
                                        dtoDataLBy.Item = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                        dtoDataLBy.Item.ID = ByItem.ID;
                                        dtoDataLBy.Item.Code = ByItem.Code;
                                        dtoDataLBy.Item.Name = ByItem.Name;
                                        //ItemCode 料号
                                        // 产出类型  
                                        //ByProduct   副产品 2 
                                        //CoProduct   联产品 1 
                                        //MainProduct 主产品 0
                                        dtoDataLBy.OutputType = moOutputs.OutputType.Value != 1 ? 1 : 2;
                                        #endregion 料品

                                        #region 存储地点  
                                        if (ByItem.InventoryInfo.Warehouse == null)
                                        {
                                            throw new Exception("编号:" + org.Code + "组织料品编码为：" + FunSV.uStr(ByItem.Code) + "的找不到存储地点");
                                        }
                                        else
                                        {
                                            wh = ByItem.InventoryInfo.Warehouse;
                                            dtoDataLBy.Wh = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                            dtoDataLBy.Wh.ID = wh.ID;
                                            dtoDataLBy.Wh.Code = wh.Code;
                                            //库位编码
                                            if (!string.IsNullOrWhiteSpace(line.BinCode))
                                            {
                                                bin = QueryEntity.GetBin(wh, line.BinCode);
                                                dtoDataLBy.Bin = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                                dtoDataLBy.Bin.ID = bin.ID;
                                                dtoDataLBy.Bin.Code = bin.Code;
                                            }
                                        }
                                        //if (!string.IsNullOrWhiteSpace(line.StorageType))
                                        //{
                                        //    dtoDataLBy.StorageType = FunSV.uInt(line.StorageType);
                                        //}
                                        //else
                                        //{
                                        dtoDataLBy.StorageType = wh.StorageType.Value;
                                        //}
                                        #endregion 存储地点



                                        #region 批号    
                                        if (ByItem.InventoryInfo.LotParam != null && wh.IsLot && !string.IsNullOrWhiteSpace(line.LotCode))
                                        {
                                            LotM = LotMaster.Finder.Find("ItemCode=@ItemCode and LotCode=@LotCode", new OqlParam(ByItem.Code), new OqlParam(line.LotCode));

                                            if (LotM != null)
                                            {
                                                dtoDataLBy.LotMaster = LotM.ID;
                                            }
                                            dtoDataLBy.LotNo = line.LotCode;
                                        }
                                        #endregion

                                        //备注
                                        //dtoDataLBy.Memo = FunSV.uStr(line.Memo);

                                        #region 扩展字段
                                        if (line.DescFlexFieldInfo != null)
                                        {
                                            dtoDataLBy.DescFlexField = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                                            #region 公共扩展字段
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg1))
                                                dtoDataLBy.DescFlexField.PubDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg1);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg2))
                                                dtoDataLBy.DescFlexField.PubDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg2);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg3))
                                                dtoDataLBy.DescFlexField.PubDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg3);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg4))
                                                dtoDataLBy.DescFlexField.PubDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg4);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg5))
                                                dtoDataLBy.DescFlexField.PubDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg5);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg6))
                                                dtoDataLBy.DescFlexField.PubDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg6);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg7))
                                                dtoDataLBy.DescFlexField.PubDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg7);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg8))
                                                dtoDataLBy.DescFlexField.PubDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg8);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg9))
                                                dtoDataLBy.DescFlexField.PubDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg9);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg10))
                                                dtoDataLBy.DescFlexField.PubDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg10);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg11))
                                                dtoDataLBy.DescFlexField.PubDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg11);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg12))
                                                dtoDataLBy.DescFlexField.PubDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg12);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg13))
                                                dtoDataLBy.DescFlexField.PubDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg13);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg14))
                                                dtoDataLBy.DescFlexField.PubDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg14);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg15))
                                                dtoDataLBy.DescFlexField.PubDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg15);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg16))
                                                dtoDataLBy.DescFlexField.PubDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg16);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg17))
                                                dtoDataLBy.DescFlexField.PubDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg17);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg18))
                                                dtoDataLBy.DescFlexField.PubDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg18);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg19))
                                                dtoDataLBy.DescFlexField.PubDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg19);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg20))
                                                dtoDataLBy.DescFlexField.PubDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg20);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg21))
                                                dtoDataLBy.DescFlexField.PubDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg21);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg22))
                                                dtoDataLBy.DescFlexField.PubDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg22);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg23))
                                                dtoDataLBy.DescFlexField.PubDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg23);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg24))
                                                dtoDataLBy.DescFlexField.PubDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg24);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg25))
                                                dtoDataLBy.DescFlexField.PubDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg25);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg26))
                                                dtoDataLBy.DescFlexField.PubDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg26);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg27))
                                                dtoDataLBy.DescFlexField.PubDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg27);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg28))
                                                dtoDataLBy.DescFlexField.PubDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg28);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg29))
                                                dtoDataLBy.DescFlexField.PubDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg29);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg30))
                                                dtoDataLBy.DescFlexField.PubDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg30);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg31))
                                                dtoDataLBy.DescFlexField.PubDescSeg31 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg31);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg32))
                                                dtoDataLBy.DescFlexField.PubDescSeg32 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg32);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg33))
                                                dtoDataLBy.DescFlexField.PubDescSeg33 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg33);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg34))
                                                dtoDataLBy.DescFlexField.PubDescSeg34 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg34);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg35))
                                                dtoDataLBy.DescFlexField.PubDescSeg35 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg35);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg36))
                                                dtoDataLBy.DescFlexField.PubDescSeg36 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg36);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg37))
                                                dtoDataLBy.DescFlexField.PubDescSeg37 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg37);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg38))
                                                dtoDataLBy.DescFlexField.PubDescSeg38 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg38);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg39))
                                                dtoDataLBy.DescFlexField.PubDescSeg39 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg39);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg40))
                                                dtoDataLBy.DescFlexField.PubDescSeg40 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg40);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg41))
                                                dtoDataLBy.DescFlexField.PubDescSeg41 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg41);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg42))
                                                dtoDataLBy.DescFlexField.PubDescSeg42 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg42);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg43))
                                                dtoDataLBy.DescFlexField.PubDescSeg43 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg43);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg44))
                                                dtoDataLBy.DescFlexField.PubDescSeg44 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg44);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg45))
                                                dtoDataLBy.DescFlexField.PubDescSeg45 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg45);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg46))
                                                dtoDataLBy.DescFlexField.PubDescSeg46 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg46);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg47))
                                                dtoDataLBy.DescFlexField.PubDescSeg47 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg47);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg48))
                                                dtoDataLBy.DescFlexField.PubDescSeg48 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg48);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg49))
                                                dtoDataLBy.DescFlexField.PubDescSeg49 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg49);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg50))
                                                dtoDataLBy.DescFlexField.PubDescSeg50 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg50);
                                            #endregion 公共扩展字段

                                            #region 私有段
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg1))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg2))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg2);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg3))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg3);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg4))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg4);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg5))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg5);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg6))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg6);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg7))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg7);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg8))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg8);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg9))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg9);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg10))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg10);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg11))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg11);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg12))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg12);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg13))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg13);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg14))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg14);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg15))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg15);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg16))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg16);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg17))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg17);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg18))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg18);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg19))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg19);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg20))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg20);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg21))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg21);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg22))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg22);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg23))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg23);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg24))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg24);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg25))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg25);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg26))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg26);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg27))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg27);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg28))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg28);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg29))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg29);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg30))
                                                dtoDataLBy.DescFlexField.PrivateDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg30);
                                            #endregion 私有段
                                        }
                                        #endregion 扩展字段

                                        dto.CompleteList.Add(dtoDataLBy);
                                        #endregion 联产品入库 
                                    }
                                }
                            }
                            #endregion 联产品
                        }
                        dtoList.Add(dto);
                        #endregion 入库单单行数据

                        #region 调用创建服务 
                        using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.RequiresNew))
                        {
                            string docNo = "";


                            ISV.MO.Proxy.CreateRcvRptDocProxy proxy = new ISV.MO.Proxy.CreateRcvRptDocProxy();
                            proxy.CompleteDocInfoDTOList = dtoList;
                            proxy.Direction = 0;
                            //收发类型 入库	0 出库  1
                            if (!string.IsNullOrWhiteSpace(bpObj.Direction))
                            {
                                proxy.Direction = FunSV.uInt(bpObj.Direction);
                            }
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            List<ISV.MO.WOKeyData> listResult = proxy.Do(org.ID);
                            foreach (ISV.MO.WOKeyData data in listResult)
                            {
                                if (!string.IsNullOrWhiteSpace(data.ErrorInfo))
                                {
                                    scope.Rollback();
                                    throw new Exception(data.ErrorInfo);
                                }
                                if (!String.IsNullOrEmpty(data.DocNo))
                                {
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                    doc = RcvRptDoc.Finder.FindByID(data.ID);
                                    if (doc != null)
                                    {
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                        doc = RcvRptDoc.Finder.FindByID(data.ID);
                                        docNo = doc.DocNo;
                                        #region 批号
                                        foreach (RcvRptDocLine curDocLine in doc.RcvRptDocLines)
                                        {
                                            #region 批号参数
                                            if (!String.IsNullOrEmpty(curDocLine.RcvLotNo))
                                            {
                                                ItemMaster item = curDocLine.Item;
                                                LotMaster LotM = LotMaster.Finder.Find("ItemCode=@ItemCode and LotCode=@LotCode",
                                                    new OqlParam(curDocLine.Item.Code), new OqlParam(curDocLine.RcvLotNo));
                                                if (LotM != null)
                                                {
                                                    using (UFSoft.UBF.Business.ISession session = UFSoft.UBF.Business.Session.Open())
                                                    {
                                                        curDocLine.RcvLotMasterKey = new LotMaster.EntityKey(LotM.ID);
                                                        curDocLine.RcvLotNo = LotM.LotCode;
                                                        curDocLine.RcvLotMaster = LotM;
                                                        curDocLine.RcvValiddate = item.InventoryInfo.LotValidDate;
                                                        curDocLine.RcvLotDisableDate = LotM.InvalidTime;
                                                        curDocLine.RcvLotEffectivedate = LotM.EffectiveDatetime;
                                                        session.InList(curDocLine);

                                                        session.Commit();
                                                    }
                                                }
                                                else
                                                {
                                                    #region 批号

                                                    if (item.MasterOrg != null)
                                                    {
                                                        item = ItemMaster.Finder.Find("Code=@Code and Org.Code=@OrgCode", new OqlParam(item.Code), new OqlParam(item.MasterOrg.Code));
                                                    }
                                                    LotProduceTimeEnum lotProduceTime = item.InventoryInfo.LotParam.LotProduceTime;
                                                    Lot.Proxy.CreateLotOnlineSVProxy createLotOnlineSVProxy = new Lot.Proxy.CreateLotOnlineSVProxy();
                                                    LotRequestDTOData lotRequestDTOData = new LotRequestDTOData();
                                                    //lotRequestDTOData.Warehouse = ((curDocLine.WhKey == null) ? -1L : curDocLine.WhKey.ID);
                                                    lotRequestDTOData.Warehouse = -1L;
                                                    if (item.InventoryInfo.LotValidDate > 0)
                                                    {
                                                        lotRequestDTOData.ValidDays = item.InventoryInfo.LotValidDate;
                                                        lotRequestDTOData.EffectiveTime = FunSV.uDateTime(curDocLine.RcvRptDoc.BusinessDate);
                                                        lotRequestDTOData.InvalidTime = FunSV.uDateTime(curDocLine.RcvRptDoc.BusinessDate).AddDays(item.InventoryInfo.LotValidDate);
                                                    }
                                                    lotRequestDTOData.UsingOrg = doc.Org.ID;
                                                    lotRequestDTOData.DocType = new BusinessEntity.EntityKey();
                                                    lotRequestDTOData.DocType.ID = doc.RcvRptDocType.ID;
                                                    lotRequestDTOData.DocType.EntityType = "UFIDA.U9.Complete.RCVRpt.RcvRptDocType";
                                                    lotRequestDTOData.Document = new BusinessEntity.EntityKey();
                                                    lotRequestDTOData.Document.ID = doc.ID;
                                                    lotRequestDTOData.Document.EntityType = "UFIDA.U9.Complete.RCVRpt.RcvRptDoc";
                                                    lotRequestDTOData.DocNo = doc.DocNo;
                                                    lotRequestDTOData.DocLine = new BusinessEntity.EntityKey();
                                                    lotRequestDTOData.DocLine.ID = curDocLine.ID;
                                                    lotRequestDTOData.DocLine.EntityType = "UFIDA.U9.Complete.RCVRpt.RcvRptDocLine";
                                                    lotRequestDTOData.DocLineNo = curDocLine.LineNum.ToString();

                                                    lotRequestDTOData.Item = item.ID;
                                                    lotRequestDTOData.ItemCode = item.Code;
                                                    lotRequestDTOData.ItemOrg = item.OrgKey.ID;
                                                    lotRequestDTOData.QueryTime = curDocLine.RcvRptDoc.BusinessDate;
                                                    lotRequestDTOData.UsingOrg = item.OrgKey.ID;
                                                    if (!string.IsNullOrEmpty(curDocLine.RcvLotNo))
                                                    {
                                                        lotRequestDTOData.Lot = curDocLine.RcvLotNo;
                                                    }
                                                    if (curDocLine.RcvRptDoc.Direction == MO.Enums.CompleteRptDirectionEnum.WhRcv)
                                                    {
                                                        lotRequestDTOData.Status = 9;
                                                    }
                                                    else
                                                    {
                                                        lotRequestDTOData.Status = 13;
                                                    }
                                                    createLotOnlineSVProxy.LotRequestDTO = lotRequestDTOData;
                                                    createLotOnlineSVProxy.IsCreateLotMaster = true;
                                                    CBO.SCM.PropertyTypes.LotInfoData lotInfoData = createLotOnlineSVProxy.Do();
                                                    if (lotInfoData != null)
                                                    {
                                                        using (UFSoft.UBF.Business.ISession session = UFSoft.UBF.Business.Session.Open())
                                                        {
                                                            if (lotInfoData.LotMaster.EntityID > 0)
                                                            {
                                                                LotM = LotMaster.Finder.FindByID(lotInfoData.LotMaster.EntityID);
                                                                if (LotM != null)
                                                                {
                                                                    curDocLine.RcvLotMasterKey = new LotMaster.EntityKey(lotInfoData.LotMaster.EntityID);
                                                                    curDocLine.RcvLotNo = lotInfoData.LotCode;
                                                                    curDocLine.RcvLotMaster = LotM;
                                                                    curDocLine.RcvValiddate = LotM.ValidDate;
                                                                    curDocLine.RcvLotDisableDate = LotM.InvalidTime;
                                                                    curDocLine.RcvLotEffectivedate = LotM.EffectiveDatetime;
                                                                    session.InList(curDocLine);
                                                                }
                                                            }
                                                            session.Commit();
                                                        }
                                                    }
                                                    #endregion
                                                }
                                            }
                                            #endregion 批号参数
                                        }
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                        #endregion

                                        #region 入库时间
                                        using (UFSoft.UBF.Business.ISession session = UFSoft.UBF.Business.Session.Open())
                                        {
                                            //入库时间
                                            if (!string.IsNullOrWhiteSpace(bpObj.ActualRcvTime))
                                            {
                                                doc.ActualRcvTime = FunSV.uDateTime(bpObj.ActualRcvTime);

                                            }
                                            //入库人
                                            if (!string.IsNullOrWhiteSpace(bpObj.RcvPerson))
                                            {
                                                Operators op = QueryEntity.GetOperators(org, FunSV.uStr(bpObj.RcvPerson));
                                                doc.RcvPerson = op;
                                                doc.RcvDep = op.Dept;
                                            }
                                            else  //入库部门
                                                if (!string.IsNullOrWhiteSpace(bpObj.RcvDep))
                                            {
                                                Department Dept = QueryEntity.GetDepartment(org, FunSV.uStr(bpObj.RcvDep));
                                                doc.RcvDep = Dept;
                                            }
                                            //备注
                                            doc.Remark = FunSV.uStr(bpObj.Memo);
                                            session.Commit();
                                        }
                                        #endregion 入库时间

                                        result.Status = "1"; //1.成功 .0.失败
                                        result.Msg = "";
                                        result.DocNo = string.Format(doc.DocNo);
                                        result.ID = string.Format(FunSV.uStr(doc.ID));
                                        List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                                        foreach (Complete.RCVRpt.RcvRptDocLine lin in doc.RcvRptDocLines)
                                        {
                                            IDictionary<string, string> Lines = new Dictionary<string, string>();
                                            Lines.Add("DocNo", doc.DocNo);
                                            Lines.Add("DocLineNo", lin.LineNum.ToString());
                                            Lines.Add("Amount", lin.RcvQtyByWhUOM.ToString());
                                            Lines.Add("outBizCode", lin.DescFlexField.PrivateDescSeg4);
                                            Lines.Add("ItemCode", lin.Item != null ? lin.Item.Code : "");
                                            Lines.Add("OutputType", lin.OutputType.Value.ToString());
                                            RetList.Add(Lines);
                                        }
                                        #region 提交操作
                                        if (FunSV.uInt(bpObj.Status) > 0 && doc.DocState.Value <= 0)
                                        {
                                            UFIDA.U9.Complete.RcvRptBP.Proxy.ApproveRcvRptProxy Proxy5 = new Complete.RcvRptBP.Proxy.ApproveRcvRptProxy();
                                            Proxy5.RcvRptDocKey = doc.ID;
                                            Proxy5.CurruntSysVersion = doc.SysVersion;
                                            Proxy5.IsAutoApproved = false;
                                            Proxy5.IsSubmit = true;
                                            RcvRptInfoDTOData listResult2 = Proxy5.Do();

                                            if (listResult2 != null && !String.IsNullOrEmpty(listResult2.ErrMessage))
                                            {
                                                scope.Rollback();
                                                throw new Exception(listResult2.ErrMessage);
                                            }
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                            doc = RcvRptDoc.Finder.FindByID(data.ID);
                                        }
                                        #endregion

                                        #region 审核
                                        if (FunSV.uInt(bpObj.Status) > 1 && doc.DocState.Value == 1)
                                        {
                                            ISV.MO.WOKeyData dataR = new ISV.MO.WOKeyData();
                                            dataR.ErrorInfo = "";
                                            dataR.ID = doc.ID;
                                            dataR.DocNo = doc.DocNo;
                                            dataR.OrgID = doc.Org.ID;
                                            dataR.SysState = doc.SysState;
                                            OperationRcvRptDocProxy proxy2 = new OperationRcvRptDocProxy();
                                            proxy2.WOKeyList = new List<ISV.MO.WOKeyData>();
                                            proxy2.WOKeyList.Add(dataR);
                                            List<ISV.MO.WOKeyData> listResult2 = proxy2.Do(doc.Org.ID);

                                            if (listResult2 != null && listResult2.Count > 0 && !String.IsNullOrEmpty(listResult2[0].ErrorInfo))
                                            {
                                                scope.Rollback();
                                                throw new Exception(listResult2[0].ErrorInfo);
                                            }
                                        }
                                        #endregion

                                        scope.Commit();

                                        result.Data = JsonConvert.SerializeObject(RetList);
                                    }
                                    else
                                    {
                                        scope.Rollback();
                                        throw new Exception("创建失败没有找到返回单号:" + data.DocNo + "!");
                                    }
                                }
                                else
                                {
                                    scope.Rollback();
                                    throw new Exception("创建失败没有返回单号!");
                                }
                            }

                            scope.Commit();
                        }
                        #endregion

                    }
                    else
                    {
                        result.Status = "1"; //1.成功 .0.失败
                        result.Msg = "";
                        result.DocNo = string.Format(doc.DocNo);
                        result.ID = string.Format(FunSV.uStr(doc.ID));
                        List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                        foreach (Complete.RCVRpt.RcvRptDocLine lin in doc.RcvRptDocLines)
                        {
                            IDictionary<string, string> Lines = new Dictionary<string, string>();
                            Lines.Add("DocNo", doc.DocNo);
                            Lines.Add("DocLineNo", lin.LineNum.ToString());
                            Lines.Add("Amount", lin.RcvQtyByWhUOM.ToString());
                            Lines.Add("outBizCode", lin.DescFlexField.PrivateDescSeg4);
                            Lines.Add("ItemCode", lin.Item != null ? lin.Item.Code : "");
                            Lines.Add("OutputType", lin.OutputType.Value.ToString());
                            RetList.Add(Lines);
                        }
                    }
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
            #endregion 创建入库单服务

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            string sec = "\r\n【耗时】:" + ts.TotalSeconds.ToString() + "秒";
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + sec, this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            Tools.WriteLogs("接收日志\\入库单", timeB, "创建入库单", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));
            //Tools.InsertU9Log(orgCode, "", "创建收货单", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace+sec, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return result;
        }
    }

    #endregion


}