using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.Base.Organization;
using UFIDA.U9.Base.Profile;
using UFIDA.U9.CBO.FI.BankAccount;
using UFIDA.U9.CBO.FI.CashAccount;
using UFIDA.U9.CBO.FI.SettlementMethod;
using UFIDA.U9.CBO.HR.Department;
using UFIDA.U9.CBO.HR.Operator;
using UFIDA.U9.CBO.SCM.Bin;
using UFIDA.U9.CBO.SCM.Customer;
using UFIDA.U9.CBO.SCM.Item;
using UFIDA.U9.CBO.SCM.ProjectTask;
using UFIDA.U9.CBO.SCM.Supplier;
using UFIDA.U9.CBO.SCM.Warehouse;
using UFIDA.U9.InvDoc.MiscRcv;
using UFIDA.U9.InvDoc.MiscShip;
using UFIDA.U9.InvDoc.TransferForm;
using UFIDA.U9.InvDoc.TransferIn;
using UFIDA.U9.InvDoc.TransferOut;
using UFIDA.U9.Lot;
using UFIDA.U9.MO.Complete;
using UFIDA.U9.MO.Issue;
using UFIDA.U9.PM.PMIssue;
using UFIDA.U9.PM.Pub;
using UFIDA.U9.PM.Rcv;
using UFIDA.U9.PPR.PurDiscountPolicy;
using UFIDA.U9.PPR.PurPriceAdjustment;
using UFIDA.U9.PR.PurchaseRequest;
using UFIDA.U9.SM.ForecastOrder;
using UFIDA.U9.SM.RMA;
using UFIDA.U9.SM.Ship;
using UFIDA.U9.SM.SO;
using UFIDA.U9.SPR.SaleDiscountPolicy;
using UFIDA.U9.SPR.SalePriceAdjustment;
using UFSoft.UBF.PL;

