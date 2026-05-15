namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Base.Organization;
    using CBO.HR.Department;
    using CBO.HR.Operator;
    using CBO.SCM.Item;
    using CBO.SCM.ProjectTask;
    using CBO.SCM.Supplier;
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
    /// CreatePR partial 
    /// </summary>	
    public partial class CreatePR 
	{	
		internal BaseStrategy Select()
		{
			return new CreatePRImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreatePRImpementStrategy : BaseStrategy
	{
		public CreatePRImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreatePR bpObj = (CreatePR)obj;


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
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[新增请购单],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());

            #region 新增请购单

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<CreatePR>(bpObj);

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
                        chkFields = FunSV.ForeachClassProperties<PRLineMDTOData>(bpObj.Lines[0]);
                        if (!FunSV.uIsNullOrEmpty(chkFields))
                        {
                            throw new Exception(chkFields);
                        }
                    }
                    #endregion 检查字段缺

                    #region 唯一性校验
                    //string StrCheck = string.Empty;
                    //foreach (PRLineMDTOData rcv in bpObj.Lines)
                    //{
                    //    if (rcv.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(rcv.DescFlexFieldInfo.U9PrivateDescSeg2))
                    //    {
                    //        PRLine rcvL = PRLine.Finder.Find("DescFlexField.PrivateDescSeg2=@PrivateDescSeg2", new OqlParam(rcv.DescFlexFieldInfo.U9PrivateDescSeg2));
                    //        if (rcvL != null)
                    //        {
                    //            StrCheck = StrCheck + "OMS明细ID:【" + rcv.DescFlexFieldInfo.U9PrivateDescSeg2
                    //          + "】 与单号:【" + FunSV.uStr(rcvL.RMA.DocNo) + "】行号:" + FunSV.uStr(rcvL.DocLineNo) + "的请购单行私有段2（OMS明细ID）重复！";
                    //        }
                    //    }
                    //}
                    //if (!string.IsNullOrWhiteSpace(StrCheck))
                    //{
                    //    throw new Exception(StrCheck);
                    //}
                    #endregion 唯一性校验

                    #region 创建请购单头

                    List<ISV.PRSV.OtherSystemPRDTOData> dtoList = new List<UFIDA.U9.ISV.PRSV.OtherSystemPRDTOData>();

                    ISV.PRSV.OtherSystemPRDTOData dto = new UFIDA.U9.ISV.PRSV.OtherSystemPRDTOData();
                    //单据类型 
                    UFIDA.U9.PR.PurchaseRequest.PRDocType DocType = QueryEntity.GetPRDocType(org, FunSV.uStr(bpObj.DocTypeCode));
                    dto.PRDocType = new Base.DTOs.IDCodeNameDTOData();
                    dto.PRDocType.ID = DocType.ID;
                    dto.PRDocType.Code = DocType.Code;

                    //单号
                    if (!string.IsNullOrWhiteSpace(bpObj.DocNo))
                    {
                        dto.DocNo = FunSV.uStr(bpObj.DocNo);
                    }
                    //单据日期
                    dto.BusinessDate = FunSV.uDateTime(bpObj.BusinessDate);

                    //组织编码
                    dto.Org = new Base.DTOs.IDCodeNameDTOData();
                    dto.Org.ID = org.ID;
                    dto.Org.Code = org.Code;

                    //交易币编码 
                    //核币编码
                    if (!string.IsNullOrWhiteSpace(bpObj.ACCode))
                    {
                        dto.AC = new Base.DTOs.IDCodeNameDTOData();
                        dto.AC.Code = bpObj.ACCode;
                    }
                    //退货说明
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
                    #endregion 创建请购单头

                    #region 创建请购单行

                    dto.PRLineList = new List<ISV.PRSV.OtherSystemPRLineDTOData>();
                    int DocLineNo = 10;
                    foreach (PRLineMDTOData line in bpObj.Lines)
                    {
                        ISV.PRSV.OtherSystemPRLineDTOData dtoDataL = new ISV.PRSV.OtherSystemPRLineDTOData();

                        //SrcDocNo 来源单据号
                        //SrcDocLineNo 源单据行号  
                        //来源类别  	出货单	1 

                        //行号
                        if (string.IsNullOrWhiteSpace(line.DocLineNo))
                        {
                            line.DocLineNo = DocLineNo.ToString();
                            DocLineNo += 10;
                        }
                        dtoDataL.DocLineNo = FunSV.uInt(line.DocLineNo);
                        dtoDataL.ApprovedQtyTU = FunSV.uDecimal(line.ReqQtyTU);
                        dtoDataL.ReqQtyTU = FunSV.uDecimal(line.ReqQtyTU);

                        // 要求交货日期
                        dtoDataL.RequiredDeliveryDate = FunSV.uDateTime(line.RequiredDeliveryDate);
                        //料品信息 
                        ItemMaster item1 = QueryEntity.GetItemMaster(org, FunSV.uStr(line.ItemCode));
                        CBO.SCM.Item.ItemInfoData itemInfo = new CBO.SCM.Item.ItemInfoData();
                        itemInfo.ItemID = item1.ID;
                        itemInfo.ItemCode = item1.Code;
                        if (!string.IsNullOrWhiteSpace(line.ItemName) && !line.ItemName.Equals(item1.Name))
                        {
                            itemInfo.ItemName = line.ItemName;
                        }
                        else
                        {
                            itemInfo.ItemName = item1.Name;
                        }
                        itemInfo.ItemVersion = item1.Version;
                        itemInfo.ItemGrade = -1;  //等级
                        itemInfo.ItemPotency = -1;  //成分
                        dtoDataL.ItemInfo = itemInfo;
                        #region 采购—核算组织
                        UFIDA.U9.CBO.SCM.Organization.OrgBusinessRelation orgBR = UFIDA.U9.CBO.SCM.Organization.OrgBusinessRelation.Finder.Find("BusinessRelationType=25 and FromOrg.Code=@FromOrgCode", new OqlParam("FromOrgCode", org.Code));
                        if (orgBR != null)
                        {
                            //BalanceOrg	
                            //AccountOrg 核算组织
                            dtoDataL.AccountOrg = new Base.DTOs.IDCodeNameDTOData();
                            dtoDataL.AccountOrg.ID = orgBR.ToOrg.ID;
                            dtoDataL.AccountOrg.Code = orgBR.ToOrg.Code;
                        }
                        #endregion 采购—核算组织
                        //业务员
                        if (!string.IsNullOrWhiteSpace(line.PurOperCode))
                        {
                            Operators op = QueryEntity.GetOperators(org, FunSV.uStr(line.PurOperCode));

                            dtoDataL.ReqEmployee = new Base.DTOs.IDCodeNameDTOData();
                            dtoDataL.ReqEmployee.ID = op.ID;
                            dtoDataL.ReqEmployee.Code = op.Code;
                            dtoDataL.ReqEmployee.Name = op.Name;

                            dtoDataL.ReqDept = new Base.DTOs.IDCodeNameDTOData();
                            dtoDataL.ReqDept.Code = op.Dept.Code;
                            dtoDataL.ReqDept.Name = op.Dept.Name;
                        }
                        else  //部门
                        if (!string.IsNullOrWhiteSpace(line.PurDeptCode))
                        {
                            Department Dept = QueryEntity.GetDepartment(org, FunSV.uStr(line.PurDeptCode));
                            dtoDataL.ReqDept = new Base.DTOs.IDCodeNameDTOData();
                            dtoDataL.ReqDept.ID = Dept.ID;
                            dtoDataL.ReqDept.Code = Dept.Code;
                            dtoDataL.ReqDept.Name = Dept.Name;
                        }
                        //存储地点
                        UFIDA.U9.CBO.SCM.Warehouse.Warehouse wh = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(org, FunSV.uStr(line.WhCode));
                        if (wh == null)
                        {
                            //throw new Exception("编号:" + org.Code + "组织找不到编码为：" + FunSV.uStr(line.WhCode) + "的存储地点");
                        }
                        else
                        {
                            dtoDataL.Warehouse = new Base.DTOs.IDCodeNameDTOData();
                            dtoDataL.Warehouse.ID = wh.ID;
                            dtoDataL.Warehouse.Code = wh.Code;
                        }
                        // 建议价格 
                        dtoDataL.SuggestedPrice = FunSV.uDecimal(line.SuggestedPrice);
                        // 建议供应商
                        if (!string.IsNullOrWhiteSpace(line.SuggestedSupplier))
                        {
                            Supplier Supp = QueryEntity.GetSupplier(org, FunSV.uStr(line.SuggestedSupplier));
                            dtoDataL.SuggestedSupplier = new Base.DTOs.IDCodeNameDTOData();
                            dtoDataL.SuggestedSupplier.ID = Supp.ID;
                            dtoDataL.SuggestedSupplier.Code = Supp.Code;
                            dtoDataL.SuggestedSupplier.Name = Supp.Name;
                        }
                        // 项目编码
                        if (!string.IsNullOrWhiteSpace(line.Project))
                        {
                            Project Proj = QueryEntity.GetProject(org, FunSV.uStr(line.Project));
                            dtoDataL.Project = new Base.DTOs.IDCodeNameDTOData();
                            dtoDataL.Project.ID = Proj.ID;
                            dtoDataL.Project.Code = Proj.Code;
                            dtoDataL.Project.Name = Proj.Name;
                        }

                        //退货说明
                        dtoDataL.Memo = FunSV.uStr(line.Memo);

                        #region 扩展字段
                        if (line.DescFlexFieldInfo != null)
                        {
                            dtoDataL.DescFlexSegments = new Base.FlexField.DescFlexField.DescFlexSegmentsData();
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

                        dto.PRLineList.Add(dtoDataL);
                    }
                    dtoList.Add(dto);
                    #endregion 创建请购单行

                    #region 唯一性校验
                    //string StrCheck = string.Empty;
                    //foreach (PRLineMDTOData rcv in bpObj.Lines)
                    //{
                    //    if (rcv.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(rcv.DescFlexFieldInfo.U9PrivateDescSeg1))
                    //    {
                    //        PR.PurchaseRequest.PRLine rcvL = PR.PurchaseRequest.PRLine.Finder.Find("DescFlexSegments.PrivateDescSeg1=@PrivateDescSeg1", new OqlParam(rcv.DescFlexFieldInfo.U9PrivateDescSeg1));
                    //        if (rcvL != null)
                    //        {
                    //            StrCheck = StrCheck + "OA明细ID:【" + rcv.DescFlexFieldInfo.U9PrivateDescSeg1 + "】 与单号:【" + FunSV.uStr(rcvL.PR.DocNo) + "】行号:" + FunSV.uStr(rcvL.DocLineNo) + "的请购单行私有段1（OA明细ID）重复！";
                    //        }
                    //        foreach (PRLineMDTOData soL in bpObj.Lines)
                    //        {
                    //            if (soL.DocLineNo != rcv.DocLineNo && soL.DescFlexFieldInfo != null && rcv.DescFlexFieldInfo.U9PrivateDescSeg1.Equals(soL.DescFlexFieldInfo.U9PrivateDescSeg1))
                    //            {
                    //                StrCheck = StrCheck + "行号:" + FunSV.uStr(rcv.DocLineNo) + "的请购单行私有段1(OA明细ID):【" + rcv.DescFlexFieldInfo.U9PrivateDescSeg1 + "】 存在重复了！";
                    //            }
                    //        }
                    //    }
                    //    else
                    //    {

                    //        StrCheck = StrCheck + "行号:" + FunSV.uStr(rcv.DocLineNo) + "的请购单行私有段1（OA明细ID）不能为空！";
                    //    }

                    //}
                    //if (!string.IsNullOrWhiteSpace(StrCheck))
                    //{
                    //    throw new Exception(StrCheck);
                    //}
                    #endregion 唯一性校验
                    #region 调用创建请购单的服务
                    using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                    {
                        ISV.PRSV.Proxy.CreatePRSVForOtherSysProxy proxy = new ISV.PRSV.Proxy.CreatePRSVForOtherSysProxy();
                        proxy.PRDTOList = dtoList;
                        proxy.TargetOrgCode = org.Code;
                        proxy.TargetOrgName = org.Name;
                        List<ISV.PRSV.PRBizKeyDTOData> retDataC = proxy.Do();

                        foreach (ISV.PRSV.PRBizKeyDTOData T in retDataC)
                        {
                            UFIDA.U9.PR.PurchaseRequest.PR doc = UFIDA.U9.PR.PurchaseRequest.PR.Finder.Find
                                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(T.DocNo));
                            if (doc == null)
                            {
                                throw new Exception("单号" + T.DocNo + "生成失败，无法捕捉异常信息,请重试");
                            }
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            result.Status = "1"; //1.成功 .0.失败
                            result.Msg = "";
                            result.DocNo = string.Format(doc.DocNo);
                            result.ID = string.Format(FunSV.uStr(doc.ID));
                            List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                            foreach (PR.PurchaseRequest.PRLine lin in doc.PRLineList)
                            {
                                IDictionary<string, string> Lines = new Dictionary<string, string>();
                                Lines.Add("DocNo", doc.DocNo);
                                Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                                Lines.Add("Amount", lin.ReqQtyTU.ToString());
                                Lines.Add("ItemCode", lin.ItemInfo.ItemCode);
                                RetList.Add(Lines);
                            }
                            result.Data = JsonConvert.SerializeObject(RetList);
                            ApproveDoc.ApprovePR(doc, FunSV.uInt(bpObj.Status));
                        }
                        scope.Commit();
                    }
                    #endregion

                }
            }
            catch (System.Exception ex)
            {
                //PR.PurchaseRequest.PR doc = PR.PurchaseRequest.PR.Finder.FindByID(FunSV.uLong(result.ID));
                //if (doc != null)
                //{
                //    ApproveDoc.ApprovePR(doc, -1);
                //}
                result.Status = "0";
                result.Msg = "U9服务错误: " + ex.Message;
                result.DocNo = "";
                result.ID = "0";
                StackTrace = ex.StackTrace;

            }
            #endregion 新增请购单

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            string sec = "\r\n【耗时】:" + ts.TotalSeconds.ToString() + "秒";
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + sec, this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            Tools.WriteLogs("接收日志\\请购单", timeB, "新增请购单", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));
            //Tools.InsertU9Log(orgCode, "", "新增请购单", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace+sec, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return result;
        }		
	}

	#endregion
	
	
}