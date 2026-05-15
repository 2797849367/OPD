namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Base.Organization;
    using CBO.HR.Operator;
    using CBO.Pub.Controller;
    using CBO.SCM;
    using CBO.SCM.Bin;
    using CBO.SCM.Item;
    using InvDoc.TransferIn;
    using ISV.TransferInISV;
    using Lot;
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
    /// CreateTransferIn partial 
    /// </summary>	
    public partial class CreateTransferIn
    {
        internal BaseStrategy Select()
        {
            return new CreateTransferInImpementStrategy();
        }
    }

    #region  implement strategy	
    /// <summary>
    /// Impement Implement
    /// 
    /// </summary>	
    internal partial class CreateTransferInImpementStrategy : BaseStrategy
    {
        public CreateTransferInImpementStrategy() { }

        public override object Do(object obj)
        {
            CreateTransferIn bpObj = (CreateTransferIn)obj;

            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            result.Status = "";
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
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[新增调入单],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());
            #region 新增调入单

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<CreateTransferIn>(bpObj);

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
                        chkFields = FunSV.ForeachClassProperties<TransferInLineMDOTData>(bpObj.Lines[0]);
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

                    #region 唯一性校验
                    string StrCheck = string.Empty;
                    foreach (TransferInLineMDOTData rcv in bpObj.Lines)
                    {
                        if (rcv.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(rcv.DescFlexFieldInfo.U9PrivateDescSeg1))
                        {
                            TransInLine rcvL = TransInLine.Finder.Find("DescFlexSegments.PrivateDescSeg1=@PrivateDescSeg1", new OqlParam(rcv.DescFlexFieldInfo.U9PrivateDescSeg1));
                            if (rcvL != null)
                            {
                                StrCheck = StrCheck + "OMS明细ID:【" + rcv.DescFlexFieldInfo.U9PrivateDescSeg1
                              + "】 与单号:【" + FunSV.uStr(rcvL.TransferIn.DocNo) + "】行号:" + FunSV.uStr(rcvL.DocLineNo) + "的调入单行私有段1（OMS明细ID）重复！";
                            }
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(StrCheck))
                    {
                        throw new Exception(StrCheck);
                    }
                    #endregion 唯一性校验

                    #region 检查单据


                    TransferIn doc = null;
                    if (!string.IsNullOrWhiteSpace(bpObj.DocNo))
                    {
                        doc = TransferIn.Finder.Find
                            ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(bpObj.DocNo));
                    }
                    else if (bpObj.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1))
                    {
                        doc = TransferIn.Finder.Find
                            ("Org.ID=@Org and DescFlexField.PrivateDescSeg1=@DocNo", new OqlParam(org.ID), new OqlParam(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1));
                        #region 组合返回数据 
                        #endregion 组合返回数据
                    }
                    else
                    {
                        throw new Exception("调入单私有段1（来源单ID）不能为空！");
                    }
                    #endregion 检查单据
                    if (doc == null)
                    {
                        #region 创建调入单头

                        List<UFIDA.U9.ISV.TransferInISV.IC_TransferInDTOData> dtoList = new List<UFIDA.U9.ISV.TransferInISV.IC_TransferInDTOData>();

                        UFIDA.U9.ISV.TransferInISV.IC_TransferInDTOData dto = new UFIDA.U9.ISV.TransferInISV.IC_TransferInDTOData();
                        //单据类型 
                        dto.TransInDocType = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                        dto.TransInDocType.ID = QueryEntity.GetTransInDocType(org, FunSV.uStr(bpObj.DocTypeCode)).ID;
                        dto.TransInDocType.Code = FunSV.uStr(bpObj.DocTypeCode);
                        //单号
                        if (!string.IsNullOrWhiteSpace(bpObj.DocNo))
                        {
                            dto.DocNo = FunSV.uStr(bpObj.DocNo);
                        }
                        //调拨方向
                        dto.TransferDirection = FunSV.uInt(bpObj.TransferDirection);
                        //单据日期
                        dto.BusinessDate = FunSV.uDateTime(bpObj.BusinessDate);
                        //组织编码
                        dto.Org = new UFIDA.U9.CBO.Pub.Controller.CommonArchiveDataDTOData();
                        dto.Org.ID = org.ID;
                        dto.Org.Code = org.Code;
                        //备注
                        dto.Memo = FunSV.uStr(bpObj.Memo);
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
                        #endregion 创建调入单头

                        #region 创建调入单行

                        dto.TransInLines = new List<ISV.TransferInISV.IC_TransInLineDTOData>();
                        int DocLineNo = 10;
                        foreach (TransferInLineMDOTData line in bpObj.Lines)
                        {
                            ISV.TransferInISV.IC_TransInLineDTOData dtoDataL = new ISV.TransferInISV.IC_TransInLineDTOData();

                            //SrcDocNo 来源单据号
                            //SrcDocLineNo 源单据行号  
                            //来源类别  	调出单	1
                            if (FunSV.uInt(bpObj.SrcDocType) == 1)
                            {
                                #region 来源调出单
                                InvDoc.TransferOut.TransOutLine poL = InvDoc.TransferOut.TransOutLine.Finder.Find("TransferOut.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(line.SrcDocNo)), new OqlParam(FunSV.uInt(line.SrcDocLineNo)));
                                if (poL == null)
                                {
                                    throw new Exception("当前组织没找不到单号为:" + FunSV.uStr(line.SrcDocNo) + ",行为:" + FunSV.uInt(line.SrcDocLineNo) + "的调出单行！");
                                }
                                else
                                {
                                    dto.TransferType = 1;
                                    dtoDataL.SrcID = FunSV.uStr(poL.TransferOut.ID);

                                }
                                #endregion 来源调出单
                            }
                            else
                            {
                            }
                            if (string.IsNullOrWhiteSpace(line.DocLineNo))
                            {
                                line.DocLineNo = DocLineNo.ToString();
                                DocLineNo += 10;
                            }
                            //行号
                            dtoDataL.DocLineNo = FunSV.uInt(line.DocLineNo);

                            //料品信息 
                            ItemMaster item1 = QueryEntity.GetItemMaster(org, FunSV.uStr(line.ItemCode));
                            CBO.SCM.Item.ItemInfoData itemInfo = new CBO.SCM.Item.ItemInfoData();
                            itemInfo.ItemID = item1.ID;
                            itemInfo.ItemCode = item1.Code;
                            itemInfo.ItemName = item1.Name;
                            itemInfo.ItemVersion = item1.Version;
                            itemInfo.ItemGrade = -1;  //等级
                            itemInfo.ItemPotency = -1;  //成分
                            dtoDataL.ItemInfo = itemInfo;
                            //库存数量
                            dtoDataL.StoreUOMQty = FunSV.uDecimal(line.StoreUOMQty);
                            //单价
                            if (!string.IsNullOrWhiteSpace(line.CostPrice))
                                dtoDataL.CostPrice = FunSV.uDecimal(line.CostPrice);
                            //成本
                            if (!string.IsNullOrWhiteSpace(line.CostMny))
                                dtoDataL.CostMoney = FunSV.uDecimal(line.CostMny);
                            //零成本 
                            if (!string.IsNullOrWhiteSpace(line.IsZeroCost))
                            {
                                dtoDataL.ZeroCost = line.IsZeroCost.Equals("1") ? true : false;
                            }
                            else
                            {
                                dtoDataL.ZeroCost = false;
                            }
                            dtoDataL.TransInOwnerOrg = new CommonArchiveDataDTOData();
                            dtoDataL.TransInOwnerOrg.ID = org.ID;
                            dtoDataL.TransInOwnerOrg.Code = org.Code;
                            //调出组织
                            Organization OutOrg = org;
                            if (!string.IsNullOrWhiteSpace(line.TransOutOrg))
                            {
                                OutOrg = Organization.FindByCode(FunSV.uStr(line.TransOutOrg));
                                if (OutOrg == null)
                                {
                                    throw new Exception("没有编码为:" + line.TransOutOrg + "的调出组织!");
                                }
                            }

                            //调入地点
                            UFIDA.U9.CBO.SCM.Warehouse.Warehouse whIn = null;
                            //调出地点
                            UFIDA.U9.CBO.SCM.Warehouse.Warehouse whOut = null;
                            whIn = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(org, FunSV.uStr(line.TransInWhCode));
                            if (whIn == null)
                            {
                                throw new Exception("编号:" + org.Code + "组织找不到编码为：" + FunSV.uStr(line.TransInWhCode) + "的调入存储地点");
                            }
                            whOut = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(OutOrg, FunSV.uStr(line.TransOutWhCode));
                            if (whOut == null)
                            {
                                throw new Exception("编号:" + OutOrg.Code + "组织找不到编码为：" + FunSV.uStr(line.TransOutWhCode) + "的调出存储地点");
                            }
                            if (whOut == whIn)
                            {
                                throw new Exception("编号:" + org.Code + "组织调出存储地点编码：" + FunSV.uStr(line.TransInWhCode) + "与调入存储地点编码：" + FunSV.uStr(line.TransOutWhCode) + "不能相同!");
                            }

                            //LotCode 批号
                            LotMaster LotM = null;
                            if (item1.InventoryInfo.LotParam != null && whIn.IsLot && !string.IsNullOrWhiteSpace(line.LotCode))
                            {
                                LotM = QueryEntity.GetLotMaster(dtoDataL.ItemInfo.ItemCode, line.LotCode);
                                dtoDataL.LotInfo = new CBO.SCM.PropertyTypes.LotInfoData();
                                dtoDataL.LotInfo.LotMaster = new Base.PropertyTypes.BizEntityKeyData();
                                dtoDataL.LotInfo.LotMaster.EntityID = LotM.ID;
                                dtoDataL.LotInfo.LotCode = line.LotCode;
                                //dtoDataL.LotInfo.Wh = whIn.ID;
                                dtoDataL.LotInfo.LotValidDate = LotM.ValidDate;
                                dtoDataL.LotInfo.DisabledDatetime = LotM.InvalidTime;
                            }
                            //调入地点
                            dtoDataL.TransInWh = new CommonArchiveDataDTOData();
                            dtoDataL.TransInWh.ID = whIn.ID;
                            dtoDataL.TransInWh.Code = whIn.Code;
                            dtoDataL.TransInWh.Name = whIn.Name;
                            dtoDataL.StorageType = whIn.StorageType.Value;
                            //调入库位编码
                            if (!string.IsNullOrWhiteSpace(line.TransInBinCode))
                            {
                                Bin bin = QueryEntity.GetBin(whIn, line.TransInBinCode);
                                dtoDataL.TransInBins = new List<ISV.TransferInISV.IC_TransInBinDTOData>();
                                ISV.TransferInISV.IC_TransInBinDTOData Locat = new ISV.TransferInISV.IC_TransInBinDTOData();
                                Locat.BinLineNo = 10;
                                Locat.BinInfo = new CBO.SCM.Bin.BinInfoData();
                                Locat.BinInfo.Bin = bin.ID;
                                Locat.BinInfo.Code = bin.Code;
                                Locat.BinInfo.Name = bin.Name;
                                Locat.StoreUOMQty = FunSV.uDecimal(line.StoreUOMQty);     //数量
                                dtoDataL.TransInBins.Add(Locat);
                            }
                            //库管员	 
                            if (!string.IsNullOrWhiteSpace(line.WhManCode))
                            {
                                Operators op = QueryEntity.GetOperators(org, FunSV.uStr(line.WhManCode));
                                dtoDataL.TransInWhMan = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                dtoDataL.TransInWhMan.ID = op.ID;
                                dtoDataL.TransInWhMan.Code = op.Code;
                            }

                            #region 调出库行信息
                            UFIDA.U9.ISV.TransferInISV.IC_TransInSubLineDTOData InSubLine = new UFIDA.U9.ISV.TransferInISV.IC_TransInSubLineDTOData();

                            InSubLine.DocLineNo = 10;
                            InSubLine.StoreUOMQty = FunSV.uDecimal(line.StoreUOMQty);
                            InSubLine.StorageType = whOut.StorageType.Value;//存储类型
                            InSubLine.CostUOMQty = FunSV.uDecimal(line.StoreUOMQty);
                            InSubLine.CostPrice = FunSV.uDecimal(line.CostPrice);//单价
                            InSubLine.CostMoney = FunSV.uDecimal(line.CostMny);//成本
                            InSubLine.TransOutOrg = new CommonArchiveDataDTOData();
                            InSubLine.TransOutOrg.ID = OutOrg.ID;
                            InSubLine.TransOutOrg.Code = OutOrg.Code;
                            InSubLine.TransOutOwnerOrg = new CommonArchiveDataDTOData();
                            InSubLine.TransOutOwnerOrg.ID = OutOrg.ID;
                            InSubLine.TransOutOwnerOrg.Code = OutOrg.Code;
                            if (item1.InventoryInfo.LotParam != null && whOut.IsLot && !string.IsNullOrWhiteSpace(line.LotCode))
                            {
                                LotM = QueryEntity.GetLotMaster(dtoDataL.ItemInfo.ItemCode, line.LotCode);
                                InSubLine.LotInfo = new CBO.SCM.PropertyTypes.LotInfoData();
                                InSubLine.LotInfo.LotMaster = new Base.PropertyTypes.BizEntityKeyData();
                                InSubLine.LotInfo.LotMaster.EntityID = LotM.ID;
                                InSubLine.LotInfo.LotCode = line.LotCode;
                                //InSubLine.LotInfo.Wh = whIn.ID; 
                                InSubLine.LotInfo.LotValidDate = LotM.ValidDate;
                                InSubLine.LotInfo.DisabledDatetime = LotM.InvalidTime;
                            }
                            //调出地点
                            InSubLine.TransOutWh = new CommonArchiveDataDTOData();
                            InSubLine.TransOutWh.ID = whOut.ID;
                            InSubLine.TransOutWh.Code = whOut.Code;
                            InSubLine.TransOutWh.Name = whOut.Name;
                            InSubLine.StorageType = whOut.StorageType.Value;

                            //调出库位编码  
                            if (!string.IsNullOrWhiteSpace(line.TransOutBinCode))
                            {
                                Bin bin = QueryEntity.GetBin(whOut, line.TransOutBinCode);
                                dtoDataL.TransInBins = new List<ISV.TransferInISV.IC_TransInBinDTOData>();
                                ISV.TransferInISV.IC_TransInBinDTOData Locat = new ISV.TransferInISV.IC_TransInBinDTOData();
                                Locat.BinLineNo = 10;
                                Locat.BinInfo = new CBO.SCM.Bin.BinInfoData();
                                Locat.BinInfo.Bin = bin.ID;
                                Locat.BinInfo.Code = bin.Code;
                                Locat.BinInfo.Name = bin.Name;
                                Locat.StoreUOMQty = FunSV.uDecimal(line.StoreUOMQty);     //数量
                                InSubLine.TransInBins.Add(Locat);
                            }
                            dtoDataL.TransInSubLines.Add(InSubLine);
                            #endregion
                            //备注
                            dtoDataL.Memo = FunSV.uStr(line.Memo);

                            #region 扩展字段
                            if (line.DescFlexFieldInfo != null)
                            {
                                dtoDataL.DescFlexSegments = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                                #region 公共扩展字段
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg1))
                                    dtoDataL.DescFlexSegments.PubDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg1);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg2))
                                    dtoDataL.DescFlexSegments.PubDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg2);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg3))
                                    dtoDataL.DescFlexSegments.PubDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg3);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg4))
                                    dtoDataL.DescFlexSegments.PubDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg4);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg5))
                                    dtoDataL.DescFlexSegments.PubDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg5);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg6))
                                    dtoDataL.DescFlexSegments.PubDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg6);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg7))
                                    dtoDataL.DescFlexSegments.PubDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg7);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg8))
                                    dtoDataL.DescFlexSegments.PubDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg8);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg9))
                                    dtoDataL.DescFlexSegments.PubDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg9);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg10))
                                    dtoDataL.DescFlexSegments.PubDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg10);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg11))
                                    dtoDataL.DescFlexSegments.PubDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg11);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg12))
                                    dtoDataL.DescFlexSegments.PubDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg12);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg13))
                                    dtoDataL.DescFlexSegments.PubDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg13);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg14))
                                    dtoDataL.DescFlexSegments.PubDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg14);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg15))
                                    dtoDataL.DescFlexSegments.PubDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg15);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg16))
                                    dtoDataL.DescFlexSegments.PubDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg16);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg17))
                                    dtoDataL.DescFlexSegments.PubDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg17);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg18))
                                    dtoDataL.DescFlexSegments.PubDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg18);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg19))
                                    dtoDataL.DescFlexSegments.PubDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg19);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg20))
                                    dtoDataL.DescFlexSegments.PubDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg20);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg21))
                                    dtoDataL.DescFlexSegments.PubDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg21);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg22))
                                    dtoDataL.DescFlexSegments.PubDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg22);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg23))
                                    dtoDataL.DescFlexSegments.PubDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg23);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg24))
                                    dtoDataL.DescFlexSegments.PubDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg24);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg25))
                                    dtoDataL.DescFlexSegments.PubDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg25);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg26))
                                    dtoDataL.DescFlexSegments.PubDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg26);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg27))
                                    dtoDataL.DescFlexSegments.PubDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg27);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg28))
                                    dtoDataL.DescFlexSegments.PubDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg28);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg29))
                                    dtoDataL.DescFlexSegments.PubDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg29);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg30))
                                    dtoDataL.DescFlexSegments.PubDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg30);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg31))
                                    dtoDataL.DescFlexSegments.PubDescSeg31 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg31);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg32))
                                    dtoDataL.DescFlexSegments.PubDescSeg32 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg32);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg33))
                                    dtoDataL.DescFlexSegments.PubDescSeg33 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg33);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg34))
                                    dtoDataL.DescFlexSegments.PubDescSeg34 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg34);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg35))
                                    dtoDataL.DescFlexSegments.PubDescSeg35 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg35);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg36))
                                    dtoDataL.DescFlexSegments.PubDescSeg36 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg36);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg37))
                                    dtoDataL.DescFlexSegments.PubDescSeg37 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg37);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg38))
                                    dtoDataL.DescFlexSegments.PubDescSeg38 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg38);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg39))
                                    dtoDataL.DescFlexSegments.PubDescSeg39 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg39);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg40))
                                    dtoDataL.DescFlexSegments.PubDescSeg40 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg40);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg41))
                                    dtoDataL.DescFlexSegments.PubDescSeg41 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg41);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg42))
                                    dtoDataL.DescFlexSegments.PubDescSeg42 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg42);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg43))
                                    dtoDataL.DescFlexSegments.PubDescSeg43 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg43);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg44))
                                    dtoDataL.DescFlexSegments.PubDescSeg44 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg44);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg45))
                                    dtoDataL.DescFlexSegments.PubDescSeg45 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg45);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg46))
                                    dtoDataL.DescFlexSegments.PubDescSeg46 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg46);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg47))
                                    dtoDataL.DescFlexSegments.PubDescSeg47 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg47);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg48))
                                    dtoDataL.DescFlexSegments.PubDescSeg48 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg48);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg49))
                                    dtoDataL.DescFlexSegments.PubDescSeg49 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg49);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg50))
                                    dtoDataL.DescFlexSegments.PubDescSeg50 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg50);
                                #endregion 公共扩展字段

                                #region 私有段
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg1))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg2))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg2);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg3))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg3);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg4))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg4);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg5))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg5);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg6))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg6);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg7))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg7);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg8))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg8);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg9))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg9);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg10))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg10);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg11))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg11);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg12))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg12);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg13))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg13);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg14))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg14);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg15))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg15);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg16))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg16);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg17))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg17);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg18))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg18);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg19))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg19);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg20))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg20);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg21))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg21);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg22))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg22);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg23))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg23);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg24))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg24);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg25))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg25);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg26))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg26);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg27))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg27);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg28))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg28);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg29))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg29);
                                if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg30))
                                    dtoDataL.DescFlexSegments.PrivateDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg30);
                                #endregion 私有段
                            }
                            #endregion 扩展字段

                            dto.TransInLines.Add(dtoDataL);
                        }
                        dtoList.Add(dto);
                        #endregion 创建调入单行

                        #region 调用创建调入单的服务
                        using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                        {
                            UFIDA.U9.ISV.TransferInISV.Proxy.CommonCreateTransferInSVProxy proxy = new UFIDA.U9.ISV.TransferInISV.Proxy.CommonCreateTransferInSVProxy();
                            proxy.TransferInDTOList = dtoList;
                            proxy.TargetOrgCode = org.Code;
                            proxy.TargetOrgName = org.Name;
                            List<CommonArchiveDataDTOData> retDataC = proxy.Do();

                            foreach (CommonArchiveDataDTOData T in retDataC)
                            {
                                doc = TransferIn.Finder.FindByID(FunSV.uLong(T.ID));
                                if (doc == null)
                                {
                                    throw new Exception("单号" + T.Code + "生成失败，无法捕捉异常信息,请重试");
                                }
                                foreach (TransferInLineMDOTData line in bpObj.Lines)
                                {
                                    TransInLine InLine = TransInLine.Finder.Find("TransferIn.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(doc.DocNo)), new OqlParam(FunSV.uStr(line.DocLineNo)));
                                    if (InLine == null)
                                    {
                                        if (line.DescFlexFieldInfo != null)
                                        {
                                            InLine = TransInLine.Finder.Find("TransferIn.DocNo=@DocNo and DescFlexSegments.PrivateDescSeg2=@DocLineNo", new OqlParam(FunSV.uStr(doc.DocNo)), new OqlParam(FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg2)));
                                        }
                                    }

                                    if (InLine != null)
                                    {
                                        //SrcDocNo 来源单据号
                                        //SrcDocLineNo 源单据行号  
                                        //来源类别  	调出单	1
                                        if (FunSV.uInt(bpObj.SrcDocType) == 1)
                                        {
                                            #region 来源调出单          
                                            using (UFSoft.UBF.Business.ISession session = Session.Open())
                                            {
                                                InLine.TransferIn.CurrAction = UFIDA.U9.InvDoc.TransferIn.TransferInActionEnum.UIUpdate;
                                                InLine.TransferIn.TransferInType = UFIDA.U9.CBO.SCM.Enums.TransferInType.TwoStepTransIn;
                                                InLine.TransferIn.SrcDocType = UFIDA.U9.InvDoc.TransferIn.SrcDocTypeEnum.TransferOut;
                                                InvDoc.TransferOut.TransOutLine poL = InvDoc.TransferOut.TransOutLine.Finder.Find("TransferOut.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(line.SrcDocNo)), new OqlParam(FunSV.uInt(line.SrcDocLineNo)));
                                                if (poL == null)
                                                {
                                                    throw new Exception("当前组织没找不到单号为:" + FunSV.uStr(line.SrcDocNo) + ",行为:" + FunSV.uInt(line.SrcDocLineNo) + "的调出单行！");
                                                }
                                                else
                                                {
                                                    InLine.SrcID = FunSV.uStr(poL.TransferOut.ID);
                                                }
                                                InLine.SrcDocInfo = new CBO.SCM.PropertyTypes.SrcDocInfo();
                                                InLine.SrcDocInfo.SrcDoc = new Base.PropertyTypes.BizEntityKey();
                                                InLine.SrcDocInfo.SrcDoc.EntityID = poL.TransferOut.ID;
                                                InLine.SrcDocInfo.SrcDoc.EntityType = "UFIDA.U9.InvDoc.TransferOut.TransferOut";
                                                InLine.SrcDocInfo.SrcDocOrg = poL.TransferOut.Org;
                                                InLine.SrcDocInfo.SrcDocBusiType = UFIDA.U9.Base.Doc.BusinessTypeEnum.INV_INVDoc;
                                                InLine.SrcDocInfo.SrcDocTransType = new Base.PropertyTypes.BizEntityKey();
                                                InLine.SrcDocInfo.SrcDocTransType.EntityID = poL.TransferOut.TransOutDocType.ID;
                                                InLine.SrcDocInfo.SrcDocTransType.EntityType = "UFIDA.U9.InvDoc.TransferOut.TransOutDocType";
                                                InLine.SrcDocInfo.SrcDocNo = poL.TransferOut.DocNo;
                                                InLine.SrcDocInfo.SrcDocDate = poL.TransferOut.BusinessDate;
                                                InLine.SrcDocInfo.SrcDocVer = poL.TransferOut.Version;
                                                InLine.SrcDocInfo.SrcDocLine = new Base.PropertyTypes.BizEntityKey();
                                                InLine.SrcDocInfo.SrcDocLine.EntityID = poL.ID;
                                                InLine.SrcDocInfo.SrcDocLine.EntityType = "UFIDA.U9.InvDoc.TransferOut.TransOutLine";
                                                InLine.SrcDocInfo.SrcDocLineNo = poL.DocLineNo;
                                                InLine.SrcDocInfo.SrcDocSubLine = new Base.PropertyTypes.BizEntityKey();
                                                InLine.SrcDocInfo.SrcDocSubLine.EntityID = poL.TransOutSubLines[0].ID;
                                                InLine.SrcDocInfo.SrcDocSubLine.EntityType = "UFIDA.U9.InvDoc.TransferOut.TransOutSubLine";
                                                InLine.SrcDocInfo.SrcDocSubLineNo = poL.TransOutSubLines[0].DocLineNo;
                                                InLine.SrcDocInfo.SrcDocSubLineNoStr = "";
                                                InLine.SrcDocLineSysVer = poL.SysVersion;
                                                //InLine.SrcSubUOM = poL.StoreSubUOM;
                                                //InLine.SrcUToBURate = poL.CUTOCBURate;  
                                                foreach (TransInSubLine subLine in InLine.TransInSubLines)
                                                {
                                                    subLine.TransOutOwnerOrg = poL.TransferOut.Org;
                                                    subLine.TransOutOrg = poL.TransferOut.Org;
                                                    if (poL.TransferOut.Org != subLine.Org)
                                                    {
                                                        subLine.IsOutRelatedOrg = true;
                                                        subLine.IsRelatedOrg = true;
                                                        subLine.SettlementOrg = subLine.Org;
                                                    }

                                                    subLine.SrcDocInfo = new CBO.SCM.PropertyTypes.SrcDocInfo();
                                                    subLine.SrcDocInfo.SrcDoc = new Base.PropertyTypes.BizEntityKey();
                                                    subLine.SrcDocInfo.SrcDoc.EntityID = poL.TransferOut.ID;
                                                    subLine.SrcDocInfo.SrcDoc.EntityType = "UFIDA.U9.InvDoc.TransferOut.TransferOut";
                                                    subLine.SrcDocInfo.SrcDocOrg = poL.TransferOut.Org;
                                                    subLine.SrcDocInfo.SrcDocBusiType = UFIDA.U9.Base.Doc.BusinessTypeEnum.INV_INVDoc;
                                                    subLine.SrcDocInfo.SrcDocTransType = new Base.PropertyTypes.BizEntityKey();
                                                    subLine.SrcDocInfo.SrcDocTransType.EntityID = poL.TransferOut.TransOutDocType.ID;
                                                    subLine.SrcDocInfo.SrcDocTransType.EntityType = "UFIDA.U9.InvDoc.TransferOut.TransOutDocType";
                                                    subLine.SrcDocInfo.SrcDocNo = poL.TransferOut.DocNo;
                                                    subLine.SrcDocInfo.SrcDocDate = poL.TransferOut.BusinessDate;
                                                    subLine.SrcDocInfo.SrcDocVer = poL.TransferOut.Version;
                                                    subLine.SrcDocInfo.SrcDocLine = new Base.PropertyTypes.BizEntityKey();
                                                    subLine.SrcDocInfo.SrcDocLine.EntityID = poL.ID;
                                                    subLine.SrcDocInfo.SrcDocLine.EntityType = "UFIDA.U9.InvDoc.TransferOut.TransOutLine";
                                                    subLine.SrcDocInfo.SrcDocLineNo = poL.DocLineNo;
                                                    subLine.SrcDocInfo.SrcDocSubLine = new Base.PropertyTypes.BizEntityKey();
                                                    subLine.SrcDocInfo.SrcDocSubLine.EntityID = poL.TransOutSubLines[0].ID;
                                                    subLine.SrcDocInfo.SrcDocSubLine.EntityType = "UFIDA.U9.InvDoc.TransferOut.TransOutSubLine";
                                                    subLine.SrcDocInfo.SrcDocSubLineNo = poL.TransOutSubLines[0].DocLineNo;
                                                    subLine.SrcDocInfo.SrcDocSubLineNoStr = "";
                                                    subLine.SrcPrice = poL.CostPrice;
                                                    session.InList(subLine);
                                                }
                                                session.InList(InLine);
                                                session.Commit();
                                            }
                                            #endregion 来源调出单
                                        }
                                    }
                                }
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                result.Status = "1"; //1.成功 .0.失败
                                result.Msg = "";
                                result.DocNo = string.Format(doc.DocNo);
                                result.ID = string.Format(FunSV.uStr(doc.ID));
                                List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                                foreach (TransInLine lin in doc.TransInLines)
                                {
                                    IDictionary<string, string> Lines = new Dictionary<string, string>();
                                    Lines.Add("DocNo", lin.TransferIn.DocNo);
                                    Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                                    Lines.Add("Amount", lin.StoreUOMQty.ToString());
                                    Lines.Add("outBizCode", lin.DescFlexSegments.PrivateDescSeg1);
                                    Lines.Add("ItemCode", lin.ItemInfo.ItemCode);
                                    RetList.Add(Lines);
                                }
                                result.Data = JsonConvert.SerializeObject(RetList);
                                ApproveDoc.ApproveTransferIn(doc, FunSV.uInt(bpObj.Status));
                            }
                            scope.Commit();
                        }
                        #endregion
                    }
                    else
                    {
                        #region 调用修改调入单行 
                        using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                        {
                            #region 修改单头 
                            using (ISession session = Session.Open())
                            {
                                if (!string.IsNullOrWhiteSpace(bpObj.BusinessDate) && FunSV.uDateTime(bpObj.BusinessDate) != doc.BusinessDate)
                                {
                                    doc.BusinessDate = FunSV.uDateTime(bpObj.BusinessDate);
                                    UFIDA.U9.Base.SOB.SOBAccountingPeriod SOBAcc = UFIDA.U9.Base.SOB.SOBAccountingPeriod.Finder.Find(
                                        "DisplayName=@DisplayName and SetofBooks.ID=@SetofBookID",
                                        new OqlParam(doc.BusinessDate.ToString("yyyy-MM")), new OqlParam(FunSV.uStr(doc.SOBAccountPeriod.SetofBooks.ID)));

                                    if (SOBAcc != doc.SOBAccountPeriod)
                                    {
                                        doc.SOBAccountPeriod = SOBAcc;
                                        foreach (TransInAccountPeriod line in doc.TransInAccountPeriods)
                                        {
                                            line.SOBAccountPeriod = SOBAcc;
                                            session.Modify(line);
                                        }
                                        foreach (TransInLine line in doc.TransInLines)
                                        {
                                            foreach (TransInSubLine Subline in line.TransInSubLines)
                                            {
                                                Subline.SOBAccountPeriod = SOBAcc;
                                                foreach (TransInAccountPeriod InAcc in Subline.TransInAccountPeriods)
                                                {
                                                    InAcc.SOBAccountPeriod = SOBAcc;
                                                    session.Modify(InAcc);
                                                }
                                                session.Modify(Subline);
                                            }
                                        }
                                        session.Modify(doc);
                                    }
                                }
                                if (!string.IsNullOrWhiteSpace(bpObj.Memo))
                                    doc.Memo = bpObj.Memo;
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

                            #region 修改单行 
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            doc = TransferIn.Finder.FindByID(doc.ID);
                            foreach (TransferInLineMDOTData line in bpObj.Lines)
                            {
                                TransInLine docLine = TransInLine.Finder.Find("TransferIn.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(doc.DocNo)), new OqlParam(FunSV.uStr(line.DocLineNo)));

                                if (docLine != null)
                                {
                                    using (ISession session = Session.Open())
                                    {
                                        if (docLine.ItemInfo.ItemID.ItemFormAttribute != ItemTypeAttributeEnum.Service && docLine.ItemInfo.ItemID.IsInventoryEnable)
                                        {
                                            foreach (TransInSubLine subLine in docLine.TransInSubLines)
                                            {
                                                if (!string.IsNullOrWhiteSpace(line.TransOutWhCode) && (subLine.TransOutWh == null || !line.TransOutWhCode.Equals(subLine.TransOutWh.Code)))
                                                {
                                                    //存储地点
                                                    UFIDA.U9.CBO.SCM.Warehouse.Warehouse whOut = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(subLine.TransOutOrg, FunSV.uStr(line.TransOutWhCode));
                                                    if (whOut == null)
                                                    {
                                                        throw new Exception("编号:" + subLine.TransOutOrg.Code + "组织找不到编码为：" + FunSV.uStr(line.TransOutWhCode) + "的调出存储地点");
                                                    }
                                                    else
                                                    {
                                                        subLine.TransOutWh = whOut;
                                                    }
                                                    if (subLine.TransOutWh != null && subLine.TransOutWh.IsLot && docLine.ItemInfo.ItemID.InventoryInfo.LotParam != null)
                                                    {
                                                        if (!string.IsNullOrWhiteSpace(line.LotCode) && !line.LotCode.Equals(subLine.LotInfo.LotCode))
                                                        {
                                                            LotMaster LotM = QueryEntity.GetLotMaster(docLine.ItemInfo.ItemCode, line.LotCode);
                                                            subLine.LotInfo.LotMaster = LotM;
                                                            subLine.LotInfo.DisabledDatetime = LotM.InvalidTime;
                                                            subLine.LotInfo.LotValidDate = LotM.ValidDate;
                                                            subLine.LotInfo.LotCode = line.LotCode;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        subLine.LotInfo.LotMaster = null;
                                                        subLine.LotInfo.DisabledDatetime = DateTime.MinValue;
                                                        subLine.LotInfo.LotValidDate = 0;
                                                        subLine.LotInfo.LotCode = string.Empty;
                                                    }
                                                    session.InList(subLine);
                                                }
                                            }
                                        }


                                        if (docLine.TransInWh != null && docLine.TransInWh.IsLot && docLine.ItemInfo.ItemID.InventoryInfo.LotParam != null)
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
                                            docLine.Memo = line.Memo;
                                        #region 扩展字段
                                        if (line.DescFlexFieldInfo != null)
                                        {
                                            #region 公共扩展字段
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg1))
                                                docLine.DescFlexSegments.PubDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg1);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg2))
                                                docLine.DescFlexSegments.PubDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg2);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg3))
                                                docLine.DescFlexSegments.PubDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg3);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg4))
                                                docLine.DescFlexSegments.PubDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg4);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg5))
                                                docLine.DescFlexSegments.PubDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg5);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg6))
                                                docLine.DescFlexSegments.PubDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg6);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg7))
                                                docLine.DescFlexSegments.PubDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg7);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg8))
                                                docLine.DescFlexSegments.PubDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg8);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg9))
                                                docLine.DescFlexSegments.PubDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg9);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg10))
                                                docLine.DescFlexSegments.PubDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg10);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg11))
                                                docLine.DescFlexSegments.PubDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg11);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg12))
                                                docLine.DescFlexSegments.PubDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg12);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg13))
                                                docLine.DescFlexSegments.PubDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg13);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg14))
                                                docLine.DescFlexSegments.PubDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg14);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg15))
                                                docLine.DescFlexSegments.PubDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg15);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg16))
                                                docLine.DescFlexSegments.PubDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg16);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg17))
                                                docLine.DescFlexSegments.PubDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg17);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg18))
                                                docLine.DescFlexSegments.PubDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg18);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg19))
                                                docLine.DescFlexSegments.PubDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg19);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg20))
                                                docLine.DescFlexSegments.PubDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg20);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg21))
                                                docLine.DescFlexSegments.PubDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg21);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg22))
                                                docLine.DescFlexSegments.PubDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg22);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg23))
                                                docLine.DescFlexSegments.PubDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg23);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg24))
                                                docLine.DescFlexSegments.PubDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg24);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg25))
                                                docLine.DescFlexSegments.PubDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg25);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg26))
                                                docLine.DescFlexSegments.PubDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg26);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg27))
                                                docLine.DescFlexSegments.PubDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg27);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg28))
                                                docLine.DescFlexSegments.PubDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg28);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg29))
                                                docLine.DescFlexSegments.PubDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg29);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg30))
                                                docLine.DescFlexSegments.PubDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg30);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg31))
                                                docLine.DescFlexSegments.PubDescSeg31 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg31);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg32))
                                                docLine.DescFlexSegments.PubDescSeg32 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg32);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg33))
                                                docLine.DescFlexSegments.PubDescSeg33 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg33);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg34))
                                                docLine.DescFlexSegments.PubDescSeg34 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg34);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg35))
                                                docLine.DescFlexSegments.PubDescSeg35 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg35);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg36))
                                                docLine.DescFlexSegments.PubDescSeg36 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg36);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg37))
                                                docLine.DescFlexSegments.PubDescSeg37 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg37);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg38))
                                                docLine.DescFlexSegments.PubDescSeg38 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg38);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg39))
                                                docLine.DescFlexSegments.PubDescSeg39 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg39);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg40))
                                                docLine.DescFlexSegments.PubDescSeg40 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg40);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg41))
                                                docLine.DescFlexSegments.PubDescSeg41 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg41);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg42))
                                                docLine.DescFlexSegments.PubDescSeg42 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg42);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg43))
                                                docLine.DescFlexSegments.PubDescSeg43 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg43);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg44))
                                                docLine.DescFlexSegments.PubDescSeg44 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg44);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg45))
                                                docLine.DescFlexSegments.PubDescSeg45 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg45);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg46))
                                                docLine.DescFlexSegments.PubDescSeg46 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg46);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg47))
                                                docLine.DescFlexSegments.PubDescSeg47 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg47);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg48))
                                                docLine.DescFlexSegments.PubDescSeg48 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg48);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg49))
                                                docLine.DescFlexSegments.PubDescSeg49 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg49);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg50))
                                                docLine.DescFlexSegments.PubDescSeg50 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg50);
                                            #endregion 公共扩展字段

                                            #region 私有段
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg1))
                                                docLine.DescFlexSegments.PrivateDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg2))
                                                docLine.DescFlexSegments.PrivateDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg2);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg3))
                                                docLine.DescFlexSegments.PrivateDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg3);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg4))
                                                docLine.DescFlexSegments.PrivateDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg4);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg5))
                                                docLine.DescFlexSegments.PrivateDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg5);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg6))
                                                docLine.DescFlexSegments.PrivateDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg6);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg7))
                                                docLine.DescFlexSegments.PrivateDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg7);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg8))
                                                docLine.DescFlexSegments.PrivateDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg8);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg9))
                                                docLine.DescFlexSegments.PrivateDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg9);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg10))
                                                docLine.DescFlexSegments.PrivateDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg10);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg11))
                                                docLine.DescFlexSegments.PrivateDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg11);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg12))
                                                docLine.DescFlexSegments.PrivateDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg12);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg13))
                                                docLine.DescFlexSegments.PrivateDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg13);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg14))
                                                docLine.DescFlexSegments.PrivateDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg14);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg15))
                                                docLine.DescFlexSegments.PrivateDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg15);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg16))
                                                docLine.DescFlexSegments.PrivateDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg16);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg17))
                                                docLine.DescFlexSegments.PrivateDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg17);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg18))
                                                docLine.DescFlexSegments.PrivateDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg18);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg19))
                                                docLine.DescFlexSegments.PrivateDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg19);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg20))
                                                docLine.DescFlexSegments.PrivateDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg20);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg21))
                                                docLine.DescFlexSegments.PrivateDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg21);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg22))
                                                docLine.DescFlexSegments.PrivateDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg22);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg23))
                                                docLine.DescFlexSegments.PrivateDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg23);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg24))
                                                docLine.DescFlexSegments.PrivateDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg24);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg25))
                                                docLine.DescFlexSegments.PrivateDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg25);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg26))
                                                docLine.DescFlexSegments.PrivateDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg26);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg27))
                                                docLine.DescFlexSegments.PrivateDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg27);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg28))
                                                docLine.DescFlexSegments.PrivateDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg28);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg29))
                                                docLine.DescFlexSegments.PrivateDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg29);
                                            if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg30))
                                                docLine.DescFlexSegments.PrivateDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg30);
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
                                    throw new Exception("编号:" + org.Code + "组织找不到单号:" + FunSV.uStr(bpObj.DocNo) + ",行号:" + FunSV.uInt(line.DocLineNo) + "的调入单行!");
                                }
                            }
                            #endregion 修改单行

                            #region 审核与组合返回数据
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            doc = TransferIn.Finder.FindByID(doc.ID);
                            ApproveDoc.ApproveTransferIn(doc, FunSV.uInt(bpObj.Status));

                            result.Status = "1"; //1.成功 .0.失败
                            result.Msg = "";
                            result.DocNo = string.Format(doc.DocNo);
                            result.ID = string.Format(FunSV.uStr(doc.ID));
                            List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                            foreach (TransInLine lin in doc.TransInLines)
                            {
                                IDictionary<string, string> Lines = new Dictionary<string, string>();
                                Lines.Add("DocNo", lin.TransferIn.DocNo);
                                Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                                Lines.Add("Amount", lin.StoreUOMQty.ToString());
                                Lines.Add("outBizCode", lin.DescFlexSegments.PrivateDescSeg1);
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
                //TransferIn doc = TransferIn.Finder.FindByID(FunSV.uLong(result.ID));
                //if (doc != null)
                //{
                //    ApproveDoc.ApproveTransferIn(doc, -1);
                //}
                result.Status = "0";
                result.Msg = "U9服务错误: " + ex.Message;
                result.DocNo = "";
                result.ID = "0";
                StackTrace = ex.StackTrace;

            }
            #endregion 新增调入单

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            string sec = "\r\n【耗时】:" + ts.TotalSeconds.ToString() + "秒";
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + sec, this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            Tools.WriteLogs("接收日志\\调入单", timeB, "新增调入单", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));
            //Tools.InsertU9Log(orgCode, "", "新增调入单", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace+sec, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return result;
        }
    }

    #endregion


}