namespace UFIDA.U9.Cust.HanYu.WebApiSV.InterfaceSV
{
    /// <summary>
    /// 查询实体
    /// </summary>
    public class QueryEntity
    {
        #region 单据类型
        /// <summary>
        /// 预测订单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static ForecastOrderDocType GetFODocType(Organization org, string code)
        {
            //单据类型
            SM.ForecastOrder.ForecastOrderDocType docType = SM.ForecastOrder.ForecastOrderDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的预测订单单据类型!");
            }
            return docType;
        }
        /// <summary>
        /// 销售订单单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static SODocType GetSODocType(Organization org, string code)
        {
            //单据类型
            UFIDA.U9.SM.SO.SODocType docType = UFIDA.U9.SM.SO.SODocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的销售订单单据类型!");
            }
            return docType;
        }
        /// <summary>
        /// 出货单单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static ShipDocType GetShipDocType(Organization org, string code)
        {
            //单据类型
            ShipDocType docType = ShipDocType.FindByCode(org, FunSV.uStr(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的出货单单据类型!");
            }
            return docType;
        }
        /// <summary>
        /// 退回处理单单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static RMADocType GetRMADocType(Organization org, string code)
        {
            //单据类型
            RMADocType docType = RMADocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的退回处理单单据类型!");
            }
            return docType;
        }
        /// <summary>
        /// 请购单单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static PRDocType GetPRDocType(Organization org, string code)
        {
            //单据类型
            UFIDA.U9.PR.PurchaseRequest.PRDocType docType = UFIDA.U9.PR.PurchaseRequest.PRDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的请购单单据类型！");
            }
            return docType;
        }
        /// <summary>
        /// ASN单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static UFIDA.U9.PM.ASN.ASNDocType GetASNDocType(Organization org, string code)
        {
            //单据类型
            UFIDA.U9.PM.ASN.ASNDocType docType = UFIDA.U9.PM.ASN.ASNDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的ASN单据类型!");
            }
            return docType;
        }
        /// <summary>
        /// 应付单单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static UFIDA.U9.AP.APBill.APDocType GetAPDocType(Organization org, string code)
        {
            //单据类型
            UFIDA.U9.AP.APBill.APDocType docType = UFIDA.U9.AP.APBill.APDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的应付单单据类型!");
            }
            return docType;
        }

        /// <summary>
        /// 收货单单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static RcvDocType GetRcvDocType(Organization org, string code)
        {
            //单据类型
            UFIDA.U9.PM.Pub.RcvDocType docType = RcvDocType.FindByCode(org, FunSV.uStr(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的收货单单据类型!");
            }
            return docType;
        }
        /// <summary>
        /// 库存杂发单单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static MiscShipDocType GetMiscShipDocType(Organization org, string code)
        {
            //单据类型
            MiscShipDocType docType = MiscShipDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的库存杂发单单据类型!");
            }
            return docType;
        }
        /// <summary>
        /// 库存杂收单单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static MiscRcvDocType GetMiscRcvDocType(Organization org, string code)
        {
            //单据类型
            MiscRcvDocType docType = MiscRcvDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的库存杂收单单据类型!");
            }
            return docType;
        }

        /// <summary>
        /// 完工报告单据类别
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static CompleteRptDocType GetCompleteRptDocType(Organization org, string code)
        {
            //单据类型
            CompleteRptDocType docType = CompleteRptDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的完工报告单据类别!");
            }


            //if (docType.IsCreatedByPush == true && docType.BusinessType.Value == 47)
            //{
            //    throw new Exception("编号:" + org.Code + "组织编号:" + code + "的完工报告单单据类型没有勾选’上游推出‘且业务类型为’标准生产‘!");
            //}
            return docType;
        }
        /// <summary>
        /// 调入单据类别
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static TransInDocType GetTransInDocType(Organization org, string code)
        {
            //单据类型
            TransInDocType docType = TransInDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的调入单据类别!");
            }
            return docType;
        }
        /// <summary>
        /// 调出单据类别
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static TransOutDocType GetTransOutDocType(Organization org, string code)
        {
            //单据类型
            TransOutDocType docType = TransOutDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的调出单据类别!");
            }
            return docType;
        }


        /// <summary>
        /// 料品形态转换单单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static TransferFormDocType GetTransferFormDocType(Organization org, string code)
        {
            //单据类型
            TransferFormDocType docType = TransferFormDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的料品形态转换单单据类型!");
            }
            return docType;
        }
        /// <summary>
        /// 付款单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static UFIDA.U9.AP.Payment.PayDocType GetPayDocType(Organization org, string code)
        {
            //付款单据类型
            UFIDA.U9.AP.Payment.PayDocType docType = UFIDA.U9.AP.Payment.PayDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的付款单据类型!");
            }
            return docType;
        }
        /// <summary>
        /// 收款单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static AR.Receival.RecDocType GetRecDocType(Organization org, string code)
        {
            //收款单据类型
            UFIDA.U9.AR.Receival.RecDocType docType = UFIDA.U9.AR.Receival.RecDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的收款单据类型!");
            }
            return docType;
        }


        /// <summary>
        /// 库存借出单单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static InvDoc.LendTrans.LendDocType GetLendDocType(Organization org, string code)
        {
            //单据类型
            UFIDA.U9.InvDoc.LendTrans.LendDocType docType = UFIDA.U9.InvDoc.LendTrans.LendDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的库存借出单单据类型!");
            }
            return docType;
        }
        /// <summary>
        /// 资产卡片单据类型
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static FA.FA_AssetCardDocTypeBE.AssetCardDocType GetAssetCardDocType(Organization org, string code)
        {
            //单据类型
            FA.FA_AssetCardDocTypeBE.AssetCardDocType docType = FA.FA_AssetCardDocTypeBE.AssetCardDocType.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (docType == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的资产卡片单据类型!");
            }
            return docType;
        }


        #endregion

        #region 单据 
        /// <summary>
        /// 请购单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static UFIDA.U9.PR.PurchaseRequest.PR GetPR(Organization org, string docNo)
        {
            UFIDA.U9.PR.PurchaseRequest.PR doc = UFIDA.U9.PR.PurchaseRequest.PR.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "请购单单据信息,请重试");
            }
            return doc;
        }
        /// <summary>
        /// 销售订单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static SO GetSO(Organization org, string docNo)
        {
            SO doc = SO.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "销售订单单据信息,请重试");
            }
            return doc;
        }
        /// <summary>
        /// 出货单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static Ship GetShip(Organization org, string docNo)
        {
            Ship doc = Ship.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "出货单单据信息,请重试");
            }
            return doc;
        }
        /// <summary>
        /// 采购订单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static PM.PO.PurchaseOrder GetPO(Organization org, string docNo)
        {
            PM.PO.PurchaseOrder doc = PM.PO.PurchaseOrder.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "采购订单单据信息,请重试");
            }
            return doc;
        }
        /// <summary>
        /// 收货单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static Receivement GetReceivement(Organization org, string docNo)
        {
            PM.Rcv.Receivement doc = PM.Rcv.Receivement.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "收货单单据信息,请重试");
            }
            return doc;
        }


        /// <summary>
        /// 生产领料单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static IssueDoc GetIssueDoc(Organization org, string docNo)
        {
            IssueDoc doc = IssueDoc.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "生产领料单单据信息,请重试");
            }
            return doc;
        }

        /// <summary>
        /// 委外发料单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static PMIssueDoc GetPMIssueDoc(Organization org, string docNo)
        {
            PMIssueDoc doc = PMIssueDoc.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "委外发料单单据信息,请重试");
            }
            return doc;
        }


        /// <summary>
        /// 库存调入单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static TransferIn GetTransferIn(Organization org, string docNo)
        {
            TransferIn doc = TransferIn.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "库存调入单单据信息,请重试");
            }
            return doc;
        }
        /// <summary>
        /// 库存调出单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static TransferOut GetTransferOut(Organization org, string docNo)
        {
            TransferOut doc = TransferOut.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "库存调入单单据信息,请重试");
            }
            return doc;
        }


        /// <summary>
        /// 库存借出单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static UFIDA.U9.InvDoc.LendTrans.LendTrans GetLendTrans(Organization org, string docNo)
        {
            UFIDA.U9.InvDoc.LendTrans.LendTrans doc = UFIDA.U9.InvDoc.LendTrans.LendTrans.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "库存借出单单据信息,请重试");
            }
            return doc;
        }
        /// <summary>
        /// 借出还入单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static UFIDA.U9.InvDoc.LendBackTrans.LendBackTrans GetLendBackTrans(Organization org, string docNo)
        {
            UFIDA.U9.InvDoc.LendBackTrans.LendBackTrans doc = UFIDA.U9.InvDoc.LendBackTrans.LendBackTrans.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "借出还入单单据信息,请重试");
            }
            return doc;
        }

        /// <summary>
        /// 库存杂发单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static MiscShipment GetMiscShipment(Organization org, string docNo)
        {
            MiscShipment doc = MiscShipment.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "库存杂发单单据信息,请重试");
            }
            return doc;
        }

        /// <summary>
        /// 库存杂收单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static MiscRcvTrans GetMiscRcvTrans(Organization org, string docNo)
        {
            MiscRcvTrans doc = MiscRcvTrans.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "库存杂收单单据信息,请重试");
            }
            return doc;
        }

        /// <summary>
        /// 完工报告单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static CompleteRpt GetCompleteRpt(Organization org, string docNo)
        {
            CompleteRpt doc = CompleteRpt.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "完工报告单据信息,请重试");
            }
            return doc;
        }


        /// <summary>
        /// 生产订单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static MO.MO.MO GetMO(Organization org, string docNo)
        {
            MO.MO.MO doc = MO.MO.MO.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到单号:" + docNo + "生产订单单据信息,请重试");
            }
            return doc;
        }
        /// <summary>
        /// 销售折扣单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static SaleDiscountPolicy GetSaleDiscountPolicy(Organization org, string docNo)
        {
            SaleDiscountPolicy doc = SaleDiscountPolicy.Finder.Find
                ("Org.ID=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到编号:" + docNo + "销售折扣单单据信息,请重试");
            }
            return doc;
        }
        /// <summary>
        /// 销售调价单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static SalePriceAdjustment GetSalePriceAdjustment(Organization org, string docNo)
        {
            SalePriceAdjustment doc = SalePriceAdjustment.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到编号:" + docNo + "销售调价单单据信息,请重试");
            }
            return doc;
        }

        /// <summary>
        /// 厂商折扣单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static PurDiscountPolicy GetPurDiscountPolicy(Organization org, string docNo)
        {
            PurDiscountPolicy doc = PurDiscountPolicy.Finder.Find
                ("Org.ID=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到编号:" + docNo + "厂商折扣单单据信息,请重试");
            }
            return doc;
        }
        /// <summary>
        /// 厂商调价单单据
        /// </summary>
        /// <param name="org"></param>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public static PurPriceAdjustment GetPurPriceAdjustment(Organization org, string docNo)
        {
            PurPriceAdjustment doc = PurPriceAdjustment.Finder.Find
                ("Org.ID=@Org and DocNo=@DocNo", new OqlParam(org.ID), new OqlParam(docNo));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织无法找到编号:" + docNo + "厂商调价单单据信息,请重试");
            }
            return doc;
        }

        #endregion

        #region 档案
        /// <summary>
        /// 参数设置
        /// </summary>
        /// <param name="ZJCode"></param>
        /// <param name="OrgCode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static string GetProfileValue(string ZJCode, string OrgCode)
        {
            string ret = string.Empty;
            ProfileValue dv = ProfileValue.Finder.Find("Profile.Code = @ZJCode and Organization.Code = @OrgCode",
                                                new OqlParam("ZJCode", ZJCode),
                                                new OqlParam("OrgCode", OrgCode)
                                                );
            if (dv != null && string.IsNullOrEmpty(dv.Value))
            {
                throw new Exception("编号:" + ZJCode + "组织没有配置编号为：" + ZJCode + "的参数设置！请维护。");
            }
            return ret;
        }
        /// <summary>
        /// 供应商
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static Supplier GetSupplier(Organization org, string code)
        {
            //供应商
            Supplier doc = Supplier.FindByCode(org, FunSV.uStr(code));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的供应商!");
            }
            return doc;
        }
        /// <summary>
        /// 供应商位置
        /// </summary>
        /// <param name="supp"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static SupplierSite GetSupplierSite(Supplier supp, string code)
        {
            //供应商位置
            SupplierSite doc = SupplierSite.Finder.FindByBusinessKey(FunSV.uStr(code), supp.Key);
            if (doc == null)
            {
                throw new Exception("在编号:" + supp.Org.Code + "组织供应商编号:" + supp.Code + "下找不到编号:" + FunSV.uStr(code) + "的供应商位置!");
            }
            return doc;
        }
        /// <summary>
        /// 客户
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static Customer GetCustomer(Organization org, string code)
        {
            //客户
            Customer doc = Customer.FindByCode(org, FunSV.uStr(code));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的客户!");
            }
            return doc;
        }
        /// <summary>
        /// 客户位置
        /// </summary>
        /// <param name="cust"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static CustomerSite GetCustomerSite(Customer cust, string code)
        {
            //客户位置
            CustomerSite doc = CustomerSite.Finder.FindByBusinessKey(FunSV.uStr(code), cust.Key);
            if (doc == null)
            {
                throw new Exception("在编号:" + cust.Org.Code + "组织客户编号:" + cust.Code + "下找不到编号:" + FunSV.uStr(code) + "的客户位置!");
            }
            return doc;
        }
        /// <summary>
        /// 料品
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static ItemMaster GetItemMaster(Organization org, string code)
        {
            //料品
            ItemMaster doc = ItemMaster.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的料品!");
            }
            return doc;
        }
        /// <summary>
        /// 存储地点
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static Warehouse GetWarehouse(Organization org, string code)
        {
            //存储地点
            Warehouse doc = Warehouse.FindByCode(org, FunSV.uStr(code));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的客户!");
            }
            return doc;
        }

        /// <summary>
        /// 库位
        /// </summary>
        /// <param name="Wh"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static Bin GetBin(Warehouse Wh, string code)
        {
            //库位
            Bin doc = Bin.Finder.Find("Warehouse.ID=@Wh and Code=@Code", new OqlParam(Wh.ID), new OqlParam(code));

            if (doc == null)
            {
                throw new Exception("编号:" + Wh.Code + "存储地点找不到编号:" + code + "的库位!");
            }
            return doc;
        }

        /// <summary>
        /// 业务员
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static Operators GetOperators(Organization org, string code)
        {
            //业务员
            Operators doc = Operators.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的业务员!");
            }
            return doc;
        }
        /// <summary>
        /// 部门
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static Department GetDepartment(Organization org, string code)
        {
            //部门
            Department doc = Department.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的部门!");
            }
            return doc;
        }
        /// <summary>
        /// 项目
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static Project GetProject(Organization org, string code)
        {
            //项目
            Project doc = Project.FindByCode(code);
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的项目!");
            }
            return doc;
        }

        /// <summary>
        /// 库存批号
        /// </summary>
        /// <param name="org"></param>
        /// <param name="ItemCode"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static LotMaster GetLotMaster(Organization org, string ItemCode, string code)
        {
            //库存批号

            LotMaster doc = LotMaster.Finder.Find("DataOwnerOrg=@DataOwnerOrg and ItemCode=@ItemCode and LotCode=@LotCode",
                new OqlParam(org.ID), new OqlParam(ItemCode), new OqlParam(code));

            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "料号:" + ItemCode + "的库存批号!");
            }
            return doc;
        }
        /// <summary>
        /// 库存批号
        /// </summary>
        /// <param name="org"></param>
        /// <param name="ItemCode"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static LotMaster GetLotMaster(string ItemCode, string code)
        {
            //库存批号

            LotMaster doc = LotMaster.Finder.Find("ItemCode=@ItemCode and LotCode=@LotCode", new OqlParam(ItemCode), new OqlParam(code));

            if (doc == null)
            {
                throw new Exception("找不到编号:" + code + "料号:" + ItemCode + "的库存批号!");
            }
            return doc;
        }

        /// <summary>
        /// 结算方式
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static SettlementMethod GetSettlementMethod(Organization org, string code)
        {
            //结算方式
            SettlementMethod doc = SettlementMethod.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的结算方式!");
            }
            return doc;
        }

        /// <summary>
        /// 现金账号
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static CashAccount GetCashAccount(Organization org, string code)
        {
            //现金账号
            CashAccount doc = CashAccount.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的现金账号!");
            }
            return doc;
        }

        /// <summary>
        /// 银行账号
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static BankAccount GetBankAccount(Organization org, string code)
        {
            //银行账号
            BankAccount doc = BankAccount.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的银行账号!");
            }
            return doc;
        }
        /// <summary>
        /// 资产类别
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static CBO.FA.FA_AssetCategoryBE.AssetCategory GetAssetCategory(Organization org, string code)
        {
            //资产类别
            CBO.FA.FA_AssetCategoryBE.AssetCategory doc = CBO.FA.FA_AssetCategoryBE.AssetCategory.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的资产类别!");
            }
            return doc;
        }
        /// <summary>
        /// 资产位置实体
        /// </summary>
        /// <param name="org"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static UFIDA.U9.FA.FA_Location.FA_Location GetFA_Location(Organization org, string code)
        {
            //资产类别
            UFIDA.U9.FA.FA_Location.FA_Location doc = UFIDA.U9.FA.FA_Location.FA_Location.Finder.Find("Org=@Org and Code=@Code", new OqlParam(org.ID), new OqlParam(code));
            if (doc == null)
            {
                throw new Exception("编号:" + org.Code + "组织找不到编号:" + code + "的资产位置实体!");
            }
            return doc;
        }
        /// <summary>
        /// 单位
        /// </summary> 
        /// <param name="code"></param>
        /// <returns></returns>
        public static Base.UOM.UOM GetUOM(string code)
        {
            //单位
            Base.UOM.UOM doc = Base.UOM.UOM.Finder.Find("Code=@Code", new OqlParam(code));
            if (doc == null)
            {
                throw new Exception("找不到编号:" + code + "的单位!");
            }
            return doc;
        }

        /// <summary>
        /// 银行账号组合
        /// </summary>
        /// <param name="bank"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static BankAccountCombin GetBankAccountCombin(BankAccount bank, string code)
        {
            //银行账号组合
            BankAccountCombin doc = BankAccountCombin.Finder.Find("Bank.ID=@Bank and SubBankAccount=@Code", new OqlParam(bank.ID), new OqlParam(code));
            if (doc == null)
            {
                throw new Exception("编号:" + bank.Org.Code + "组织找不到编号:" + bank.Code + "的银行账号下:" + code + "的银行子账号!");
            }
            return doc;
        }


        #endregion

        #region SQL查询

        /// <summary>
        /// OQL解析
        /// </summary>
        /// <param name="oql"></param>
        /// <returns></returns>
        public static UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData ParsOql(string oql)
        {
            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();

            try
            {

                UFSoft.UBF.Business.EntityViewQuery viewQuery = new UFSoft.UBF.Business.EntityViewQuery();
                UFSoft.UBF.View.Query.ObjectQuery query = viewQuery.CreateQuery(oql);
                UFSoft.UBF.View.Query.CompiledQuery cq = query.CompiledQuery;
                string ResultSql = cq.SelectStatement;
                result.Status = "1";
                result.Msg = "";
                result.DocNo = "";
                result.Data = ResultSql;
                result.ID = "0";
                return result;
            }
            catch (Exception ex)
            {
                result.Status = "0";
                result.Msg = ex.Message;
                result.DocNo = "";
                result.ID = "0";
                return result;
            }

        }

        /// <summary>
        /// 查询SQL
        /// </summary>
        /// <param name="strSql"></param>
        /// <returns></returns>
        public static UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData GetSqlQuery(string strSql)
        {

            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            System.Data.DataSet ds1 = new System.Data.DataSet();
            int i = UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), strSql, null, out ds1);
            if (ds1 != null && ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
            {
                result.Status = "";
                result.Msg = "";
                result.DocNo = "";
                result.Data = DataSetToJson(ds1);
                result.ID = i.ToString();
                return result;
            }
            else
            {
                result.Status = "";
                result.Msg = "";
                result.DocNo = "";
                result.ID = "0";
                return result;
            }
        }

        /// <summary>
        /// 执行OQL
        /// </summary>
        /// <param name="strOql"></param>
        /// <returns></returns>
        public static UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData GetOqlQuery(string strOql)
        {
            string Data = "";
            UFSoft.UBF.Business.EntityViewQuery entityViewQuery = new UFSoft.UBF.Business.EntityViewQuery();
            IDataReader dataReader = entityViewQuery.ExecuteReader(entityViewQuery.CreateQuery(strOql), null);
            while (dataReader.Read())
            {
                Data = dataReader.GetValue(0).ToString();
            }
            dataReader.Close();
            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            System.Data.DataSet ds1 = new System.Data.DataSet();
            //.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), strSql, null, out ds1);
            if (ds1 != null && ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
            {
                result.Status = "";
                result.Msg = "";
                result.DocNo = "";
                result.Data = Data;
                result.ID = "";
                return result;
            }
            else
            {
                result.Status = "";
                result.Msg = "";
                result.DocNo = "";
                result.ID = "0";
                return result;
            }
        }



        /// <summary>
        /// 执行SQL
        /// </summary>
        /// <param name="strSql"></param>
        /// <returns></returns>
        public static UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData ExecuteSql(string strSql)
        {

            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            System.Data.DataSet ds1 = new System.Data.DataSet();
            int i = UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), strSql, null, out ds1);
            if (ds1 != null && ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
            {
                List<IDictionary<string, object>> json = new List<IDictionary<string, object>>();
                foreach (DataRow row in ds1.Tables[0].Rows)
                {
                    IDictionary<string, object> ColumnsD = new Dictionary<string, object>();
                    for (int j = 0; j < ds1.Tables[0].Columns.Count; j++)
                    {
                        ColumnsD.Add(ds1.Tables[0].Columns[j].ColumnName, row[j]);
                    }
                    json.Add(ColumnsD);
                }
                result.Status = "";
                result.Msg = "";
                result.DocNo = "";
                result.Data = Newtonsoft.Json.JsonConvert.SerializeObject(json);
                result.ID = i.ToString();
                return result;
            }
            else
            {
                result.Status = "";
                result.Msg = "";
                result.DocNo = "";
                result.ID = "0";
                return result;
            }
        }


        /// <summary>
        /// 获取数据库名称
        /// </summary>
        /// <param name="strSql"></param>
        /// <returns></returns>
        public static UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData GetDBName(string strSql)
        {

            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            if (string.IsNullOrWhiteSpace(strSql))
            {
                strSql = System.Net.Dns.GetHostName().ToString();
            }
            DataSet ds1 = new DataSet();
            System.Data.SqlClient.SqlConnection selectConnection = new System.Data.SqlClient.SqlConnection("data source=" + strSql + ";Initial Catalog=Master;Integrated Security=True;Connect Timeout=10;");
            string selectCommandText = "Select * FROM Master.dbo.SysDatabases orDER BY Name";
            System.Data.SqlClient.SqlDataAdapter sqlDataAdapter = new System.Data.SqlClient.SqlDataAdapter(selectCommandText, selectConnection);
            sqlDataAdapter.Fill(ds1, "db");
            //this.cmbDBName.Items.Clear();

            if (ds1 != null && ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
            {
                int i = ds1.Tables[0].Rows.Count;
                List<IDictionary<string, object>> json = new List<IDictionary<string, object>>();
                foreach (DataRow row in ds1.Tables[0].Rows)
                {
                    IDictionary<string, object> ColumnsD = new Dictionary<string, object>();
                    for (int j = 0; j < ds1.Tables[0].Columns.Count; j++)
                    {
                        ColumnsD.Add(ds1.Tables[0].Columns[j].ColumnName, row[j]);
                    }
                    json.Add(ColumnsD);
                }
                result.Status = "1";
                result.Msg = "";
                result.DocNo = "";
                result.Data = Newtonsoft.Json.JsonConvert.SerializeObject(json);
                result.ID = i.ToString();
                return result;
            }
            else
            {
                result.Status = "0";
                result.Msg = "";
                result.DocNo = "";
                result.ID = "0";
                return result;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="strSql"></param>
        public static UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData TestSqlUserConnect(string strSql)
        {
            //"data source=127.0.0.1;Initial Catalog=test;User Id=sa;Password=bjAbcd321!;Connect Timeout=10;Enlist=true;Pooling=true;Max Pool Size = 300;Min Pool Size = 5;Connection Lifetime=200;packet size=4096"
            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            try
            {
                if (!string.IsNullOrWhiteSpace(strSql))
                {
                    System.Data.SqlClient.SqlConnection sqlConnection = new System.Data.SqlClient.SqlConnection(strSql);
                    sqlConnection.Open();
                    sqlConnection.Close();
                    result.Status = "1";
                    result.Msg = "连接成功！";
                    result.DocNo = "";
                    result.Data = "";
                    result.ID = "";
                    return result;
                }
                else
                {
                    result.Status = "";
                    result.Msg = "连接失败";
                    result.DocNo = "";
                    result.ID = "0";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Status = "";
                result.Msg = "连接失败：\r\n" + ex.Message;
                result.DocNo = "";
                result.ID = "0";
                return result;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="execute"></param>
        /// <param name="connectionString"></param>
        /// <param name="sqlstr"></param>
        /// <returns></returns>
        public static UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData RunSql(string execute, string connectionString, string sqlstr)
        {
            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection();
            conn.ConnectionString = connectionString;
            try
            {
                conn.Open();
            }
            catch (Exception ex)
            {
                result.Status = "0";
                result.Msg = "数据库连接失败：\r\n" + ex.Message;
                result.DocNo = "";
                result.ID = "0";
                return result;
            }
            System.Data.SqlClient.SqlCommand sqlCommand = new System.Data.SqlClient.SqlCommand(sqlstr, conn);
            try
            {
                if (execute.Equals("Reader"))
                {
                    //返回只能读取,不能写入的SqlDataReader对象
                    System.Data.SqlClient.SqlDataReader reader = sqlCommand.ExecuteReader();
                    DataTable table = new DataTable();
                    table.Load(reader);
                    List<IDictionary<string, object>> json = new List<IDictionary<string, object>>();
                    foreach (DataRow row in table.Rows)
                    {
                        IDictionary<string, object> ColumnsD = new Dictionary<string, object>();
                        for (int j = 0; j < table.Columns.Count; j++)
                        {
                            ColumnsD.Add(table.Columns[j].ColumnName, row[j]);
                        }
                        json.Add(ColumnsD);
                    }
                    reader.Close();
                    result.Data = Newtonsoft.Json.JsonConvert.SerializeObject(json);

                }
                else if (execute.Equals("NonQuery"))
                {
                    int reader = sqlCommand.ExecuteNonQuery();
                    result.Data = reader.ToString();
                }
                else if (execute.Equals("Scalar"))
                {
                    object reader = sqlCommand.ExecuteScalar();
                    result.Data = reader.ToString();
                }
            }
            catch (Exception ex)
            {
                result.Status = "0";
                result.Msg = "执行SQL错误：\r\n" + ex.Message;
                result.DocNo = "";
                result.ID = "0";
                return result;
            }
            conn.Close();
            result.Status = "1";
            result.Msg = "";
            result.DocNo = "";
            result.ID = "1";
            return result;
        }

        #region dataset转Json

        /// <summary>
        /// DataSet转Json
        /// </summary>
        /// <param name="ds"></param>
        /// <returns></returns>
        public static string DataSetToJson(System.Data.DataSet ds)
        {
            List<IDictionary<string, object>> json = new List<IDictionary<string, object>>();
            foreach (System.Data.DataTable dt in ds.Tables)
            {
                IDictionary<string, object> Lines = new Dictionary<string, object>();
                List<IDictionary<string, object>> rowList = new List<IDictionary<string, object>>();
                foreach (DataRow row in dt.Rows)
                {
                    IDictionary<string, object> ColumnsD = new Dictionary<string, object>();
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        ColumnsD.Add(dt.Columns[j].ColumnName, row[j]);
                    }
                    rowList.Add(ColumnsD);
                }
                Lines.Add(dt.TableName, rowList);
                json.Add(Lines);
            }
            return Newtonsoft.Json.JsonConvert.SerializeObject(json);
        }


        /// <summary>
        /// table转json
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static string DataTableToJson(System.Data.DataTable dt)
        {
            StringBuilder jsonBuilder = new StringBuilder();
            jsonBuilder.Append("{\"Name\":\"" + dt.TableName + "\",\"Rows");
            jsonBuilder.Append("\":[");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                jsonBuilder.Append("{");
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    jsonBuilder.Append("\"");
                    jsonBuilder.Append(dt.Columns[j].ColumnName);
                    jsonBuilder.Append("\":\"");
                    jsonBuilder.Append(dt.Rows[i][j].ToString().Replace("\"", "\\\""));
                    jsonBuilder.Append("\",");
                }
                jsonBuilder.Remove(jsonBuilder.Length - 1, 1);
                jsonBuilder.Append("},");
            }
            jsonBuilder.Remove(jsonBuilder.Length - 1, 1);
            jsonBuilder.Append("]");
            jsonBuilder.Append("}");
            return jsonBuilder.ToString();
        }

        /// <summary>
        /// dataset转Json
        /// </summary>
        /// <param name="ds"></param>
        /// <returns></returns>
        public static string DatasetToJson(System.Data.DataSet ds)
        {
            StringBuilder json = new StringBuilder();
            json.Append("{\"Tables\":");
            json.Append("[");
            foreach (System.Data.DataTable dt in ds.Tables)
            {
                json.Append(DataTableToJson(dt));
                json.Append(",");
            }
            json.Remove(json.Length - 1, 1);
            json.Append("]");
            json.Append("}");
            return json.ToString();
        }

        /// <summary>
        /// DataTable转Json
        /// </summary>
        /// <param name="jsonName"></param>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static string DataTableToJson1(string jsonName, DataTable dt)
        {
            StringBuilder Json = new StringBuilder();
            Json.Append("{\"" + jsonName + "\":[");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Json.Append("{");
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        Json.Append("\"" + dt.Columns[j].ColumnName.ToString() + "\":\"" + dt.Rows[i][j].ToString() + "\"");
                        if (j < dt.Columns.Count - 1)
                        {
                            Json.Append(",");
                        }
                    }
                    Json.Append("}");
                    if (i < dt.Rows.Count - 1)
                    {
                        Json.Append(",");
                    }
                }
            }
            Json.Append("]}");
            return Json.ToString();
        }

        /// <summary>
        /// 主方法
        /// </summary>
        /// <param name="ds"></param>
        /// <returns></returns>
        public static string Dataset2Json(DataSet ds)
        {
            StringBuilder json = new StringBuilder();

            foreach (DataTable dt in ds.Tables)
            {
                json.Append("{\"");
                json.Append(dt.TableName);
                json.Append("\":");
                json.Append(DataTableToJson2(dt));
                json.Append("}");
            }
            return json.ToString();
        }

        /// <summary>
        /// 调用方法
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static string DataTableToJson2(DataTable dt)
        {
            StringBuilder Json = new StringBuilder();
            Json.Append("{\"" + dt.TableName + "\":[");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Json.Append("\r\n" + "{\"device\":" + "\r\n" + "{");
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        string columName = dt.Columns[j].ColumnName.ToString();
                        string columValue = dt.Rows[i][j].ToString();
                        if (j == 9)//"radios":{"wifiMAC":~~},
                            Json.Append("\"radios\":{\"" + columName + "\":\"" + columValue + "\"}");
                        else if (j == 10 || j == 11)//"partDetails":{"mainLogicBoardSerialNumber":~~, "batterySerialNumber":~~ }      
                        {
                            if (j == 10)
                                Json.Append("\"partDetails\":{\"" + columName + "\":\"" + columValue + "\"");
                            else
                                Json.Append("\"" + columName + "\":\"" + columValue + "\"}}");
                        }
                        else if (j == 12)
                            Json.Append("\"order\":{\"" + columName + "\":\"" + columValue + "\"");
                        else if (j == 16)
                            Json.Append("\"" + columName + "\":\"" + columValue + "\"}");
                        else
                            Json.Append("\"" + columName + "\":\"" + columValue + "\"");

                        if (j < dt.Columns.Count - 1)
                            Json.Append(",");
                    }
                    Json.Append("}");
                    if (i < dt.Rows.Count - 1)
                    {
                        Json.Append(",");
                    }
                }
            }
            Json.Append("\r\n" + "]}");
            return Json.ToString();
        }


        public static string RestartIIS()
        {
            //停止IIS服务
            //System.ServiceProcess.ServiceController sc = new System.ServiceProcess.ServiceController("iisadmin");
            //if (sc.Status == System.ServiceProcess.ServiceControllerStatus.Running)
            //    sc.Stop();

            //重启IIS服务
            //System.ServiceProcess.ServiceController sc = new System.ServiceProcess.ServiceController("iisadmin");
            //sc.Start();

            //重启进程
            Process.Start("iisreset");
            System.ServiceProcess.ServiceController sc = new System.ServiceProcess.ServiceController("iisadmin");
            if (sc.Status == System.ServiceProcess.ServiceControllerStatus.Running)
            {
                sc.Stop();
                sc.WaitForStatus(System.ServiceProcess.ServiceControllerStatus.Stopped); //等待服务停止
                if (sc.Status == System.ServiceProcess.ServiceControllerStatus.Stopped)
                {
                    sc.Start();
                }
            }
            else
            {
                sc.Start();
            }

            //HttpRuntime.UnloadAppDomain();

            return "1";
        }

        #endregion

        #endregion

    }
}
