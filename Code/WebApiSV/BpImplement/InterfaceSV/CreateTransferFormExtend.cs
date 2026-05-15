namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Base.Organization;
    using CBO.HR.Department;
    using CBO.HR.Operator;
    using CBO.Pub.Controller;
    using CBO.SCM.Bin;
    using CBO.SCM.Item;
    using InvDoc.TransferForm;
    using Lot;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using UFSoft.UBF.AopFrame;
    using UFSoft.UBF.PL;
    using UFSoft.UBF.Transactions;
    using UFSoft.UBF.Util.Context;
    using WebApiSV.InterfaceSV;

    /// <summary>
    /// CreateTransferForm partial 
    /// </summary>	
    public partial class CreateTransferForm
    {
        internal BaseStrategy Select()
        {
            return new CreateTransferFormImpementStrategy();
        }
    }

    #region  implement strategy	
    /// <summary>
    /// Impement Implement
    /// 
    /// </summary>	
    internal partial class CreateTransferFormImpementStrategy : BaseStrategy
    {
        public CreateTransferFormImpementStrategy() { }

        public override object Do(object obj)
        {
            CreateTransferForm bpObj = (CreateTransferForm)obj;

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
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[新增料品形态转换单],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());
            #region 新增料品形态转换单

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<CreateTransferForm>(bpObj);

                    if (!FunSV.uIsNull(chkFields))
                    {
                        throw new Exception(chkFields);
                    }
                    if (bpObj.Lines == null)
                    {
                        throw new Exception("行数据为null");
                    }
                    if (bpObj.Lines.Count > 0)
                    {
                        chkFields = FunSV.ForeachClassProperties<TransferFormLMDTOData>(bpObj.Lines[0]);
                        if (!FunSV.uIsNull(chkFields))
                        {
                            throw new Exception(chkFields);
                        }
                        if (bpObj.Lines[0].TransferFormSLs.Count > 0)
                        {
                            chkFields = FunSV.ForeachClassProperties<TransferFormSLMDTOData>(bpObj.Lines[0].TransferFormSLs[0]);
                            if (!FunSV.uIsNull(chkFields))
                            {
                                throw new Exception(chkFields);
                            }
                        }
                    }
                    #endregion 检查字段缺

                    #region 唯一性校验
                    //string StrCheck = string.Empty;
                    //foreach (TransferFormLMDTOData rcv in bpObj.Lines)
                    //{
                    //    if (rcv.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(rcv.DescFlexFieldInfo.U9PrivateDescSeg2))
                    //    {
                    //        TransferFormL rcvL = TransferFormL.Finder.Find("DescFlexSegments.PrivateDescSeg2=@PrivateDescSeg2", new OqlParam(rcv.DescFlexFieldInfo.U9PrivateDescSeg2));
                    //        if (rcvL != null)
                    //        {
                    //            StrCheck = StrCheck + "OMS明细ID:【" + rcv.DescFlexFieldInfo.U9PrivateDescSeg2
                    //       + "】 与单号:【" + FunSV.uStr(rcvL.TransferForm.DocNo) + "】行号:" + FunSV.uStr(rcvL.DocLineNo) + "的调出单行私有段2（OMS明细ID）重复！";
                    //        }
                    //    }
                    //}
                    //if (!string.IsNullOrWhiteSpace(StrCheck))
                    //{
                    //    throw new Exception(StrCheck);
                    //}
                    #endregion 唯一性校验

                    #region 创建料品形态转换单头

                    List<UFIDA.U9.ISV.TransferFormISV.IC_TransferFormDTOData> dtoList = new List<UFIDA.U9.ISV.TransferFormISV.IC_TransferFormDTOData>();

                    UFIDA.U9.ISV.TransferFormISV.IC_TransferFormDTOData dto = new UFIDA.U9.ISV.TransferFormISV.IC_TransferFormDTOData();
                    //单据类型 
                    dto.TransferFormTransType = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                    dto.TransferFormTransType.ID = QueryEntity.GetTransferFormDocType(org, FunSV.uStr(bpObj.DocTypeCode)).ID;
                    dto.TransferFormTransType.Code = FunSV.uStr(bpObj.DocTypeCode);

                    //单号
                    if (!string.IsNullOrWhiteSpace(bpObj.DocNo))
                    {
                        dto.DocNo = FunSV.uStr(bpObj.DocNo);
                    }
                    //单据日期
                    dto.BussinessDate = FunSV.uDateTime(bpObj.BusinessDate);
                    //组织编码
                    dto.Org = new UFIDA.U9.CBO.Pub.Controller.CommonArchiveDataDTOData();
                    dto.Org.ID = org.ID;
                    dto.Org.Code = org.Code;
                    dto.OperationType = 0;
                    //备注
                    dto.Memo = FunSV.uStr(bpObj.Memo);
                    #region 扩展字段
                    if (bpObj.DescFlexFieldInfo != null)
                    {
                        dto.DescFlexSegments = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                        #region 公共扩展字段
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg1))
                            dto.DescFlexSegments.PubDescSeg1 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg1);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg2))
                            dto.DescFlexSegments.PubDescSeg2 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg2);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg3))
                            dto.DescFlexSegments.PubDescSeg3 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg3);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg4))
                            dto.DescFlexSegments.PubDescSeg4 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg4);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg5))
                            dto.DescFlexSegments.PubDescSeg5 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg5);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg6))
                            dto.DescFlexSegments.PubDescSeg6 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg6);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg7))
                            dto.DescFlexSegments.PubDescSeg7 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg7);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg8))
                            dto.DescFlexSegments.PubDescSeg8 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg8);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg9))
                            dto.DescFlexSegments.PubDescSeg9 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg9);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg10))
                            dto.DescFlexSegments.PubDescSeg10 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg10);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg11))
                            dto.DescFlexSegments.PubDescSeg11 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg11);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg12))
                            dto.DescFlexSegments.PubDescSeg12 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg12);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg13))
                            dto.DescFlexSegments.PubDescSeg13 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg13);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg14))
                            dto.DescFlexSegments.PubDescSeg14 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg14);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg15))
                            dto.DescFlexSegments.PubDescSeg15 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg15);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg16))
                            dto.DescFlexSegments.PubDescSeg16 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg16);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg17))
                            dto.DescFlexSegments.PubDescSeg17 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg17);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg18))
                            dto.DescFlexSegments.PubDescSeg18 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg18);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg19))
                            dto.DescFlexSegments.PubDescSeg19 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg19);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg20))
                            dto.DescFlexSegments.PubDescSeg20 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg20);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg21))
                            dto.DescFlexSegments.PubDescSeg21 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg21);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg22))
                            dto.DescFlexSegments.PubDescSeg22 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg22);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg23))
                            dto.DescFlexSegments.PubDescSeg23 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg23);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg24))
                            dto.DescFlexSegments.PubDescSeg24 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg24);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg25))
                            dto.DescFlexSegments.PubDescSeg25 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg25);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg26))
                            dto.DescFlexSegments.PubDescSeg26 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg26);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg27))
                            dto.DescFlexSegments.PubDescSeg27 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg27);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg28))
                            dto.DescFlexSegments.PubDescSeg28 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg28);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg29))
                            dto.DescFlexSegments.PubDescSeg29 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg29);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg30))
                            dto.DescFlexSegments.PubDescSeg30 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg30);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg31))
                            dto.DescFlexSegments.PubDescSeg31 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg31);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg32))
                            dto.DescFlexSegments.PubDescSeg32 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg32);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg33))
                            dto.DescFlexSegments.PubDescSeg33 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg33);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg34))
                            dto.DescFlexSegments.PubDescSeg34 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg34);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg35))
                            dto.DescFlexSegments.PubDescSeg35 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg35);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg36))
                            dto.DescFlexSegments.PubDescSeg36 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg36);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg37))
                            dto.DescFlexSegments.PubDescSeg37 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg37);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg38))
                            dto.DescFlexSegments.PubDescSeg38 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg38);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg39))
                            dto.DescFlexSegments.PubDescSeg39 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg39);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg40))
                            dto.DescFlexSegments.PubDescSeg40 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg40);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg41))
                            dto.DescFlexSegments.PubDescSeg41 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg41);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg42))
                            dto.DescFlexSegments.PubDescSeg42 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg42);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg43))
                            dto.DescFlexSegments.PubDescSeg43 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg43);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg44))
                            dto.DescFlexSegments.PubDescSeg44 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg44);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg45))
                            dto.DescFlexSegments.PubDescSeg45 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg45);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg46))
                            dto.DescFlexSegments.PubDescSeg46 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg46);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg47))
                            dto.DescFlexSegments.PubDescSeg47 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg47);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg48))
                            dto.DescFlexSegments.PubDescSeg48 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg48);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg49))
                            dto.DescFlexSegments.PubDescSeg49 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg49);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg50))
                            dto.DescFlexSegments.PubDescSeg50 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg50);
                        #endregion 公共扩展字段

                        #region 私有段
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1))
                            dto.DescFlexSegments.PrivateDescSeg1 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg2))
                            dto.DescFlexSegments.PrivateDescSeg2 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg2);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg3))
                            dto.DescFlexSegments.PrivateDescSeg3 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg3);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4))
                            dto.DescFlexSegments.PrivateDescSeg4 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg4);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg5))
                            dto.DescFlexSegments.PrivateDescSeg5 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg5);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg6))
                            dto.DescFlexSegments.PrivateDescSeg6 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg6);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg7))
                            dto.DescFlexSegments.PrivateDescSeg7 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg7);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg8))
                            dto.DescFlexSegments.PrivateDescSeg8 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg8);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg9))
                            dto.DescFlexSegments.PrivateDescSeg9 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg9);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg10))
                            dto.DescFlexSegments.PrivateDescSeg10 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg10);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg11))
                            dto.DescFlexSegments.PrivateDescSeg11 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg11);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg12))
                            dto.DescFlexSegments.PrivateDescSeg12 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg12);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg13))
                            dto.DescFlexSegments.PrivateDescSeg13 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg13);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg14))
                            dto.DescFlexSegments.PrivateDescSeg14 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg14);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg15))
                            dto.DescFlexSegments.PrivateDescSeg15 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg15);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg16))
                            dto.DescFlexSegments.PrivateDescSeg16 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg16);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg17))
                            dto.DescFlexSegments.PrivateDescSeg17 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg17);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg18))
                            dto.DescFlexSegments.PrivateDescSeg18 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg18);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg19))
                            dto.DescFlexSegments.PrivateDescSeg19 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg19);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg20))
                            dto.DescFlexSegments.PrivateDescSeg20 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg20);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg21))
                            dto.DescFlexSegments.PrivateDescSeg21 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg21);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg22))
                            dto.DescFlexSegments.PrivateDescSeg22 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg22);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg23))
                            dto.DescFlexSegments.PrivateDescSeg23 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg23);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg24))
                            dto.DescFlexSegments.PrivateDescSeg24 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg24);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg25))
                            dto.DescFlexSegments.PrivateDescSeg25 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg25);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg26))
                            dto.DescFlexSegments.PrivateDescSeg26 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg26);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg27))
                            dto.DescFlexSegments.PrivateDescSeg27 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg27);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg28))
                            dto.DescFlexSegments.PrivateDescSeg28 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg28);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg29))
                            dto.DescFlexSegments.PrivateDescSeg29 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg29);
                        if (!FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PrivateDescSeg30))
                            dto.DescFlexSegments.PrivateDescSeg30 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PrivateDescSeg30);
                        #endregion 私有段
                    }
                    #endregion 扩展字段
                    #endregion 创建料品形态转换单头

                    #region 创建料品形态转换单行

                    dto.TransferFormLine = new List<ISV.TransferFormISV.IC_TransferFormLDTOData>();
                    foreach (TransferFormLMDTOData line in bpObj.Lines)
                    {
                        ISV.TransferFormISV.IC_TransferFormLDTOData dtoDataL = new ISV.TransferFormISV.IC_TransferFormLDTOData();

                        //客户编码
                        if (!string.IsNullOrWhiteSpace(bpObj.CustomerCode))
                        {
                            dtoDataL.CustomerInfo = new CBO.SCM.Customer.CustomerMISCInfoData();
                            dtoDataL.CustomerInfo.Customer = QueryEntity.GetCustomer(org, FunSV.uStr(bpObj.CustomerCode)).ID;
                            dtoDataL.CustomerInfo.Code = FunSV.uStr(bpObj.CustomerCode);
                        }
                        //供应商编码
                        if (!string.IsNullOrWhiteSpace(bpObj.SupplierCode))
                        {
                            dtoDataL.SupplierInfo = new CBO.SCM.Supplier.SupplierMISCInfoData();
                            dtoDataL.SupplierInfo.Supplier = QueryEntity.GetSupplier(org, FunSV.uStr(bpObj.SupplierCode)).ID;
                            dtoDataL.SupplierInfo.Code = FunSV.uStr(bpObj.SupplierCode);
                        }
                        //OperCode 业务员编码
                        if (!string.IsNullOrWhiteSpace(bpObj.OperCode))
                        {
                            Operators op = QueryEntity.GetOperators(org, FunSV.uStr(bpObj.OperCode));

                            dtoDataL.HandlePsn = new CommonArchiveDataDTOData();
                            dtoDataL.HandlePsn.ID = op.ID;
                            dtoDataL.HandlePsn.Code = op.Code;
                            dtoDataL.HandlePsn.Name = op.Name;

                            dtoDataL.HandleDept = new CommonArchiveDataDTOData();
                            dtoDataL.HandleDept.Code = op.Dept.Code;
                            dtoDataL.HandleDept.Name = op.Dept.Name;
                        }
                        else  //部门
                        if (!string.IsNullOrWhiteSpace(bpObj.DeptCode))
                        {
                            Department Dept = QueryEntity.GetDepartment(org, FunSV.uStr(bpObj.DeptCode));
                            dtoDataL.HandleDept = new CommonArchiveDataDTOData();
                            dtoDataL.HandleDept.ID = Dept.ID;
                            dtoDataL.HandleDept.Code = Dept.Code;
                            dtoDataL.HandleDept.Name = Dept.Name;
                        }

                        //行号
                        dtoDataL.DocLineNo = FunSV.uInt(line.DocLineNo).ToString();

                        //转换类别	转换后	1 ,转换前 0 
                        dtoDataL.TransferType = FunSV.uInt(line.TransferFormType);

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
                        //Lot_Code 批号
                        LotMaster LotM = null;
                        if (!string.IsNullOrWhiteSpace(line.LotCode))
                        {
                            LotM = QueryEntity.GetLotMaster(org, dtoDataL.ItemInfo.ItemCode, line.LotCode);
                            dtoDataL.LotInfo = new LotMasterInfoData();
                            dtoDataL.LotInfo.LotMaster = LotM.ID;
                            dtoDataL.LotInfo.LotCode = LotM.LotCode;
                        }
                        //成本联动
                        dtoDataL.IsCostDependent = true;
                        //库存数量
                        dtoDataL.StoreUOMQty = FunSV.uDecimal(line.StoreUOMQty);
                        //单价
                        dtoDataL.CostPrice = FunSV.uDecimal(line.CostPrice);

                        //货主组织 
                        Organization OutOrg = org;
                        if (!string.IsNullOrWhiteSpace(line.OwnerOrg))
                        {
                            OutOrg = Organization.FindByCode(FunSV.uStr(line.OwnerOrg));
                            if (OutOrg == null)
                            {
                                throw new Exception("没有编码为:" + line.OwnerOrg + "的货主组织!");
                            }
                        }

                        //存储地点
                        UFIDA.U9.CBO.SCM.Warehouse.Warehouse wh = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(org, FunSV.uStr(line.WhCode));
                        if (wh == null)
                        {
                            throw new Exception("编号:" + org.Code + "组织找不到编码为：" + FunSV.uStr(line.WhCode) + "的存储地点");
                        }
                        else
                        {
                            dtoDataL.StoreType = wh.StorageType.Value;
                            dtoDataL.Wh = new CommonArchiveDataDTOData();
                            dtoDataL.Wh.ID = wh.ID;
                            dtoDataL.Wh.Code = wh.Code;
                            dtoDataL.StoreType = wh.StorageType.Value;
                        }
                        // 库位编码
                        if (!string.IsNullOrWhiteSpace(line.BinCode))
                        {
                            Bin bin = QueryEntity.GetBin(wh, line.BinCode);
                            dtoDataL.BinInfo = new BinInfoData();
                            dtoDataL.BinInfo.Bin = bin.ID;
                            dtoDataL.BinInfo.Code = bin.Code;
                            dtoDataL.BinInfo.Name = bin.Name;
                        }
                        // 库管员编码  
                        if (!string.IsNullOrWhiteSpace(line.WhMan))
                        {
                            Operators op = QueryEntity.GetOperators(org, FunSV.uStr(line.WhMan));
                            dtoDataL.WhMan = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                            dtoDataL.WhMan.ID = op.ID;
                            dtoDataL.WhMan.Code = op.Code;
                        }
                        //备注
                        dtoDataL.Memo = FunSV.uStr(line.Memo);
                        //实体扩展字段集合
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

                        #region 料品形态转换单子行信息
                        List<ISV.TransferFormISV.IC_TransferFormSLDTOData> TransferFormSubLine = new List<ISV.TransferFormISV.IC_TransferFormSLDTOData>();
                        foreach (TransferFormSLMDTOData FormSLs in line.TransferFormSLs)
                        {
                            ISV.TransferFormISV.IC_TransferFormSLDTOData SubLine = new ISV.TransferFormISV.IC_TransferFormSLDTOData();

                            //子行号
                            SubLine.DocSubLineNo = FunSV.uInt(FormSLs.DocLineNo).ToString();

                            //转换类别	转换后	1 ,转换前 0 
                            SubLine.TransferType = FunSV.uInt(line.TransferFormType) == 0 ? 1 : 0;

                            //料品信息 
                            ItemMaster item2 = QueryEntity.GetItemMaster(org, FunSV.uStr(FormSLs.ItemCode));
                            SubLine.ItemInfo = new ItemInfoData();
                            SubLine.ItemInfo.ItemID = item2.ID;
                            SubLine.ItemInfo.ItemCode = item2.Code;
                            SubLine.ItemInfo.ItemName = item2.Name;
                            SubLine.ItemInfo.ItemVersion = item2.Version;
                            //Lot_Code 批号
                            LotMaster LotM2 = null;
                            if (!string.IsNullOrWhiteSpace(FormSLs.LotCode))
                            {
                                LotM2 = QueryEntity.GetLotMaster(org, SubLine.ItemInfo.ItemCode, FormSLs.LotCode);
                                SubLine.LotInfo = new LotMasterInfoData();
                                SubLine.LotInfo.LotMaster = LotM2.ID;
                                SubLine.LotInfo.LotCode = LotM2.LotCode;
                            }
                            //库存数量
                            SubLine.StoreUOMQty = FunSV.uDecimal(FormSLs.StoreUOMQty);
                            //单价
                            SubLine.CostPrice = FunSV.uDecimal(FormSLs.CostPrice);

                            //货主组织 
                            Organization OutOrg2 = org;
                            if (!string.IsNullOrWhiteSpace(FormSLs.OwnerOrg))
                            {
                                OutOrg2 = Organization.FindByCode(FunSV.uStr(FormSLs.OwnerOrg));
                                if (OutOrg2 == null)
                                {
                                    throw new Exception("没有编码为:" + FormSLs.OwnerOrg + "的成本组织!");
                                }
                            }

                            //存储地点
                            UFIDA.U9.CBO.SCM.Warehouse.Warehouse wh2 = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(org, FunSV.uStr(FormSLs.WhCode));
                            if (wh2 == null)
                            {
                                throw new Exception("编号:" + org.Code + "组织找不到编码为：" + FunSV.uStr(FormSLs.WhCode) + "的存储地点");
                            }
                            else
                            {
                                SubLine.StoreType = wh2.StorageType.Value;
                                SubLine.Wh = new CommonArchiveDataDTOData();
                                SubLine.Wh.ID = wh2.ID;
                                SubLine.Wh.Code = wh2.Code;
                                SubLine.StoreType = wh.StorageType.Value;
                            }
                            // 库位编码
                            if (!string.IsNullOrWhiteSpace(FormSLs.BinCode))
                            {
                                Bin bin = QueryEntity.GetBin(wh, FormSLs.BinCode);
                                SubLine.BinInfo = new BinInfoData();
                                SubLine.BinInfo.Bin = bin.ID;
                                SubLine.BinInfo.Code = bin.Code;
                                SubLine.BinInfo.Name = bin.Name;
                            }
                            // 库管员编码  
                            if (!string.IsNullOrWhiteSpace(FormSLs.WhMan))
                            {
                                Operators op = QueryEntity.GetOperators(org, FunSV.uStr(FormSLs.WhMan));
                                SubLine.WhMan = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                SubLine.WhMan.ID = op.ID;
                                SubLine.WhMan.Code = op.Code;
                            }
                            //备注
                            SubLine.Memo = FunSV.uStr(FormSLs.Memo);

                            //实体扩展字段集合
                            #region 扩展字段
                            if (FormSLs.DescFlexFieldInfo != null)
                            {
                                SubLine.DescFlexSegments = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                                #region 公共扩展字段
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg1))
                                    SubLine.DescFlexSegments.PubDescSeg1 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg1);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg2))
                                    SubLine.DescFlexSegments.PubDescSeg2 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg2);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg3))
                                    SubLine.DescFlexSegments.PubDescSeg3 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg3);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg4))
                                    SubLine.DescFlexSegments.PubDescSeg4 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg4);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg5))
                                    SubLine.DescFlexSegments.PubDescSeg5 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg5);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg6))
                                    SubLine.DescFlexSegments.PubDescSeg6 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg6);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg7))
                                    SubLine.DescFlexSegments.PubDescSeg7 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg7);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg8))
                                    SubLine.DescFlexSegments.PubDescSeg8 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg8);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg9))
                                    SubLine.DescFlexSegments.PubDescSeg9 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg9);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg10))
                                    SubLine.DescFlexSegments.PubDescSeg10 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg10);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg11))
                                    SubLine.DescFlexSegments.PubDescSeg11 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg11);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg12))
                                    SubLine.DescFlexSegments.PubDescSeg12 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg12);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg13))
                                    SubLine.DescFlexSegments.PubDescSeg13 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg13);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg14))
                                    SubLine.DescFlexSegments.PubDescSeg14 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg14);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg15))
                                    SubLine.DescFlexSegments.PubDescSeg15 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg15);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg16))
                                    SubLine.DescFlexSegments.PubDescSeg16 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg16);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg17))
                                    SubLine.DescFlexSegments.PubDescSeg17 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg17);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg18))
                                    SubLine.DescFlexSegments.PubDescSeg18 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg18);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg19))
                                    SubLine.DescFlexSegments.PubDescSeg19 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg19);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg20))
                                    SubLine.DescFlexSegments.PubDescSeg20 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg20);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg21))
                                    SubLine.DescFlexSegments.PubDescSeg21 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg21);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg22))
                                    SubLine.DescFlexSegments.PubDescSeg22 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg22);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg23))
                                    SubLine.DescFlexSegments.PubDescSeg23 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg23);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg24))
                                    SubLine.DescFlexSegments.PubDescSeg24 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg24);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg25))
                                    SubLine.DescFlexSegments.PubDescSeg25 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg25);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg26))
                                    SubLine.DescFlexSegments.PubDescSeg26 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg26);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg27))
                                    SubLine.DescFlexSegments.PubDescSeg27 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg27);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg28))
                                    SubLine.DescFlexSegments.PubDescSeg28 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg28);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg29))
                                    SubLine.DescFlexSegments.PubDescSeg29 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg29);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg30))
                                    SubLine.DescFlexSegments.PubDescSeg30 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg30);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg31))
                                    SubLine.DescFlexSegments.PubDescSeg31 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg31);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg32))
                                    SubLine.DescFlexSegments.PubDescSeg32 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg32);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg33))
                                    SubLine.DescFlexSegments.PubDescSeg33 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg33);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg34))
                                    SubLine.DescFlexSegments.PubDescSeg34 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg34);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg35))
                                    SubLine.DescFlexSegments.PubDescSeg35 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg35);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg36))
                                    SubLine.DescFlexSegments.PubDescSeg36 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg36);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg37))
                                    SubLine.DescFlexSegments.PubDescSeg37 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg37);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg38))
                                    SubLine.DescFlexSegments.PubDescSeg38 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg38);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg39))
                                    SubLine.DescFlexSegments.PubDescSeg39 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg39);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg40))
                                    SubLine.DescFlexSegments.PubDescSeg40 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg40);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg41))
                                    SubLine.DescFlexSegments.PubDescSeg41 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg41);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg42))
                                    SubLine.DescFlexSegments.PubDescSeg42 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg42);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg43))
                                    SubLine.DescFlexSegments.PubDescSeg43 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg43);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg44))
                                    SubLine.DescFlexSegments.PubDescSeg44 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg44);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg45))
                                    SubLine.DescFlexSegments.PubDescSeg45 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg45);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg46))
                                    SubLine.DescFlexSegments.PubDescSeg46 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg46);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg47))
                                    SubLine.DescFlexSegments.PubDescSeg47 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg47);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg48))
                                    SubLine.DescFlexSegments.PubDescSeg48 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg48);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg49))
                                    SubLine.DescFlexSegments.PubDescSeg49 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg49);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PubDescSeg50))
                                    SubLine.DescFlexSegments.PubDescSeg50 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PubDescSeg50);
                                #endregion 公共扩展字段

                                #region 私有段
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg1))
                                    SubLine.DescFlexSegments.PrivateDescSeg1 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg2))
                                    SubLine.DescFlexSegments.PrivateDescSeg2 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg2);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg3))
                                    SubLine.DescFlexSegments.PrivateDescSeg3 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg3);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg4))
                                    SubLine.DescFlexSegments.PrivateDescSeg4 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg4);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg5))
                                    SubLine.DescFlexSegments.PrivateDescSeg5 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg5);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg6))
                                    SubLine.DescFlexSegments.PrivateDescSeg6 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg6);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg7))
                                    SubLine.DescFlexSegments.PrivateDescSeg7 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg7);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg8))
                                    SubLine.DescFlexSegments.PrivateDescSeg8 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg8);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg9))
                                    SubLine.DescFlexSegments.PrivateDescSeg9 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg9);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg10))
                                    SubLine.DescFlexSegments.PrivateDescSeg10 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg10);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg11))
                                    SubLine.DescFlexSegments.PrivateDescSeg11 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg11);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg12))
                                    SubLine.DescFlexSegments.PrivateDescSeg12 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg12);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg13))
                                    SubLine.DescFlexSegments.PrivateDescSeg13 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg13);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg14))
                                    SubLine.DescFlexSegments.PrivateDescSeg14 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg14);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg15))
                                    SubLine.DescFlexSegments.PrivateDescSeg15 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg15);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg16))
                                    SubLine.DescFlexSegments.PrivateDescSeg16 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg16);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg17))
                                    SubLine.DescFlexSegments.PrivateDescSeg17 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg17);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg18))
                                    SubLine.DescFlexSegments.PrivateDescSeg18 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg18);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg19))
                                    SubLine.DescFlexSegments.PrivateDescSeg19 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg19);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg20))
                                    SubLine.DescFlexSegments.PrivateDescSeg20 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg20);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg21))
                                    SubLine.DescFlexSegments.PrivateDescSeg21 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg21);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg22))
                                    SubLine.DescFlexSegments.PrivateDescSeg22 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg22);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg23))
                                    SubLine.DescFlexSegments.PrivateDescSeg23 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg23);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg24))
                                    SubLine.DescFlexSegments.PrivateDescSeg24 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg24);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg25))
                                    SubLine.DescFlexSegments.PrivateDescSeg25 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg25);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg26))
                                    SubLine.DescFlexSegments.PrivateDescSeg26 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg26);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg27))
                                    SubLine.DescFlexSegments.PrivateDescSeg27 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg27);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg28))
                                    SubLine.DescFlexSegments.PrivateDescSeg28 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg28);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg29))
                                    SubLine.DescFlexSegments.PrivateDescSeg29 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg29);
                                if (!FunSV.uIsNull(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg30))
                                    SubLine.DescFlexSegments.PrivateDescSeg30 = FunSV.uStr(FormSLs.DescFlexFieldInfo.U9PrivateDescSeg30);
                                #endregion 私有段
                            }
                            #endregion

                            TransferFormSubLine.Add(SubLine);
                        }
                        dtoDataL.TransferFormSubLine = TransferFormSubLine;
                        #endregion  料品形态转换单子行


                        dto.TransferFormLine.Add(dtoDataL);
                    }
                    dtoList.Add(dto);
                    #endregion 创建料品形态转换单行

                    #region 调用创建料品形态转换单的服务
                    using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.RequiresNew))
                    {

                        UFIDA.U9.ISV.TransferFormISV.Proxy.CommonCreateTransferFormSRVProxy proxy = new UFIDA.U9.ISV.TransferFormISV.Proxy.CommonCreateTransferFormSRVProxy();
                        proxy.TransferFormDTOList = dtoList;
                        proxy.TargetOrgCode = org.Code;
                        proxy.TargetOrgName = org.Name;
                        List<CommonArchiveDataDTOData> retDataC = proxy.Do(org.ID);

                        foreach (CommonArchiveDataDTOData T in retDataC)
                        {
                            TransferForm doc = TransferForm.Finder.FindByID(FunSV.uLong(T.ID));
                            if (doc == null)
                            {
                                throw new Exception("单号" + T.Code + "生成失败，无法捕捉异常信息,请重试");
                            }
                            if (bpObj.DescFlexFieldInfo != null && !FunSV.uIsNull(bpObj.DescFlexFieldInfo.U9PubDescSeg3))
                                doc.DescFlexField.PubDescSeg3 = FunSV.uStr(bpObj.DescFlexFieldInfo.U9PubDescSeg3);
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            result.Status = "1"; //1.成功 .0.失败
                            result.Msg = "";
                            result.DocNo = string.Format(doc.DocNo);
                            result.ID = string.Format(FunSV.uStr(doc.ID));
                            List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                            foreach (TransferFormL lin in doc.TransferFormLs)
                            {
                                IDictionary<string, string> Lines = new Dictionary<string, string>();
                                Lines.Add("DocNo", doc.DocNo);
                                Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                                Lines.Add("Amount", lin.StoreUOMQty.ToString());
                                Lines.Add("outBizCode", lin.DescFlexSegments.PrivateDescSeg2);
                                Lines.Add("ItemCode", lin.ItemInfo.ItemCode);
                                RetList.Add(Lines);
                            }
                            result.Data = JsonConvert.SerializeObject(RetList);
                            ApproveDoc.ApproveTransferForm(doc, FunSV.uInt(bpObj.Status));
                        }
                        scope.Commit();
                    }
                    #endregion
                }
            }
            catch (System.Exception ex)
            {
                TransferForm doc = TransferForm.Finder.FindByID(FunSV.uLong(result.ID));
                if (doc != null)
                {
                    ApproveDoc.ApproveTransferForm(doc, -1);
                }
                result.Status = "0";
                result.Msg = "U9服务错误: " + ex.Message;
                result.DocNo = "";
                result.ID = "0";
                StackTrace = ex.StackTrace;

            }
            #endregion 新增料品形态转换单

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            int sec = (int)ts.TotalSeconds;
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + " ,耗时:" + sec.ToString() + "秒", this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            Tools.WriteLogs("接收日志\\料品形态转换单", timeB, "新增料品形态转换单", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));
            //Tools.InsertU9Log(orgCode, "", "新增料品形态转换单", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return result;
        }
    }

    #endregion


}