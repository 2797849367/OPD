namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Base.Organization;
    using InvDoc.MiscRcv;
    using InvDoc.MiscShip;
    using InvDoc.TransferIn;
    using InvDoc.TransferOut;
    using MO.Complete;
    using MO.Issue;
    using Newtonsoft.Json;
    using PM.PMIssue;
    using PM.Rcv;
    using SM.Ship;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using UFSoft.UBF.AopFrame;
    using UFSoft.UBF.Business;
    using UFSoft.UBF.Transactions;
    using UFSoft.UBF.Util.Context;
    using WebApiSV.InterfaceSV;

    /// <summary>
    /// DocRetFromMRP partial 
    /// </summary>	
    public partial class DocRetFromMRP 
	{	
		internal BaseStrategy Select()
		{
			return new DocRetFromMRPImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class DocRetFromMRPImpementStrategy : BaseStrategy
	{
		public DocRetFromMRPImpementStrategy() { }

		public override object Do(object obj)
		{						
			DocRetFromMRP bpObj = (DocRetFromMRP)obj;


            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            result.Status = "";
            result.Msg = "";
            result.DocNo = bpObj.DocNo;
            result.ID = "0";
            result.SrcID = bpObj.SrcID;
            long orgID = UFIDA.U9.Base.Context.LoginOrg.ID;
            string orgCode = UFIDA.U9.Base.Context.LoginOrg.Code;
            string userCode = UFIDA.U9.Base.Context.LoginUser;
            Organization org = Organization.Finder.FindByID(FunSV.uLong(orgID));
            string guid1 = Guid.NewGuid().ToString();
            DateTime timeB = DateTime.Now;
            string StackTrace = "";
            #region 审核单据服务

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<DocRetFromMRP>(bpObj);

                    if (!FunSV.uIsNull(chkFields))
                    {
                        throw new Exception(chkFields);
                    }
                    if (FunSV.uIsNull(bpObj.DocClass))
                    {
                        throw new Exception("单据种类:DocClass数据为null");
                    }
                    if (FunSV.uIsNull(bpObj.DocNo))
                    {
                        throw new Exception("单号:DocNo数据为null");
                    }
                    if (FunSV.uIsNull(bpObj.ApprovalStatus))
                    {
                        throw new Exception("审核状态:ApprovalStatus数据为null");
                    }
                    #region 阝


                    try
                    {

                        //using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                        //{
                        #region OA单据回传功能点
                        switch (bpObj.DocClass)
                        {
                            #region SQL查询
                            case "OQL解析":
                                {
                                    result = QueryEntity.ParsOql(bpObj.DocNo);
                                    return result;
                                }
                            case "SQL查询":
                                {
                                    result = QueryEntity.GetSqlQuery(bpObj.DocNo);
                                    return result;
                                }
                            case "OQL查询":
                                {
                                    result = QueryEntity.GetOqlQuery(bpObj.DocNo);
                                    return result;
                                }
                            case "执行SQL":
                                {
                                    result = QueryEntity.ExecuteSql(bpObj.DocNo);
                                    return result;
                                }
                            case "获取数据库名称":
                                {
                                    result = QueryEntity.GetDBName(bpObj.ApprovalMsg);
                                    return result;
                                }
                            case "iisreset":
                                {
                                    System.Diagnostics.Process.Start("iisreset");//重启 
                                    result.Status = QueryEntity.RestartIIS();
                                    result.Msg = "iisreset";
                                    return result;
                                }
                            case "测试连接":
                                {
                                    result = QueryEntity.TestSqlUserConnect(bpObj.ApprovalMsg);
                                    return result;
                                }
                            case "execute":
                                {
                                    result = QueryEntity.RunSql(bpObj.ApprovalStatus, bpObj.ApprovalMsg, bpObj.DocNo);
                                    return result;
                                }

                                #endregion
                        }
                        #endregion OA单据回传功能点  d
                        //    scope.Commit();
                        //}
                    }
                    catch (Exception exc)
                    {

                        result.Status = "0";
                        result.Msg = "U9服务错误: " + exc.Message;
                        result.DocNo = StackTrace = exc.StackTrace;
                        result.ID = "0";
                        return result;
                    }

                    #endregion
                    #endregion 检查字段缺


                    #region 调用审核单据服务
                    FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[审核单据服务],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());

                    #region 完工报告
                    if (bpObj.DocClass.Equals("完工报告"))
                    {
                        CompleteRpt doc = QueryEntity.GetCompleteRpt(org, bpObj.DocNo);
                        if (!string.IsNullOrWhiteSpace(bpObj.ApprovalMsg))
                        {
                            CBO.SCM.Bin.Bin bin = QueryEntity.GetBin(doc.RcvWh, bpObj.ApprovalMsg);
                            if (bin != null)
                            {
                                using (ISession session = Session.Open())
                                {
                                    doc.Bin = bin;
                                    foreach (CompleteRptRcvLine line in doc.CompleteRptRcvLines)
                                    {
                                        line.Bin = bin;
                                        //foreach (CompleteRptRcvLineBalanceRoute RcvLine in line.CompleteRptRcvLineBalanceRoutes)
                                        //{
                                        //    RcvLine.ToBin = bin;
                                        //    session.InList(RcvLine);
                                        //}
                                        session.InList(line);
                                    }
                                    session.Commit();
                                }
                            }
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            doc = CompleteRpt.Finder.FindByID(FunSV.uLong(doc.ID));
                        }
                    }
                    #endregion

                    using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                    {
                        #region OA单据回传功能点
                        switch (bpObj.DocClass)
                        {
                            #region 审核

                            case "请购单":
                                {
                                    UFIDA.U9.PR.PurchaseRequest.PR doc = QueryEntity.GetPR(org, bpObj.DocNo);
                                    ApproveDoc.ApprovePR(doc, FunSV.uInt(bpObj.ApprovalStatus));
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = string.Format(doc.DocNo);
                                    result.ID = string.Format(FunSV.uStr(doc.ID));
                                    break;
                                }
                            case "销售订单":
                                {
                                    SM.SO.SO doc = QueryEntity.GetSO(org, bpObj.DocNo);
                                    ApproveDoc.ApproveSO(doc, FunSV.uInt(bpObj.ApprovalStatus));
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = string.Format(doc.DocNo);
                                    result.ID = string.Format(FunSV.uStr(doc.ID));
                                    break;
                                }
                            case "收货单":
                                {
                                    Receivement doc = QueryEntity.GetReceivement(org, bpObj.DocNo);
                                    ApproveDoc.ApproveRcv(doc, FunSV.uInt(bpObj.ApprovalStatus));
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = string.Format(doc.DocNo);
                                    result.ID = string.Format(FunSV.uStr(doc.ID));
                                    break;
                                }
                            case "出货单":
                                {
                                    Ship doc = QueryEntity.GetShip(org, bpObj.DocNo);
                                    ApproveDoc.ApproveShip(doc, FunSV.uInt(bpObj.ApprovalStatus));
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = string.Format(doc.DocNo);
                                    result.ID = string.Format(FunSV.uStr(doc.ID));
                                    break;
                                }
                            case "生产领料单":
                                {
                                    IssueDoc doc = QueryEntity.GetIssueDoc(org, bpObj.DocNo);
                                    ApproveDoc.ApproveIssueDoc(doc, FunSV.uInt(bpObj.ApprovalStatus));
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = string.Format(doc.DocNo);
                                    result.ID = string.Format(FunSV.uStr(doc.ID));
                                    break;
                                }
                            case "库存调入单":
                                {
                                    TransferIn doc = QueryEntity.GetTransferIn(org, bpObj.DocNo);
                                    ApproveDoc.ApproveTransferIn(doc, FunSV.uInt(bpObj.ApprovalStatus));
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = string.Format(doc.DocNo);
                                    result.ID = string.Format(FunSV.uStr(doc.ID));
                                    break;
                                }
                            case "库存调出单":
                                {
                                    TransferOut doc = QueryEntity.GetTransferOut(org, bpObj.DocNo);
                                    ApproveDoc.ApproveTransferOut(doc, FunSV.uInt(bpObj.ApprovalStatus));
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = string.Format(doc.DocNo);
                                    result.ID = string.Format(FunSV.uStr(doc.ID));
                                    break;
                                }
                            case "委外发料单":
                                {
                                    PMIssueDoc doc = QueryEntity.GetPMIssueDoc(org, bpObj.DocNo);
                                    ApproveDoc.ApprovePMIssueDoc(doc, FunSV.uInt(bpObj.ApprovalStatus));
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = string.Format(doc.DocNo);
                                    result.ID = string.Format(FunSV.uStr(doc.ID));
                                    break;
                                }
                            case "库存杂发单":
                                {
                                    MiscShipment doc = QueryEntity.GetMiscShipment(org, bpObj.DocNo);
                                    ApproveDoc.ApproveMiscShipment(doc, FunSV.uInt(bpObj.ApprovalStatus));
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = string.Format(doc.DocNo);
                                    result.ID = string.Format(FunSV.uStr(doc.ID));
                                    break;
                                }
                            case "库存杂收单":
                                {
                                    MiscRcvTrans doc = QueryEntity.GetMiscRcvTrans(org, bpObj.DocNo);
                                    ApproveDoc.ApproveMiscRcvTrans(doc, FunSV.uInt(bpObj.ApprovalStatus));
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = string.Format(doc.DocNo);
                                    result.ID = string.Format(FunSV.uStr(doc.ID));
                                    break;
                                }
                            case "完工报告":
                                {
                                    CompleteRpt doc = QueryEntity.GetCompleteRpt(org, bpObj.DocNo);
                                    ApproveDoc.ApproveCompleteRpt(doc, FunSV.uInt(bpObj.ApprovalStatus));
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = string.Format(doc.DocNo);
                                    result.ID = string.Format(FunSV.uStr(doc.ID));
                                    break;
                                }
                            default:
                                {
                                    throw new Exception("暂未提供这种单据的回传接口!");
                                }
                                #endregion
                        }
                        #endregion OA单据回传功能点 
                        //using (UFSoft.UBF.Business.ISession session = Session.Open())
                        //{
                        //    session.Commit(); 
                        //}
                        scope.Commit();
                    }
                    #endregion

                }
            }
            catch (System.Exception ex)
            {
                result.Status = "0";
                result.Msg = "U9服务错误: " + ex.Message;
                //result.DocNo = "";
                result.ID = "0";
                StackTrace = ex.StackTrace;

            }
            #endregion 审核单据服务

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            int sec = (int)ts.TotalSeconds;
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + " ,耗时:" + sec.ToString() + "秒", this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            //Tools.InsertU9Log(orgCode, "", "审核单据服务", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace, JsonConvert.SerializeObject(result), result.DocNo, result.ID);
            Tools.WriteLogs("接收日志\\审核单据服务", timeB, "审核单据服务", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));
            return result;
        }		
	}

	#endregion
	
	
}