namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Base.Organization;
    using Base.SOB;
    using CBO.DTOs;
    using CBO.FI.BankAccount;
    using CBO.FI.CashAccount;
    using CBO.HR.Department;
    using CBO.HR.Operator;
    using CBO.SCM.Bin;
    using CBO.SCM.Enums;
    using CBO.SCM.Item;
    using Lot;
    using Newtonsoft.Json;
    using PM.ASN;
    using PM.Enums;
    using PM.Pub;
    using PM.Rcv;
    using SM.RMA;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Security.Cryptography;
    using System.Text;
    using UFIDA.U9.Base.Format;
    using UFIDA.U9.CBO.FI.Account;
    using UFIDA.U9.CBO.FI.Enums; 
    using UFIDA.U9.InvDoc.CompensationCheck;
    using UFIDA.U9.InvDoc.ItemRequest;
    using UFIDA.U9.MO.SFC.DispatchCODocApprove.Data;
    using UFSoft.UBF.AopFrame;
    using UFSoft.UBF.Business;
    using UFSoft.UBF.PL;
    using UFSoft.UBF.Transactions;
    using UFSoft.UBF.Util.Context;
    using WebApiSV.InterfaceSV;

    /// <summary>
    /// CreateRcv partial 
    /// </summary>	
    public partial class CreateRcv 
	{	
		internal BaseStrategy Select()
		{
			return new CreateRcvImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class CreateRcvImpementStrategy : BaseStrategy
	{
		public CreateRcvImpementStrategy() { }

		public override object Do(object obj)
		{						
			CreateRcv bpObj = (CreateRcv)obj;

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
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[创建收货单],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());

            #region 创建收货单服务

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<CreateRcv>(bpObj);

                    if (!FunSV.uIsNullOrEmpty(chkFields))
                    {
                        throw new Exception(chkFields);
                    }
                    #endregion 检查字段缺


                    result.SrcID = bpObj.DescFlexFieldInfo != null ? bpObj.DescFlexFieldInfo.U9PrivateDescSeg2 : "";
                    PM.Rcv.Receivement doc = null;
                    if (!string.IsNullOrWhiteSpace(bpObj.DocNo))
                    {
                        doc = PM.Rcv.Receivement.Finder.Find
                            ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(bpObj.DocNo));
                    }
                    result.SrcID = bpObj.DescFlexFieldInfo != null ? bpObj.DescFlexFieldInfo.U9PrivateDescSeg2 : "";
                    if (doc == null)
                    {
                        if (bpObj.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(bpObj.DescFlexFieldInfo.U9PrivateDescSeg2))
                        {
                            doc = PM.Rcv.Receivement.Finder.Find
                                ("Org.ID=@Org and DescFlexField.PrivateDescSeg2=@DocNo", new OqlParam(org.ID), new OqlParam(bpObj.DescFlexFieldInfo.U9PrivateDescSeg2));
                            if (doc != null)
                            {
                                #region 审核与组合返回数据
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                                result.Status = "1"; //1.成功 .0.失败
                                result.Msg = "";
                                result.DocNo = string.Format(doc.DocNo);
                                result.ID = string.Format(FunSV.uStr(doc.ID));
                                List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                                foreach (RcvLine lin in doc.RcvLines)
                                {
                                    IDictionary<string, string> Lines = new Dictionary<string, string>();
                                    Lines.Add("DocNo", doc.DocNo);
                                    Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                                    Lines.Add("outBizCode", lin.DescFlexSegments.PrivateDescSeg4);
                                    Lines.Add("ItemCode", lin.ItemInfo.ItemCode);
                                    RetList.Add(Lines);
                                }
                                result.Data = JsonConvert.SerializeObject(RetList);

                                DateTime timeE1 = DateTime.Now;
                                TimeSpan ts1 = timeE1.Subtract(timeB);
                                string sec1 = "\r\n【耗时】:" + ts1.TotalSeconds.ToString() + "秒";
                                FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
                                FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + sec1, this.GetType());
                                FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
                                Tools.WriteLogs("接收日志\\收货单", timeB, "创建收货单", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec1, JsonConvert.SerializeObject(result));

                                return result;
                                #endregion 审核与组合返回数据
                            }
                        }
                        else
                        {
                            throw new Exception("收货单私有段2（来源单ID）不能为空！");
                        }
                    }

                    if (doc == null)
                    {
                        #region 创建
                        if (FunSV.uInt(bpObj.SrcDocType) == 13)
                        {
                            #region ASN单转收货 

                            #region ASN单转收货
                            PM.ASN.Proxy.ASNToRcvBPProxy asntoRcvBPProxy = new PM.ASN.Proxy.ASNToRcvBPProxy();
                            List<string> splitTerms = new List<string>();
                            asntoRcvBPProxy.SplitTerms = splitTerms;
                            List<ASNToRcvTransDTOData> list = new List<ASNToRcvTransDTOData>();
                            foreach (RcvLineMDTOData rcv in bpObj.Lines)
                            {
                                ASNToRcvTransDTOData ASNDTOData = new ASNToRcvTransDTOData();

                                ASNLine SrcDocL = ASNLine.Finder.Find(" ASN.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(rcv.SrcDocNo)), new OqlParam(FunSV.uStr(rcv.SrcDocLineNo)));
                                if (SrcDocL == null)
                                {
                                    throw new Exception("当前组织没找不到单号为:" + FunSV.uStr(rcv.SrcDocNo) + ",行为:" + FunSV.uStr(rcv.SrcDocLineNo) + "的ASN单行！");
                                }
                                else
                                {
                                    if (FunSV.uDecimal(rcv.TransQty) == 0m)
                                    {
                                        rcv.TransQty = (SrcDocL.ShipQtyTU - SrcDocL.TotalRcvQtyTU).ToString();
                                    }
                                    if (FunSV.uDecimal(rcv.TransQty) <= 0m)
                                    {
                                        throw new Exception("当前组织单号为:" + FunSV.uStr(rcv.SrcDocNo) + ",行为:" + FunSV.uStr(rcv.SrcDocLineNo) + "的ASN单行已经全部收完货！");
                                    }
                                    else
                                    {
                                        long asnlineKey = SrcDocL.ID;
                                        ASNDTOData.ASNLineKey = asnlineKey;
                                        if (SrcDocL.SysVersion > 0)
                                        {
                                            ASNDTOData.ASNLineSysVersion = SrcDocL.SysVersion;
                                        }
                                        CBO.DTOs.DoubleQuantityData doubleQuantityData = new CBO.DTOs.DoubleQuantityData();
                                        doubleQuantityData.Amount1 = FunSV.uDecimal(rcv.TransQty);
                                        doubleQuantityData.UOM1 = new UOMInfoDTOData();
                                        doubleQuantityData.UOM1.UOMMain = SrcDocL.TradeUOM.ID;
                                        doubleQuantityData.UOM1.UOMSub = SrcDocL.TradeBaseUOM.ID;
                                        doubleQuantityData.UOM1.Rate = SrcDocL.TUToTBURate;
                                        doubleQuantityData.UOM2 = new UOMInfoDTOData();

                                        if (SrcDocL.ItemInfo.ItemID.IsDualQuantity)
                                        {
                                            doubleQuantityData.Amount2 = 0m;
                                            doubleQuantityData.UOM2.UOMMain = SrcDocL.TradeUOM2.ID;
                                            doubleQuantityData.UOM2.UOMSub = SrcDocL.TradeBaseUOM2.ID;
                                            doubleQuantityData.UOM2.Rate = SrcDocL.TUToTBURate2;
                                        }
                                        ASNDTOData.TransQty = doubleQuantityData;
                                        list.Add(ASNDTOData);
                                    }
                                }
                            }
                            asntoRcvBPProxy.ASNToRcvTransDTOs = list;
                            PM.DTOs.RcvResultDTOData rcvResultDTOData = null;
                            try
                            {
                                rcvResultDTOData = asntoRcvBPProxy.Do();
                            }
                            catch (Exception ex)
                            {
                                throw new Exception("单据生成失败，请重试." + ex.Message);
                            }
                            #endregion

                            List<string> RcvDocNos = new List<string>();
                            List<long> RcvKeyList = new List<long>();
                            try
                            {
                                using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                                {
                                    if (rcvResultDTOData != null && rcvResultDTOData.RcvKeys.Count > 0)
                                    {
                                        #region 查询
                                        foreach (long rcvKey in rcvResultDTOData.RcvKeys)
                                        {
                                            Receivement rcv = Receivement.Finder.FindByID(rcvKey);
                                            if (rcv != null)
                                            {
                                                RcvKeyList.Add(rcv.ID);
                                                RcvDocNos.Add(rcv.DocNo);
                                            }
                                        }
                                        UFIDA.U9.ISV.RCV.Proxy.QueryRCVDTOByDocNOSRVProxy Proxy6 = new ISV.RCV.Proxy.QueryRCVDTOByDocNOSRVProxy();
                                        Proxy6.RcvDocNos = RcvDocNos;
                                        List<ISV.RCV.DTO.OBAReceivementDTOData> RCVList = Proxy6.Do(org.ID);

                                        #endregion

                                        foreach (ISV.RCV.DTO.OBAReceivementDTOData dto in RCVList)
                                        {
                                            #region 单据
                                            //单据日期
                                            dto.BusinessDate = FunSV.uDateTime(bpObj.BusinessDate);
                                            //送货单号
                                            if (!string.IsNullOrWhiteSpace(bpObj.DeliverBillNo))
                                            {
                                                dto.DeliverBillNo = FunSV.uStr(bpObj.DeliverBillNo);
                                            }
                                            //备注
                                            dto.Memo = FunSV.uStr(bpObj.Memo);

                                            #endregion

                                            #region 扩展字段
                                            if (bpObj.DescFlexFieldInfo != null)
                                            {
                                                if (dto.DescFlexField == null)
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

                                            #region 单据行
                                            foreach (ISV.RCV.DTO.OBARcvLineDTOData docLine in dto.RcvLines)
                                            {
                                                //ASN线索表
                                               // ASNClewInfo SrcDocL = ASNClewInfo.Finder.Find("RcvLine.ID=@RcvLine", new OqlParam(FunSV.uStr(docLine.ID)));

                                                RcvLineExt SrcDocL = RcvLineExt.Finder.Find("RcvLine.ID=@RcvLine", new OqlParam(FunSV.uStr(docLine.ID)));
                                                foreach (RcvLineMDTOData line in bpObj.Lines)
                                                {
                                                    if (SrcDocL != null && SrcDocL.SrcASNInfo.SrcDocNo.Equals(FunSV.uStr(line.SrcDocNo)) && line.SrcDocLineNo.Equals(FunSV.uStr(SrcDocL.SrcASNInfo.SrcDocLineNo)))
                                                    {
                                                        RcvLine rcvLine = RcvLine.Finder.FindByID(SrcDocL.RcvLine.ID);
                                                        if (rcvLine != null)
                                                        {
                                                            line.DocLineNo = docLine.DocLineNo.ToString();
                                                            //Rcv.ArriveQtyTBU = decimal.Zero;     //实到数量2
                                                            //Rcv.ArriveQtyTU = FunSV.uDecimal(rcv.TransQty); // 实到数量1

                                                            #region 修改数量、
                                                            if (!string.IsNullOrWhiteSpace(line.Memo))
                                                            {
                                                                docLine.Memo = line.Memo;
                                                            }


                                                            if (SrcDocL.SrcASNInfo != null && SrcDocL.SrcASNInfo.SrcDocLine != null)
                                                            {
                                                                ASNLine aSNLine = ASNLine.Finder.FindByID(SrcDocL.SrcASNInfo.SrcDocLine.EntityID);
                                                                if (aSNLine != null)
                                                                {
                                                                    docLine.ItemInfo.ItemName = aSNLine.ItemInfo.ItemName;
                                                                }
                                                            }
                                                            //docLine.ItemInfo.ItemName = SrcDocL.ASNLine.ItemInfo.ItemName;
                                                            // 点收数量1
                                                            decimal amount = FunSV.uDecimal(line.EyeballingQtyTU);
                                                            // 点收数量1(计价单位)
                                                            decimal amountPU = FunSV.uDecimal(line.EyeballingQtyTU);
                                                            if (docLine.PriceUOM != docLine.TradeUOM)
                                                            {
                                                                if (FunSV.uDecimal(line.EyeballingQtyPU) > 0)
                                                                {
                                                                    amountPU = FunSV.uDecimal(line.EyeballingQtyPU);
                                                                    //docLine.PUToPBURate = amountPU/ amount;
                                                                    docLine.TBUToPBURate = Math.Round(amountPU / amount, 9, MidpointRounding.AwayFromZero);
                                                                    //docLine.TBUToPBURate = 1;
                                                                }
                                                                else if (FunSV.uDecimal(line.RtnFillQtyTU) > 0 && FunSV.uDecimal(line.RtnFillQtyPU) > 0)
                                                                {
                                                                    amountPU = Math.Round(FunSV.uDecimal(line.EyeballingQtyPU), 9, MidpointRounding.AwayFromZero);
                                                                    docLine.TBUToPBURate = Math.Round(FunSV.uDecimal(line.RtnFillQtyPU) / FunSV.uDecimal(line.RtnFillQtyTU), 9, MidpointRounding.AwayFromZero);
                                                                    //docLine.TBUToPBURate = 1;
                                                                }
                                                            }
                                                            if ((docLine.EyeballingQtyTU != amount || docLine.EyeballingQtyPU != amountPU))
                                                            {
                                                                //修改点收数量
                                                                docLine.EyeballingQtyTU = amount;
                                                                docLine.EyeballingQtyPU = amountPU;
                                                                docLine.EyeballingQtyCU = amount;
                                                                docLine.EyeballingQtySU = amount;
                                                                //修改实收数量
                                                                docLine.RcvQtyTU = amount;
                                                                docLine.RcvQtyPU = amountPU;
                                                                docLine.RcvQtyCU = amount;
                                                                docLine.RcvQtySU = amount;
                                                                //实到数量
                                                                docLine.ArriveQtyTU = FunSV.uDecimal(line.TransQty) > 0 ? FunSV.uDecimal(line.TransQty) : docLine.ArriveQtyTU;
                                                                docLine.ArriveQtyPU = FunSV.uDecimal(line.TransQtyPU) > 0 ? FunSV.uDecimal(line.TransQtyPU) : docLine.ArriveQtyPU;
                                                                docLine.ArriveQtyCU = FunSV.uDecimal(line.TransQty) > 0 ? FunSV.uDecimal(line.TransQty) : docLine.ArriveQtyCU;
                                                                docLine.ArriveQtySU = FunSV.uDecimal(line.TransQty) > 0 ? FunSV.uDecimal(line.TransQty) : docLine.ArriveQtySU;
                                                                //可立账数量
                                                                //docLine.CanAPConfirmQtyTU = amount;
                                                                //docLine.CanAPConfirmQtyPU = amountPU;
                                                                //docLine.CanAPConfirmQtyCU = amount;
                                                                //docLine.CanAPConfirmQtySU = amount;
                                                                //拒收数量
                                                                docLine.RejectQtyTU = docLine.ArriveQtyTU >= amount ? (docLine.ArriveQtyTU - amount) : 0;
                                                                docLine.RejectQtyPU = docLine.ArriveQtyPU >= amountPU ? (docLine.ArriveQtyPU - amountPU) : 0;
                                                                docLine.RejectQtyCU = docLine.ArriveQtyTU >= amount ? (docLine.ArriveQtyTU - amount) : 0;
                                                                docLine.RejectQtySU = docLine.ArriveQtyTU >= amount ? (docLine.ArriveQtyTU - amount) : 0;
                                                                //退补数量
                                                                docLine.RtnFillQtyTU = docLine.ArriveQtyTU >= amount ? (docLine.ArriveQtyTU - amount) : 0;
                                                                docLine.RtnFillQtyPU = docLine.ArriveQtyPU >= amountPU ? (docLine.ArriveQtyPU - amountPU) : 0;
                                                                docLine.RtnFillQtyCU = docLine.ArriveQtyTU >= amount ? (docLine.ArriveQtyTU - amount) : 0;
                                                                docLine.RtnFillQtySU = docLine.ArriveQtyTU >= amount ? (docLine.ArriveQtyTU - amount) : 0;

                                                                 
                                                                //估价金额
                                                                docLine.EvaluationMnyFC = FunSV.uDecimalF2(amountPU * docLine.EvaluationPriceCU);
                                                                docLine.EvaluationMnyTC = FunSV.uDecimalF2(amountPU * docLine.EvaluationPriceCU);
                                                                docLine.EvaluationMnyAC = FunSV.uDecimalF2(amountPU * docLine.EvaluationPriceCU);

                                                                decimal FinallyPriceFC = docLine.FinallyPriceAC * docLine.ACToFCExchRate;
                                                                if (docLine.IsPriceIncludeTax)
                                                                {
                                                                    //实收价税合计
                                                                    docLine.TotalMnyTC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceTC);
                                                                    docLine.TotalMnyFC = FunSV.uDecimalF2(docLine.RcvQtyPU * FinallyPriceFC);
                                                                    docLine.TotalMnyAC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceAC);
                                                                    //实收未税额
                                                                    docLine.TotalNetMnyTC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceTC / (1 + docLine.TaxRate));
                                                                    docLine.TotalNetMnyFC = FunSV.uDecimalF2(docLine.RcvQtyPU * FinallyPriceFC / (1 + docLine.TaxRate));
                                                                    docLine.TotalNetMnyAC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceAC / (1 + docLine.TaxRate));
                                                                    //实收税额
                                                                    docLine.TotalTaxTC = FunSV.uDecimalF2(docLine.TotalMnyTC - docLine.TotalNetMnyTC);
                                                                    docLine.TotalTaxFC = FunSV.uDecimalF2(docLine.TotalMnyFC - docLine.TotalNetMnyFC);
                                                                    docLine.TotalTaxAC = FunSV.uDecimalF2(docLine.TotalMnyAC - docLine.TotalNetMnyAC);


                                                                    //实到价税合计
                                                                    docLine.ArriveTotalMnyTC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceTC);
                                                                    docLine.ArriveTotalMnyFC = FunSV.uDecimalF2(docLine.ArriveQtyPU * FinallyPriceFC);
                                                                    docLine.ArriveTotalMnyAC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceAC);
                                                                    //实到未税额
                                                                    docLine.ArriveTotalNetMnyTC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceTC / (1 + docLine.TaxRate));
                                                                    docLine.ArriveTotalNetMnyFC = FunSV.uDecimalF2(docLine.ArriveQtyPU * FinallyPriceFC / (1 + docLine.TaxRate));
                                                                    docLine.ArriveTotalNetMnyAC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceAC / (1 + docLine.TaxRate));
                                                                    //实到税额
                                                                    docLine.ArriveTotalTaxTC = FunSV.uDecimalF2(docLine.ArriveTotalMnyTC - docLine.ArriveTotalNetMnyTC);
                                                                    docLine.ArriveTotalTaxFC = FunSV.uDecimalF2(docLine.ArriveTotalMnyFC - docLine.ArriveTotalNetMnyFC);
                                                                    docLine.ArriveTotalTaxAC = FunSV.uDecimalF2(docLine.ArriveTotalMnyAC - docLine.ArriveTotalNetMnyAC);

                                                                }
                                                                else
                                                                {
                                                                    //价格不含税 :未税金额=价格*数量; 价税合计=未税金额*（1+税率）；税额=未税金额*税率或者价税合计-未税金额
                                                                    //实收价税合计
                                                                    docLine.TotalMnyTC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceTC * (1 + docLine.TaxRate));
                                                                    docLine.TotalMnyFC = FunSV.uDecimalF2(docLine.RcvQtyPU * FinallyPriceFC * (1 + docLine.TaxRate));
                                                                    docLine.TotalMnyAC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceAC * (1 + docLine.TaxRate));
                                                                    //实收未税额
                                                                    docLine.TotalNetMnyTC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceTC);
                                                                    docLine.TotalNetMnyFC = FunSV.uDecimalF2(docLine.RcvQtyPU * FinallyPriceFC);
                                                                    docLine.TotalNetMnyAC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceAC);
                                                                    //实收税额
                                                                    docLine.TotalTaxTC = FunSV.uDecimalF2(docLine.TotalMnyTC - docLine.TotalNetMnyTC);
                                                                    docLine.TotalTaxFC = FunSV.uDecimalF2(docLine.TotalMnyFC - docLine.TotalNetMnyFC);
                                                                    docLine.TotalTaxAC = FunSV.uDecimalF2(docLine.TotalMnyAC - docLine.TotalNetMnyAC);


                                                                    //实到价税合计
                                                                    docLine.ArriveTotalMnyTC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceTC * (1 + docLine.TaxRate));
                                                                    docLine.ArriveTotalMnyFC = FunSV.uDecimalF2(docLine.ArriveQtyPU * FinallyPriceFC * (1 + docLine.TaxRate));
                                                                    docLine.ArriveTotalMnyAC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceAC * (1 + docLine.TaxRate));
                                                                    //实到未税额
                                                                    docLine.ArriveTotalNetMnyTC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceTC);
                                                                    docLine.ArriveTotalNetMnyFC = FunSV.uDecimalF2(docLine.ArriveQtyPU * FinallyPriceFC);
                                                                    docLine.ArriveTotalNetMnyAC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceAC);
                                                                    //实到税额
                                                                    docLine.ArriveTotalTaxTC = FunSV.uDecimalF2(docLine.ArriveTotalMnyTC - docLine.ArriveTotalNetMnyTC);
                                                                    docLine.ArriveTotalTaxFC = FunSV.uDecimalF2(docLine.ArriveTotalMnyFC - docLine.ArriveTotalNetMnyFC);
                                                                    docLine.ArriveTotalTaxAC = FunSV.uDecimalF2(docLine.ArriveTotalMnyAC - docLine.ArriveTotalNetMnyAC);

                                                                }
                                                                #region 修改税明细字表
                                                                foreach (UFIDA.U9.ISV.RCV.DTO.OBARcvTaxDTOData rcvTax in docLine.RcvTaxs)
                                                                {
                                                                    if (rcvTax.TaxMnyType == 1)
                                                                    {
                                                                        rcvTax.TaxMnyTC = docLine.TotalTaxTC;
                                                                        rcvTax.TaxMnyAC = docLine.TotalTaxAC;
                                                                        rcvTax.TaxMnyFC = docLine.TotalTaxFC;
                                                                    }
                                                                    else if (rcvTax.TaxMnyType == 2)
                                                                    {
                                                                        rcvTax.TaxMnyTC = docLine.ArriveTotalTaxTC;
                                                                        rcvTax.TaxMnyAC = docLine.ArriveTotalTaxAC;
                                                                        rcvTax.TaxMnyFC = docLine.ArriveTotalTaxFC;
                                                                    }
                                                                }
                                                                #endregion
                                                            }

                                                            #endregion 修改数量

                                                            #region 入库确认日期 
                                                            if (!string.IsNullOrWhiteSpace(line.ConfirmDate))
                                                            {
                                                                docLine.ConfirmDate = FunSV.uDateTime(line.ConfirmDate);
                                                            }
                                                            //入库确认日期
                                                            if (!string.IsNullOrWhiteSpace(line.ConfirmDate))
                                                            {
                                                                docLine.ArrivedTime = FunSV.uDateTime(line.ConfirmDate);
                                                            }
                                                            //存储地点
                                                            UFIDA.U9.CBO.SCM.Warehouse.Warehouse wh = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(org, FunSV.uStr(line.WhCode));
                                                            if (wh == null)
                                                            {
                                                                throw new Exception("编号:" + org.Code + "组织找不到编码为：" + FunSV.uStr(line.WhCode) + "的存储地点");
                                                            }
                                                            else
                                                            {
                                                                docLine.Wh = new PM.DTOs.BESimp4UIDTOData();
                                                                docLine.Wh.ID = wh.ID;
                                                                docLine.Wh.Code = wh.Code;
                                                                docLine.StorageType = wh.StorageType.Value;
                                                            }
                                                            #endregion

                                                            #region 批号   
                                                            LotMaster LotM = null;
                                                            if (rcvLine.ItemInfo.ItemID.InventoryInfo.LotParam != null && wh.IsLot && !string.IsNullOrWhiteSpace(line.LotCode))
                                                            {

                                                                LotM = LotMaster.Finder.Find("ItemCode=@ItemCode and LotCode=@LotCode", new OqlParam(line.ItemCode), new OqlParam(line.LotCode));

                                                                if (LotM != null)
                                                                {
                                                                    docLine.InvLot = LotM.ID;
                                                                }
                                                                docLine.InvLotCode = line.LotCode;
                                                            }
                                                            #endregion

                                                            #region 库位编码
                                                            if (!string.IsNullOrWhiteSpace(line.BinCode))
                                                            {
                                                                Bin bin = QueryEntity.GetBin(wh, line.BinCode);
                                                                docLine.RcvLineLocations = new List<ISV.RCV.DTO.OBARcvLineLocationDTOData>();
                                                                ISV.RCV.DTO.OBARcvLineLocationDTOData Locat = new ISV.RCV.DTO.OBARcvLineLocationDTOData();
                                                                Locat.LocationNo = 1;
                                                                Locat.Location = new PM.DTOs.BESimp4UIDTOData(bin.ID, bin.Code, bin.Name);


                                                                Locat.LocationQtyTBU = docLine.RcvQtyTBU;     //实到数量2
                                                                if (docLine.RcvQtyTU > 0)
                                                                {
                                                                    Locat.LocationQtyTU = docLine.RcvQtyTU; //实收数量1
                                                                }
                                                                else if (docLine.ArriveQtyTU > 0)
                                                                {
                                                                    Locat.LocationQtyTU = docLine.ArriveQtyTU;
                                                                }
                                                                if (LotM != null)
                                                                {
                                                                    Locat.InvLot = LotM.ID;
                                                                }
                                                                if (!string.IsNullOrWhiteSpace(line.LotCode))
                                                                {
                                                                    Locat.InvLotCode = LotM.LotCode;
                                                                }
                                                                docLine.RcvLineLocations.Add(Locat);
                                                            }
                                                            //库管员	 
                                                            if (!string.IsNullOrWhiteSpace(line.WhManCode))
                                                            {
                                                                Operators op = QueryEntity.GetOperators(org, FunSV.uStr(line.WhManCode));
                                                                docLine.WhMan = new PM.DTOs.BESimp4UIDTOData();
                                                                docLine.WhMan.ID = op.ID;
                                                                docLine.WhMan.Code = op.Code;
                                                            }
                                                            //业务员
                                                            if (!string.IsNullOrWhiteSpace(bpObj.PurOperCode))
                                                            {
                                                                Operators op = QueryEntity.GetOperators(org, FunSV.uStr(bpObj.PurOperCode));

                                                                docLine.PurOper = new PM.DTOs.BESimp4UIDTOData();
                                                                docLine.PurOper.ID = op.ID;
                                                                docLine.PurOper.Code = op.Code;

                                                                docLine.PurDept = new PM.DTOs.BESimp4UIDTOData();
                                                                docLine.PurDept.ID = op.Dept.ID;
                                                                docLine.PurDept.Code = op.Dept.Code;
                                                                docLine.PurDept.Name = op.Dept.Name;
                                                            }
                                                            else  //部门
                                                            if (!string.IsNullOrWhiteSpace(bpObj.PurDeptCode))
                                                            {
                                                                Department Dept = QueryEntity.GetDepartment(org, FunSV.uStr(bpObj.PurDeptCode));
                                                                docLine.PurDept = new PM.DTOs.BESimp4UIDTOData();
                                                                docLine.PurDept.ID = Dept.ID;
                                                                docLine.PurDept.Code = Dept.Code;
                                                                docLine.PurDept.Name = Dept.Name;
                                                            }
                                                            #endregion 库位编码

                                                            #region 扩展字段
                                                            if (line.DescFlexFieldInfo != null)
                                                            {
                                                                if (docLine.DescFlexSegments == null)
                                                                    docLine.DescFlexSegments = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                                                                #region 公共扩展字段
                                                                /*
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
                                                                */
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
                                                        }
                                                    }
                                                }
                                            }
                                            #endregion
                                        }
                                        UFIDA.U9.ISV.RCV.Proxy.ModifyRCVSRVProxy Proxy2 = new ISV.RCV.Proxy.ModifyRCVSRVProxy();
                                        Proxy2.RCVList = RCVList;
                                        List<PM.Rcv.ReceivementData> IDList = Proxy2.Do();

                                        #region 审核
                                        foreach (PM.Rcv.ReceivementData T in IDList)
                                        {
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                            PM.Rcv.Receivement Rvc1 = PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(T.ID));

                                            using (UFSoft.UBF.Business.ISession session = Session.Open())
                                            {
                                                foreach (RcvLine rcvLine in Rvc1.RcvLines)
                                                {

                                                    PM.PO.POLine poL = PM.PO.POLine.Finder.FindByID(rcvLine.SrcDoc.SrcDocLine.EntityID);
                                                    if (poL != null)
                                                    {
                                                        rcvLine.ItemInfo = poL.ItemInfo;
                                                        session.InList(rcvLine);
                                                    }
                                                }
                                                session.Commit();
                                            }

                                            if (Rvc1 == null)
                                            {
                                                throw new Exception("单号" + T.DocNo + "生成失败，无法捕捉异常信息,请重试");
                                            }
                                            if (!Rvc1.RcvDocType.IsLineApprove)
                                            {
                                                ApproveDoc.ApproveRcv(Rvc1, FunSV.uInt(bpObj.Status));
                                            }
                                            else
                                            {
                                                foreach (RcvLineMDTOData line in bpObj.Lines)
                                                {
                                                    RcvLine docLine = RcvLine.Finder.Find("Receivement.DocNo=@DocNo and DocLineNo=@DocLineNo"
                                                        , new OqlParam(FunSV.uStr(Rvc1.DocNo)), new OqlParam(FunSV.uInt(line.DocLineNo)));
                                                    if (docLine != null)
                                                    {
                                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                                        docLine = RcvLine.Finder.FindByID(docLine.ID);
                                                        if (!string.IsNullOrWhiteSpace(line.Status))
                                                        {
                                                            ApproveDoc.ApproveRcvLine(docLine, FunSV.uInt(line.Status));
                                                        }
                                                    }
                                                }
                                            }
                                            result.Status = "1"; //1.成功 .0.失败
                                            result.Msg = "";
                                            result.DocNo = string.Format(Rvc1.DocNo);
                                            result.ID = string.Format(FunSV.uStr(Rvc1.ID));
                                            List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                                            foreach (RcvLine lin in Rvc1.RcvLines)
                                            {
                                                IDictionary<string, string> Lines = new Dictionary<string, string>();
                                                Lines.Add("DocNo", Rvc1.DocNo);
                                                Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                                                Lines.Add("outBizCode", lin.DescFlexSegments.PrivateDescSeg4);
                                                Lines.Add("ItemCode", lin.ItemInfo.ItemCode);
                                                RetList.Add(Lines);
                                            }
                                            result.Data = JsonConvert.SerializeObject(RetList);
                                        }
                                        #endregion
                                    }
                                    scope.Commit();
                                }
                            }
                            catch (Exception ex)
                            {
                                if (RcvKeyList != null && RcvKeyList.Count > 0)
                                {
                                    UFIDA.U9.ISV.RCV.Proxy.DeleteRCVSRVProxy DeleteRCVProxy2 = new ISV.RCV.Proxy.DeleteRCVSRVProxy();
                                    DeleteRCVProxy2.RCVKeyList = RcvKeyList;
                                    DeleteRCVProxy2.Do();
                                }
                                throw new Exception(ex.Message);
                            }

                            #endregion ASN单转收货
                        }
                        else
                        {
                            #region 创建收货单数据单头

                            List<ISV.RCV.DTO.OBAReceivementDTOData> RCVList = new List<ISV.RCV.DTO.OBAReceivementDTOData>();
                            ISV.RCV.DTO.OBAReceivementDTOData dto = new ISV.RCV.DTO.OBAReceivementDTOData();
                            if (FunSV.uInt(bpObj.SrcDocType) == 8)
                            {
                                //	客户  
                                dto.RtnCustomer = new CBO.SCM.Customer.CustomerMISCInfoData();
                                dto.RtnCustomer.Customer = QueryEntity.GetCustomer(org, FunSV.uStr(bpObj.RtnCustomerCode)).ID;
                                dto.RtnCustomer.Code = FunSV.uStr(bpObj.RtnCustomerCode);
                                dto.Supplier = new CBO.SCM.Supplier.SupplierMISCInfoData();
                                dto.Supplier.Code = FunSV.uStr(bpObj.RtnCustomerCode);
                            }
                            else
                            {
                                //	供应商 
                                dto.Supplier = new CBO.SCM.Supplier.SupplierMISCInfoData();
                                dto.Supplier.Supplier = QueryEntity.GetSupplier(org, FunSV.uStr(bpObj.SupplierCode)).ID;
                                dto.Supplier.Code = FunSV.uStr(bpObj.SupplierCode);
                            }
                            //单号
                            if (!string.IsNullOrWhiteSpace(bpObj.DocNo))
                            {
                                dto.DocNo = FunSV.uStr(bpObj.DocNo);
                            }
                            dto.CreatedBy = Base.Context.LoginUser;
                            //单据日期
                            dto.BusinessDate = FunSV.uDateTime(bpObj.BusinessDate);
                            //交易币编码
                            if (!string.IsNullOrWhiteSpace(bpObj.TCCode))
                            {
                                dto.TC = new PM.DTOs.BESimp4UIDTOData();
                                dto.TC.Code = FunSV.uStr(bpObj.TCCode);
                            }
                            //核币编码
                            if (!string.IsNullOrWhiteSpace(bpObj.ACCode))
                            {
                                dto.AC = new PM.DTOs.BESimp4UIDTOData();
                                dto.AC.Code = FunSV.uStr(bpObj.ACCode);
                            }

                            //送货单号
                            if (!string.IsNullOrWhiteSpace(bpObj.DeliverBillNo))
                            {
                                dto.DeliverBillNo = FunSV.uStr(bpObj.DeliverBillNo);
                            }

                            //价格含税
                            if (!string.IsNullOrWhiteSpace(bpObj.IsTaxPrice))
                            {
                                dto.IsPriceIncludeTax = FunSV.uBool(bpObj.IsTaxPrice);
                            }
                            //来源类别  手工创建:0,采购订单:1,收货单:5,销售退回处理单:8
                            dto.SrcDocType = FunSV.uInt(bpObj.SrcDocType);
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
                            #endregion 创建收货单数据单头

                            #region 创建收货单数据行

                            int DocLineNo = 10;
                            dto.RcvLines = new List<ISV.RCV.DTO.OBARcvLineDTOData>();
                            foreach (RcvLineMDTOData rcv in bpObj.Lines)
                            {
                                ISV.RCV.DTO.OBARcvLineDTOData Rcv = new ISV.RCV.DTO.OBARcvLineDTOData();

                                UFIDA.U9.CBO.SCM.Item.ItemMaster Im = UFIDA.U9.CBO.SCM.Item.ItemMaster.Finder.Find("Org=@Org and Code=@Code", new OqlParam(orgID), new OqlParam(FunSV.uStr(rcv.ItemCode)));
                                if (Im == null)
                                {
                                    throw new Exception("当前组织没找不到料号为:" + FunSV.uStr(rcv.ItemCode) + "的料品！");
                                }
                                Rcv.SrcDocType = FunSV.uInt(bpObj.SrcDocType);
                                //来源类别   手工创建:0,采购订单:1,收货单:5,采购退货申请单 ： 6,销售退回处理单:8
                                if (FunSV.uInt(bpObj.SrcDocType) == 1)
                                {
                                    #region 来源采购订单


                                    UFIDA.U9.PM.PO.POLine poL = UFIDA.U9.PM.PO.POLine.Finder.Find(" PurchaseOrder.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(rcv.SrcDocNo)), new OqlParam(FunSV.uStr(rcv.SrcDocLineNo)));
                                    if (poL == null)
                                    {
                                        throw new Exception("当前组织没找不到单号为:" + FunSV.uStr(rcv.SrcDocNo) + ",行为:" + FunSV.uStr(rcv.SrcDocLineNo) + "的采购订单行！");
                                    }
                                    else
                                    {
                                        Rcv.ItemInfo = new CBO.SCM.Item.ItemInfoData();
                                        Rcv.ItemInfo.ItemID = poL.ItemInfo.ItemID.ID;
                                        Rcv.ItemInfo.ItemCode = poL.ItemInfo.ItemCode;
                                        Rcv.ItemInfo.ItemName = FunSV.uStr(poL.ItemInfo.ItemName);
                                        //BalanceOrg	结算组织
                                        dto.BalanceOrg = new PM.DTOs.BESimp4UIDTOData();
                                        dto.BalanceOrg.ID = poL.PurchaseOrder.SettleOrg.ID;
                                        dto.BalanceOrg.Code = poL.PurchaseOrder.SettleOrg.Code;
                                        //AccountOrg 核算组织
                                        dto.AccountOrg = new PM.DTOs.BESimp4UIDTOData();
                                        dto.AccountOrg.ID = poL.PurchaseOrder.AccountOrg.ID;
                                        dto.AccountOrg.Code = poL.PurchaseOrder.AccountOrg.Code;

                                        dto.IsPriceIncludeTax = poL.PurchaseOrder.IsPriceIncludeTax;
                                        Rcv.IsPriceIncludeTax = poL.PurchaseOrder.IsPriceIncludeTax;

                                        //交易币编码 
                                        dto.TC = new PM.DTOs.BESimp4UIDTOData();
                                        dto.TC.Code = poL.PurchaseOrder.TC.Code;
                                        //核币编码 
                                        dto.AC = new PM.DTOs.BESimp4UIDTOData();
                                        dto.AC.Code = poL.PurchaseOrder.AC.Code;
                                        //SubLineNo 

                                        UFIDA.U9.PM.PO.POShipLine POShipL = UFIDA.U9.PM.PO.POShipLine.Finder.Find("POLine.ID = @POLine", new OqlParam(poL.ID));

                                        if (!string.IsNullOrWhiteSpace((rcv.SrcDocSubLineNo)))
                                        {
                                            POShipL = UFIDA.U9.PM.PO.POShipLine.Finder.Find("POLine.ID = @POLine and SubLineNo = @SubLineNo", new OqlParam(poL.ID), new OqlParam(rcv.SrcDocSubLineNo));
                                            if (POShipL == null)
                                            {
                                                throw new Exception("编号:" + org.Code + "组织没找不到单号为:" + FunSV.uStr(rcv.SrcDocNo) + ",行号为:" + FunSV.uStr(rcv.SrcDocLineNo) + ",源单据子行号为:" + FunSV.uStr(rcv.SrcDocSubLineNo) + "的采购订单子行！");
                                            }
                                        }

                                        //来源类别       手工创建:	0   采购订单:	1
                                        Rcv.SrcDocType = 1;
                                        //源单据版本
                                        Rcv.SrcSysVersion = poL.PurchaseOrder.SysVersion;
                                        //来源单据
                                        Rcv.SrcDoc = new UFIDA.U9.CBO.SCM.PropertyTypes.SrcDocInfoData();
                                        //源单据
                                        Rcv.SrcDoc.SrcDoc = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcDoc.SrcDoc.EntityID = poL.PurchaseOrder.ID;
                                        Rcv.SrcDoc.SrcDoc.EntityType = "UFIDA.U9.PM.PO.PurchaseOrder";
                                        //源单业务类型
                                        Rcv.SrcDoc.SrcDocTransType = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcDoc.SrcDocTransType.EntityID = poL.PurchaseOrder.DocumentType.ID;
                                        Rcv.SrcDoc.SrcDocTransType.EntityType = "UFIDA.U9.PM.Pub.PODocType";
                                        //源单据日期
                                        Rcv.SrcDoc.SrcDocDate = poL.PurchaseOrder.BusinessDate;
                                        //源单据行
                                        Rcv.SrcDoc.SrcDocLine = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcDoc.SrcDocLine.EntityID = poL.ID;
                                        Rcv.SrcDoc.SrcDocLine.EntityType = "UFIDA.U9.PM.PO.POLine";
                                        //源单据行号
                                        Rcv.SrcDoc.SrcDocLineNo = poL.DocLineNo;
                                        //来源单据号
                                        Rcv.SrcDoc.SrcDocNo = poL.PurchaseOrder.DocNo;
                                        //源单组织
                                        Rcv.SrcDoc.SrcDocOrg = poL.PurchaseOrder.Org.ID;
                                        //源单业务类型
                                        Rcv.SrcDoc.SrcDocBusiType = poL.PurchaseOrder.BizType.Value;
                                        //源单据版本
                                        Rcv.SrcDoc.SrcDocVer = poL.PurchaseOrder.Version;
                                        if (POShipL != null)
                                        {
                                            //源单子行
                                            Rcv.SrcDoc.SrcDocSubLine = new Base.PropertyTypes.BizEntityKeyData();
                                            Rcv.SrcDoc.SrcDocSubLine.EntityID = POShipL.ID;
                                            Rcv.SrcDoc.SrcDocSubLine.EntityType = "UFIDA.U9.PM.PO.POShipLine";
                                            //源单子行号
                                            Rcv.SrcDoc.SrcDocSubLineNo = POShipL.SubLineNo;
                                        }

                                        //源采购订单
                                        Rcv.SrcPO = new UFIDA.U9.CBO.SCM.PropertyTypes.SrcDocInfoData();
                                        //源单据
                                        Rcv.SrcPO.SrcDoc = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcPO.SrcDoc.EntityID = poL.PurchaseOrder.ID;
                                        Rcv.SrcPO.SrcDoc.EntityType = "UFIDA.U9.PM.PO.PurchaseOrder";
                                        //源单业务类型
                                        Rcv.SrcPO.SrcDocTransType = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcPO.SrcDocTransType.EntityID = poL.PurchaseOrder.DocumentType.ID;
                                        Rcv.SrcPO.SrcDocTransType.EntityType = "UFIDA.U9.PM.Pub.PODocType";
                                        //源单据日期
                                        Rcv.SrcPO.SrcDocDate = poL.PurchaseOrder.BusinessDate;
                                        //源单据行
                                        Rcv.SrcPO.SrcDocLine = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcPO.SrcDocLine.EntityID = poL.ID;
                                        //源单据行号
                                        Rcv.SrcPO.SrcDocLineNo = poL.DocLineNo;
                                        //来源单据号
                                        Rcv.SrcPO.SrcDocNo = poL.PurchaseOrder.DocNo;
                                        //源单组织
                                        Rcv.SrcPO.SrcDocOrg = poL.PurchaseOrder.Org.ID;
                                        //源单业务类型
                                        Rcv.SrcPO.SrcDocBusiType = poL.PurchaseOrder.BizType.Value;
                                        //源单据版本
                                        Rcv.SrcPO.SrcDocVer = poL.PurchaseOrder.Version;
                                        //套件是否成套收货
                                        Rcv.IsKitWholeSet = false;
                                        //收货方式
                                        Rcv.ChargeType = 0;
                                        //数量类型
                                        Rcv.QuantityType = 0;
                                        if (POShipL != null)
                                        {
                                            //源单子行
                                            Rcv.SrcPO.SrcDocSubLine = new Base.PropertyTypes.BizEntityKeyData();
                                            Rcv.SrcPO.SrcDocSubLine.EntityID = POShipL.ID;
                                            Rcv.SrcPO.SrcDocSubLine.EntityType = "UFIDA.U9.PM.PO.POShipLine";
                                            //源单子行号
                                            Rcv.SrcPO.SrcDocSubLineNo = POShipL.SubLineNo;
                                        }
                                        //料品 
                                        Rcv.ItemInfo = new CBO.SCM.Item.ItemInfoData();
                                        Rcv.ItemInfo.ItemID = poL.ItemInfo.ItemID.ID;
                                        Rcv.ItemInfo.ItemCode = poL.ItemInfo.ItemCode;
                                        Rcv.ItemInfo.ItemName = poL.ItemInfo.ItemName;
                                        //价格含税
                                        Rcv.IsPriceIncludeTax = poL.PurchaseOrder.IsPriceIncludeTax;


                                        Rcv.ArriveQtyTBU = decimal.Zero;     //实到数量2
                                        Rcv.ArriveQtyTU = FunSV.uDecimal(rcv.TransQty); // 实到数量1

                                        // Rcv.PlanQtyTU = poL.PurQtyTU;        //计划到货量
                                        //价格来源
                                        Rcv.PriceSource = 3;
                                        Rcv.SrcFinallyPriceAC = poL.FinallyPriceAC;//来源系统价
                                        Rcv.SrcFinallyPriceTC = poL.FinallyPriceTC;//来源系统价
                                                                                   //汇率是否从来源带入
                                        Rcv.IsTCToACRateFromSrc = true;
                                        //来源单据汇率类型
                                        //Rcv.SrcDocExchRateType = poL.rate;
                                        Rcv.SysPriceTC = poL.SystemPriceTC;//系统价
                                        Rcv.OrderPriceTC = poL.OrderPriceTC;//定价
                                        Rcv.FinallyPriceTC = poL.FinallyPriceTC;//最终价
                                        Rcv.SysState = UFSoft.UBF.PL.Engine.ObjectState.Inserted;
                                        if (poL.IsPresent)
                                        {
                                            Rcv.IsPresent = true;      //赠品
                                            Rcv.FreeReason = -1;       //免费品原因
                                            Rcv.FreeType = 0;          //免费品类型
                                        }
                                        //计价单位
                                        if (poL.PriceUOM != null)
                                        {
                                            Rcv.PriceUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.PriceUOM.ID = poL.PriceUOM.ID;
                                            Rcv.PriceUOM.Code = poL.PriceUOM.Code;
                                        }
                                        //库存单位
                                        if (poL.StoreUOM != null)
                                        {
                                            Rcv.StoreUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.StoreUOM.ID = poL.StoreUOM.ID;
                                            Rcv.StoreUOM.Code = poL.StoreUOM.Code;
                                        }
                                        //采购单位
                                        if (poL.TradeUOM != null)
                                        {
                                            Rcv.TradeUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.TradeUOM.ID = poL.TradeUOM.ID;
                                            Rcv.TradeUOM.Code = poL.TradeUOM.Code;
                                        }
                                        //成本单位
                                        if (poL.CostUOM != null)
                                        {
                                            Rcv.CostUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.CostUOM.ID = poL.CostUOM.ID;
                                            Rcv.CostUOM.Code = poL.CostUOM.Code;
                                        }
                                        //采购基准单位
                                        if (poL.TradeBaseUOM != null)
                                        {
                                            Rcv.TradeBaseUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.TradeBaseUOM.ID = poL.TradeBaseUOM.ID;
                                            Rcv.TradeBaseUOM.Code = poL.TradeBaseUOM.Code;
                                        }
                                        //成本基准单位
                                        if (poL.CostBaseUOM != null)
                                        {
                                            Rcv.CostBaseUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.CostBaseUOM.ID = poL.CostBaseUOM.ID;
                                            Rcv.CostBaseUOM.Code = poL.CostBaseUOM.Code;
                                        }
                                    }
                                    #endregion 来源采购订单
                                }
                                else if (FunSV.uInt(bpObj.SrcDocType) == 5)
                                {
                                    #region 收货单
                                    RcvLine rcvL = RcvLine.Finder.Find("Receivement.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(rcv.SrcDocNo)), new OqlParam(FunSV.uStr(rcv.SrcDocLineNo)));

                                    if (rcvL == null)
                                    {
                                        throw new Exception("当前组织没找不到单号为:" + FunSV.uStr(rcv.SrcDocNo) + ",行为:" + FunSV.uStr(rcv.SrcDocLineNo) + "的收货单行！");
                                    }
                                    else
                                    {
                                        Rcv.ItemInfo = new CBO.SCM.Item.ItemInfoData();
                                        Rcv.ItemInfo.ItemID = rcvL.ItemInfo.ItemID.ID;
                                        Rcv.ItemInfo.ItemCode = rcvL.ItemInfo.ItemCode;
                                        Rcv.ItemInfo.ItemName = FunSV.uStr(rcvL.ItemInfo.ItemName);
                                        //BalanceOrg	结算组织
                                        dto.BalanceOrg = new PM.DTOs.BESimp4UIDTOData();
                                        dto.BalanceOrg.ID = rcvL.AccountOrg.ID;
                                        dto.BalanceOrg.Code = rcvL.AccountOrg.Code;
                                        //AccountOrg 核算组织
                                        dto.AccountOrg = new PM.DTOs.BESimp4UIDTOData();
                                        dto.AccountOrg.ID = rcvL.AccountOrg.ID;
                                        dto.AccountOrg.Code = rcvL.AccountOrg.Code;

                                        //交易币编码 
                                        dto.TC = new PM.DTOs.BESimp4UIDTOData();
                                        dto.TC.Code = rcvL.Receivement.TC.Code;
                                        //核币编码 
                                        dto.AC = new PM.DTOs.BESimp4UIDTOData();
                                        dto.AC.Code = rcvL.Receivement.AC.Code;

                                        dto.IsPriceIncludeTax = rcvL.Receivement.IsPriceIncludeTax;
                                        Rcv.IsPriceIncludeTax = rcvL.Receivement.IsPriceIncludeTax;
                                        //来源类别   手工创建:0,采购订单:1,收货单:5,销售退回处理单:8 
                                        Rcv.SrcDocType = 5;
                                        //源单据版本
                                        Rcv.SrcSysVersion = rcvL.Receivement.SysVersion;
                                        //来源单据
                                        Rcv.SrcDoc = new UFIDA.U9.CBO.SCM.PropertyTypes.SrcDocInfoData();
                                        //源单据
                                        Rcv.SrcDoc.SrcDoc = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcDoc.SrcDoc.EntityID = rcvL.Receivement.ID;
                                        Rcv.SrcDoc.SrcDoc.EntityType = "UFIDA.U9.PM.Rcv.Receivement";
                                        //源单业务类型
                                        Rcv.SrcDoc.SrcDocTransType = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcDoc.SrcDocTransType.EntityID = rcvL.Receivement.RcvDocType.ID;
                                        Rcv.SrcDoc.SrcDocTransType.EntityType = "UFIDA.U9.PM.Pub.RcvDocType";
                                        //源单据日期
                                        Rcv.SrcDoc.SrcDocDate = rcvL.Receivement.BusinessDate;
                                        //源单据行
                                        Rcv.SrcDoc.SrcDocLine = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcDoc.SrcDocLine.EntityID = rcvL.ID;
                                        Rcv.SrcDoc.SrcDoc.EntityType = "UFIDA.U9.PM.Rcv.RcvLine";
                                        //源单据行号
                                        Rcv.SrcDoc.SrcDocLineNo = rcvL.DocLineNo;
                                        //来源单据号
                                        Rcv.SrcDoc.SrcDocNo = rcvL.Receivement.DocNo;
                                        //源单组织
                                        Rcv.SrcDoc.SrcDocOrg = rcvL.Receivement.Org.ID;
                                        //源单业务类型
                                        Rcv.SrcDoc.SrcDocBusiType = rcvL.Receivement.DocType.BusinessType.Value;
                                        //源单据版本
                                        Rcv.SrcDoc.SrcDocVer = rcvL.Receivement.Version;
                                        //收货方式
                                        Rcv.ChargeType = -1;
                                        //数量类型
                                        Rcv.QuantityType = -1;
                                        //转RMA类型 凭单制
                                        Rcv.RCVToRMAType = rcvL.RCVToRMAType.Value;
                                        Rcv.FreeType = rcvL.FreeType.Value;
                                        Rcv.FreeReason = rcvL.FreeReason.Value;

                                        //料品 
                                        Rcv.ItemInfo = new CBO.SCM.Item.ItemInfoData();
                                        Rcv.ItemInfo.ItemID = rcvL.ItemInfo.ItemID.ID;
                                        Rcv.ItemInfo.ItemCode = rcvL.ItemInfo.ItemCode;
                                        Rcv.ItemInfo.ItemName = rcvL.ItemInfo.ItemName;
                                        //价格含税
                                        //Rcv.IsPriceIncludeTax = false; 
                                        Rcv.ArriveQtyTBU = decimal.Zero;     //实到数量2
                                        Rcv.ArriveQtyTU = FunSV.uDecimal(rcv.TransQty); // 实到数量1

                                        //Rcv.PlanQtyTU = rcvL.PlanQtyTU;        //计划到货量
                                        //价格来源
                                        Rcv.PriceSource = 3;
                                        Rcv.SrcFinallyPriceAC = rcvL.SrcFinallyPriceAC;//来源系统价
                                        Rcv.SrcFinallyPriceTC = rcvL.SrcFinallyPriceTC;//来源系统价

                                        //汇率是否从来源带入
                                        Rcv.IsTCToACRateFromSrc = true;
                                        //来源单据汇率类型
                                        //Rcv.SrcDocExchRateType = poL.rate;
                                        Rcv.SysPriceTC = rcvL.SysPriceTC;//系统价
                                        Rcv.OrderPriceTC = rcvL.OrderPriceTC;//定价
                                        Rcv.FinallyPriceTC = rcvL.FinallyPriceTC;//最终价
                                        Rcv.SysState = UFSoft.UBF.PL.Engine.ObjectState.Inserted;


                                        //计价单位
                                        if (rcvL.PriceUOM != null)
                                        {
                                            Rcv.PriceUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.PriceUOM.ID = rcvL.PriceUOM.ID;
                                            Rcv.PriceUOM.Code = rcvL.PriceUOM.Code;
                                        }
                                        //库存单位
                                        if (rcvL.StoreUOM != null)
                                        {
                                            Rcv.StoreUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.StoreUOM.ID = rcvL.StoreUOM.ID;
                                            Rcv.StoreUOM.Code = rcvL.StoreUOM.Code;
                                        }
                                        //采购单位
                                        if (rcvL.TradeUOM != null)
                                        {
                                            Rcv.TradeUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.TradeUOM.ID = rcvL.TradeUOM.ID;
                                            Rcv.TradeUOM.Code = rcvL.TradeUOM.Code;
                                        }
                                        //成本单位
                                        if (rcvL.CostUOM != null)
                                        {
                                            Rcv.CostUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.CostUOM.ID = rcvL.CostUOM.ID;
                                            Rcv.CostUOM.Code = rcvL.CostUOM.Code;
                                        }
                                        //采购基准单位
                                        if (rcvL.TradeBaseUOM != null)
                                        {
                                            Rcv.TradeBaseUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.TradeBaseUOM.ID = rcvL.TradeBaseUOM.ID;
                                            Rcv.TradeBaseUOM.Code = rcvL.TradeBaseUOM.Code;
                                        }
                                        //成本基准单位
                                        if (rcvL.CostBaseUOM != null)
                                        {
                                            Rcv.CostBaseUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.CostBaseUOM.ID = rcvL.CostBaseUOM.ID;
                                            Rcv.CostBaseUOM.Code = rcvL.CostBaseUOM.Code;
                                        }
                                    }
                                    #endregion 收货单
                                }
                                else if (FunSV.uInt(bpObj.SrcDocType) == 6)
                                {
                                    #region 采购退货申请单	6
                                    UFIDA.U9.PM.Rtn.RtnLine rmaL = PM.Rtn.RtnLine.Finder.Find("Rtn.DocNo=@DocNo and RtnLineNO=@DocLineNo", new OqlParam(FunSV.uStr(rcv.SrcDocNo)), new OqlParam(FunSV.uStr(rcv.SrcDocLineNo)));

                                    if (rmaL == null)
                                    {
                                        throw new Exception("当前组织没找不到单号为:" + FunSV.uStr(rcv.SrcDocNo) + ",行为:" + FunSV.uStr(rcv.SrcDocLineNo) + "的销售退回处理单行！");
                                    }
                                    else
                                    {
                                        Rcv.ItemInfo = new CBO.SCM.Item.ItemInfoData();
                                        Rcv.ItemInfo.ItemID = rmaL.ItemInfo.ItemID.ID;
                                        Rcv.ItemInfo.ItemCode = rmaL.ItemInfo.ItemCode;
                                        Rcv.ItemInfo.ItemName = FunSV.uStr(rmaL.ItemInfo.ItemName);
                                        //BalanceOrg	结算组织
                                        dto.BalanceOrg = new PM.DTOs.BESimp4UIDTOData();
                                        dto.BalanceOrg.ID = rmaL.AccountOrg.ID;
                                        dto.BalanceOrg.Code = rmaL.AccountOrg.Code;
                                        //AccountOrg 核算组织
                                        dto.AccountOrg = new PM.DTOs.BESimp4UIDTOData();
                                        dto.AccountOrg.ID = rmaL.Rtn.AccountOrg.ID;
                                        dto.AccountOrg.Code = rmaL.Rtn.AccountOrg.Code;

                                        //交易币编码 
                                        dto.TC = new PM.DTOs.BESimp4UIDTOData();
                                        dto.TC.Code = rmaL.TC.Code;
                                        //核币编码 
                                        dto.AC = new PM.DTOs.BESimp4UIDTOData();
                                        dto.AC.Code = rmaL.AC.Code;

                                        dto.IsPriceIncludeTax = rmaL.Rtn.IsPriceIncludeTax;
                                        Rcv.IsPriceIncludeTax = rmaL.Rtn.IsPriceIncludeTax;
                                        //来源类别       采购退货申请单	6
                                        Rcv.SrcDocType = 6;
                                        dto.SrcDocType = 6;
                                        //源单据版本
                                        Rcv.SrcSysVersion = rmaL.Rtn.SysVersion;
                                        //来源单据
                                        Rcv.SrcDoc = new UFIDA.U9.CBO.SCM.PropertyTypes.SrcDocInfoData();
                                        //源单据
                                        Rcv.SrcDoc.SrcDoc = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcDoc.SrcDoc.EntityID = rmaL.Rtn.ID;
                                        Rcv.SrcDoc.SrcDoc.EntityType = "UFIDA.U9.PM.Rtn.Rtn";
                                        //源单业务类型
                                        Rcv.SrcDoc.SrcDocTransType = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcDoc.SrcDocTransType.EntityID = rmaL.Rtn.RtnDocType.ID;
                                        Rcv.SrcDoc.SrcDocTransType.EntityType = "UFIDA.U9.PM.Rtn.RtnDocType";
                                        //源单据日期
                                        Rcv.SrcDoc.SrcDocDate = rmaL.Rtn.BusinessDate;
                                        //源单据行
                                        Rcv.SrcDoc.SrcDocLine = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcDoc.SrcDocLine.EntityID = rmaL.ID;
                                        Rcv.SrcDoc.SrcDocLine.EntityType = "UFIDA.U9.PM.Rtn.RtnLine";
                                        //源单据行号
                                        Rcv.SrcDoc.SrcDocLineNo = rmaL.RtnLineNO;
                                        //来源单据号
                                        Rcv.SrcDoc.SrcDocNo = rmaL.Rtn.DocNo;
                                        //源单组织
                                        Rcv.SrcDoc.SrcDocOrg = rmaL.Rtn.Org.ID;
                                        //源单业务类型
                                        Rcv.SrcDoc.SrcDocBusiType = rmaL.Rtn.RtnDocType.BusinessType.Value;
                                        //源单据版本
                                        Rcv.SrcDoc.SrcDocVer = rmaL.Rtn.Version;

                                        //套件是否成套收货
                                        Rcv.IsKitWholeSet = false;
                                        //收货方式
                                        Rcv.ChargeType = -1;
                                        //数量类型
                                        Rcv.QuantityType = -1;

                                        //料品 
                                        Rcv.ItemInfo = new CBO.SCM.Item.ItemInfoData();
                                        Rcv.ItemInfo.ItemID = rmaL.ItemInfo.ItemID.ID;
                                        Rcv.ItemInfo.ItemCode = rmaL.ItemInfo.ItemCode;
                                        Rcv.ItemInfo.ItemName = rmaL.ItemInfo.ItemName;
                                        //Rcv.RcvProcedure = rmaL.ItemInfo.ItemID.PurchaseInfo.ReceiptMode.Value;
                                        //价格含税
                                        //Rcv.IsPriceIncludeTax = false; 
                                        Rcv.ArriveQtyTBU = decimal.Zero;     //实到数量2
                                        Rcv.ArriveQtyTU = FunSV.uDecimal(rcv.TransQty); // 实到数量1

                                        //Rcv.PlanQtyTU = rmaL.ApplyQtyTU1;        //计划到货量
                                        //价格来源
                                        Rcv.PriceSource = 3;
                                        Rcv.SrcFinallyPriceAC = rmaL.RtnPriceTC;//来源系统价
                                        Rcv.SrcFinallyPriceTC = rmaL.RtnPriceTC;//来源系统价
                                                                                //汇率是否从来源带入
                                        Rcv.IsTCToACRateFromSrc = true;
                                        //来源单据汇率类型
                                        //Rcv.SrcDocExchRateType = poL.rate;
                                        Rcv.SysPriceTC = rmaL.RtnPriceTC;//系统价
                                        Rcv.OrderPriceTC = rmaL.RtnPriceTC;//定价
                                        Rcv.FinallyPriceTC = rmaL.RtnPriceTC;//最终价
                                        Rcv.SysState = UFSoft.UBF.PL.Engine.ObjectState.Inserted;


                                        //计价单位
                                        if (rmaL.PriceUOM != null)
                                        {
                                            Rcv.PriceUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.PriceUOM.ID = rmaL.PriceUOM.ID;
                                            Rcv.PriceUOM.Code = rmaL.PriceUOM.Code;
                                        }
                                        //库存单位
                                        if (rmaL.StoreUOM != null)
                                        {
                                            Rcv.StoreUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.StoreUOM.ID = rmaL.StoreUOM.ID;
                                            Rcv.StoreUOM.Code = rmaL.StoreUOM.Code;
                                        }
                                        //采购单位
                                        if (rmaL.PriceUOM != null)
                                        {
                                            Rcv.TradeUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.TradeUOM.ID = rmaL.PriceUOM.ID;
                                            Rcv.TradeUOM.Code = rmaL.PriceUOM.Code;
                                        }
                                        //成本单位
                                        if (rmaL.ItemInfo.ItemID.CostUOM != null)
                                        {
                                            Rcv.CostUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.CostUOM.ID = rmaL.ItemInfo.ItemID.CostUOM.ID;
                                            Rcv.CostUOM.Code = rmaL.ItemInfo.ItemID.CostUOM.Code;
                                        }
                                        //成本基准单位
                                        if (rmaL.ItemInfo.ItemID.CostUOM != null)
                                        {
                                            Rcv.CostBaseUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.CostBaseUOM.ID = rmaL.ItemInfo.ItemID.CostUOM.ID;
                                            Rcv.CostBaseUOM.Code = rmaL.ItemInfo.ItemID.CostUOM.Code;
                                        }
                                    }
                                    #endregion 销售退回处理单
                                }
                                else if (FunSV.uInt(bpObj.SrcDocType) == 8)
                                {
                                    #region 销售退回处理单
                                    RMALine rmaL = RMALine.Finder.Find("RMA.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(rcv.SrcDocNo)), new OqlParam(FunSV.uStr(rcv.SrcDocLineNo)));

                                    if (rmaL == null)
                                    {
                                        throw new Exception("当前组织没找不到单号为:" + FunSV.uStr(rcv.SrcDocNo) + ",行为:" + FunSV.uStr(rcv.SrcDocLineNo) + "的销售退回处理单行！");
                                    }
                                    else
                                    {
                                        Rcv.ItemInfo = new CBO.SCM.Item.ItemInfoData();
                                        Rcv.ItemInfo.ItemID = rmaL.ItemInfo.ItemID.ID;
                                        Rcv.ItemInfo.ItemCode = rmaL.ItemInfo.ItemCode;
                                        Rcv.ItemInfo.ItemName = FunSV.uStr(rmaL.ItemInfo.ItemName);

                                        //BalanceOrg	结算组织
                                        dto.BalanceOrg = new PM.DTOs.BESimp4UIDTOData();
                                        dto.BalanceOrg.ID = rmaL.RMA.SettlementOrg.ID;
                                        dto.BalanceOrg.Code = rmaL.RMA.SettlementOrg.Code;
                                        //AccountOrg 核算组织
                                        dto.AccountOrg = new PM.DTOs.BESimp4UIDTOData();
                                        dto.AccountOrg.ID = rmaL.RMA.AccountOrg.ID;
                                        dto.AccountOrg.Code = rmaL.RMA.AccountOrg.Code;
                                        //交易币编码 
                                        dto.TC = new PM.DTOs.BESimp4UIDTOData();
                                        dto.TC.Code = rmaL.TC.Code;
                                        //核币编码 
                                        dto.AC = new PM.DTOs.BESimp4UIDTOData();
                                        dto.AC.Code = rmaL.AC.Code;

                                        //来源类别       手工创建:	0   采购订单:	1 销售退回处理单	8
                                        Rcv.SrcDocType = 8;
                                        //源单据版本
                                        Rcv.SrcSysVersion = rmaL.RMA.SysVersion;
                                        //来源单据
                                        Rcv.SrcDoc = new UFIDA.U9.CBO.SCM.PropertyTypes.SrcDocInfoData();
                                        //源单据
                                        Rcv.SrcDoc.SrcDoc = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcDoc.SrcDoc.EntityID = rmaL.RMA.ID;
                                        Rcv.SrcDoc.SrcDoc.EntityType = "UFIDA.U9.SM.RMA.RMA";
                                        //源单业务类型
                                        Rcv.SrcDoc.SrcDocTransType = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcDoc.SrcDocTransType.EntityID = rmaL.RMA.DocumentType.ID;
                                        Rcv.SrcDoc.SrcDocTransType.EntityType = "UFIDA.U9.SM.RMA.RMADocType";
                                        //源单据日期
                                        Rcv.SrcDoc.SrcDocDate = rmaL.RMA.BusinessDate;
                                        //源单据行
                                        Rcv.SrcDoc.SrcDocLine = new Base.PropertyTypes.BizEntityKeyData();
                                        Rcv.SrcDoc.SrcDocLine.EntityID = rmaL.ID;
                                        Rcv.SrcDoc.SrcDocLine.EntityType = "UFIDA.U9.SM.RMA.RMALine";
                                        //源单据行号
                                        Rcv.SrcDoc.SrcDocLineNo = rmaL.DocLineNo;
                                        //来源单据号
                                        Rcv.SrcDoc.SrcDocNo = rmaL.RMA.DocNo;
                                        //源单组织
                                        Rcv.SrcDoc.SrcDocOrg = rmaL.RMA.Org.ID;
                                        //源单业务类型
                                        Rcv.SrcDoc.SrcDocBusiType = rmaL.RMA.DocumentType.BusinessType.Value;
                                        //源单据版本
                                        Rcv.SrcDoc.SrcDocVer = rmaL.RMA.Version;

                                        //套件是否成套收货
                                        Rcv.IsKitWholeSet = false;
                                        //收货方式
                                        Rcv.ChargeType = -1;
                                        //数量类型
                                        Rcv.QuantityType = -1;
                                        //转RMA类型 凭单制
                                        Rcv.RCVToRMAType = 0;
                                        Rcv.FreeType = rmaL.FreeType.Value;
                                        Rcv.FreeReason = rmaL.FreeReason.Value;
                                        //料品 
                                        Rcv.ItemInfo = new CBO.SCM.Item.ItemInfoData();
                                        Rcv.ItemInfo.ItemID = rmaL.ItemInfo.ItemID.ID;
                                        Rcv.ItemInfo.ItemCode = rmaL.ItemInfo.ItemCode;
                                        Rcv.ItemInfo.ItemName = rmaL.ItemInfo.ItemName;
                                        // Rcv.RcvProcedure = rmaL.ItemInfo.ItemID.PurchaseInfo.ReceiptMode.Value;
                                        //价格含税
                                        //Rcv.IsPriceIncludeTax = false; 
                                        Rcv.ArriveQtyTBU = decimal.Zero;     //实到数量2
                                        Rcv.ArriveQtyTU = FunSV.uDecimal(rcv.TransQty); // 实到数量1

                                        //Rcv.PlanQtyTU = rmaL.ApplyQtyTU1;        //计划到货量
                                        //价格来源
                                        Rcv.PriceSource = 3;
                                        Rcv.SrcFinallyPriceAC = rmaL.OrderPrice;//来源系统价
                                        Rcv.SrcFinallyPriceTC = rmaL.OrderPrice;//来源系统价
                                                                                //汇率是否从来源带入
                                        Rcv.IsTCToACRateFromSrc = true;
                                        //来源单据汇率类型
                                        //Rcv.SrcDocExchRateType = poL.rate;

                                        Rcv.EvaluationPriceCU = rmaL.OrderPrice;//系统价
                                        Rcv.EvaluationPricePU = rmaL.OrderPrice;//系统价
                                        Rcv.SysPriceTC = rmaL.OrderPrice;//系统价
                                        Rcv.OrderPriceTC = rmaL.OrderPrice;//定价
                                        Rcv.FinallyPriceTC = rmaL.OrderPrice;//最终价
                                        Rcv.SysState = UFSoft.UBF.PL.Engine.ObjectState.Inserted;

                                        //计价单位
                                        if (rmaL.PU != null)
                                        {
                                            Rcv.PriceUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.PriceUOM.ID = rmaL.PU.ID;
                                            Rcv.PriceUOM.Code = rmaL.PU.Code;
                                        }
                                        //库存单位
                                        if (rmaL.IU != null)
                                        {
                                            Rcv.StoreUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.StoreUOM.ID = rmaL.IU.ID;
                                            Rcv.StoreUOM.Code = rmaL.IU.Code;
                                        }
                                        //采购单位
                                        if (rmaL.TU != null)
                                        {
                                            Rcv.TradeUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.TradeUOM.ID = rmaL.TU.ID;
                                            Rcv.TradeUOM.Code = rmaL.TU.Code;
                                        }
                                        //成本单位
                                        if (rmaL.ItemInfo.ItemID.CostUOM != null)
                                        {
                                            Rcv.CostUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.CostUOM.ID = rmaL.ItemInfo.ItemID.CostUOM.ID;
                                            Rcv.CostUOM.Code = rmaL.ItemInfo.ItemID.CostUOM.Code;
                                        }
                                        //采购基准单位
                                        if (rmaL.Tbmu != null)
                                        {
                                            Rcv.TradeBaseUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.TradeBaseUOM.ID = rmaL.Tbmu.ID;
                                            Rcv.TradeBaseUOM.Code = rmaL.Tbmu.Code;
                                        }
                                        //成本基准单位
                                        if (rmaL.ItemInfo.ItemID.CostUOM != null)
                                        {
                                            Rcv.CostBaseUOM = new PM.DTOs.BESimp4UIDTOData();
                                            Rcv.CostBaseUOM.ID = rmaL.ItemInfo.ItemID.CostUOM.ID;
                                            Rcv.CostBaseUOM.Code = rmaL.ItemInfo.ItemID.CostUOM.Code;
                                        }
                                    }
                                    #endregion 销售退回处理单
                                }
                                else
                                {
                                    #region 来源手工
                                    #region 采购—核算
                                    UFIDA.U9.CBO.SCM.Organization.OrgBusinessRelation orgBR = UFIDA.U9.CBO.SCM.Organization.OrgBusinessRelation.Finder.Find("BusinessRelationType=25 and FromOrg.Code=@FromOrgCode", new OqlParam("FromOrgCode", org.Code));
                                    if (orgBR != null)
                                    {
                                        //BalanceOrg	结算组织
                                        dto.BalanceOrg = new PM.DTOs.BESimp4UIDTOData();
                                        dto.BalanceOrg.ID = orgBR.ToOrg.ID;
                                        dto.BalanceOrg.Code = orgBR.ToOrg.Code;
                                        //AccountOrg 核算组织
                                        dto.AccountOrg = new PM.DTOs.BESimp4UIDTOData();
                                        dto.AccountOrg.ID = orgBR.ToOrg.ID;
                                        dto.AccountOrg.Code = orgBR.ToOrg.Code;
                                        //InvoiceOrg	开票组织 
                                    }
                                    #endregion 采购—核算
                                    //料品 
                                    Rcv.ItemInfo = new CBO.SCM.Item.ItemInfoData();
                                    Rcv.ItemInfo.ItemID = Im.ID;
                                    Rcv.ItemInfo.ItemCode = Im.Code;
                                    Rcv.ItemInfo.ItemName = FunSV.uStr(Im.Name);
                                    //Rcv.RcvProcedure = Im.PurchaseInfo.ReceiptMode.Value;

                                    //套件是否成套收货
                                    Rcv.IsKitWholeSet = false;
                                    //收货方式
                                    Rcv.ChargeType = -1;
                                    //数量类型
                                    Rcv.QuantityType = -1;

                                    Rcv.SysPriceTC = FunSV.uDecimal(rcv.FinallyPriceTC);//系统价
                                    Rcv.OrderPriceTC = FunSV.uDecimal(rcv.OrderPriceTC);//定价
                                    Rcv.FinallyPriceTC = FunSV.uDecimal(rcv.FinallyPriceTC);//最终价  
                                                                                            //实到数量2
                                    Rcv.ArriveQtyTBU = decimal.Zero;
                                    //Rcv.ArriveQtyTU = FunSV.uDecimal(rcv.TransQty);                 // 实到数量1
                                    //Rcv.PlanQtyTU = FunSV.uDecimal(rcv.TransQty);                   //计划到货量


                                    //价格含税
                                    Rcv.IsPriceIncludeTax = true;

                                    Rcv.SysState = UFSoft.UBF.PL.Engine.ObjectState.Inserted;

                                    //计价单位
                                    Rcv.PriceUOM = new PM.DTOs.BESimp4UIDTOData();
                                    Rcv.PriceUOM.ID = Im.PriceUOM.ID;
                                    Rcv.PriceUOM.Code = Im.PriceUOM.Code;
                                    //库存单位
                                    Rcv.StoreUOM = new PM.DTOs.BESimp4UIDTOData();
                                    Rcv.StoreUOM.ID = Im.InventorySecondUOM.ID;
                                    Rcv.StoreUOM.Code = Im.InventorySecondUOM.Code;
                                    //采购单位
                                    Rcv.TradeUOM = new PM.DTOs.BESimp4UIDTOData();
                                    Rcv.TradeUOM.ID = Im.PurchaseUOM.ID;
                                    Rcv.TradeUOM.Code = Im.PurchaseUOM.Code;
                                    //成本单位
                                    Rcv.CostUOM = new PM.DTOs.BESimp4UIDTOData();
                                    Rcv.CostUOM.ID = Im.CostUOM.ID;
                                    Rcv.CostUOM.Code = Im.CostUOM.Code;
                                    #endregion 来源手工
                                }
                                if (!string.IsNullOrWhiteSpace(rcv.EyeballingQtyTU))
                                {
                                    //收货—点收—入库
                                    Rcv.RcvProcedure = 1;
                                }

                                #region 拒收数量
                                // 实到数量1
                                if (FunSV.uDecimal(rcv.TransQty) > 0)
                                {
                                    Rcv.ArriveQtyTU = FunSV.uDecimal(rcv.TransQty);
                                }
                                // 点收数量1
                                if (FunSV.uDecimal(rcv.EyeballingQtyTU) > 0)
                                {
                                    Rcv.EyeballingQtyTU = FunSV.uDecimal(rcv.EyeballingQtyTU);
                                }
                                // 实收数量1
                                if (FunSV.uDecimal(rcv.RcvQtyTU) > 0)
                                {
                                    Rcv.RcvQtyTU = FunSV.uDecimal(rcv.RcvQtyTU);
                                }
                                // 退补数量1
                                if (FunSV.uDecimal(rcv.RtnFillQtyTU) > 0)
                                {
                                    Rcv.RtnFillQtyTU = FunSV.uDecimal(rcv.RtnFillQtyTU);
                                }
                                // 退扣数量1
                                if (FunSV.uDecimal(rcv.RtnDeductQtyTU) > 0)
                                {
                                    Rcv.RtnDeductQtyTU = FunSV.uDecimal(rcv.RtnDeductQtyTU);
                                }
                                // 拒收数量1
                                if (FunSV.uDecimal(rcv.RejectQtyTU) > 0)
                                {
                                    Rcv.RejectQtyTU = FunSV.uDecimal(rcv.RejectQtyTU);
                                }

                                // 实到数量(计价单位)
                                if (FunSV.uDecimal(rcv.TransQtyPU) > 0)
                                {
                                    Rcv.ArriveQtyPU = FunSV.uDecimal(rcv.TransQtyPU);
                                }
                                // 点收数量(计价单位)
                                if (FunSV.uDecimal(rcv.EyeballingQtyPU) > 0)
                                {
                                    Rcv.EyeballingQtyPU = FunSV.uDecimal(rcv.EyeballingQtyPU);
                                }
                                // 实收数量(计价单位)
                                if (FunSV.uDecimal(rcv.RcvQtyPU) > 0)
                                {
                                    Rcv.RcvQtyPU = FunSV.uDecimal(rcv.RcvQtyPU);
                                }
                                // 退补数量(计价单位)
                                if (FunSV.uDecimal(rcv.RtnFillQtyPU) > 0)
                                {
                                    Rcv.RtnFillQtyPU = FunSV.uDecimal(rcv.RtnFillQtyPU);
                                }
                                // 退扣数量(计价单位)
                                if (FunSV.uDecimal(rcv.RtnDeductQtyPU) > 0)
                                {
                                    Rcv.RtnDeductQtyPU = FunSV.uDecimal(rcv.RtnDeductQtyPU);
                                }
                                // 拒收数量(计价单位)
                                if (FunSV.uDecimal(rcv.RejectQtyPU) > 0)
                                {
                                    Rcv.RejectQtyPU = FunSV.uDecimal(rcv.RejectQtyPU);
                                }
                                #endregion

                                #region 行参数
                                if (string.IsNullOrWhiteSpace(rcv.DocLineNo))
                                {
                                    rcv.DocLineNo = DocLineNo.ToString();
                                    DocLineNo += 10;
                                }
                                //行号
                                Rcv.DocLineNo = FunSV.uInt(rcv.DocLineNo);

                                //入库确认日期 
                                if (!string.IsNullOrWhiteSpace(rcv.ConfirmDate))
                                {
                                    Rcv.ConfirmDate = FunSV.uDateTime(rcv.ConfirmDate);
                                }
                                //入库确认日期
                                if (!string.IsNullOrWhiteSpace(rcv.ConfirmDate))
                                {
                                    Rcv.ArrivedTime = FunSV.uDateTime(rcv.ConfirmDate);
                                }
                                //存储地点
                                UFIDA.U9.CBO.SCM.Warehouse.Warehouse wh = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(org, FunSV.uStr(rcv.WhCode));
                                if (wh == null)
                                {
                                    throw new Exception("编号:" + org.Code + "组织找不到编码为：" + FunSV.uStr(rcv.WhCode) + "的存储地点");
                                }
                                else
                                {
                                    Rcv.Wh = new PM.DTOs.BESimp4UIDTOData();
                                    Rcv.Wh.ID = wh.ID;
                                    Rcv.Wh.Code = wh.Code;
                                    Rcv.StorageType = wh.StorageType.Value;
                                }
                                #region 批号   
                                LotMaster LotM = null;
                                if (Im.InventoryInfo.LotParam != null && wh.IsLot && !string.IsNullOrWhiteSpace(rcv.LotCode))
                                {
                                    LotM = LotMaster.Finder.Find("ItemCode=@ItemCode and LotCode=@LotCode", new OqlParam(rcv.ItemCode), new OqlParam(rcv.LotCode));

                                    if (LotM != null)
                                    {
                                        Rcv.InvLot = LotM.ID;
                                    }
                                    Rcv.InvLotCode = rcv.LotCode;
                                }
                                #endregion 
                                //库位编码
                                if (!string.IsNullOrWhiteSpace(rcv.BinCode))
                                {
                                    Bin bin = QueryEntity.GetBin(wh, rcv.BinCode);
                                    Rcv.RcvLineLocations = new List<ISV.RCV.DTO.OBARcvLineLocationDTOData>();
                                    ISV.RCV.DTO.OBARcvLineLocationDTOData Locat = new ISV.RCV.DTO.OBARcvLineLocationDTOData();
                                    Locat.LocationNo = 1;
                                    Locat.Location = new PM.DTOs.BESimp4UIDTOData(bin.ID, bin.Code, bin.Name);


                                    Locat.LocationQtyTBU = Rcv.RcvQtyTBU;     //实到数量2
                                    if (Rcv.RcvQtyTU > 0)
                                    {
                                        Locat.LocationQtyTU = Rcv.RcvQtyTU; //实收数量1
                                    }
                                    else if (Rcv.ArriveQtyTU > 0)
                                    {
                                        Locat.LocationQtyTU = Rcv.ArriveQtyTU;
                                    }
                                    if (Im.InventoryInfo.LotParam != null && wh.IsLot && !string.IsNullOrWhiteSpace(rcv.LotCode))
                                    {
                                        LotM = LotMaster.Finder.Find("ItemCode=@ItemCode and LotCode=@LotCode", new OqlParam(rcv.ItemCode), new OqlParam(rcv.LotCode));

                                        if (LotM != null)
                                        {
                                            Locat.InvLot = LotM.ID;
                                        }
                                        Locat.InvLotCode = LotM.LotCode;
                                    }
                                    Rcv.RcvLineLocations.Add(Locat);
                                }
                                //库管员	 
                                if (!string.IsNullOrWhiteSpace(rcv.WhManCode))
                                {
                                    Operators op = QueryEntity.GetOperators(org, FunSV.uStr(rcv.WhManCode));
                                    Rcv.WhMan = new PM.DTOs.BESimp4UIDTOData();
                                    Rcv.WhMan.ID = op.ID;
                                    Rcv.WhMan.Code = op.Code;
                                }
                                if (!string.IsNullOrWhiteSpace(rcv.Memo))
                                {
                                    Rcv.Memo = rcv.Memo;
                                }
                                //业务员
                                if (!string.IsNullOrWhiteSpace(bpObj.PurOperCode))
                                {
                                    Operators op = QueryEntity.GetOperators(org, FunSV.uStr(bpObj.PurOperCode));

                                    Rcv.PurOper = new PM.DTOs.BESimp4UIDTOData();
                                    Rcv.PurOper.ID = op.ID;
                                    Rcv.PurOper.Code = op.Code;

                                    Rcv.PurDept = new PM.DTOs.BESimp4UIDTOData();
                                    Rcv.PurDept.ID = op.Dept.ID;
                                    Rcv.PurDept.Code = op.Dept.Code;
                                    Rcv.PurDept.Name = op.Dept.Name;
                                }
                                else  //部门
                                if (!string.IsNullOrWhiteSpace(bpObj.PurDeptCode))
                                {
                                    Department Dept = QueryEntity.GetDepartment(org, FunSV.uStr(bpObj.PurDeptCode));
                                    Rcv.PurDept = new PM.DTOs.BESimp4UIDTOData();
                                    Rcv.PurDept.ID = Dept.ID;
                                    Rcv.PurDept.Code = Dept.Code;
                                    Rcv.PurDept.Name = Dept.Name;
                                }
                                #endregion 行参数

                                #region 扩展字段
                                if (rcv.DescFlexFieldInfo != null)
                                {
                                    Rcv.DescFlexSegments = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                                    #region 公共扩展字段
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg1))
                                        Rcv.DescFlexSegments.PubDescSeg1 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg1);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg2))
                                        Rcv.DescFlexSegments.PubDescSeg2 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg2);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg3))
                                        Rcv.DescFlexSegments.PubDescSeg3 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg3);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg4))
                                        Rcv.DescFlexSegments.PubDescSeg4 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg4);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg5))
                                        Rcv.DescFlexSegments.PubDescSeg5 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg5);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg6))
                                        Rcv.DescFlexSegments.PubDescSeg6 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg6);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg7))
                                        Rcv.DescFlexSegments.PubDescSeg7 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg7);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg8))
                                        Rcv.DescFlexSegments.PubDescSeg8 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg8);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg9))
                                        Rcv.DescFlexSegments.PubDescSeg9 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg9);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg10))
                                        Rcv.DescFlexSegments.PubDescSeg10 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg10);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg11))
                                        Rcv.DescFlexSegments.PubDescSeg11 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg11);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg12))
                                        Rcv.DescFlexSegments.PubDescSeg12 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg12);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg13))
                                        Rcv.DescFlexSegments.PubDescSeg13 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg13);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg14))
                                        Rcv.DescFlexSegments.PubDescSeg14 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg14);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg15))
                                        Rcv.DescFlexSegments.PubDescSeg15 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg15);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg16))
                                        Rcv.DescFlexSegments.PubDescSeg16 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg16);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg17))
                                        Rcv.DescFlexSegments.PubDescSeg17 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg17);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg18))
                                        Rcv.DescFlexSegments.PubDescSeg18 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg18);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg19))
                                        Rcv.DescFlexSegments.PubDescSeg19 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg19);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg20))
                                        Rcv.DescFlexSegments.PubDescSeg20 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg20);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg21))
                                        Rcv.DescFlexSegments.PubDescSeg21 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg21);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg22))
                                        Rcv.DescFlexSegments.PubDescSeg22 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg22);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg23))
                                        Rcv.DescFlexSegments.PubDescSeg23 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg23);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg24))
                                        Rcv.DescFlexSegments.PubDescSeg24 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg24);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg25))
                                        Rcv.DescFlexSegments.PubDescSeg25 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg25);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg26))
                                        Rcv.DescFlexSegments.PubDescSeg26 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg26);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg27))
                                        Rcv.DescFlexSegments.PubDescSeg27 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg27);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg28))
                                        Rcv.DescFlexSegments.PubDescSeg28 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg28);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg29))
                                        Rcv.DescFlexSegments.PubDescSeg29 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg29);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg30))
                                        Rcv.DescFlexSegments.PubDescSeg30 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg30);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg31))
                                        Rcv.DescFlexSegments.PubDescSeg31 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg31);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg32))
                                        Rcv.DescFlexSegments.PubDescSeg32 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg32);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg33))
                                        Rcv.DescFlexSegments.PubDescSeg33 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg33);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg34))
                                        Rcv.DescFlexSegments.PubDescSeg34 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg34);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg35))
                                        Rcv.DescFlexSegments.PubDescSeg35 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg35);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg36))
                                        Rcv.DescFlexSegments.PubDescSeg36 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg36);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg37))
                                        Rcv.DescFlexSegments.PubDescSeg37 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg37);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg38))
                                        Rcv.DescFlexSegments.PubDescSeg38 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg38);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg39))
                                        Rcv.DescFlexSegments.PubDescSeg39 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg39);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg40))
                                        Rcv.DescFlexSegments.PubDescSeg40 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg40);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg41))
                                        Rcv.DescFlexSegments.PubDescSeg41 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg41);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg42))
                                        Rcv.DescFlexSegments.PubDescSeg42 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg42);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg43))
                                        Rcv.DescFlexSegments.PubDescSeg43 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg43);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg44))
                                        Rcv.DescFlexSegments.PubDescSeg44 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg44);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg45))
                                        Rcv.DescFlexSegments.PubDescSeg45 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg45);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg46))
                                        Rcv.DescFlexSegments.PubDescSeg46 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg46);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg47))
                                        Rcv.DescFlexSegments.PubDescSeg47 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg47);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg48))
                                        Rcv.DescFlexSegments.PubDescSeg48 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg48);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg49))
                                        Rcv.DescFlexSegments.PubDescSeg49 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg49);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PubDescSeg50))
                                        Rcv.DescFlexSegments.PubDescSeg50 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PubDescSeg50);
                                    #endregion 公共扩展字段

                                    #region 私有段
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg1))
                                        Rcv.DescFlexSegments.PrivateDescSeg1 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg2))
                                        Rcv.DescFlexSegments.PrivateDescSeg2 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg2);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg3))
                                        Rcv.DescFlexSegments.PrivateDescSeg3 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg3);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg4))
                                        Rcv.DescFlexSegments.PrivateDescSeg4 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg4);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg5))
                                        Rcv.DescFlexSegments.PrivateDescSeg5 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg5);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg6))
                                        Rcv.DescFlexSegments.PrivateDescSeg6 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg6);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg7))
                                        Rcv.DescFlexSegments.PrivateDescSeg7 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg7);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg8))
                                        Rcv.DescFlexSegments.PrivateDescSeg8 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg8);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg9))
                                        Rcv.DescFlexSegments.PrivateDescSeg9 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg9);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg10))
                                        Rcv.DescFlexSegments.PrivateDescSeg10 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg10);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg11))
                                        Rcv.DescFlexSegments.PrivateDescSeg11 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg11);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg12))
                                        Rcv.DescFlexSegments.PrivateDescSeg12 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg12);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg13))
                                        Rcv.DescFlexSegments.PrivateDescSeg13 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg13);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg14))
                                        Rcv.DescFlexSegments.PrivateDescSeg14 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg14);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg15))
                                        Rcv.DescFlexSegments.PrivateDescSeg15 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg15);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg16))
                                        Rcv.DescFlexSegments.PrivateDescSeg16 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg16);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg17))
                                        Rcv.DescFlexSegments.PrivateDescSeg17 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg17);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg18))
                                        Rcv.DescFlexSegments.PrivateDescSeg18 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg18);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg19))
                                        Rcv.DescFlexSegments.PrivateDescSeg19 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg19);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg20))
                                        Rcv.DescFlexSegments.PrivateDescSeg20 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg20);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg21))
                                        Rcv.DescFlexSegments.PrivateDescSeg21 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg21);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg22))
                                        Rcv.DescFlexSegments.PrivateDescSeg22 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg22);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg23))
                                        Rcv.DescFlexSegments.PrivateDescSeg23 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg23);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg24))
                                        Rcv.DescFlexSegments.PrivateDescSeg24 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg24);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg25))
                                        Rcv.DescFlexSegments.PrivateDescSeg25 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg25);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg26))
                                        Rcv.DescFlexSegments.PrivateDescSeg26 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg26);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg27))
                                        Rcv.DescFlexSegments.PrivateDescSeg27 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg27);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg28))
                                        Rcv.DescFlexSegments.PrivateDescSeg28 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg28);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg29))
                                        Rcv.DescFlexSegments.PrivateDescSeg29 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg29);
                                    if (!FunSV.uIsNull(rcv.DescFlexFieldInfo.U9PrivateDescSeg30))
                                        Rcv.DescFlexSegments.PrivateDescSeg30 = FunSV.uStr(rcv.DescFlexFieldInfo.U9PrivateDescSeg30);
                                    #endregion 私有段
                                }
                                #endregion 扩展字段

                                dto.RcvLines.Add(Rcv);
                            }
                            RCVList.Add(dto);
                            #endregion 创建收货单数据行

                            #region 单据类型 
                            RcvDocType rcvDT = null;
                            rcvDT = RcvDocType.FindByCode(org, FunSV.uStr(bpObj.DocTypeCode));
                            if (rcvDT == null)
                            {
                                throw new Exception("编号:" + org.Code + "组织找不到编号:" + FunSV.uStr(bpObj.DocTypeCode) + "的收货单单据类型!");
                            }
                            dto.RcvDocType = new PM.DTOs.BESimp4UIDTOData();
                            dto.RcvDocType.ID = rcvDT.ID;
                            dto.RcvDocType.Code = FunSV.uStr(bpObj.DocTypeCode);

                            //ReceivementType	收货单类型
                            dto.ReceivementType = rcvDT.ReceivementType.Value;
                            //源RCV退货类型
                            dto.RtnType = rcvDT.RtnType.Value;

                            dto.IsLineApprove = rcvDT.IsLineApprove;
                            #endregion

                            #region 调用创建收货单的服务
                            using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                            {
                                UFIDA.U9.ISV.RCV.Proxy.CreateRCVSRVProxy Proxy1 = new ISV.RCV.Proxy.CreateRCVSRVProxy();
                                Proxy1.RCVList = RCVList;
                                List<PM.Rcv.ReceivementData> IDList = Proxy1.Do();

                                foreach (PM.Rcv.ReceivementData T in IDList)
                                {
                                    using (UFSoft.UBF.Business.ISession session = Session.Open())
                                    {
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                        PM.Rcv.Receivement Rvc1 = PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(T.ID));
                                        #region 来源单据类别
                                        if (Rvc1 != null)
                                        {
                                            if (FunSV.uInt(bpObj.SrcDocType) == 1)
                                            {
                                                //来源单据类别
                                                Rvc1.SrcDocType = RcvSrcDocTypeEnum.PO;
                                                foreach (RcvLine RcvL in Rvc1.RcvLines)
                                                {
                                                    PM.PO.POLine rcvL = PM.PO.POLine.Finder.FindByID(RcvL.SrcDoc.SrcDocLine.EntityID);

                                                    if (rcvL != null)
                                                    {
                                                        RcvL.ItemInfo = rcvL.ItemInfo;
                                                        //交易币编码  
                                                        Rvc1.TC = rcvL.PurchaseOrder.TC;
                                                        Rvc1.AC = rcvL.PurchaseOrder.AC;
                                                        Rvc1.IsPriceIncludeTax = rcvL.PurchaseOrder.IsPriceIncludeTax;
                                                        RcvL.IsPriceIncludeTax = rcvL.PurchaseOrder.IsPriceIncludeTax;
                                                        RcvL.SrcDocType = RcvSrcDocTypeEnum.PO;
                                                        session.InList(RcvL);
                                                    }
                                                }
                                            }
                                            else if (FunSV.uInt(bpObj.SrcDocType) == 5 && Rvc1.SrcDocType != RcvSrcDocTypeEnum.Rcv)
                                            {
                                                //来源单据类别   
                                                Rvc1.SrcDocType = RcvSrcDocTypeEnum.Rcv;
                                                foreach (RcvLine Rcv in Rvc1.RcvLines)
                                                {
                                                    RcvLine rcvL = RcvLine.Finder.FindByID(Rcv.SrcDoc.SrcDocLine.EntityID);
                                                    Rvc1.SrcDocType = RcvSrcDocTypeEnum.Rcv;
                                                    if (rcvL != null)
                                                    {
                                                        Rvc1.TC = rcvL.Receivement.TC;
                                                        Rvc1.AC = rcvL.Receivement.AC;
                                                        Rvc1.IsPriceIncludeTax = rcvL.Receivement.IsPriceIncludeTax;
                                                        Rcv.IsPriceIncludeTax = rcvL.Receivement.IsPriceIncludeTax;
                                                        //源采购订单
                                                        Rcv.SrcPO = rcvL.SrcPO;
                                                        Rcv.SrcDocType = RcvSrcDocTypeEnum.Rcv;
                                                        session.InList(Rcv);
                                                    }
                                                }
                                                session.InList(Rvc1);
                                            }
                                            else if (FunSV.uInt(bpObj.SrcDocType) == 6 && Rvc1.SrcDocType != RcvSrcDocTypeEnum.Rtn)
                                            {
                                                //来源单据类别   
                                                Rvc1.SrcDocType = RcvSrcDocTypeEnum.Rtn;
                                                foreach (RcvLine RcvL in Rvc1.RcvLines)
                                                {
                                                    RcvL.SrcDocType = RcvSrcDocTypeEnum.Rtn;
                                                    session.InList(RcvL);
                                                }
                                                session.InList(Rvc1);
                                            }
                                            else if (FunSV.uInt(bpObj.SrcDocType) == 8)
                                            {
                                                //来源单据类别   
                                                Rvc1.SrcDocType = RcvSrcDocTypeEnum.RMA;
                                                foreach (RcvLine RcvL in Rvc1.RcvLines)
                                                {
                                                    RMALine rmaL = RMALine.Finder.Find("RMA.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(RcvL.SrcDoc.SrcDocNo)), new OqlParam(FunSV.uStr(RcvL.SrcDoc.SrcDocLineNo)));
                                                    if (rmaL != null && rmaL.ReceiveUsedQty1 <= 0)
                                                    {
                                                        DataSet ds1 = new DataSet();
                                                        string sql = string.Format(@"UPDATE A SET A.ReceiveUsedQty1='{0}' FROM SM_RMALine AS A Where A.ID = {1}", (rmaL.ReceiveUsedQty1 + RcvL.RcvQtyTU), rmaL.ID);
                                                        UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                                                        //rmaL.ReceiveUsedQty1 = rmaL.ReceiveUsedQty1 + RcvL.RcvQtyTU;
                                                        //session.InList(rmaL);
                                                    }
                                                    RcvL.RCVToRMAType = AccrueModeEnum.BillConfirm;
                                                    RcvL.SrcDocType = RcvSrcDocTypeEnum.RMA;
                                                    session.InList(RcvL);
                                                }
                                                session.InList(Rvc1);
                                            }
                                            else
                                            {
                                                //来源单据类别
                                                Rvc1.SrcDocType = RcvSrcDocTypeEnum.CreateManual;
                                                foreach (RcvLine RcvL in Rvc1.RcvLines)
                                                {
                                                    RcvL.SrcDocType = RcvSrcDocTypeEnum.CreateManual;
                                                    session.InList(RcvL);
                                                }
                                                session.InList(Rvc1);
                                            }
                                            foreach (RcvLine RcvL in Rvc1.RcvLines)
                                            {
                                                if (RcvL.EyeballingQtyTU != RcvL.ArriveQtyTU)
                                                {
                                                    RcvL.EyeballedTime = DateTime.Now;
                                                    session.InList(RcvL);
                                                }
                                            }
                                            session.Commit();
                                        }
                                        else
                                        {
                                            throw new Exception("单号" + T.DocNo + "生成失败，无法捕捉异常信息,请重试");
                                        }
                                        #endregion

                                        if (!Rvc1.RcvDocType.IsLineApprove)
                                        {
                                            ApproveDoc.ApproveRcv(Rvc1, FunSV.uInt(bpObj.Status));
                                        }
                                        else
                                        {

                                            foreach (RcvLineMDTOData line in bpObj.Lines)
                                            {
                                                RcvLine docLine = RcvLine.Finder.Find("Receivement.DocNo=@DocNo and DocLineNo=@DocLineNo"
                                                    , new OqlParam(FunSV.uStr(Rvc1.DocNo)), new OqlParam(FunSV.uInt(line.DocLineNo)));
                                                if (docLine != null)
                                                {
                                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                                    docLine = RcvLine.Finder.FindByID(docLine.ID);
                                                    if (!string.IsNullOrWhiteSpace(line.Status))
                                                    {
                                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                                        docLine = RcvLine.Finder.FindByID(docLine.ID);
                                                        if (!string.IsNullOrWhiteSpace(line.Status))
                                                        {
                                                            ApproveDoc.ApproveRcvLine(docLine, FunSV.uInt(line.Status));
                                                        }
                                                    }
                                                }
                                            }
                                        }

                                        result.Status = "1"; //1.成功 .0.失败
                                        result.Msg = "";
                                        result.DocNo = string.Format(Rvc1.DocNo);
                                        result.ID = string.Format(FunSV.uStr(Rvc1.ID));
                                        List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                                        foreach (RcvLine lin in Rvc1.RcvLines)
                                        {
                                            IDictionary<string, string> Lines = new Dictionary<string, string>();
                                            Lines.Add("DocNo", Rvc1.DocNo);
                                            Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                                            Lines.Add("outBizCode", lin.DescFlexSegments.PrivateDescSeg4);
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
                        #endregion 创建
                    }
                    else
                    {
                        #region 调用修改收货单行 
                        using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                        {
                            #region 查询
                            List<string> RcvDocNos = new List<string>();
                            if (doc != null)
                            {
                                RcvDocNos.Add(doc.DocNo);
                            }
                            UFIDA.U9.ISV.RCV.Proxy.QueryRCVDTOByDocNOSRVProxy Proxy6 = new ISV.RCV.Proxy.QueryRCVDTOByDocNOSRVProxy();
                            Proxy6.RcvDocNos = RcvDocNos;
                            List<ISV.RCV.DTO.OBAReceivementDTOData> RCVList = Proxy6.Do(org.ID);
                            #endregion 查询

                            List<ISV.RCV.DTO.OBARcvLineDTOData> RCVLineList = new List<ISV.RCV.DTO.OBARcvLineDTOData>();

                            //List<ISV.RCV.DTO.OBAReceivementDTOData> dTOData = new List<ISV.RCV.DTO.OBAReceivementDTOData>();
                            foreach (ISV.RCV.DTO.OBAReceivementDTOData dto in RCVList)
                            {
                                #region 
                                List<ISV.RCV.DTO.OBARcvLineDTOData> oBARcvL = new List<ISV.RCV.DTO.OBARcvLineDTOData>();
                                foreach (ISV.RCV.DTO.OBARcvLineDTOData docLine in dto.RcvLines)
                                {
                                    foreach (RcvLineMDTOData line in bpObj.Lines)
                                    {
                                        //ASN线索表
                                        ASNClewInfo SrcDocL = ASNClewInfo.Finder.Find("RcvLine.ID=@RcvLine", new OqlParam(FunSV.uStr(docLine.ID)));

                                        RcvLine rcvLine = null;
                                        if (SrcDocL != null && SrcDocL.ASNLine.ASN.DocNo.Equals(FunSV.uStr(line.SrcDocNo)) && line.SrcDocLineNo.Equals(FunSV.uStr(SrcDocL.ASNLine.DocLineNo)))
                                        {
                                            docLine.ItemInfo.ItemName = SrcDocL.ASNLine.ItemInfo.ItemName;
                                            rcvLine = RcvLine.Finder.FindByID(SrcDocL.RcvLine.ID);

                                        }
                                        if (docLine.DocLineNo.Equals(FunSV.uInt(line.DocLineNo)) && docLine.ItemInfo != null && docLine.ItemInfo.ItemCode.Equals(line.ItemCode))
                                        {
                                            rcvLine = RcvLine.Finder.Find("Receivement.DocNo=@DocNo and DocLineNo=@DocLineNo", new OqlParam(FunSV.uStr(docLine.Receivement.DocNo)), new OqlParam(FunSV.uStr(line.DocLineNo)));
                                            //.FindByID(SrcDocL.RcvLine.ID); 
                                        }
                                        if (docLine.DocLineNo.Equals(FunSV.uInt(line.DocLineNo)) && docLine.ItemInfo != null && docLine.ItemInfo.ItemCode.Equals(line.ItemCode))
                                        {
                                            // if (rcvLine != null && docLine.ID == rcvLine.ID && rcvLine.Status.Value <= 3)
                                            //{
                                            //	销售退回收货单
                                            decimal TBUToPBURate = 0;
                                            if (doc.ReceivementType != UFIDA.U9.CBO.SCM.Enums.ReceivementTypeEnum.SaleReturn)
                                            {
                                                #region 修改数量、  
                                                decimal amount = FunSV.uDecimal(line.EyeballingQtyTU);
                                                // 点收数量1(计价单位)
                                                decimal amountPU = FunSV.uDecimal(line.EyeballingQtyTU);

                                                //// 点收数量1
                                                //decimal amount = FunSV.uDecimal(line.EyeballingQtyTU) > 0 ? FunSV.uDecimal(line.EyeballingQtyTU) : FunSV.uDecimal(line.TransQty);

                                                //// 点收数量1(计价单位)
                                                //decimal amountPU = FunSV.uDecimal(line.EyeballingQtyTU) > 0 ? FunSV.uDecimal(line.EyeballingQtyTU) : FunSV.uDecimal(line.TransQty);

                                                if (docLine.PriceUOM != docLine.TradeUOM)
                                                {
                                                    if (FunSV.uDecimal(line.EyeballingQtyPU) > 0)
                                                    {
                                                        amountPU = FunSV.uDecimal(line.EyeballingQtyPU);
                                                        //docLine.PUToPBURate = amountPU/ amount;
                                                        docLine.TBUToPBURate = Math.Round(amountPU / amount, 9, MidpointRounding.AwayFromZero);
                                                    }
                                                    else if (FunSV.uDecimal(line.RtnFillQtyTU) > 0 && FunSV.uDecimal(line.RtnFillQtyPU) > 0)
                                                    {
                                                        amountPU = Math.Round(FunSV.uDecimal(line.EyeballingQtyPU), 9, MidpointRounding.AwayFromZero);
                                                        docLine.TBUToPBURate = Math.Round(FunSV.uDecimal(line.RtnFillQtyPU) / FunSV.uDecimal(line.RtnFillQtyTU), 9, MidpointRounding.AwayFromZero);

                                                    }
                                                    TBUToPBURate = docLine.TBUToPBURate;
                                                }
                                                if ((docLine.EyeballingQtyTU != amount || docLine.EyeballingQtyPU != amountPU))
                                                {
                                                    //修改点收数量
                                                    docLine.EyeballingQtyTU = amount;
                                                    docLine.EyeballingQtyPU = amountPU;
                                                    docLine.EyeballingQtyCU = amount;
                                                    docLine.EyeballingQtySU = amount;
                                                    //修改实收数量
                                                    docLine.RcvQtyTU = amount;
                                                    docLine.RcvQtyPU = amountPU;
                                                    docLine.RcvQtyCU = amount;
                                                    docLine.RcvQtySU = amount;
                                                    //实到数量
                                                    //docLine.ArriveQtyTU = docLine.ArriveQtyTU;
                                                    //docLine.ArriveQtyPU = docLine.ArriveQtyPU;
                                                    //docLine.ArriveQtyCU = docLine.ArriveQtyCU;
                                                    //docLine.ArriveQtySU = docLine.ArriveQtySU;

                                                    docLine.ArriveQtyTU = FunSV.uDecimal(line.TransQty) > 0 ? FunSV.uDecimal(line.TransQty) : docLine.ArriveQtyTU;
                                                    docLine.ArriveQtyPU = FunSV.uDecimal(line.TransQtyPU) > 0 ? FunSV.uDecimal(line.TransQtyPU) : docLine.ArriveQtyPU;
                                                    docLine.ArriveQtyCU = FunSV.uDecimal(line.TransQty) > 0 ? FunSV.uDecimal(line.TransQty) : docLine.ArriveQtyCU;
                                                    docLine.ArriveQtySU = FunSV.uDecimal(line.TransQty) > 0 ? FunSV.uDecimal(line.TransQty) : docLine.ArriveQtySU;
                                                    //可立账数量
                                                    //docLine.CanAPConfirmQtyTU = amount;
                                                    //docLine.CanAPConfirmQtyPU = amountPU;
                                                    //docLine.CanAPConfirmQtyCU = amount;
                                                    //docLine.CanAPConfirmQtySU = amount;
                                                    //拒收数量
                                                    docLine.RejectQtyTU = docLine.ArriveQtyTU >= amount ? (docLine.ArriveQtyTU - amount) : 0;
                                                    docLine.RejectQtyPU = docLine.ArriveQtyPU >= amountPU ? (docLine.ArriveQtyPU - amountPU) : 0;
                                                    docLine.RejectQtyCU = docLine.ArriveQtyTU >= amount ? (docLine.ArriveQtyTU - amount) : 0;
                                                    docLine.RejectQtySU = docLine.ArriveQtyTU >= amount ? (docLine.ArriveQtyTU - amount) : 0;
                                                    //退补数量
                                                    docLine.RtnFillQtyTU = docLine.ArriveQtyTU >= amount ? (docLine.ArriveQtyTU - amount) : 0;
                                                    docLine.RtnFillQtyPU = docLine.ArriveQtyPU >= amountPU ? (docLine.ArriveQtyPU - amountPU) : 0;
                                                    docLine.RtnFillQtyCU = docLine.ArriveQtyTU >= amount ? (docLine.ArriveQtyTU - amount) : 0;
                                                    docLine.RtnFillQtySU = docLine.ArriveQtyTU >= amount ? (docLine.ArriveQtyTU - amount) : 0;


                                                    decimal FinallyPriceFC = docLine.FinallyPriceAC * docLine.ACToFCExchRate;
                                                    //估价金额
                                                    docLine.EvaluationMnyFC = FunSV.uDecimalF2(amountPU * docLine.EvaluationPriceCU);
                                                    docLine.EvaluationMnyTC = FunSV.uDecimalF2(amountPU * docLine.EvaluationPriceCU);
                                                    docLine.EvaluationMnyAC = FunSV.uDecimalF2(amountPU * docLine.EvaluationPriceCU);
                                                     
                                                    if (docLine.IsPriceIncludeTax)
                                                    {
                                                        //实收价税合计
                                                        docLine.TotalMnyTC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceTC);
                                                        docLine.TotalMnyFC = FunSV.uDecimalF2(docLine.RcvQtyPU * FinallyPriceFC);
                                                        docLine.TotalMnyAC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceAC);
                                                        //实收未税额
                                                        docLine.TotalNetMnyTC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceTC / (1 + docLine.TaxRate));
                                                        docLine.TotalNetMnyFC = FunSV.uDecimalF2(docLine.RcvQtyPU * FinallyPriceFC / (1 + docLine.TaxRate));
                                                        docLine.TotalNetMnyAC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceAC / (1 + docLine.TaxRate));
                                                        //实收税额
                                                        docLine.TotalTaxTC = FunSV.uDecimalF2(docLine.TotalMnyTC - docLine.TotalNetMnyTC);
                                                        docLine.TotalTaxFC = FunSV.uDecimalF2(docLine.TotalMnyFC - docLine.TotalNetMnyFC);
                                                        docLine.TotalTaxAC = FunSV.uDecimalF2(docLine.TotalMnyAC - docLine.TotalNetMnyAC);


                                                        //实到价税合计
                                                        docLine.ArriveTotalMnyTC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceTC);
                                                        docLine.ArriveTotalMnyFC = FunSV.uDecimalF2(docLine.ArriveQtyPU * FinallyPriceFC);
                                                        docLine.ArriveTotalMnyAC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceAC);
                                                        //实到未税额
                                                        docLine.ArriveTotalNetMnyTC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceTC / (1 + docLine.TaxRate));
                                                        docLine.ArriveTotalNetMnyFC = FunSV.uDecimalF2(docLine.ArriveQtyPU * FinallyPriceFC / (1 + docLine.TaxRate));
                                                        docLine.ArriveTotalNetMnyAC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceAC / (1 + docLine.TaxRate));
                                                        //实到税额
                                                        docLine.ArriveTotalTaxTC = FunSV.uDecimalF2(docLine.ArriveTotalMnyTC - docLine.ArriveTotalNetMnyTC);
                                                        docLine.ArriveTotalTaxFC = FunSV.uDecimalF2(docLine.ArriveTotalMnyFC - docLine.ArriveTotalNetMnyFC);
                                                        docLine.ArriveTotalTaxAC = FunSV.uDecimalF2(docLine.ArriveTotalMnyAC - docLine.ArriveTotalNetMnyAC);

                                                    }
                                                    else
                                                    {
                                                        //价格不含税 :未税金额=价格*数量; 价税合计=未税金额*（1+税率）；税额=未税金额*税率或者价税合计-未税金额
                                                        //实收价税合计
                                                        docLine.TotalMnyTC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceTC * (1 + docLine.TaxRate));
                                                        docLine.TotalMnyFC = FunSV.uDecimalF2(docLine.RcvQtyPU * FinallyPriceFC * (1 + docLine.TaxRate));
                                                        docLine.TotalMnyAC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceAC * (1 + docLine.TaxRate));
                                                        //实收未税额
                                                        docLine.TotalNetMnyTC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceTC);
                                                        docLine.TotalNetMnyFC = FunSV.uDecimalF2(docLine.RcvQtyPU * FinallyPriceFC);
                                                        docLine.TotalNetMnyAC = FunSV.uDecimalF2(docLine.RcvQtyPU * docLine.FinallyPriceAC);
                                                        //实收税额
                                                        docLine.TotalTaxTC = FunSV.uDecimalF2(docLine.TotalMnyTC - docLine.TotalNetMnyTC);
                                                        docLine.TotalTaxFC = FunSV.uDecimalF2(docLine.TotalMnyFC - docLine.TotalNetMnyFC);
                                                        docLine.TotalTaxAC = FunSV.uDecimalF2(docLine.TotalMnyAC - docLine.TotalNetMnyAC);


                                                        //实到价税合计
                                                        docLine.ArriveTotalMnyTC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceTC * (1 + docLine.TaxRate));
                                                        docLine.ArriveTotalMnyFC = FunSV.uDecimalF2(docLine.ArriveQtyPU * FinallyPriceFC * (1 + docLine.TaxRate));
                                                        docLine.ArriveTotalMnyAC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceAC * (1 + docLine.TaxRate));
                                                        //实到未税额
                                                        docLine.ArriveTotalNetMnyTC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceTC);
                                                        docLine.ArriveTotalNetMnyFC = FunSV.uDecimalF2(docLine.ArriveQtyPU * FinallyPriceFC);
                                                        docLine.ArriveTotalNetMnyAC = FunSV.uDecimalF2(docLine.ArriveQtyPU * docLine.FinallyPriceAC);
                                                        //实到税额
                                                        docLine.ArriveTotalTaxTC = FunSV.uDecimalF2(docLine.ArriveTotalMnyTC - docLine.ArriveTotalNetMnyTC);
                                                        docLine.ArriveTotalTaxFC = FunSV.uDecimalF2(docLine.ArriveTotalMnyFC - docLine.ArriveTotalNetMnyFC);
                                                        docLine.ArriveTotalTaxAC = FunSV.uDecimalF2(docLine.ArriveTotalMnyAC - docLine.ArriveTotalNetMnyAC);

                                                    }

                                                    #region 修改税明细字表
                                                    foreach (UFIDA.U9.ISV.RCV.DTO.OBARcvTaxDTOData rcvTax in docLine.RcvTaxs)
                                                    {
                                                        //if (rcvLine.RcvTaxs!=null)
                                                        //{
                                                        //    using (ISession session = Session.Open())
                                                        //    { 
                                                        //        for (int i = rcvLine.RcvTaxs.Count; i > 0; i--)
                                                        //        {
                                                        //            rcvLine.RcvTaxs[i - 1].Remove();
                                                        //        } 
                                                        //        session.Commit();
                                                        //    }
                                                        //}
                                                        //.TaxLineNo = 1;
                                                        if (rcvTax.TaxMnyType == 1)
                                                        {
                                                            rcvTax.TaxMnyTC = docLine.TotalTaxTC;
                                                            rcvTax.TaxMnyAC = docLine.TotalTaxAC;
                                                            rcvTax.TaxMnyFC = docLine.TotalTaxFC;
                                                        }
                                                        else if (rcvTax.TaxMnyType == 2)
                                                        {
                                                            rcvTax.TaxMnyTC = docLine.ArriveTotalTaxTC;
                                                            rcvTax.TaxMnyAC = docLine.ArriveTotalTaxAC;
                                                            rcvTax.TaxMnyFC = docLine.ArriveTotalTaxFC;
                                                        }
                                                    }
                                                    #endregion
                                                }

                                                #endregion 修改数量

                                            }
                                            //入库确认日期
                                            if (!string.IsNullOrWhiteSpace(line.ConfirmDate))
                                            {
                                                docLine.ConfirmDate = FunSV.uDateTime(line.ConfirmDate);
                                            }

                                            if (!string.IsNullOrWhiteSpace(line.Memo))
                                            {
                                                docLine.Memo = line.Memo;
                                            }
                                            #region 存储地点
                                            UFIDA.U9.CBO.SCM.Warehouse.Warehouse wh = null;
                                            if (!string.IsNullOrWhiteSpace(line.WhCode))
                                            {
                                                wh = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(org, FunSV.uStr(line.WhCode));
                                                if (wh == null)
                                                {
                                                    throw new Exception("编号:" + org.Code + "组织找不到编码为：" + FunSV.uStr(line.WhCode) + "的存储地点");
                                                }
                                                else
                                                {
                                                    docLine.Wh = new PM.DTOs.BESimp4UIDTOData();
                                                    docLine.Wh.ID = wh.ID;
                                                    docLine.Wh.Code = wh.Code;
                                                    docLine.StorageType = wh.StorageType.Value;
                                                }

                                                #region 库位编码
                                                if (!string.IsNullOrWhiteSpace(line.BinCode))
                                                {
                                                    Bin bin = QueryEntity.GetBin(wh, line.BinCode);
                                                    docLine.RcvLineLocations = new List<ISV.RCV.DTO.OBARcvLineLocationDTOData>();
                                                    ISV.RCV.DTO.OBARcvLineLocationDTOData Locat = new ISV.RCV.DTO.OBARcvLineLocationDTOData();
                                                    Locat.LocationNo = 1;
                                                    Locat.Location = new PM.DTOs.BESimp4UIDTOData(bin.ID, bin.Code, bin.Name);


                                                    //	销售退回收货单
                                                    if (doc.ReceivementType != UFIDA.U9.CBO.SCM.Enums.ReceivementTypeEnum.SaleReturn)
                                                    {
                                                        Locat.LocationQtyTBU = docLine.RcvQtyTBU;     //实到数量2
                                                        if (docLine.RcvQtyTU > 0)
                                                        {
                                                            Locat.LocationQtyTU = docLine.RcvQtyTU; //实收数量1
                                                        }
                                                        else if (docLine.ArriveQtyTU > 0)
                                                        {
                                                            Locat.LocationQtyTU = docLine.ArriveQtyTU;
                                                        }
                                                    }
                                                    if (!string.IsNullOrWhiteSpace(line.LotCode))
                                                    {
                                                        Locat.InvLotCode = line.LotCode;
                                                    }
                                                    docLine.RcvLineLocations.Add(Locat);
                                                }
                                                #endregion 库位编码
                                            }
                                            if (wh == null && docLine.Wh != null)
                                            {
                                                wh = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(org, FunSV.uStr(docLine.Wh.Code));
                                            }

                                            #region 批号   
                                            LotMaster LotM = null;
                                            ItemMaster Item = ItemMaster.Finder.FindByID(docLine.ItemInfo.ItemID);
                                            if (Item != null && Item.InventoryInfo.LotParam != null && wh != null && wh.IsLot && !string.IsNullOrWhiteSpace(line.LotCode))
                                            {
                                                LotM = LotMaster.Finder.Find("ItemCode=@ItemCode and LotCode=@LotCode", new OqlParam(line.ItemCode), new OqlParam(line.LotCode));

                                                if (LotM != null)
                                                {
                                                    docLine.InvLot = LotM.ID;
                                                }
                                                docLine.InvLotCode = line.LotCode;
                                            }
                                            #endregion 批号
                                            #endregion 存储地点

                                            #region 扩展字段
                                            if (line.DescFlexFieldInfo != null)
                                            {
                                                if (docLine.DescFlexSegments == null)
                                                    docLine.DescFlexSegments = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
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

                                                line.DescFlexFieldInfo.U9PubDescSeg50 = TBUToPBURate.ToString();
                                            }
                                            #endregion 扩展字段
                                            //docLine.ActionType = 12;
                                            //docLine.ActionType = FunSV.uInt(line.FreeType);
                                            //docLine.ActionType = 1;
                                            RCVLineList.Add(docLine);
                                            ////oBARcvL.Add(docLine);
                                        }
                                        //else if (rcvLine != null && docLine.ID == rcvLine.ID)
                                        //{
                                        //    docLine.ActionType = 1;
                                        //    //docLine.ActionType = FunSV.uInt(line.FreeType);
                                        //    ////oBARcvL.Add(docLine);
                                        //}
                                    }
                                }

                                //dto.RcvLines = RCVLineList;
                                #endregion
                            }

                            #region 修改单行  
                            if (RCVLineList.Count > 0)
                            {
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                //UFIDA.U9.ISV.RCV.Proxy.ModifyRCVSRVProxy Proxy2 = new ISV.RCV.Proxy.ModifyRCVSRVProxy();
                                //Proxy2.RCVList = RCVList;
                                //List<PM.Rcv.ReceivementData> IDList = Proxy2.Do();

                                UFIDA.U9.ISV.RCV.Proxy.ModifyRCVLineSRVProxy Proxy2 = new ISV.RCV.Proxy.ModifyRCVLineSRVProxy();
                                Proxy2.RCVLineList = RCVLineList;
                                List<PM.Rcv.RcvLineData> IDList = Proxy2.Do(org.ID);
                            }
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            doc = Receivement.Finder.FindByID(doc.ID);
                            using (UFSoft.UBF.Business.ISession session = Session.Open())
                            {
                                foreach (RcvLine rcvLine in doc.RcvLines)
                                {

                                    PM.PO.POLine poL = PM.PO.POLine.Finder.FindByID(rcvLine.SrcDoc.SrcDocLine.EntityID);
                                    if (poL != null)
                                    {
                                        rcvLine.ItemInfo = poL.ItemInfo;
                                        session.InList(rcvLine);
                                    }
                                }
                                session.Commit();
                            }
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            if (!doc.RcvDocType.IsLineApprove)
                            {
                                ApproveDoc.ApproveRcv(doc, FunSV.uInt(bpObj.Status));
                            }
                            else
                            {
                                foreach (RcvLineMDTOData line in bpObj.Lines)
                                {
                                    RcvLine docLine = RcvLine.Finder.Find("Receivement.DocNo=@DocNo and DocLineNo=@DocLineNo"
                                        , new OqlParam(FunSV.uStr(bpObj.DocNo)), new OqlParam(FunSV.uInt(line.DocLineNo)));
                                    if (string.IsNullOrWhiteSpace(line.DocLineNo) && line.DescFlexFieldInfo != null && !string.IsNullOrWhiteSpace(line.DescFlexFieldInfo.U9PrivateDescSeg2))
                                    {
                                        docLine = RcvLine.Finder.Find("Receivement.DocNo=@DocNo and DescFlexSegments.PrivateDescSeg4=@DocLineNo"
                                           , new OqlParam(FunSV.uStr(bpObj.DocNo)), new OqlParam(line.DescFlexFieldInfo.U9PrivateDescSeg2));
                                    }
                                    if (docLine != null)
                                    {
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                        UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                        docLine = RcvLine.Finder.FindByID(docLine.ID);
                                        if (!string.IsNullOrWhiteSpace(line.Status))
                                        {
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                            docLine = RcvLine.Finder.FindByID(docLine.ID);
                                            if (!string.IsNullOrWhiteSpace(line.Status))
                                            {
                                                ApproveDoc.ApproveRcvLine(docLine, FunSV.uInt(line.Status));
                                            }
                                        }
                                    }
                                    else if (!string.IsNullOrWhiteSpace(line.DocLineNo))
                                    {
                                        throw new Exception("编号:" + org.Code + "组织找不到单号:" + FunSV.uStr(bpObj.DocNo) + ",行号:" + FunSV.uInt(line.DocLineNo) + "的收货单行!");
                                    }
                                }
                            }
                            #endregion 修改单行

                            #region 审核与组合返回数据
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            doc = Receivement.Finder.FindByID(doc.ID);

                            result.Status = "1"; //1.成功 .0.失败
                            result.Msg = "";
                            result.DocNo = string.Format(doc.DocNo);
                            result.ID = string.Format(FunSV.uStr(doc.ID));
                            List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                            foreach (RcvLine lin in doc.RcvLines)
                            {
                                IDictionary<string, string> Lines = new Dictionary<string, string>();
                                Lines.Add("DocNo", doc.DocNo);
                                Lines.Add("DocLineNo", lin.DocLineNo.ToString());
                                Lines.Add("outBizCode", lin.DescFlexSegments.PrivateDescSeg4);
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
                result.DocNo = "";
                result.ID = "0";
                StackTrace = ex.StackTrace;
            }
            #endregion 创建收货单服务

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            string sec = "\r\n【耗时】:" + ts.TotalSeconds.ToString() + "秒";
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + sec, this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            Tools.WriteLogs("接收日志\\收货单", timeB, "创建收货单", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));
            //Tools.InsertU9Log(orgCode, "", "创建收货单", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace+sec, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return result;
        }

        /// <summary>
        /// 修改收货单行数量
        /// </summary>
        /// <param name="ID"></param>
        public static void ModifyRcvLineQtyPU(RcvLine line, decimal amount, decimal amountPU)
        {
            using (ISession session = Session.Open())
            {
                Receivement rcv = line.Receivement;

                //修改点收数量
                line.EyeballingQtyTU = amount;
                line.EyeballingQtyPU = amountPU;
                line.EyeballingQtyCU = amount;
                line.EyeballingQtySU = amount;
                //修改实收数量
                line.RcvQtyTU = amount;
                line.RcvQtyPU = amountPU;
                line.RcvQtyCU = amount;
                line.RcvQtySU = amount;
                //可立账数量
                line.CanAPConfirmQtyTU = amount;
                line.CanAPConfirmQtyPU = amount;
                line.CanAPConfirmQtyCU = amount;
                line.CanAPConfirmQtySU = amount;
                //拒收数量
                line.RejectQtyTU = line.ArriveQtyTU - amount;
                line.RejectQtyPU = line.ArriveQtyTU - amount;
                line.RejectQtyCU = line.ArriveQtyTU - amount;
                line.RejectQtySU = line.ArriveQtyTU - amount;
                //退补数量
                line.RtnFillQtyTU = line.ArriveQtyTU - amount;
                line.RtnFillQtyPU = line.ArriveQtyTU - amount;
                line.RtnFillQtyCU = line.ArriveQtyTU - amount;
                line.RtnFillQtySU = line.ArriveQtyTU - amount;
                ////实收价税合计
                //line.TotalMnyTC = amount * line.FinallyPriceTC;
                //line.TotalMnyFC = amount * line.FinallyPriceTC;
                //line.TotalMnyAC = amount * line.FinallyPriceTC;

                if (rcv.IsPriceIncludeTax)
                {
                    line.ArriveTotalMnyTC = rcv.AC.MoneyRound.GetRoundValue(line.FinallyPriceTC * line.ArriveQtyPU);//  价税合计(原币)  

                    if (line.TaxRate == 0)
                    {
                        line.ArriveTotalTaxTC = 0;//税额(原本)
                        line.ArriveTotalNetMnyTC = rcv.AC.MoneyRound.GetRoundValue(line.ArriveTotalMnyTC - line.ArriveTotalTaxTC);//  未税金额(原币) 
                    }
                    else if (line.TaxSchedule.TaxScheduleTaxs[0].Tax.TaxAmountCalMethod == UFIDA.U9.CBO.FI.Tax.TaxAmountCalMethodEnum.TaxByMoneyEmbedded)
                    {
                        line.ArriveTotalTaxTC = rcv.AC.MoneyRound.GetRoundValue(line.ArriveTotalMnyTC * line.TaxRate);//税额(原本)
                        line.ArriveTotalNetMnyTC = rcv.AC.MoneyRound.GetRoundValue(line.ArriveTotalMnyTC - line.ArriveTotalTaxTC);//  未税金额(原币)                     
                    }
                    else if (line.TaxSchedule.TaxScheduleTaxs[0].Tax.TaxAmountCalMethod == UFIDA.U9.CBO.FI.Tax.TaxAmountCalMethodEnum.TaxByMoneyAdded)
                    {
                        line.ArriveTotalNetMnyTC = rcv.AC.MoneyRound.GetRoundValue(line.ArriveTotalMnyTC / (1 + line.TaxRate));//  未税金额(原币)  
                        line.ArriveTotalTaxTC = rcv.AC.MoneyRound.GetRoundValue(line.ArriveTotalMnyTC - line.ArriveTotalNetMnyTC);//税额(原本) 
                    }
                }
                else
                {
                    line.ArriveTotalNetMnyTC = rcv.AC.MoneyRound.GetRoundValue(line.FinallyPriceTC * line.ArriveQtyPU);//未税金额(原币) 
                    if (line.TaxRate == 0)
                    {
                        line.ArriveTotalMnyTC = rcv.AC.MoneyRound.GetRoundValue(line.ArriveTotalNetMnyTC);//价税合计(原币)  
                        line.ArriveTotalTaxTC = 0;//税额(原本)
                    }
                    else if (line.TaxSchedule.TaxScheduleTaxs[0].Tax.TaxAmountCalMethod == UFIDA.U9.CBO.FI.Tax.TaxAmountCalMethodEnum.TaxByMoneyEmbedded)
                    {
                        line.ArriveTotalMnyTC = rcv.AC.MoneyRound.GetRoundValue(line.ArriveTotalNetMnyTC / (1 - line.TaxRate));//价税合计(原币)  
                        line.ArriveTotalTaxTC = rcv.AC.MoneyRound.GetRoundValue(line.ArriveTotalMnyTC - line.ArriveTotalNetMnyTC);//税额(原本)
                    }
                    else if (line.TaxSchedule.TaxScheduleTaxs[0].Tax.TaxAmountCalMethod == UFIDA.U9.CBO.FI.Tax.TaxAmountCalMethodEnum.TaxByMoneyAdded)
                    {
                        line.ArriveTotalTaxTC = rcv.AC.MoneyRound.GetRoundValue(line.ArriveTotalNetMnyTC * line.TaxRate);//税额(原本)
                        line.ArriveTotalMnyTC = rcv.AC.MoneyRound.GetRoundValue(line.ArriveTotalNetMnyTC + line.ArriveTotalTaxTC);//价税合计(原币)                        
                    }
                }
                line.TotalMnyTC = line.ArriveTotalMnyTC;
                line.TotalTaxTC = line.ArriveTotalTaxTC;
                line.TotalNetMnyTC = line.ArriveTotalNetMnyTC;

                session.Commit();
            }
        }
    }

	#endregion
	
	
}