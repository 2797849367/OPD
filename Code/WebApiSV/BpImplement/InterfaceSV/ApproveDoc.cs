using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.AP.Payment;
using UFIDA.U9.Base.Doc;
using UFIDA.U9.Base.Organization;
using UFIDA.U9.CBO.Pub.Controller;
using UFIDA.U9.CBO.SCM.Supplier;
using UFIDA.U9.FA.FA_AssetCardBE;
using UFIDA.U9.FA.FA_Enum;
using UFIDA.U9.InvDoc.Enums;
using UFIDA.U9.InvDoc.LendBackTrans;
using UFIDA.U9.InvDoc.LendBackTrans.Proxy;
using UFIDA.U9.InvDoc.LendTrans;
using UFIDA.U9.InvDoc.MiscRcv;
using UFIDA.U9.InvDoc.MiscShip;
using UFIDA.U9.InvDoc.TransferForm;
using UFIDA.U9.InvDoc.TransferIn;
using UFIDA.U9.InvDoc.TransferOut;
using UFIDA.U9.ISV.LendTransISV.Proxy;
using UFIDA.U9.ISV.MiscRcvISV.Proxy;
using UFIDA.U9.ISV.MiscShipISV.Proxy;
using UFIDA.U9.ISV.MO;
using UFIDA.U9.ISV.MO.Proxy;
using UFIDA.U9.ISV.PMIssue.Proxy;
using UFIDA.U9.ISV.SM.Proxy;
using UFIDA.U9.ISV.TransferFormISV;
using UFIDA.U9.ISV.TransferFormISV.Proxy;
using UFIDA.U9.ISV.TransferInISV.Proxy;
using UFIDA.U9.ISV.TransferOutISV.Proxy;
using UFIDA.U9.MO.Complete;
using UFIDA.U9.MO.Enums;
using UFIDA.U9.MO.Issue;
using UFIDA.U9.MO.MO;
using UFIDA.U9.PM.PMIssue;
using UFIDA.U9.PM.PMIssue_Enum;
using UFIDA.U9.PM.PMIssueBP.Proxy;
using UFIDA.U9.PM.PO;
using UFIDA.U9.PM.POChange;
using UFIDA.U9.PM.Rcv;
using UFIDA.U9.PPR.PurDiscountPolicy;
using UFIDA.U9.SM.RMA;
using UFIDA.U9.SM.Ship;
using UFIDA.U9.SM.SO;
using UFIDA.U9.SM.SOModify.Proxy;
using UFIDA.U9.SPR.SaleDiscountPolicy;
using UFSoft.UBF.Business;
using UFSoft.UBF.PL;

namespace UFIDA.U9.Cust.HanYu.WebApiSV.InterfaceSV
{
    /// <summary>
    /// 审核单据
    /// </summary>
    public class ApproveDoc
    {
        #region 在线下发

        /// <summary>
        /// 在线下发
        /// </summary>
        /// <param name="EntityID">	实体ID</param>
        /// <param name="EntityType">实体类型</param>
        /// <param name="FromOrg">下发组织</param>
        public static void OnlineSendObj(long EntityID, string EntityType, long FromOrg)
        {
            #region 取下发组织 
            List<long> list = new List<long>();
            List<CBO.Pub.Controller.OrgRefData> orglist;
            CBO.Pub.Controller.Proxy.GetSendOrglistProxy getSendOrglistProxy = new CBO.Pub.Controller.Proxy.GetSendOrglistProxy();
            getSendOrglistProxy.FromOrg = FromOrg;
            getSendOrglistProxy.EntityType = EntityType;
            //if (1 != 1)
            //{
            //    getSendOrglistProxy.OrgHierachyType = 1;
            //}
            orglist = getSendOrglistProxy.Do();
            if (orglist != null && orglist.Count > 0)
            {
                foreach (CBO.Pub.Controller.OrgRefData orgE in orglist)
                {
                    list.Add(orgE.ID);
                }
            }
            #endregion

            new CBO.Pub.Controller.Proxy.OnlineSendObjProxy
            {
                EntitySent = new BusinessEntity.EntityKey(EntityID, EntityType),
                FromOrg = FromOrg,
                ToOrgList = list
            }.Do();

        }

        /// <summary>
        /// 批量在线下发
        /// </summary>
        /// <param name="EntityID">	实体ID</param>
        /// <param name="EntityType">实体类型</param>
        /// <param name="FromOrg">下发组织</param>
        public static void OnlineSendObjs(List<long> EntityID, string EntityType, long FromOrg)
        {
            #region 取下发组织 
            List<long> list = new List<long>();
            List<CBO.Pub.Controller.OrgRefData> orglist;
            CBO.Pub.Controller.Proxy.GetSendOrglistProxy getSendOrglistProxy = new CBO.Pub.Controller.Proxy.GetSendOrglistProxy();
            getSendOrglistProxy.FromOrg = FromOrg;
            getSendOrglistProxy.EntityType = EntityType;
            if (1 != 1)
            {
                //getSendOrglistProxy.OrgHierachyType = 1;
            }
            orglist = getSendOrglistProxy.Do();
            if (orglist != null && orglist.Count > 0)
            {
                foreach (CBO.Pub.Controller.OrgRefData orgE in orglist)
                {
                    list.Add(orgE.ID);
                }
            }
            #endregion


            List<Base.Util.EntityBatchDeleteResultData> list2 = new CBO.Pub.Controller.Proxy.OnlineSendObjsProxy
            {
                FullName = EntityType,
                IDs = EntityID,
                FromOrg = FromOrg,
                ToOrgList = list
            }.Do();
        }

        #endregion

        #region 取消下发

        /// <summary>
        /// 在线下发
        /// </summary>
        /// <param name="EntityID">	实体ID</param>
        /// <param name="EntityType">实体类型</param>
        /// <param name="FromOrg">下发组织</param>
        public static void CancelSendObj(long EntityID, string EntityType, long FromOrg)
        {
            #region 取下发组织 
            List<long> list = new List<long>();
            List<CBO.Pub.Controller.OrgRefData> orglist;
            CBO.Pub.Controller.Proxy.GetSendOrglistProxy getSendOrglistProxy = new CBO.Pub.Controller.Proxy.GetSendOrglistProxy();
            getSendOrglistProxy.FromOrg = FromOrg;
            getSendOrglistProxy.EntityType = EntityType;
            if (1 != 1)
            {
                //getSendOrglistProxy.OrgHierachyType = 1;
            }
            orglist = getSendOrglistProxy.Do();
            if (orglist != null && orglist.Count > 0)
            {
                foreach (CBO.Pub.Controller.OrgRefData orgE in orglist)
                {
                    list.Add(orgE.ID);
                }
            }
            #endregion

            //new CBO.Pub.Controller.Proxy.CancelSendObjProxy
            //{
            //    EntityList = new List<long> /// new BusinessEntity.EntityKey(EntityID, EntityType),
            //    FromOrg = FromOrg,
            //    ToOrgList = list
            //}.Do();

        }

        #endregion

        #region 客户
        /// <summary>
        /// 客户审核
        /// </summary>
        public static void ApproveCustomer(CBO.SCM.Customer.Customer doc, int Status)
        {
            #region 客户审核

            #region 提交 
            if (Status < 2)
            {
                using (ISession session = Session.Open())
                {
                    doc.State = CBO.SCM.Customer.CustomerStatesEnum.TargetCustomer;
                    doc.DescFlexField.PrivateDescSeg1 = "";
                    session.Commit();
                }
                //UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                //UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                //UFIDA.U9.CBO.SCM.Customer.Proxy.CustomerUnapproveBPProxy proxy = new CBO.SCM.Customer.Proxy.CustomerUnapproveBPProxy();
                //proxy.CustomerID = doc.ID;
                //CBO.SCM.Customer.CustomerData data = proxy.Do(); 
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = CBO.SCM.Customer.Customer.Finder.FindByID(FunSV.uLong(doc.ID));
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                using (ISession session = Session.Open())
                {
                    doc.State = CBO.SCM.Customer.CustomerStatesEnum.VerifiedCustomer;
                    session.Commit();
                }
                //UFIDA.U9.CBO.SCM.Customer.Proxy.CustomerApproveBPProxy proxy = new CBO.SCM.Customer.Proxy.CustomerApproveBPProxy();
                //proxy.CustomerID = doc.ID;
                //proxy.Do();
                //using (ISession session = Session.Open())
                //{
                //    doc.State = CBO.SCM.Customer.CustomerStatesEnum.VerifiedCustomer;
                //    session.Commit();
                //}
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = CBO.SCM.Customer.Customer.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.State != CBO.SCM.Customer.CustomerStatesEnum.VerifiedCustomer)
                {
                    throw new Exception("单号" + doc.Code + "已成功生成订单，但审核未通过,请重试");
                }
            }
            #endregion
            #endregion 客户审核

            #region 客户删除 
            if (Status < 0)
            {
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                #region 返回信息 
                if (doc != null)
                {
                    throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.Code + "客户删除失败!,请重试");
                }
                #endregion 返回信息
            }

            #endregion 客户删除
        }
        #endregion

        #region 供应商
        /// <summary>
        /// 供应商审核
        /// </summary>
        public static void ApproveSupplier(CBO.SCM.Supplier.Supplier doc, int Status)
        {
            #region 供应商审核

            #region 提交 
            if (Status < 2)
            {
                UFIDA.U9.CBO.SCM.Supplier.Proxy.SupplierUnapproveBPProxy proxy = new CBO.SCM.Supplier.Proxy.SupplierUnapproveBPProxy();
                proxy.SupplierID = doc.ID;
                CBO.SCM.Supplier.SupplierData data = proxy.Do();

                //using (ISession session = Session.Open())
                //{
                //    doc.State = CBO.SCM.Supplier.SupplierStatesEnum.Verifying;
                //    session.Commit();
                //}
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = CBO.SCM.Supplier.Supplier.Finder.FindByID(FunSV.uLong(doc.ID));
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                UFIDA.U9.CBO.SCM.Supplier.Proxy.SupplierApproveBPProxy proxy = new CBO.SCM.Supplier.Proxy.SupplierApproveBPProxy();
                proxy.SupplierID = doc.ID;
                proxy.Do();
                //using (ISession session = Session.Open())
                //{
                //    doc.State = CBO.SCM.Supplier.SupplierStatesEnum.VerifiedSupplier;
                //    session.Commit();
                //}
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = CBO.SCM.Supplier.Supplier.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.State != CBO.SCM.Supplier.SupplierStateEnum.Verified)
                {
                    throw new Exception("单号" + doc.Code + "已成功生成订单，但审核未通过,请重试");
                }
            }
            #endregion
            #endregion 供应商审核

            #region 供应商删除 
            if (Status < 0)
            {
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                #region 返回信息 
                if (doc != null)
                {
                    throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.Code + "供应商删除失败!,请重试");
                }
                #endregion 返回信息
            }

            #endregion 供应商删除
        }
        #endregion

        #region 销售订单审核
        /// <summary>
        /// 销售订单审核
        /// </summary>
        public static void ApproveSO(SO doc, int Status)
        {
            #region 销售订单审核
            #region 提交
            if (Status >= 1 && doc.Status == SODocStatusEnum.Open)
            {
                using (ISession session = Session.Open())
                {
                    doc.Status = SODocStatusEnum.Approving;
                    session.Commit();
                }
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
            }
            #endregion

            #region 审核
            if (Status >= 2 && doc.Status == SODocStatusEnum.Approving)
            {
                using (ISession session = Session.Open())
                {
                    if (doc != null)
                    {
                        doc.Status = SODocStatusEnum.Approved;
                    }
                    session.Commit();
                }
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.Status != SODocStatusEnum.Approved)
                {
                    throw new Exception("单号" + doc.DocNo + "销售订单，审核未通过,请重试");
                }
                #region 内推 
                if (doc.Status == SODocStatusEnum.Approved && doc.TradePath != null)
                {
                    CommonArchiveDataDTOData DataD = new CommonArchiveDataDTOData();
                    List<long> SOToPOlineID = new List<long>();
                    DataD.SysState = doc.SysState;
                    DataD.Code = doc.DocNo;
                    DataD.ID = doc.ID;
                    foreach (SOLine soLine in doc.SOLines)
                    {
                        foreach (SOShipline soshipLine in soLine.SOShiplines)
                        {
                            SOToPOlineID.Add(soshipLine.ID);
                        }
                    }
                    try
                    {

                        SM.SO.Proxy.SOToPOCreatedProxy SOToPOProxy = new SM.SO.Proxy.SOToPOCreatedProxy();
                        SOToPOProxy.Org = doc.Org.ID;
                        SOToPOProxy.SOShiplineID = new List<long>();
                        SOToPOProxy.PODatetime = doc.BusinessDate;
                        SOToPOProxy.ThrowType = 1;
                        SOToPOProxy.SplitStringList = new List<string>();
                        SOToPOProxy.SOShiplineID = SOToPOlineID;
                        SOToPOCreatedResultDTOData SOToPO = SOToPOProxy.Do();
                        if (SOToPO != null && !string.IsNullOrWhiteSpace(SOToPO.ErrorMsg))
                        {
                            throw new Exception(SOToPO.ErrorMsg);
                        }

                    }
                    catch (Exception Ex)
                    {
                        throw new Exception(Ex.Message);
                    }
                }
                #endregion

            }
            #endregion

            #region 关闭 
            //if (Status == 3 && doc.SOLines[0].Status.Value <=3)
            //{ 
            //    UFIDA.U9.SM.SO.Proxy.CloseSOBPProxy proxy5 = new SM.SO.Proxy.CloseSOBPProxy();
            //    proxy5.CloseSO = new List<CloseSaleOrderDTOData>();
            //    CloseSaleOrderDTOData SaleDTO = new CloseSaleOrderDTOData();
            //    SaleDTO.CloseReason = "";
            //    SaleDTO.SOKey = doc.ID;
            //    SaleDTO.SysVersion = doc.SysVersion;
            //    proxy5.CloseSO.Add(SaleDTO);
            //    List<SOStatusDTOData> statusDTO = proxy5.Do();
            //    //if(statusDTO!=null && statusDTO.Count>0 && statusDTO[0].) 
            //    #region 2-1.增加返回DTO
            //    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
            //    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
            //    doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
            //    if (doc.SOLines[0].Status.Value<=3)
            //    { 
            //        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "销售订单关闭失败!,请重试");
            //    }
            //    #endregion 2-1.增加返回DTO
            //}
            #endregion 发料确认

            #region 打开 
            //if (Status == 4 && doc.SOLines[0].Status.Value>3)
            //{ 
            //    UFIDA.U9.SM.SO.Proxy.ReOpenSOBPProxy proxy5 = new SM.SO.Proxy.ReOpenSOBPProxy();
            //    proxy5.ReOpenSODTOs = new List<ReOpenSaleOrderDTOData>();
            //    ReOpenSaleOrderDTOData SaleDTO = new ReOpenSaleOrderDTOData(); 
            //    SaleDTO.SOKey = doc.ID;
            //    SaleDTO.SysVersion = doc.SysVersion;
            //    proxy5.ReOpenSODTOs.Add(SaleDTO);
            //    List<SOStatusDTOData> statusDTO = proxy5.Do();
            //    //if(statusDTO!=null && statusDTO.Count>0 && statusDTO[0].) 
            //    #region 2-1.增加返回DTO
            //    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
            //    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
            //    doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
            //    if (doc.SOLines[0].Status.Value > 3)
            //    {
            //        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "销售订单打开失败!,请重试");
            //    }
            //    #endregion 2-1.增加返回DTO
            //}
            #endregion 打开

            #endregion 销售订单审核

            #region 开立删除
            if (Status <= 0)
            {
                #region 弃审
                if (doc.Status.Value >= 3)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.DescFlexField.PrivateDescSeg1 = "";
                        doc.Status = SODocStatusEnum.Open;
                        session.Commit();
                    }
                    //SM.SOModify.Proxy.SOModifyStatusModifyBPProxy Proxy1 = new SM.SOModify.Proxy.SOModifyStatusModifyBPProxy();
                    //Proxy1.SOModifyDtos = new List<SM.SOModify.SOModifyDTOData>();
                    //SM.SOModify.SOModifyDTOData sODTO = new SM.SOModify.SOModifyDTOData();
                    //sODTO.ID = doc.ID;
                    //sODTO.Status = 1;
                    //sODTO.SysVersion = doc.SysVersion;
                    //Proxy1.SOModifyDtos.Add(sODTO);
                    //Proxy1.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                if (doc.Status.Value <= 2)
                {
                    using (ISession session = Session.Open())
                    {
                        if (doc != null)
                        {
                            doc.Status = SODocStatusEnum.Open;
                            doc.DescFlexField.PrivateDescSeg1 = "";
                            //doc.DescFlexField.PrivateDescSeg2 = "";
                        }
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
                }

                #endregion 弃审

                #region 删除 
                if (Status < 0)
                {
                    CommonDeleteSOSRVProxy DeleteSO = new CommonDeleteSOSRVProxy();
                    DeleteSO.SOs = new List<CommonArchiveDataDTOData>();
                    CommonArchiveDataDTOData DataD = new CommonArchiveDataDTOData();
                    DataD.SysState = doc.SysState;
                    DataD.Code = doc.DocNo;
                    DataD.ID = doc.ID;
                    DeleteSO.SOs.Add(DataD);
                    DeleteSO.Do();

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc != null)
                        doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc != null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "删除销售订单失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion 删除

            }
            #endregion

        }
        #endregion

        #region 删除销售订单
        /// <summary>
        /// 删除销售订单
        /// </summary>
        public static void DeleteSO(SO doc, int Status)
        {
            #region 删除销售订单

            #region 打开 
            if (doc.SOLines[0].Status.Value > 3)
            {

                UFIDA.U9.SM.SO.Proxy.ReOpenSOBPProxy proxy5 = new SM.SO.Proxy.ReOpenSOBPProxy();
                proxy5.ReOpenSODTOs = new List<ReOpenSaleOrderDTOData>();
                ReOpenSaleOrderDTOData SaleDTO = new ReOpenSaleOrderDTOData();
                SaleDTO.SOKey = doc.ID;
                SaleDTO.SysVersion = doc.SysVersion;
                proxy5.ReOpenSODTOs.Add(SaleDTO);
                List<SOStatusDTOData> statusDTO = proxy5.Do();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
            }
            #endregion 打开


            #region 取消内推
            CommonArchiveDataDTOData DataD = new CommonArchiveDataDTOData();
            doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
            if (doc != null && doc.TradePath != null)
            {



                POLine poline = POLine.Finder.Find("SrcDocInfo.SrcDocNo=@SrcDocNo", new OqlParam(doc.DocNo));
                if (poline != null)
                {
                    SOShipline soshipline = SOShipline.Finder.Find("SrcDocNo=@SrcDocNo", new OqlParam(poline.PurchaseOrder.DocNo));
                    if (soshipline != null)
                    {
                        SO srcDoc = soshipline.SOLine.SO;
                        #region 弃审
                        if (srcDoc.Status.Value >= 3)
                        {
                            SM.SOModify.Proxy.SOModifyStatusModifyBPProxy Proxy1 = new SM.SOModify.Proxy.SOModifyStatusModifyBPProxy();
                            Proxy1.SOModifyDtos = new List<SM.SOModify.SOModifyDTOData>();
                            SM.SOModify.SOModifyDTOData sODTO = new SM.SOModify.SOModifyDTOData();
                            sODTO.ID = srcDoc.ID;
                            sODTO.Status = 1;
                            sODTO.SysVersion = srcDoc.SysVersion;
                            Proxy1.SOModifyDtos.Add(sODTO);
                            Proxy1.Do();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            srcDoc = SO.Finder.FindByID(FunSV.uLong(srcDoc.ID));
                        }
                        if (srcDoc.Status.Value >= 3)
                        {
                            using (ISession session = Session.Open())
                            {
                                srcDoc = SO.Finder.FindByID(srcDoc.ID);
                                if (srcDoc != null)
                                {
                                    srcDoc.Status = SODocStatusEnum.Open;
                                }
                                session.Commit();
                            }
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            srcDoc = SO.Finder.FindByID(FunSV.uLong(srcDoc.ID));
                        }
                        #endregion 弃审

                        #region 删除  
                        //CommonDeleteSOSRVProxy DeleteSO1 = new CommonDeleteSOSRVProxy();
                        //DeleteSO1.SOs = new List<CommonArchiveDataDTOData>();
                        //DataD.SysState = srcDoc.SysState;
                        //DataD.Code = srcDoc.DocNo;
                        //DataD.ID = srcDoc.ID;
                        //DeleteSO1.SOs.Add(DataD);
                        //DeleteSO1.Do();

                        //UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                        //UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                        //if (srcDoc != null)
                        //    srcDoc = SO.Finder.FindByID(FunSV.uLong(srcDoc.ID));
                        //if (srcDoc != null)
                        //{
                        //    throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "删除失败!,请重试");
                        //}

                        #endregion 删除

                    }
                }








                List<long> SOToPOlineID = new List<long>();
                DataD.SysState = doc.SysState;
                DataD.Code = doc.DocNo;
                DataD.ID = doc.ID;
                foreach (SOLine soLine in doc.SOLines)
                {
                    foreach (SOShipline soshipLine in soLine.SOShiplines)
                    {
                        SOToPOlineID.Add(soshipLine.ID);
                    }
                }
                try
                {
                    SM.SO.Proxy.SOToPOCreatedCancelProxy SOToPOProxy = new SM.SO.Proxy.SOToPOCreatedCancelProxy();
                    SOToPOProxy.ThrowType = 1;
                    SOToPOProxy.SOShplineIDs = new List<long>();
                    SOToPOProxy.ThrowType = 1;
                    SOToPOProxy.SOShplineIDs = SOToPOlineID;
                    SOToPOCreatedResultDTOData SOToPO = SOToPOProxy.Do();
                    if (SOToPO != null && !string.IsNullOrWhiteSpace(SOToPO.ErrorMsg))
                    {
                        throw new Exception(SOToPO.ErrorMsg);
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                }
                catch (Exception Ex)
                {
                    throw new Exception(Ex.Message);
                }
            }
            #endregion


            #region 弃审
            if (doc.Status.Value >= 3)
            {
                SM.SOModify.Proxy.SOModifyStatusModifyBPProxy Proxy1 = new SM.SOModify.Proxy.SOModifyStatusModifyBPProxy();
                Proxy1.SOModifyDtos = new List<SM.SOModify.SOModifyDTOData>();
                SM.SOModify.SOModifyDTOData sODTO = new SM.SOModify.SOModifyDTOData();
                sODTO.ID = doc.ID;
                sODTO.Status = 1;
                sODTO.SysVersion = doc.SysVersion;
                Proxy1.SOModifyDtos.Add(sODTO);
                Proxy1.Do();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
            }
            if (doc.Status.Value >= 3)
            {
                using (ISession session = Session.Open())
                {
                    doc = SO.Finder.FindByID(doc.ID);
                    if (doc != null)
                    {
                        doc.Status = SODocStatusEnum.Open;
                    }
                    session.Commit();
                }
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
            }
            #endregion 弃审


            #region 删除  
            CommonDeleteSOSRVProxy DeleteSO = new CommonDeleteSOSRVProxy();
            DeleteSO.SOs = new List<CommonArchiveDataDTOData>();
            DataD.SysState = doc.SysState;
            DataD.Code = doc.DocNo;
            DataD.ID = doc.ID;
            DeleteSO.SOs.Add(DataD);
            DeleteSO.Do();

            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
            if (doc != null)
                doc = SO.Finder.FindByID(FunSV.uLong(doc.ID));
            if (doc != null)
            {
                throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "删除失败!,请重试");
            }

            #endregion 删除

            #endregion

        }
        #endregion

        #region 付款单审核
        /// <summary>
        /// 付款单审核
        /// </summary>
        public static void ApprovePayBillHead(PayBillHead doc, int Status)
        {
            #region 付款单审核 
            #region 提交
            if (Status > 0)
            {
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = UFIDA.U9.AP.Payment.PayBillHead.Finder.FindByID(doc.ID);
                if (doc.DocStatus == UFIDA.U9.CBO.FI.Enums.BillStatusEnum.Opened)
                {
                    new AP.Payment.Proxy.PayBillChangeStatusBPProxy
                    {
                        PayBillHead = doc.ID,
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
            if (Status > 1)
            {
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = UFIDA.U9.AP.Payment.PayBillHead.Finder.FindByID(doc.ID);
                if (doc.DocStatus == UFIDA.U9.CBO.FI.Enums.BillStatusEnum.Approving)
                {
                    UFIDA.U9.AP.PaymentSV.Proxy.PayBillSysApproveSVProxy Proxy = new AP.PaymentSV.Proxy.PayBillSysApproveSVProxy();
                    Proxy.Payment = doc.ID;
                    Proxy.Payment_SKey = doc.Key;
                    Proxy.Do();
                }
            }
            #endregion 审核
            #endregion 付款单审核
        }
        #endregion

        #region 请购单审核
        /// <summary>
        /// 请购单审核
        /// </summary>
        public static void ApprovePR(PR.PurchaseRequest.PR doc, int Status)
        {
            #region 请购单审核
            List<long> PRLines = new List<long>();
            foreach (UFIDA.U9.PR.PurchaseRequest.PRLine PRLine in doc.PRLineList)
            {
                PRLines.Add(PRLine.ID);
            }
            #region 提交
            if (Status >= 1)
            {
                if (doc.Status.Value <= 0)
                {
                    UFIDA.U9.PR.PurchaseRequest.Proxy.PRSubmitBPNewProxy proxy = new PR.PurchaseRequest.Proxy.PRSubmitBPNewProxy();
                    proxy.PRLines = PRLines;
                    proxy.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.PR.PurchaseRequest.PR.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {

                if (doc.Status.Value <= 1)
                {
                    UFIDA.U9.PR.PurchaseRequest.Proxy.PRApproveBPProxy proxy = new PR.PurchaseRequest.Proxy.PRApproveBPProxy();
                    proxy.PRLines = PRLines;
                    proxy.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.PR.PurchaseRequest.PR.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status.Value < 2)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion


            #region 弃审核
            if (Status <= 0)
            {
                if (doc.Status.Value == 1)
                {
                    UFIDA.U9.PR.PurchaseRequest.Proxy.PRApproveBPProxy proxy = new PR.PurchaseRequest.Proxy.PRApproveBPProxy();
                    proxy.PRLines = PRLines;
                    proxy.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.PR.PurchaseRequest.PR.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status.Value < 2)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }

                if (doc.Status.Value >= 2)
                {
                    UFIDA.U9.PR.PurchaseRequest.Proxy.PRUnApproveBPProxy proxy = new PR.PurchaseRequest.Proxy.PRUnApproveBPProxy();
                    proxy.PRLines = PRLines;
                    proxy.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.PR.PurchaseRequest.PR.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                using (ISession session = Session.Open())
                {
                    if (doc != null)
                    {
                        if (doc.Status == PR.PurchaseRequest.PRStatusEnum.Approving)
                            doc.Status = UFIDA.U9.PR.PurchaseRequest.PRStatusEnum.OpenOpen;
                        doc.DescFlexField.PrivateDescSeg1 = "";
                    }
                    session.Commit();
                }
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = UFIDA.U9.PR.PurchaseRequest.PR.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.Status.Value >= 1)
                {
                    throw new Exception("单号" + doc.DocNo + "已成功生成订单，但弃审核未通过,请重试");
                }
            }

            #endregion

            #endregion 请购单审核
        }
        #endregion

        #region 收货单审核
        /// <summary>
        /// 收货单审核
        /// </summary>
        public static void ApproveRcv(Receivement doc, int Status)
        {
            #region 收货单审核

            #region 提交
            if (Status >= 1)
            {
                if (doc.Status.Value < 3)
                {
                    ISV.RCV.Proxy.ApproveRCVSRVProxy sv = new ISV.RCV.Proxy.ApproveRCVSRVProxy();
                    sv.ActType = 7;
                    sv.RCVLogicKeyINFOs = new List<ISV.RCV.DTO.RCVLogicKeyINFOData>();
                    ISV.RCV.DTO.RCVLogicKeyINFOData info = new ISV.RCV.DTO.RCVLogicKeyINFOData();
                    info.DocNo = doc.DocNo;
                    info.RcvID = doc.ID;
                    info.Org = doc.Org.ID;
                    sv.RCVLogicKeyINFOs.Add(info);
                    sv.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            if (Status >= 2)
            {
                if (doc.Status.Value <= 3)
                {
                    ISV.RCV.Proxy.ApproveRCVSRVProxy sv = new ISV.RCV.Proxy.ApproveRCVSRVProxy();
                    sv.ActType = 8;
                    sv.RCVLogicKeyINFOs = new List<ISV.RCV.DTO.RCVLogicKeyINFOData>();
                    ISV.RCV.DTO.RCVLogicKeyINFOData info = new ISV.RCV.DTO.RCVLogicKeyINFOData();
                    info.DocNo = doc.DocNo;
                    info.RcvID = doc.ID;
                    info.Org = doc.Org.ID;
                    sv.RCVLogicKeyINFOs.Add(info);
                    sv.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                #region 入库确认日         
                using (UFSoft.UBF.Business.ISession session = Session.Open())
                {
                    foreach (RcvLine line in doc.RcvLines)
                    {
                        line.ConfirmDate = FunSV.uDateTime(line.ConfirmDate);
                        session.InList(line);
                    }
                    session.Commit();
                }
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                #endregion 入库确认日
                if (doc.Status.Value == 4)
                {
                    ISV.RCV.Proxy.ApproveRCVSRVProxy sv = new ISV.RCV.Proxy.ApproveRCVSRVProxy();
                    sv.ActType = 3;
                    sv.RCVLogicKeyINFOs = new List<ISV.RCV.DTO.RCVLogicKeyINFOData>();
                    ISV.RCV.DTO.RCVLogicKeyINFOData info = new ISV.RCV.DTO.RCVLogicKeyINFOData();
                    info.DocNo = doc.DocNo;
                    info.RcvID = doc.ID;
                    info.Org = doc.Org.ID;
                    sv.RCVLogicKeyINFOs.Add(info);
                    sv.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                }
                //doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.Status.Value <= 4)
                {
                    throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                }
            }
            #endregion
            #endregion 收货单审核
        }
        #endregion

        #region 收货单审核
        /// <summary>
        /// 收货单行审核
        /// </summary>
        public static void ApproveRcvLine(RcvLine doc, int Status)
        {
            #region 收货单行审核
            string Exce = "";
            #region 提交
            if (Status >= 1)
            {
                if (doc.Status.Value <= 3)
                {
                    UFIDA.U9.PM.Rcv.Proxy.RcvLineApprovedBPProxy sv = new PM.Rcv.Proxy.RcvLineApprovedBPProxy();
                    sv.ActType = 7;
                    sv.RcvLine = doc.ID;
                    List<PMDocErrListDTOData> ErrList = sv.Do();
                    if (ErrList != null && ErrList.Count > 0 && !string.IsNullOrWhiteSpace(ErrList[0].ErrMsg))
                    {
                        Exce = "单号" + doc.Receivement.DocNo + "已成功生成订单，但提交未通过,请重试!" + ErrList[0].ErrMsg;
                        //throw new Exception("单号" + doc.Receivement.DocNo + "已成功生成订单，但提交未通过,请重试!" + ErrList[0].ErrMsg);
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.PM.Rcv.RcvLine.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            if (Status >= 2)
            {
                if (doc.Status.Value <= 3)
                {
                    UFIDA.U9.PM.Rcv.Proxy.RcvLineApprovedBPProxy sv = new PM.Rcv.Proxy.RcvLineApprovedBPProxy();
                    sv.ActType = 8;
                    sv.RcvLine = doc.ID;
                    List<PMDocErrListDTOData> ErrList = sv.Do();
                    if (ErrList != null && ErrList.Count > 0 && !string.IsNullOrWhiteSpace(ErrList[0].ErrMsg))
                    {
                        throw new Exception(Exce + "单号" + doc.Receivement.DocNo + "已成功生成订单，但审核未通过,请重试!" + ErrList[0].ErrMsg);
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.PM.Rcv.RcvLine.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                #region 入库确认日         
                using (UFSoft.UBF.Business.ISession session = Session.Open())
                {
                    doc.ConfirmDate = FunSV.uDateTime(doc.ConfirmDate);
                    session.Commit();
                }
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = UFIDA.U9.PM.Rcv.RcvLine.Finder.FindByID(FunSV.uLong(doc.ID));
                #endregion 入库确认日
                if (doc.Status.Value == 4)
                {
                    UFIDA.U9.PM.Rcv.Proxy.RcvLineApprovedBPProxy sv = new PM.Rcv.Proxy.RcvLineApprovedBPProxy();
                    sv.ActType = 3;
                    sv.RcvLine = doc.ID;

                    List<PMDocErrListDTOData> ErrList = sv.Do();
                    if (ErrList != null && ErrList.Count > 0 && !string.IsNullOrWhiteSpace(ErrList[0].ErrMsg))
                    {
                        throw new Exception("单号" + doc.Receivement.DocNo + "已成功生成订单，但审核未通过,请重试!" + ErrList[0].ErrMsg);
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.PM.Rcv.RcvLine.Finder.FindByID(FunSV.uLong(doc.ID));

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                }
                //doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.Status.Value <= 4)
                {
                    throw new Exception("单号" + doc.Receivement.DocNo + "已成功生成订单，但审核未通过,请重试");
                }
            }
            #endregion
            #endregion 收货单审核
        }
        #endregion

        #region 出货单审核
        /// <summary>
        /// 出货单审核
        /// </summary>
        public static void ApproveShip(Ship doc, int Status)
        {
            #region 出货单审核
            #region 提交
            if (Status >= 1)
            {
                if (doc.Status == ShipStateEnum.Creates)
                {
                    UFIDA.U9.SM.Ship.Proxy.ShipmentSubmitProxy proxy0 = new UFIDA.U9.SM.Ship.Proxy.ShipmentSubmitProxy();
                    proxy0.ShipmentKey = doc.ID;
                    proxy0.SysVersion = doc.SysVersion;
                    UFIDA.U9.SM.Common.ErrorMessageDTOData Err = proxy0.Do();
                    if (Err != null && !string.IsNullOrWhiteSpace(Err.ErrorMessage))
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，" + Err.ErrorMessage + ",请重试");
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                //doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.Status == ShipStateEnum.Approving)
                {
                    UFIDA.U9.SM.Ship.Proxy.ShipmentApproveProxy proxy1 = new UFIDA.U9.SM.Ship.Proxy.ShipmentApproveProxy();
                    proxy1.ShipmentKey = doc.ID;
                    proxy1.SysVersion = doc.SysVersion;
                    proxy1.IsUnApprove = false;
                    UFIDA.U9.SM.Common.ErrorMessageDTOData Err = proxy1.Do();
                    if (Err != null && !string.IsNullOrWhiteSpace(Err.ErrorMessage))
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，" + Err.ErrorMessage + ",请重试");
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = Ship.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                if (doc.Status != ShipStateEnum.Approved)
                {
                    throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                }
            }
            #endregion

            #endregion 出货单审核

            #region 取消审核
            if (Status <= 0)
            {
                #region 弃审  
                if (doc.Status == ShipStateEnum.Approved)
                {
                    UFIDA.U9.ISV.SM.Proxy.AuditShipSVProxy proxy = new UFIDA.U9.ISV.SM.Proxy.AuditShipSVProxy();

                    proxy.ShipKeys = new List<ISV.SM.DocKeyDTOData>();
                    ISV.SM.DocKeyDTOData shipKey1 = new ISV.SM.DocKeyDTOData();
                    shipKey1.DocID = doc.ID;
                    shipKey1.DocNO = doc.DocNo;
                    proxy.ShipKeys.Add(shipKey1);
                    proxy.IsUnApprove = true;
                    proxy.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                }
                #endregion 弃审
                #region 删除
                if (Status < 0)
                {
                    UFIDA.U9.ISV.SM.Proxy.DeleteShipProxy proxy = new UFIDA.U9.ISV.SM.Proxy.DeleteShipProxy();

                    proxy.ShipIDs = new List<long>();
                    proxy.ShipIDs.Add(doc.ID);
                    proxy.ShipDocNos = new List<string>();
                    proxy.ShipDocNos.Add(doc.DocNo);
                    proxy.IsUnApprove = true;
                    proxy.Do();

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc == null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "出货单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion 
        }
        #endregion

        #region 退回处理单审核
        /// <summary>
        /// 退回处理单审核
        /// </summary>
        public static void ApproveRMA(RMA doc, int Status)
        {
            #region 退回处理单审核
            List<ISV.SM.DocKeyDTOData> rpts = new List<ISV.SM.DocKeyDTOData>();
            ISV.SM.DocKeyDTOData ap = new ISV.SM.DocKeyDTOData();
            ap.DocID = doc.ID;
            ap.DocNO = doc.DocNo;
            rpts.Add(ap);
            #region 提交
            if (Status >= 1)
            {
                if (doc.Status == RMAStatusEnum.Open)
                {

                    SubmitRMASRVProxy subProxy = new SubmitRMASRVProxy();
                    subProxy.RMAKeys = rpts;
                    subProxy.Do();

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = RMA.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                //doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.Status == RMAStatusEnum.Posting)
                {
                    AuditRMASRVProxy auditProxy = new AuditRMASRVProxy();
                    auditProxy.RMAKeys = rpts;
                    auditProxy.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = RMA.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                if (doc.Status != RMAStatusEnum.Posted)
                {
                    throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                }
            }
            #endregion

            #endregion 退回处理单审核

            #region 取消审核
            if (Status <= 0)
            {
                #region 弃审  
                if (doc.Status == RMAStatusEnum.Posted)
                {
                    CancelAuditRMASRVProxy auditProxy = new CancelAuditRMASRVProxy();
                    auditProxy.RMAKeys = rpts;
                    auditProxy.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = RMA.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                #endregion 弃审
                #region 删除
                if (Status < 0)
                {

                    DeleteRMASRVProxy auditProxy = new DeleteRMASRVProxy();
                    auditProxy.RMAKeys = rpts;
                    auditProxy.Do();

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc != null)
                        doc = RMA.Finder.FindByID(doc.ID);
                    if (doc == null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "退回处理单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion 
        }
        #endregion

        #region 料品形态转换单审核
        /// <summary>
        /// 料品形态转换单审核
        /// </summary>
        public static void ApproveTransferForm(TransferForm doc, int Status)
        {
            #region 查询 
            List<CommonArchiveDataDTOData> QueryDTOList = new List<CommonArchiveDataDTOData>();
            CommonArchiveDataDTOData QueDTo = new CommonArchiveDataDTOData();
            QueDTo.ID = doc.ID;
            QueDTo.Code = doc.DocNo;
            QueryDTOList.Add(QueDTo);
            //List<IC_TransferFormDTOData> rpts = new List<IC_TransferFormDTOData>();
            //CommonQueryTransferFormSRVProxy queryProxy = new CommonQueryTransferFormSRVProxy();
            //queryProxy.QueryDTOList = QueryDTOList;
            //queryProxy.TargetOrgCode = doc.Org.Code;
            //rpts = queryProxy.Do(doc.Org.ID);

            #endregion 查询

            #region 审核
            #region 提交
            if (Status >= 1)
            {
                if (doc.Status == INVDocStatus.Open)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.CurrAction = UFIDA.U9.InvDoc.TransferForm.ActivityEnum.UIUpdate;
                        doc.Status = INVDocStatus.Approving;
                        session.Commit();
                    }
                    //InvDoc.TransferForm.Proxy.CommitTransferFormBPProxy subProxy = new InvDoc.TransferForm.Proxy.CommitTransferFormBPProxy();
                    //subProxy.DocKeyList = new List<long>();
                    //subProxy.DocKeyList.Add(doc.ID); 
                    //subProxy.Do();
                    //CommonCreateTransferFormSRVProxy subProxy = new CommonCreateTransferFormSRVProxy();
                    //subProxy.TransferFormDTOList = rpts;
                    //subProxy.Do(doc.Org.ID);

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = TransferForm.Finder.FindByID(doc.ID);
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                //doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.Status == INVDocStatus.Approving)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.Status = INVDocStatus.Approved;
                        doc.ApprovedBy = UFIDA.U9.Base.Context.LoginUser;
                        doc.ApprovedOn = DateTime.Now;
                        doc.CancelApprovedBy = null;
                        session.Commit();
                    }
                    //InvDoc.TransferForm.Proxy.ApprovedTransferFormBPProxy appProxy = new InvDoc.TransferForm.Proxy.ApprovedTransferFormBPProxy();
                    //appProxy.DocKeyList = new List<long>();
                    //appProxy.DocKeyList.Add(doc.ID); 
                    //appProxy.Do();
                    //CommonApprovedTransferFormSRVProxy appProxy = new CommonApprovedTransferFormSRVProxy();
                    //appProxy.QueryList = QueryDTOList;
                    //appProxy.Do(doc.Org.ID);
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = TransferForm.Finder.FindByID(doc.ID);
                }
                if (doc.Status != INVDocStatus.Approved)
                {
                    throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                }
            }
            #endregion

            #endregion 退回处理单审核

            #region 取消审核
            if (Status <= 0)
            {
                #region 弃审  
                if (doc.Status == INVDocStatus.Approved)
                {
                    //InvDoc.TransferForm.Proxy.OpenTransferFormBPProxy openProxy = new InvDoc.TransferForm.Proxy.OpenTransferFormBPProxy();
                    //openProxy.DocKeyList = new List<long>();
                    //openProxy.DocKeyList.Add(doc.ID);
                    //openProxy.DocKeyList_SKey.Add(doc.Key);
                    //openProxy.Do();
                    CommonUnApprovedTransferFormSRVProxy auditProxy = new CommonUnApprovedTransferFormSRVProxy();
                    auditProxy.QueryList = QueryDTOList;
                    auditProxy.Do(doc.Org.ID);
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = TransferForm.Finder.FindByID(doc.ID);
                }
                #endregion 弃审

                #region 删除
                if (Status < 0)
                {
                    //InvDoc.TransferForm.Proxy.DeleteTransferFormBPProxy deleProxy = new InvDoc.TransferForm.Proxy.DeleteTransferFormBPProxy();
                    //deleProxy.DocKeyList = new List<long>();
                    //deleProxy.DocKeyList.Add(doc.ID); 
                    //deleProxy.DocKeyList_SKey.Add(doc.Key);
                    //deleProxy.Do();

                    CommonDeleteTransferFormSRVProxy auditProxy = new CommonDeleteTransferFormSRVProxy();
                    auditProxy.QueryList = QueryDTOList;
                    auditProxy.Do();

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                    #region 返回信息 
                    if (doc != null)
                        doc = TransferForm.Finder.FindByID(doc.ID);
                    if (doc != null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "退回处理单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion 
        }
        #endregion

        #region 生产领料单审核
        /// <summary>
        /// 生产领料单审核
        /// </summary>
        public static void ApproveIssueDoc(IssueDoc doc, int Status)
        {
            #region 生产领料单审核
            #region 提交
            if (Status >= 1)
            {
                if (doc.DocState == UFIDA.U9.MO.Enums.IssueTXNStateEnum.Opened)
                {
                    UFIDA.U9.MO.Issue.Proxy.BatchSubmitIssueTXNProxy Proxy = new MO.Issue.Proxy.BatchSubmitIssueTXNProxy();
                    Proxy.IssueTXNs = new List<MO.MO.BatchOperationDTOData>();
                    MO.MO.BatchOperationDTOData Dto = new MO.MO.BatchOperationDTOData();
                    Dto.DocNo = doc.DocNo;
                    Dto.CurrentSysVersion = doc.SysVersion;
                    Proxy.IssueTXNs.Add(Dto);
                    Proxy.Do();


                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = IssueDoc.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                //doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.DocState == UFIDA.U9.MO.Enums.IssueTXNStateEnum.Approving)
                {
                    UFIDA.U9.MO.Issue.Proxy.ApproveIssueDocProxy Proxy = new UFIDA.U9.MO.Issue.Proxy.ApproveIssueDocProxy();
                    Proxy.IssueDoc = doc.ID;
                    Proxy.CurrentSysVersion = doc.SysVersion;
                    Proxy.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = IssueDoc.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                //doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.DocState != UFIDA.U9.MO.Enums.IssueTXNStateEnum.Approved)
                {
                    throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                }
            }
            #endregion

            #region 发料确认 
            if (Status >= 3 && doc.DocState == UFIDA.U9.MO.Enums.IssueTXNStateEnum.Approved)
            {
                List<ISV.MO.ApproveIssueDoc4ExternalDTOData> doc5s = new List<ISV.MO.ApproveIssueDoc4ExternalDTOData>();
                ISV.MO.ApproveIssueDoc4ExternalDTOData doc5 = new ISV.MO.ApproveIssueDoc4ExternalDTOData();
                doc5.DocNo = doc.DocNo;
                doc5.OperateType = true;
                doc5s.Add(doc5);

                IssueComfirm4ExternalSrvProxy proxy5 = new IssueComfirm4ExternalSrvProxy();
                proxy5.DocNoList = doc5s;
                proxy5.TargetOrgCode = doc.Org.Code;
                doc5s = proxy5.Do(doc.Org.ID);
                #region 2-1.增加返回DTO
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = IssueDoc.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.DocState == UFIDA.U9.MO.Enums.IssueTXNStateEnum.Approved)
                {
                    string ErrorMsg = "";
                    if (doc5s != null && doc5s.Count > 0)
                    {
                        ErrorMsg = doc5s[0].ErrorMsg;
                    }
                    throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "领料单发料确认失败!" + ErrorMsg + ",请重试");
                }
                #endregion 2-1.增加返回DTO
            }
            #endregion 发料确认
            #endregion 生产领料单审核

            #region 取消领料
            if (Status <= 0)
            {
                #region 取消领料
                if (doc.DocState == UFIDA.U9.MO.Enums.IssueTXNStateEnum.Closed)
                {
                    //doc = IssueDoc.Finder.FindByID(FunSV.uLong(doc.ID));

                    List<ApproveIssueDoc4ExternalDTOData> doc5s = new List<ISV.MO.ApproveIssueDoc4ExternalDTOData>();
                    ISV.MO.ApproveIssueDoc4ExternalDTOData doc5 = new ISV.MO.ApproveIssueDoc4ExternalDTOData();
                    doc5.DocNo = doc.DocNo;
                    doc5.OperateType = false;
                    doc5s.Add(doc5);

                    IssueComfirm4ExternalSrvProxy proxy5 = new IssueComfirm4ExternalSrvProxy();
                    proxy5.DocNoList = doc5s;
                    proxy5.TargetOrgCode = doc.Org.Code;
                    proxy5.IsNotNewTransaction = true;
                    proxy5.Do(doc.Org.ID);

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = IssueDoc.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                #endregion 取消领料

                #region 弃审
                //doc = IssueDoc.Finder.FindByID(ID);
                if (doc.DocState == UFIDA.U9.MO.Enums.IssueTXNStateEnum.Approved)
                {
                    UFIDA.U9.MO.Issue.Proxy.UndoApproveIssueDocProxy proxy = new MO.Issue.Proxy.UndoApproveIssueDocProxy();
                    proxy.CurrentSysVersion = doc.SysVersion;
                    proxy.IssueDoc = doc.ID;
                    proxy.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = IssueDoc.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                if (Status < 0)
                {
                    List<IssueKeyDTOData> DtoL = new List<IssueKeyDTOData>();
                    IssueKeyDTOData Dto = new IssueKeyDTOData();
                    Dto.ID = doc.ID;
                    Dto.DocNo = doc.DocNo;
                    DtoL.Add(Dto);
                    UFIDA.U9.ISV.MO.Proxy.DeleteIssue4ExternalProxy proxy1 = new DeleteIssue4ExternalProxy();
                    proxy1.IssueKeyDTOs = DtoL;
                    proxy1.Do();

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc != null)
                    {
                        doc = IssueDoc.Finder.FindByID(FunSV.uLong(doc.ID));
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "领料单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion 弃审

            }
            #endregion
        }
        #endregion

        #region 库存调入单审核
        /// <summary>
        /// 库存调入单审核
        /// </summary>
        public static void ApproveTransferIn(TransferIn doc, int Status)
        {
            #region 审核
            List<CommonArchiveDataDTOData> docLines1 = new List<CommonArchiveDataDTOData>();
            CommonArchiveDataDTOData docLine1 = new CommonArchiveDataDTOData();
            docLine1.ID = doc.ID;
            docLine1.Code = doc.DocNo;
            docLines1.Add(docLine1);
            #region 提交
            if (Status > 0)
            {
                if (doc.Status == TransInStatus.Opening)
                {
                    TransferInBatchCommitSRVProxy proxy2 = new TransferInBatchCommitSRVProxy();
                    proxy2.DocList = docLines1;
                    proxy2.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = TransferIn.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2 || Status <= 0)
            {
                if (doc.Status == TransInStatus.Approving)
                {
                    TransferInBatchApproveSRVProxy proxy3 = new TransferInBatchApproveSRVProxy();
                    proxy3.DocList = docLines1;
                    proxy3.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = TransferIn.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != TransInStatus.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion

            #endregion 审核

            #region 取消审核
            if (Status <= 0)
            {
                #region 弃审  
                if (doc.Status == TransInStatus.Approved)
                {
                    UFIDA.U9.ISV.TransferInISV.Proxy.TransferInBatchUnApproveSRVProxy proxy = new TransferInBatchUnApproveSRVProxy();
                    proxy.DocList = docLines1;
                    proxy.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = TransferIn.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                #endregion 弃审

                #region 删除
                if (Status < 0)
                {
                    UFIDA.U9.ISV.TransferInISV.Proxy.CommonDeleteTransferInSVProxy proxy1 = new CommonDeleteTransferInSVProxy();
                    proxy1.BeDelTransferInDocInfoList = docLines1;
                    proxy1.Do();

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc == null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "库存调入单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion
        }
        #endregion

        #region 库存调出单审核
        /// <summary>
        /// 库存调出单审核
        /// </summary>
        public static void ApproveTransferOut(TransferOut doc, int Status)
        {
            #region 审核
            List<CommonArchiveDataDTOData> docLines1 = new List<CommonArchiveDataDTOData>();
            CommonArchiveDataDTOData docLine1 = new CommonArchiveDataDTOData();
            docLine1.ID = doc.ID;
            docLine1.Code = doc.DocNo;
            docLines1.Add(docLine1);
            #region 提交
            if (Status > 0)
            {
                if (doc.Status == UFIDA.U9.InvDoc.TransferOut.Status.Opening)
                {
                    TransferOutBatchApproveSRVProxy proxy2 = new TransferOutBatchApproveSRVProxy();
                    proxy2.DocList = docLines1;
                    proxy2.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = TransferOut.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2 || Status <= 0)
            {
                //doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.Status == UFIDA.U9.InvDoc.TransferOut.Status.Approving)
                {
                    TransferOutBatchApproveSRVProxy proxy2 = new TransferOutBatchApproveSRVProxy();
                    proxy2.DocList = docLines1;
                    proxy2.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = TransferOut.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != UFIDA.U9.InvDoc.TransferOut.Status.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion

            #endregion 审核

            #region 取消审核
            if (Status <= 0)
            {
                #region 弃审  
                if (doc.Status == UFIDA.U9.InvDoc.TransferOut.Status.Approved)
                {
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = TransferOut.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                #endregion 弃审

                #region 删除
                if (Status < 0)
                {
                    UFIDA.U9.ISV.TransferOutISV.Proxy.CommonDeleteTransferOutSVProxy proxy1 = new UFIDA.U9.ISV.TransferOutISV.Proxy.CommonDeleteTransferOutSVProxy();
                    proxy1.CommonDTOList = docLines1;
                    proxy1.Do();

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc == null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "库存调入单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion
        }
        #endregion

        #region 库存杂发单审核
        /// <summary>
        /// 库存杂发单审核
        /// </summary>
        public static void ApproveMiscShipment(MiscShipment doc, int Status)
        {
            #region 审核
            List<CommonArchiveDataDTOData> docDTOs = new List<CommonArchiveDataDTOData>();
            CommonArchiveDataDTOData docDTO = new CommonArchiveDataDTOData();
            docDTO.ID = doc.ID;
            docDTO.Code = doc.DocNo;
            docDTOs.Add(docDTO);
            #region 提交
            if (Status > 0)
            {
                if (doc.Status == INVDocStatus.Open)
                {
                    CommonCommitMiscShipSVProxy proxy0 = new CommonCommitMiscShipSVProxy();
                    proxy0.MiscShipmentKeyList = docDTOs;
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = MiscShipment.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2 || Status <= 0)
            {
                if (doc.Status == INVDocStatus.Approving)
                {
                    CommonApproveMiscShipSVProxy proxy1 = new CommonApproveMiscShipSVProxy();
                    proxy1.MiscShipmentKeyList = docDTOs;
                    proxy1.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = MiscShipment.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != INVDocStatus.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion

            #endregion 审核

            #region 取消审核
            if (Status <= 0)
            {
                #region 弃审  
                if (doc.Status == INVDocStatus.Approved)
                {
                    CommonUnApporveMiscShipSVProxy proxy0 = new CommonUnApporveMiscShipSVProxy();
                    proxy0.MiscShipmentKeyList = docDTOs;
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = MiscShipment.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                #endregion 弃审
                #region 删除
                if (Status < 0)
                {
                    CommonDeleteMiscShipProxy proxy0 = new CommonDeleteMiscShipProxy();
                    proxy0.MiscShipmentKeyList = docDTOs;
                    proxy0.Do();

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc != null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "库存杂发单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion
        }
        #endregion

        #region 库存杂收单审核
        /// <summary>
        /// 库存杂收单审核
        /// </summary>
        public static void ApproveMiscRcvTrans(MiscRcvTrans doc, int Status)
        {
            #region 审核
            List<CommonArchiveDataDTOData> docDTOs = new List<CommonArchiveDataDTOData>();
            CommonArchiveDataDTOData docDTO = new CommonArchiveDataDTOData();
            docDTO.ID = doc.ID;
            docDTO.Code = doc.DocNo;
            docDTOs.Add(docDTO);
            #region 提交
            if (Status > 0)
            {
                if (doc.Status == INVDocStatus.Open)
                {
                    CommonCommitMiscRcvProxy proxy0 = new CommonCommitMiscRcvProxy();
                    proxy0.MiscRcvKeys = docDTOs;
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = MiscRcvTrans.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2 || Status <= 0)
            {
                //doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.Status == INVDocStatus.Approving)
                {
                    CommonApproveMiscRcvProxy proxy1 = new CommonApproveMiscRcvProxy();
                    proxy1.MiscRcvKeys = docDTOs;
                    proxy1.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = MiscRcvTrans.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != INVDocStatus.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion

            #endregion 审核

            #region 取消审核
            if (Status <= 0)
            {
                #region 弃审  
                if (doc.Status == INVDocStatus.Approved)
                {
                    CommonUnApproveMiscRcvProxy proxy0 = new CommonUnApproveMiscRcvProxy();
                    proxy0.MiscRcvKeys = docDTOs;
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = MiscRcvTrans.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                #endregion 弃审
                #region 删除
                if (Status < 0)
                {
                    CommonDeleteMiscRcvProxy proxy0 = new CommonDeleteMiscRcvProxy();
                    proxy0.MiscRcvKeyList = docDTOs;
                    proxy0.Do();

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc == null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "库存杂收单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion
        }
        #endregion

        #region 委外发料单审核
        /// <summary>
        /// 委外发料单审核
        /// </summary>
        public static void ApprovePMIssueDoc(PMIssueDoc doc, int Status)
        {
            #region 审核

            #region 提交
            if (Status > 0)
            {
                if (doc.DocState == PMIssueDocState.Opened)
                {
                    ApprovePMIssueBPProxy proxy0 = new ApprovePMIssueBPProxy();
                    proxy0.CurrentSysVersion = doc.SysVersion;
                    proxy0.PMIssueDoc = doc.ID;
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PMIssueDoc.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2 || Status <= 0)
            {
                //doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.DocState == PMIssueDocState.Approving)
                {
                    ApprovePMIssueBPProxy proxy0 = new ApprovePMIssueBPProxy();
                    proxy0.CurrentSysVersion = doc.SysVersion;
                    proxy0.PMIssueDoc = doc.ID;
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PMIssueDoc.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.DocState != PMIssueDocState.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion

            #region 发料确认
            if (Status > 2)
            {
                //doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.DocState == PMIssueDocState.Approved)
                {
                    PMIssueDocSendBPProxy proxy0 = new PMIssueDocSendBPProxy();
                    proxy0.CurrentSysVersion = doc.SysVersion;
                    proxy0.PMIssueDoc = doc.ID;
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PMIssueDoc.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.DocState != PMIssueDocState.Closed)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但发料确认未通过,请重试");
                    }
                }
            }
            #endregion

            #endregion 审核

            #region 取消审核
            if (Status <= 0)
            {
                #region 取消发料  
                if (doc.DocState == PMIssueDocState.Closed)
                {
                    throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "委外发料单取消发料失败!,请重试");
                }
                #endregion 弃审
                #region 弃审  
                if (doc.DocState == PMIssueDocState.Approved)
                {
                    UnApprovePMIssueBPProxy proxy0 = new UnApprovePMIssueBPProxy();
                    proxy0.CurrentSysVersion = doc.SysVersion;
                    proxy0.PMIssueDoc = doc.ID;
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PMIssueDoc.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                #endregion 弃审
                #region 删除
                if (Status < 0)
                {
                    DeletePMIssue4ExternalProxy proxy0 = new DeletePMIssue4ExternalProxy();
                    proxy0.PMIssueKeyDTOs = new List<ISV.PMIssue.PMIssueKeyDTOData>();
                    ISV.PMIssue.PMIssueKeyDTOData data = new ISV.PMIssue.PMIssueKeyDTOData();
                    data.ID = doc.ID;
                    data.DocNo = doc.DocNo;
                    proxy0.PMIssueKeyDTOs.Add(data);
                    proxy0.TargetOrgCode = doc.Org.Code;
                    proxy0.Do();

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc == null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "委外发料单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion
        }
        #endregion

        #region 完工报告审核
        /// <summary>
        /// 完工报告审核
        /// </summary>
        public static void ApproveCompleteRpt(CompleteRpt doc, int Status)
        {
            #region 完工报告审核

            #region 提交 
            if (Status >= 1)
            {
                if (doc.DocState == UFIDA.U9.MO.Enums.CompleteRptStateEnum.Opened)
                {
                    List<MO.MO.BatchOperationDTOData> List = new List<MO.MO.BatchOperationDTOData>();
                    BatchOperationDTOData data = new BatchOperationDTOData();
                    data.ID = doc.ID;
                    data.DocNo = doc.DocNo;
                    data.CurrentSysVersion = doc.SysVersion;
                    data.ItemMaster = doc.Item.ID;
                    List.Add(data);
                    UFIDA.U9.MO.Complete.Proxy.BatchSubmitCompleteRptProxy Proxy0 = new MO.Complete.Proxy.BatchSubmitCompleteRptProxy();
                    Proxy0.CompleteRpts = List;
                    Proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = CompleteRpt.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                if (doc.DocState == UFIDA.U9.MO.Enums.CompleteRptStateEnum.Approving)
                {
                    List<MO.MO.BatchOperationDTOData> List = new List<MO.MO.BatchOperationDTOData>();
                    BatchOperationDTOData data = new BatchOperationDTOData();
                    data.ID = doc.ID;
                    data.DocNo = doc.DocNo;
                    data.CurrentSysVersion = doc.SysVersion;
                    data.ItemMaster = doc.Item.ID;
                    List.Add(data);
                    UFIDA.U9.MO.Complete.Proxy.BatchApproveCompleteRptProxy Proxy0 = new MO.Complete.Proxy.BatchApproveCompleteRptProxy();
                    Proxy0.CompleteRpts = List;
                    List = Proxy0.Do();
                    if (List.Count > 0 && !string.IsNullOrWhiteSpace(List[0].ErrorMsg))
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "完工报告审核未通过!" + List[0].ErrorMsg + ",请重试");
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = CompleteRpt.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.DocState != UFIDA.U9.MO.Enums.CompleteRptStateEnum.Approved && doc.DocState != UFIDA.U9.MO.Enums.CompleteRptStateEnum.Received)
                    {
                        if (List != null && List.Count > 0)
                        {
                            throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过," + List[0].ErrorMsg + "请重试");
                        }
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion

            #region 入库确认 
            if (Status >= 3 && doc.DocState == UFIDA.U9.MO.Enums.CompleteRptStateEnum.Approved)
            {
                List<CompRptKeyDTOData> List = new List<CompRptKeyDTOData>();
                CompRptKeyDTOData data = new CompRptKeyDTOData();
                data.ID = doc.ID;
                data.DocNo = doc.DocNo;
                data.OperateResult = true;
                data.OperateType = true;
                List.Add(data);
                UFIDA.U9.ISV.MO.Proxy.RcvCompleteRpt4ExternalSrvProxy Proxy0 = new UFIDA.U9.ISV.MO.Proxy.RcvCompleteRpt4ExternalSrvProxy();
                Proxy0.DocNoList = List;
                //Proxy0.IsNotNewTransaction = true;
                List = Proxy0.Do();
                if (List.Count > 0 && !string.IsNullOrWhiteSpace(List[0].ErrorMsg))
                {
                    throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "完工报告入库确认失败!" + List[0].ErrorMsg + ",请重试");
                }
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                doc = CompleteRpt.Finder.FindByID(FunSV.uLong(doc.ID));
                #region 2-1.增加返回DTO 
                if (doc.DocState != UFIDA.U9.MO.Enums.CompleteRptStateEnum.Received)
                {
                    throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "完工报告入库确认失败!,请重试");
                }
                #endregion 2-1.增加返回DTO
            }
            #endregion 入库确认
            #endregion 完工报告审核

            #region 取消入库
            if (Status <= 0)
            {
                #region 取消入库
                if (doc.DocState == CompleteRptStateEnum.Received)
                {
                    //doc = IssueDoc.Finder.FindByID(ID); 

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                }
                #endregion 取消入库

                #region 弃审
                //doc = IssueDoc.Finder.FindByID(ID); 
                if (doc.DocState == CompleteRptStateEnum.Approved)
                {
                    List<MO.MO.BatchOperationDTOData> List = new List<MO.MO.BatchOperationDTOData>();
                    BatchOperationDTOData data = new BatchOperationDTOData();
                    data.ID = doc.ID;
                    data.DocNo = doc.DocNo;
                    data.CurrentSysVersion = doc.SysVersion;
                    data.ItemMaster = doc.Item.ID;
                    List.Add(data);
                    UFIDA.U9.MO.Complete.Proxy.BatchUnApproveCompleteRptProxy Proxy0 = new MO.Complete.Proxy.BatchUnApproveCompleteRptProxy();
                    Proxy0.CompleteRpts = List;
                    Proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = CompleteRpt.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                if (Status < 0)
                {
                    List<CompRptKeyDTOData> List = new List<CompRptKeyDTOData>();
                    CompRptKeyDTOData data = new CompRptKeyDTOData();
                    data.ID = doc.ID;
                    data.DocNo = doc.DocNo;
                    data.Org = new CommonArchiveDataDTOData();
                    data.Org.ID = doc.Org.ID;
                    data.Org.Code = doc.Org.Code;
                    data.Org.Name = doc.Org.Name;
                    data.OperateType = true;
                    List.Add(data);
                    UFIDA.U9.ISV.MO.Proxy.DeleteCompRptSrvProxy Proxy0 = new UFIDA.U9.ISV.MO.Proxy.DeleteCompRptSrvProxy();
                    Proxy0.CompRptKeyDTOs = List;
                    Proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                    #region 返回信息 
                    if (doc == null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "领料单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion 弃审

            }
            #endregion
        }
        #endregion

        #region 销售折扣单
        /// <summary>
        /// 销售折扣单审核
        /// </summary>
        public static void ApproveSaleDiscountPolicy(SaleDiscountPolicy doc, int Status)
        {
            #region 销售折扣单审核

            #region 提交 
            if (Status >= 1)
            {
                if (doc.Status == UFIDA.U9.SPR.Enums.Status.Opened)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.Status = UFIDA.U9.SPR.Enums.Status.Approving;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = SaleDiscountPolicy.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                if (doc.Status == UFIDA.U9.SPR.Enums.Status.Approving)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.Status = UFIDA.U9.SPR.Enums.Status.Approved;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = SaleDiscountPolicy.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != UFIDA.U9.SPR.Enums.Status.Approved)
                    {
                        throw new Exception("单号" + doc.Code + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion 
            #endregion 销售折扣单审核

            #region 取消入库
            if (Status <= 0)
            {

                #region 弃审
                //doc = IssueDoc.Finder.FindByID(ID); 
                if (doc.Status == UFIDA.U9.SPR.Enums.Status.Approving)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.Status = UFIDA.U9.SPR.Enums.Status.Opened;
                        doc.DescFlexField.PrivateDescSeg1 = string.Empty;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = SaleDiscountPolicy.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                if (Status < 0)
                {
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                    #region 返回信息 
                    if (doc != null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.Code + "销售折扣单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion 弃审

            }
            #endregion
        }
        #endregion

        #region 销售调价单
        /// <summary>
        /// 销售调价单审核
        /// </summary>
        public static void ApproveSalePriceAdjustment(UFIDA.U9.SPR.SalePriceAdjustment.SalePriceAdjustment doc, int Status)
        {
            #region 销售调价单审核

            #region 提交 
            if (Status >= 1)
            {
                if (doc.Status == UFIDA.U9.SPR.Enums.Status.Opened)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.Status = UFIDA.U9.SPR.Enums.Status.Approving;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.SPR.SalePriceAdjustment.SalePriceAdjustment.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                if (doc.Status == UFIDA.U9.SPR.Enums.Status.Approving)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.Status = UFIDA.U9.SPR.Enums.Status.Approved;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.SPR.SalePriceAdjustment.SalePriceAdjustment.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != UFIDA.U9.SPR.Enums.Status.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion 
            #endregion 销售调价单审核

            #region 取消入库
            if (Status <= 0)
            {

                #region 弃审
                //doc = IssueDoc.Finder.FindByID(ID); 
                if (doc.Status == UFIDA.U9.SPR.Enums.Status.Approving)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.Status = UFIDA.U9.SPR.Enums.Status.Opened;
                        doc.DescFlexField.PrivateDescSeg1 = string.Empty;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.SPR.SalePriceAdjustment.SalePriceAdjustment.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                if (Status < 0)
                {
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                    #region 返回信息 
                    if (doc != null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "销售调价单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion 弃审

            }
            #endregion
        }
        #endregion

        #region 厂商折扣单
        /// <summary>
        /// 厂商折扣单审核
        /// </summary>
        public static void ApprovePurDiscountPolicy(PurDiscountPolicy doc, int Status)
        {
            #region 厂商折扣单审核

            #region 提交 
            if (Status >= 1)
            {
                if (doc.Status == UFIDA.U9.PPR.Enums.Status.Opened)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.Status = UFIDA.U9.PPR.Enums.Status.Approving;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PurDiscountPolicy.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                if (doc.Status == UFIDA.U9.PPR.Enums.Status.Approving)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.Status = UFIDA.U9.PPR.Enums.Status.Approved;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PurDiscountPolicy.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != UFIDA.U9.PPR.Enums.Status.Approved)
                    {
                        throw new Exception("单号" + doc.Code + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion 
            #endregion 厂商折扣单审核

            #region 取消入库
            if (Status <= 0)
            {

                #region 弃审
                //doc = IssueDoc.Finder.FindByID(ID); 
                if (doc.Status == UFIDA.U9.PPR.Enums.Status.Approving)
                {
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    System.Data.DataSet ds1 = new System.Data.DataSet();
                    string sql = string.Format(@"UPDATE A SET  A.Status=0,A.DescFlexField_PrivateDescSeg1='' FROM PPR_PurDiscountPolicy AS A Where A.ID={0}", FunSV.uLong(doc.ID));
                    UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);

                    //using (ISession session = Session.Open())
                    //{
                    //    doc.Status = UFIDA.U9.PPR.Enums.Status.Opened;
                    //    doc.DescFlexField.PrivateDescSeg1 = string.Empty;
                    //    session.Commit();
                    //}
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PurDiscountPolicy.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                if (Status < 0)
                {
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                    #region 返回信息 
                    if (doc != null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.Code + "厂商折扣单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion 弃审

            }
            #endregion
        }
        #endregion

        #region 厂商调价单
        /// <summary>
        /// 厂商调价单审核
        /// </summary>
        public static void ApprovePurPriceAdjustment(PPR.PurPriceAdjustment.PurPriceAdjustment doc, int Status)
        {
            #region 厂商调价单审核

            #region 提交 
            if (Status >= 1)
            {
                if (doc.Status == UFIDA.U9.PPR.Enums.Status.Opened)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.Status = UFIDA.U9.PPR.Enums.Status.Approving;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PPR.PurPriceAdjustment.PurPriceAdjustment.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                if (doc.Status == UFIDA.U9.PPR.Enums.Status.Approving)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.Status = UFIDA.U9.PPR.Enums.Status.Approved;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PPR.PurPriceAdjustment.PurPriceAdjustment.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != UFIDA.U9.PPR.Enums.Status.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion 
            #endregion 厂商调价单审核

            #region 取消入库
            if (Status <= 0)
            {

                #region 弃审
                //doc = IssueDoc.Finder.FindByID(ID); 
                if (doc.Status == UFIDA.U9.PPR.Enums.Status.Approving)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.Status = UFIDA.U9.PPR.Enums.Status.Opened;
                        doc.DescFlexField.PrivateDescSeg1 = string.Empty;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PPR.PurPriceAdjustment.PurPriceAdjustment.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                if (Status < 0)
                {
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                    #region 返回信息 
                    if (doc != null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "厂商调价单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion 弃审

            }
            #endregion
        }
        #endregion

        #region 采购订单审核
        /// <summary>
        /// 采购订单审核
        /// </summary>
        public static void ApprovePO(PM.PO.PurchaseOrder doc, int Status)
        {
            #region 采购订单审核

            #region 提交 
            List<Base.DTOs.IDCodeNameDTOData> poDTOs = new List<Base.DTOs.IDCodeNameDTOData>();
            Base.DTOs.IDCodeNameDTOData poDTO = new Base.DTOs.IDCodeNameDTOData();

            poDTO.ID = doc.ID;
            poDTO.Code = doc.DocNo;
            poDTOs.Add(poDTO);
            if (Status >= 1)
            {
                if (doc.Status == UFIDA.U9.PM.PO.PODOCStatusEnum.Opened)
                {
                    //using (ISession session = Session.Open())
                    //{
                    //    doc.Status = UFIDA.U9.PM.PO.PODOCStatusEnum.Approving;
                    //    session.Commit();
                    //}
                    ISV.PO.Proxy.ApprovePOISVProxy proxy0 = new ISV.PO.Proxy.ApprovePOISVProxy();
                    proxy0.ActionType = 7; //7.提交
                    proxy0.POList = poDTOs;
                    List<PM.DTOs.PMDocListDTOData> poRetDTOs0 = proxy0.Do();
                    if (poRetDTOs0 != null && poRetDTOs0.Count > 0 && !string.IsNullOrWhiteSpace(poRetDTOs0[0].ErrMessage))
                    {
                        throw new Exception("单号" + doc.DocNo + "提交失败,请重试" + poRetDTOs0[0].ErrMessage);
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PM.PO.PurchaseOrder.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                if (doc.Status == UFIDA.U9.PM.PO.PODOCStatusEnum.Approving)
                {
                    //using (ISession session = Session.Open())
                    //{
                    //    doc.Status = UFIDA.U9.PM.PO.PODOCStatusEnum.Approved;
                    //    session.Commit();
                    //}

                    ISV.PO.Proxy.ApprovePOISVProxy proxy0 = new ISV.PO.Proxy.ApprovePOISVProxy();
                    proxy0.ActionType = 8; //7.提交
                    proxy0.POList = poDTOs;
                    List<PM.DTOs.PMDocListDTOData> poRetDTOs0 = proxy0.Do();
                    if (poRetDTOs0 != null && poRetDTOs0.Count > 0 && !string.IsNullOrWhiteSpace(poRetDTOs0[0].ErrMessage))
                    {
                        throw new Exception("单号" + doc.DocNo + "审核失败,请重试" + poRetDTOs0[0].ErrMessage);
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PM.PO.PurchaseOrder.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != UFIDA.U9.PM.PO.PODOCStatusEnum.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion 
            #endregion 采购订单审核

            #region 取消入库
            if (Status <= 0)
            {

                #region 弃审
                //doc = IssueDoc.Finder.FindByID(ID); 
                if (doc.Status == UFIDA.U9.PM.PO.PODOCStatusEnum.Approved)
                {
                    ISV.PO.Proxy.ApprovePOISVProxy proxy0 = new ISV.PO.Proxy.ApprovePOISVProxy();
                    proxy0.ActionType = 9;
                    proxy0.POList = poDTOs;
                    List<PM.DTOs.PMDocListDTOData> poRetDTOs0 = proxy0.Do();
                    if (poRetDTOs0 != null && poRetDTOs0.Count > 0 && !string.IsNullOrWhiteSpace(poRetDTOs0[0].ErrMessage))
                    {
                        throw new Exception("单号" + doc.DocNo + "弃审失败,请重试" + poRetDTOs0[0].ErrMessage);
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = PM.PO.PurchaseOrder.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                using (ISession session = Session.Open())
                {
                    if (doc.Status == UFIDA.U9.PM.PO.PODOCStatusEnum.Approving)
                        doc.Status = UFIDA.U9.PM.PO.PODOCStatusEnum.Opened;
                    doc.DescFlexField.PrivateDescSeg1 = string.Empty;
                    session.Commit();
                }
                if (Status < 0)
                {
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                    #region 返回信息 
                    if (doc != null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "采购订单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion 弃审

            }
            #endregion
        }
        #endregion 采购订单

        #region 销售订单变更单审核
        /// <summary>
        /// 销售订单变更单审核
        /// </summary>
        public static void ApproveSOModify(UFIDA.U9.SM.SOModify.SOModify doc, int Status)
        {
            #region 审核 
            #region 提交
            if (Status > 0)
            {
                if (doc.Status == UFIDA.U9.SM.SOModify.SOModifyStatusEnum.Openend)
                {
                    UFIDA.U9.SM.SOModify.Proxy.SOModifyStatusModifyBPProxy proxy0 = new UFIDA.U9.SM.SOModify.Proxy.SOModifyStatusModifyBPProxy();
                    proxy0.SOModifyDtos = new List<UFIDA.U9.SM.SOModify.SOModifyDTOData>();
                    UFIDA.U9.SM.SOModify.SOModifyDTOData docDTO = new UFIDA.U9.SM.SOModify.SOModifyDTOData();
                    docDTO.ID = doc.ID;
                    docDTO.SysVersion = doc.SysVersion;
                    docDTO.Status = 1;
                    proxy0.SOModifyDtos.Add(docDTO);
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.SM.SOModify.SOModify.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                if (doc.Status == UFIDA.U9.SM.SOModify.SOModifyStatusEnum.Approving)
                {
                    UFIDA.U9.SM.SOModify.Proxy.SOModifyStatusModifyBPProxy proxy0 = new UFIDA.U9.SM.SOModify.Proxy.SOModifyStatusModifyBPProxy();
                    proxy0.SOModifyDtos = new List<UFIDA.U9.SM.SOModify.SOModifyDTOData>();
                    UFIDA.U9.SM.SOModify.SOModifyDTOData docDTO = new UFIDA.U9.SM.SOModify.SOModifyDTOData();
                    docDTO.ID = doc.ID;
                    docDTO.Status = 2;
                    docDTO.SysVersion = doc.SysVersion;
                    proxy0.SOModifyDtos.Add(docDTO);
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.SM.SOModify.SOModify.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != UFIDA.U9.SM.SOModify.SOModifyStatusEnum.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion

            #endregion 审核

            #region 取消审核
            if (Status <= 0)
            {
                using (ISession session = Session.Open())
                {
                    if (doc.Status == UFIDA.U9.SM.SOModify.SOModifyStatusEnum.Approving)
                    {
                        doc.Status = UFIDA.U9.SM.SOModify.SOModifyStatusEnum.Openend;
                    }
                    doc.DescFlexField.PrivateDescSeg1 = "";
                    session.Commit();
                }
                #region 弃审  
                //if (doc.Status == UFIDA.U9.SM.SOModify.SOModifyStatusEnum.Approved)
                //{
                //    UFIDA.U9.SM.SOModify.Proxy.SOModifyStatusModifyBPProxy proxy0 = new UFIDA.U9.SM.SOModify.Proxy.SOModifyStatusModifyBPProxy();
                //    proxy0.SOModifyDtos = new List<UFIDA.U9.SM.SOModify.SOModifyDTOData>();
                //    UFIDA.U9.SM.SOModify.SOModifyDTOData docDTO = new UFIDA.U9.SM.SOModify.SOModifyDTOData();
                //    docDTO.ID = doc.ID;
                //    docDTO.Status = 0;
                //    proxy0.SOModifyDtos.Add(docDTO);
                //    proxy0.Do();
                //    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                //    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache(); 
                //    doc = UFIDA.U9.SM.SOModify.SOModify.Finder.FindByID(FunSV.uLong(doc.ID));
                //}
                #endregion 弃审

                #region 删除
                if (Status < 0)
                {
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc == null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "销售订单变更单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion
        }
        #endregion

        #region 采购订单变更单审核
        /// <summary>
        /// 销售订单变更单审核
        /// </summary>
        public static void ApprovePOModify(UFIDA.U9.PM.POChange.POModify doc, int Status)
        {
            #region 审核 
            #region 提交
            if (Status > 0)
            {
                if (doc.Status == UFIDA.U9.PM.POChange.POChangeListStatusEnum.Opened)
                {

                    List<PurchaseOrderChangeListBP.POModifyDTOData> list = new List<PurchaseOrderChangeListBP.POModifyDTOData>();
                    PurchaseOrderChangeListBP.POModifyDTOData docDTO = new PurchaseOrderChangeListBP.POModifyDTOData();
                    docDTO.IDKey = doc.ID;
                    docDTO.SysVersion = doc.SysVersion;
                    list.Add(docDTO);
                    new PurchaseOrderChangeListBP.Proxy.POModifySubmitBPProxy
                    {
                        POModifyDTOs = list
                    }.Do();
                    //using (ISession session = Session.Open())
                    //{
                    //    doc.Status = UFIDA.U9.PM.POChange.POChangeListStatusEnum.Approving; 
                    //    session.Commit();
                    //}
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.PM.POChange.POModify.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2)
            {
                if (doc.Status == UFIDA.U9.PM.POChange.POChangeListStatusEnum.Approving)
                {
                    List<PurchaseOrderChangeListBP.POModifyDTOData> list = new List<PurchaseOrderChangeListBP.POModifyDTOData>();
                    PurchaseOrderChangeListBP.POModifyDTOData docDTO = new PurchaseOrderChangeListBP.POModifyDTOData();
                    docDTO.IDKey = doc.ID;
                    docDTO.SysVersion = doc.SysVersion;

                    list.Add(docDTO);
                    new PurchaseOrderChangeListBP.Proxy.POModifyApproveBPProxy
                    {
                        POModifyDTOs = list
                    }.Do();
                    //UFIDA.U9.SM.SOModify.Proxy.SOModifyStatusModifyBPProxy proxy0 = new UFIDA.U9.SM.SOModify.Proxy.SOModifyStatusModifyBPProxy();
                    //proxy0.SOModifyDtos = new List<UFIDA.U9.SM.SOModify.SOModifyDTOData>();
                    //UFIDA.U9.SM.SOModify.SOModifyDTOData docDTO = new UFIDA.U9.SM.SOModify.SOModifyDTOData();
                    //docDTO.ID = doc.ID;
                    //docDTO.SysVersion = doc.SysVersion; 
                    //docDTO.Status = 2;
                    //proxy0.SOModifyDtos.Add(docDTO);
                    //proxy0.Do();
                    //using (ISession session = Session.Open())
                    //{
                    //    doc.Status = UFIDA.U9.PM.POChange.POChangeListStatusEnum.Approved;
                    //    session.Commit();
                    //}
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = UFIDA.U9.PM.POChange.POModify.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != UFIDA.U9.PM.POChange.POChangeListStatusEnum.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion

            #endregion 审核

            #region 取消审核
            if (Status <= 0)
            {
                #region 弃审  
                using (ISession session = Session.Open())
                {
                    if (doc.Status == UFIDA.U9.PM.POChange.POChangeListStatusEnum.Approving)
                    {
                        doc.Status = UFIDA.U9.PM.POChange.POChangeListStatusEnum.Opened;
                    }
                    doc.DescFlexField.PrivateDescSeg1 = "";
                    session.Commit();
                }
                //if (doc.Status == UFIDA.U9.PM.POChange.POChangeListStatusEnum.Approved)
                //{ 
                //    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                //    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                //    doc = UFIDA.U9.PM.POChange.POModify.Finder.FindByID(FunSV.uLong(doc.ID));
                //}
                #endregion 弃审
                #region 删除
                if (Status < 0)
                {
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc == null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "采购订单变更单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion
        }
        #endregion

        #region 借出单审核
        /// <summary>
        /// 借出单审核
        /// </summary>
        public static void ApproveLendTrans(LendTrans doc, int Status)
        {
            #region 审核
            List<CommonArchiveDataDTOData> docDTOs = new List<CommonArchiveDataDTOData>();
            CommonArchiveDataDTOData docDTO = new CommonArchiveDataDTOData();
            docDTO.ID = doc.ID;
            docDTO.Code = doc.DocNo;
            docDTOs.Add(docDTO);
            #region 提交
            if (Status > 0)
            {
                if (doc.Status == INVDocStatus.Open)
                {
                    CommonCommitLendTransProxy proxy0 = new CommonCommitLendTransProxy();
                    proxy0.LendTransKeys = docDTOs;
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = LendTrans.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2 || Status <= 0)
            {
                //doc = UFIDA.U9.PM.Rcv.Receivement.Finder.FindByID(FunSV.uLong(doc.ID));
                if (doc.Status == INVDocStatus.Approving)
                {
                    CommonApproveLendTransProxy proxy1 = new CommonApproveLendTransProxy();
                    proxy1.LendTransKeys = docDTOs;
                    proxy1.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = LendTrans.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != INVDocStatus.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion

            #endregion 审核

            #region 取消审核
            if (Status <= 0)
            {
                #region 弃审  
                if (doc.Status == INVDocStatus.Approved)
                {
                    CommonUnApproveLendTransProxy proxy0 = new CommonUnApproveLendTransProxy();
                    proxy0.LendTransKeys = docDTOs;
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = LendTrans.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                #endregion 弃审
                #region 删除
                if (Status < 0)
                {
                    CommonDeleteLendTransProxy proxy0 = new CommonDeleteLendTransProxy();
                    proxy0.LendTransKeyList = docDTOs;
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc == null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "借出单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion
        }
        #endregion

        #region 借出还入单审核
        /// <summary>
        /// 借出还入单审核
        /// </summary>
        public static void ApproveLendBackTrans(LendBackTrans doc, int Status)
        {
            #region 审核 
            #region 提交
            if (Status > 0)
            {
                if (doc.Status == INVDocStatus.Open)
                {
                    //UpdateLendBackStatusBPProxy proxy0 = new UpdateLendBackStatusBPProxy();
                    //proxy0.DocKey = FunSV.uLong(doc.ID);
                    //proxy0.DocStatus = 1;
                    //proxy0.Do();
                    using (ISession session = Session.Open())
                    {
                        doc.Status = INVDocStatus.Approving;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = LendBackTrans.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2 || Status <= 0)
            {
                if (doc.Status == INVDocStatus.Approving)
                {
                    //UpdateLendBackStatusBPProxy proxy0 = new UpdateLendBackStatusBPProxy();
                    //proxy0.DocKey = FunSV.uLong(doc.ID);
                    //proxy0.DocStatus = 2;
                    //proxy0.Do(); 
                    using (ISession session = Session.Open())
                    {
                        doc.Status = INVDocStatus.Approved;
                        doc.ApprovedBy = UFSoft.UBF.Util.Context.PlatformContext.Current.UserCode;
                        doc.ApprovedOn = DateTime.Now;
                        doc.CancelApprovedBy = string.Empty;
                        doc.CancelApprovedOn = DateTime.Now;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = LendBackTrans.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Status != UFIDA.U9.InvDoc.Enums.INVDocStatus.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion

            #endregion 审核

            #region 取消审核
            if (Status <= 0)
            {
                #region 弃审  
                if (doc.Status == INVDocStatus.Approved)
                {
                    //UpdateLendBackStatusBPProxy proxy0 = new UpdateLendBackStatusBPProxy();
                    //proxy0.DocKey = FunSV.uLong(doc.ID);
                    //proxy0.DocStatus = 0;
                    //proxy0.Do();

                    using (ISession session = Session.Open())
                    {
                        doc.Status = INVDocStatus.Open;
                        doc.CancelApprovedBy = UFSoft.UBF.Util.Context.PlatformContext.Current.UserCode;
                        doc.CancelApprovedOn = DateTime.Now;
                        doc.ApprovedBy = string.Empty;
                        doc.ApprovedOn = DateTime.Now;
                        session.Commit();
                    }

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = LendBackTrans.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                #endregion 弃审
                #region 删除
                if (Status < 0)
                {
                    DeleteLendBackBPProxy proxy0 = new DeleteLendBackBPProxy();
                    proxy0.DocKey = FunSV.uLong(doc.ID);
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc == null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "借出还入单删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion
        }
        #endregion

        #region 资产卡片审核
        /// <summary>
        /// 资产卡片审核
        /// </summary>
        public static void ApproveAssetCard(AssetCard doc, int Status)
        {
            #region 审核 
            #region 提交
            if (Status > 0)
            {
                if (doc.Statues == AssetCardStatues.FAOpen)
                {
                    //UFIDA.U9.FA.FA_AssetCardBP.Proxy.AssetCardPostProxy proxy0 = new FA.FA_AssetCardBP.Proxy.AssetCardPostProxy();
                    //proxy0.DocList = new List<FA.FA_AssetCardBP.AssetCardDTOData>();
                    //FA.FA_AssetCardBP.AssetCardDTOData dto = new FA.FA_AssetCardBP.AssetCardDTOData();
                    //dto.AssetCard = doc.ID; 
                    //dto.AssetCard_SKey = doc.Key;
                    //dto.SysVersion = doc.SysVersion;
                    //proxy0.DocList.Add(dto);
                    //FA.FA_PropertyType.FABPReturnDTOData DTOData = proxy0.Do();
                    //if (DTOData != null)
                    //{ 
                    //}
                    using (ISession session = Session.Open())
                    {
                        doc.Post();
                        //doc.Statues = AssetCardStatues.Approving;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = AssetCard.Finder.FindByID(FunSV.uLong(doc.ID));
                }
            }
            #endregion

            #region 审核
            if (Status >= 2 || Status <= 0)
            {
                if (doc.Statues == AssetCardStatues.Approving)
                {
                    //UFIDA.U9.FA.FA_AssetCardBP.Proxy.AssetCardApproveProxy proxy0 = new FA.FA_AssetCardBP.Proxy.AssetCardApproveProxy();
                    //proxy0.DocList = new List<FA.FA_AssetCardBP.AssetCardDTOData>();
                    //FA.FA_AssetCardBP.AssetCardDTOData dto = new FA.FA_AssetCardBP.AssetCardDTOData();
                    //dto.AssetCard = doc.ID;
                    //dto.AssetCard_SKey = doc.Key;
                    //dto.SysVersion = doc.SysVersion;
                    //proxy0.DocList.Add(dto);
                    //FA.FA_PropertyType.FABPReturnDTOData DTOData = proxy0.Do();
                    //if (DTOData != null)
                    //{
                    //}
                    using (ISession session = Session.Open())
                    {
                        doc.Approve();
                        //doc.Statues = AssetCardStatues.Approved;
                        session.Commit();
                    }
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = AssetCard.Finder.FindByID(FunSV.uLong(doc.ID));
                    if (doc.Statues != AssetCardStatues.Approved)
                    {
                        throw new Exception("单号" + doc.DocNo + "已成功生成订单，但审核未通过,请重试");
                    }
                }
            }
            #endregion

            #endregion 审核

            #region 取消审核
            if (Status <= 0)
            {
                #region 弃审  
                if (doc.Statues == AssetCardStatues.Approved)
                {
                    using (ISession session = Session.Open())
                    {
                        doc.UnApproved();
                        //doc.Statues = AssetCardStatues.FAOpen; 
                        session.Commit();
                    }

                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    doc = AssetCard.Finder.FindByID(FunSV.uLong(doc.ID));
                }
                #endregion 弃审
                #region 删除
                if (Status < 0)
                {
                    UFIDA.U9.ISV.FA.Proxy.DeleteImportAssetCardSVProxy proxy0 = new ISV.FA.Proxy.DeleteImportAssetCardSVProxy();
                    proxy0.AssetCardQueryConditionDTOList = new List<ISV.FA.FADocQueryConditionDTOData>();
                    ISV.FA.FADocQueryConditionDTOData dto = new ISV.FA.FADocQueryConditionDTOData();
                    dto.DocNO = doc.DocNo;
                    dto.ID = doc.ID;
                    dto.Org = new CommonArchiveDataDTOData();
                    dto.Org.ID = doc.Org.ID;
                    dto.Org.Code = doc.Org.Code;
                    proxy0.AssetCardQueryConditionDTOList.Add(dto);
                    proxy0.Do();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                    #region 返回信息 
                    if (doc == null)
                    {
                        throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "资产卡片删除失败!,请重试");
                    }
                    #endregion 返回信息
                }
                #endregion
            }
            #endregion
        }
        #endregion

        #region 更新历史采购单
        /// <summary>
        /// 更新历史采购单
        /// </summary>
        public static string UpdateHistoryPO()
        {
            string Error = "";
            string strSql = string.Format(@"SELECT  POLine,NewPrice,isShip FROM [dbo].[v_hy_erp_UpdateHistoryPO];");

            DataSet ds1 = new DataSet();
            UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), strSql, null, out ds1);
            if (ds1 != null && ds1.Tables[0] != null && ds1.Tables[0].Rows.Count > 0)
            {
                foreach (System.Data.DataRow Datarow in ds1.Tables[0].Rows)
                {
                    if (FunSV.uDecimal(Datarow["NewPrice"]) > 0 && FunSV.uLong(Datarow["POLine"]) > 0)
                    {
                        Decimal NewPrice = FunSV.uDecimal(Datarow["NewPrice"]);
                        POLine poline = POLine.Finder.FindByID(FunSV.uLong(Datarow["POLine"]));
                        if (poline != null)
                        {
                            if (FunSV.uInt(Datarow["isShip"]) == 1)
                            {
                                try
                                {
                                    #region 更新历史采购单  
                                    using (ISession session = Session.Open())
                                    {
                                        if (poline != null && poline.OrderPriceTC != NewPrice && (poline.OrderPriceTC == poline.FinallyPriceTC)
                                            //&& poline.TotalConfirmedMnyTC<= 0 
                                            && !poline.IsBizClosed && !poline.IsFIClose)
                                        {
                                            UFIDA.U9.PM.POChange.POModify pOModify = POModify.Finder.Find("PO.DocNo=@DocNo and Status<2", new OqlParam(poline.PurchaseOrder.DocNo));
                                            if (pOModify != null)
                                            {
                                                throw new Exception("采购单单号：[" + poline.PurchaseOrder.DocNo + "]存在未审核的采购变更单:[" + pOModify.DocNo + "],请先审核采购变更单,再审核厂商调价单！");
                                            }
                                            Error = Error + ("采购单单号：" + poline.PurchaseOrder.DocNo + "行号：" + poline.DocLineNo + "价格为:" + poline.FinallyPriceTC.ToString() + "修改后价格为:" + NewPrice.ToString());
                                            poline.ActionType = PM.Enums.ActivateTypeEnum.AdjustPriceAct;

                                            //价格来源赋值为：手工
                                            poline.PriceSource = CBO.SCM.Enums.PriceSourceEnum.Custom;
                                            //最终价赋值为0
                                            poline.OrderPriceTC = NewPrice;
                                            poline.FinallyPriceTC = poline.OrderPriceTC;
                                            poline.SystemPriceTC = poline.OrderPriceTC;

                                            decimal TaxRate = poline.TaxRate;
                                            if (poline.TaxSchedule != null && poline.TaxSchedule.TaxScheduleTaxs.Count > 0)
                                            {
                                                TaxRate = poline.TaxSchedule.TaxScheduleTaxs[0].Tax.TaxRate;
                                            }
                                            if (poline.PurchaseOrder.IsPriceIncludeTax)
                                            {
                                                poline.TotalMnyTC = poline.FinallyPriceTC * poline.SupplierConfirmQtyTU;
                                                poline.NetMnyTC = System.Decimal.Round(poline.TotalMnyTC / (TaxRate + 1), 2);
                                                poline.TotalTaxTC = poline.TotalMnyTC - poline.NetMnyTC;

                                                poline.TotalMnyAC = poline.FinallyPriceAC * poline.SupplierConfirmQtyTU;
                                                poline.NetMnyAC = System.Decimal.Round(poline.TotalMnyAC / (TaxRate + 1), 2);
                                                poline.TotalTaxAC = poline.TotalMnyAC - poline.NetMnyAC;

                                                poline.TotalMnyFC = poline.FinallyPriceFC * poline.SupplierConfirmQtyTU;
                                                poline.NetMnyFC = System.Decimal.Round(poline.TotalMnyFC / (TaxRate + 1), 2);
                                                poline.TotalTaxFC = poline.TotalMnyFC - poline.NetMnyFC;
                                            }
                                            else
                                            {
                                                poline.NetMnyTC = poline.FinallyPriceTC * poline.SupplierConfirmQtyTU;
                                                poline.TotalTaxTC = poline.FinallyPriceTC * poline.SupplierConfirmQtyTU * TaxRate;
                                                poline.TotalMnyTC = poline.FinallyPriceTC * poline.SupplierConfirmQtyTU + poline.FinallyPriceTC * poline.SupplierConfirmQtyTU * TaxRate;

                                                poline.NetMnyAC = poline.FinallyPriceAC * poline.SupplierConfirmQtyTU;
                                                poline.TotalTaxAC = poline.FinallyPriceAC * poline.SupplierConfirmQtyTU * TaxRate;
                                                poline.TotalMnyAC = poline.FinallyPriceAC * poline.SupplierConfirmQtyTU + poline.FinallyPriceAC * poline.SupplierConfirmQtyTU * TaxRate;

                                                poline.NetMnyFC = poline.FinallyPriceFC * poline.SupplierConfirmQtyTU;
                                                poline.TotalTaxFC = poline.FinallyPriceFC * poline.SupplierConfirmQtyTU * TaxRate;
                                                poline.TotalMnyFC = poline.FinallyPriceFC * poline.SupplierConfirmQtyTU + poline.FinallyPriceFC * poline.SupplierConfirmQtyTU * TaxRate;
                                            }

                                            foreach (PM.PO.POTax poTax in poline.POTaxs)
                                            {
                                                poTax.TaxMnyTC = poline.TotalTaxTC;
                                                poTax.TaxMnyAC = poline.TotalTaxAC;
                                                poTax.TaxMnyFC = poline.TotalTaxFC;
                                            }

                                            foreach (UFIDA.U9.PM.PO.POShipLine POShipLine in poline.POShiplines)
                                            {
                                                if (poline.PurchaseOrder.IsPriceIncludeTax)
                                                {
                                                    POShipLine.TotalMnyTC = poline.FinallyPriceTC * POShipLine.SupplierConfirmQtyTU;
                                                    POShipLine.NetMnyTC = System.Decimal.Round(POShipLine.TotalMnyTC / (poline.TaxRate + 1), 2);
                                                    POShipLine.TotalTaxTC = POShipLine.TotalMnyTC - POShipLine.NetMnyTC;

                                                    POShipLine.TotalMnyAC = poline.FinallyPriceAC * POShipLine.SupplierConfirmQtyTU;
                                                    POShipLine.NetMnyAC = System.Decimal.Round(POShipLine.TotalMnyAC / (poline.TaxRate + 1), 2);
                                                    POShipLine.TotalTaxAC = POShipLine.TotalMnyAC - POShipLine.NetMnyAC;

                                                    POShipLine.TotalMnyFC = poline.FinallyPriceFC * POShipLine.SupplierConfirmQtyTU;
                                                    POShipLine.NetMnyFC = System.Decimal.Round(POShipLine.TotalMnyFC / (poline.TaxRate + 1), 2);
                                                    POShipLine.TotalTaxFC = POShipLine.TotalMnyFC - POShipLine.NetMnyFC;

                                                }
                                                else
                                                {

                                                    POShipLine.NetMnyTC = poline.FinallyPriceTC * POShipLine.SupplierConfirmQtyTU;
                                                    POShipLine.TotalTaxTC = poline.FinallyPriceTC * POShipLine.SupplierConfirmQtyTU * poline.TaxRate;
                                                    POShipLine.TotalMnyTC = poline.FinallyPriceTC * POShipLine.SupplierConfirmQtyTU + poline.FinallyPriceTC * POShipLine.SupplierConfirmQtyTU * poline.TaxRate;

                                                    POShipLine.NetMnyAC = poline.NetFinallyPriceAC * POShipLine.SupplierConfirmQtyTU;
                                                    POShipLine.TotalTaxAC = poline.FinallyPriceAC * POShipLine.SupplierConfirmQtyTU * poline.TaxRate;
                                                    POShipLine.TotalMnyAC = poline.FinallyPriceAC * POShipLine.SupplierConfirmQtyTU + poline.FinallyPriceAC * POShipLine.SupplierConfirmQtyTU * poline.TaxRate;

                                                    POShipLine.NetMnyFC = poline.FinallyPriceFC * POShipLine.SupplierConfirmQtyTU;
                                                    POShipLine.TotalTaxFC = poline.FinallyPriceFC * POShipLine.SupplierConfirmQtyTU * poline.TaxRate;
                                                    POShipLine.TotalMnyFC = poline.FinallyPriceFC * POShipLine.SupplierConfirmQtyTU + poline.FinallyPriceFC * POShipLine.SupplierConfirmQtyTU * poline.TaxRate;
                                                }
                                                foreach (PM.PO.POTax poTax in POShipLine.POTaxs)
                                                {
                                                    poTax.TaxMnyTC = POShipLine.TotalTaxTC;
                                                    poTax.TaxMnyAC = POShipLine.TotalTaxAC;
                                                    poTax.TaxMnyFC = POShipLine.TotalTaxFC;
                                                }
                                                //实收价税合计 
                                            }
                                            decimal TotalMnyTC = 0;
                                            decimal TotalTaxMnyTC = 0;
                                            decimal TotalNetMnyTC = 0;
                                            decimal TotalMnyFC = 0;
                                            decimal TotalTaxMnyFC = 0;
                                            decimal TotalNetMnyFC = 0;
                                            decimal TotalMnyAC = 0;
                                            decimal TotalTaxMnyAC = 0;
                                            decimal TotalNetMnyAC = 0;
                                            foreach (PM.PO.POLine pol in poline.PurchaseOrder.POLines)
                                            {
                                                TotalMnyTC += pol.TotalMnyTC;
                                                TotalTaxMnyTC += pol.TotalTaxTC;
                                                TotalNetMnyTC += pol.NetMnyTC;
                                                TotalMnyAC += pol.TotalMnyAC;
                                                TotalTaxMnyAC += pol.TotalTaxAC;
                                                TotalNetMnyAC += pol.NetMnyAC;
                                                TotalMnyFC += pol.TotalMnyFC;
                                                TotalTaxMnyFC += pol.TotalTaxFC;
                                                TotalNetMnyFC += pol.NetMnyFC;
                                            }


                                            poline.PurchaseOrder.TotalMnyTC = TotalMnyTC;
                                            poline.PurchaseOrder.TotalTaxMnyTC = TotalTaxMnyTC;
                                            poline.PurchaseOrder.TotalNetMnyTC = TotalNetMnyTC;
                                            poline.PurchaseOrder.TotalMnyAC = TotalMnyAC;
                                            poline.PurchaseOrder.TotalTaxMnyAC = TotalTaxMnyAC;
                                            poline.PurchaseOrder.TotalNetMnyAC = TotalNetMnyAC;
                                            poline.PurchaseOrder.TotalMnyFC = TotalMnyFC;
                                            poline.PurchaseOrder.TotalTaxMnyFC = TotalTaxMnyFC;
                                            poline.PurchaseOrder.TotalNetMnyFC = TotalNetMnyFC;

                                            //poline.PurchaseOrder.SetPriceInfoOBA(poline.PurchaseOrder.GetDocPriceInfo());
                                            poline.ActionType = UFIDA.U9.PM.Enums.ActivateTypeEnum.OBAUpdate;

                                            //是否修改定价赋值为True IsModifyOrderPriceTC
                                            poline.IsPriceModify = true;
                                            //定价赋值为0
                                            //poline.OrderPriceTC = FinallyPriceTC;
                                            //SOPriceCal 
                                            //免费品类型赋值为赠品
                                            //poline.FreeType = CBO.SCM.Enums.FreeTypeEnum.Empty;
                                            session.Commit();
                                        }
                                    }
                                    #endregion 更新历史销售单 
                                }
                                catch (Exception Ex)
                                {
                                    Error = Error + Ex.Message;
                                }
                            }
                            RcvLine.EntityList RcvLEL = RcvLine.Finder.FindAll("SrcDoc.SrcDocNo=@DocNo and SrcDoc.SrcDocLineNo=@SrcDocLineNo and Status<=2"
                                , new OqlParam(poline.PurchaseOrder.DocNo), new OqlParam(poline.DocLineNo));
                            foreach (RcvLine RcvL in RcvLEL)
                            {
                                try
                                {
                                    #region 更新历史未核准收货单 
                                    using (ISession session = Session.Open())
                                    {
                                        RcvLine rcvline = RcvLine.Finder.FindByID(RcvL.ID);
                                        if (FunSV.uInt(Datarow["isShip"]) != 2 && rcvline != null && NewPrice != rcvline.FinallyPriceTC && (rcvline.OrderPriceTC == rcvline.FinallyPriceTC) && !rcvline.IsFIClose)
                                        {
                                            Error = Error + ("收货单单号：" + rcvline.Receivement.DocNo + "行号：" + rcvline.DocLineNo + "价格为:" + rcvline.FinallyPriceTC.ToString() + "修改后价格为:" + NewPrice.ToString());

                                            rcvline.ActivateType = PM.Enums.ActivateTypeEnum.AdjustPriceAct;
                                            //价格来源赋值为：手工
                                            rcvline.PriceSource = CBO.SCM.Enums.PriceSourceEnum.Custom;
                                            //最终价赋值为0
                                            rcvline.OrderPriceTC = NewPrice;
                                            rcvline.FinallyPriceTC = NewPrice;
                                            rcvline.EvaluationPriceCU = NewPrice;

                                            rcvline.FinallyPriceAC = rcvline.FinallyPriceTC * rcvline.TCToACExchRate;
                                            decimal FinallyPriceFC = rcvline.FinallyPriceAC * rcvline.ACToFCExchRate;

                                            decimal amount = rcvline.RcvQtyTU;

                                            //估价金额
                                            rcvline.EvaluationMnyFC = amount * rcvline.EvaluationPriceCU;
                                            rcvline.EvaluationMnyTC = amount * rcvline.EvaluationPriceCU;
                                            rcvline.EvaluationMnyAC = amount * rcvline.EvaluationPriceCU;
                                            if (rcvline.Receivement.IsPriceIncludeTax)
                                            {
                                                //实收价税合计
                                                rcvline.TotalMnyTC = amount * rcvline.FinallyPriceTC;
                                                rcvline.TotalMnyFC = amount * FinallyPriceFC;
                                                rcvline.TotalMnyAC = amount * rcvline.FinallyPriceAC;
                                                //实收未税额
                                                rcvline.TotalNetMnyTC = amount * rcvline.FinallyPriceTC - amount * (rcvline.TaxRate * rcvline.FinallyPriceTC);
                                                rcvline.TotalNetMnyFC = amount * FinallyPriceFC - amount * (rcvline.TaxRate * FinallyPriceFC);
                                                rcvline.TotalNetMnyAC = amount * rcvline.FinallyPriceAC - amount * (rcvline.TaxRate * rcvline.FinallyPriceAC);
                                                //实收税额
                                                rcvline.TotalTaxTC = amount * (rcvline.TaxRate * rcvline.FinallyPriceTC);
                                                rcvline.TotalTaxFC = amount * (rcvline.TaxRate * FinallyPriceFC);
                                                rcvline.TotalTaxAC = amount * (rcvline.TaxRate * rcvline.FinallyPriceAC);
                                            }
                                            else
                                            {
                                                //实收未税额
                                                rcvline.TotalNetMnyTC = amount * rcvline.FinallyPriceTC;
                                                rcvline.TotalNetMnyFC = amount * FinallyPriceFC;
                                                rcvline.TotalNetMnyAC = amount * rcvline.FinallyPriceAC;
                                                //实收税额
                                                rcvline.TotalTaxTC = rcvline.TotalNetMnyTC * rcvline.TaxRate;
                                                rcvline.TotalTaxFC = rcvline.TotalNetMnyFC * rcvline.TaxRate;
                                                rcvline.TotalTaxAC = rcvline.TotalNetMnyAC * rcvline.TaxRate;
                                                //实收价税合计
                                                rcvline.TotalMnyTC = rcvline.TotalNetMnyTC + rcvline.TotalTaxTC;
                                                rcvline.TotalMnyFC = rcvline.TotalNetMnyFC + rcvline.TotalTaxFC;
                                                rcvline.TotalMnyAC = rcvline.TotalNetMnyAC + rcvline.TotalTaxAC;

                                            }
                                            #region 修改税明细字表
                                            UFIDA.U9.PM.Rcv.RcvTax rcvTax = UFIDA.U9.PM.Rcv.RcvTax.Finder.Find("RcvLine=" + rcvline.ID + " and TaxMnyType=1");
                                            if (rcvTax != null)
                                            {
                                                rcvTax.TaxMnyAC = amount * (rcvline.TaxRate * rcvline.FinallyPriceTC);
                                                rcvTax.TaxMnyTC = amount * (rcvline.TaxRate * rcvline.FinallyPriceTC);
                                                rcvTax.TaxMnyFC = amount * (rcvline.TaxRate * rcvline.FinallyPriceTC);
                                            }
                                            #endregion

                                            session.Commit();
                                        }
                                        session.Commit();
                                    }
                                    #endregion 更新历史未核准出货单
                                }
                                catch (Exception Ex)
                                {
                                    Error = Error + Ex.Message;
                                }
                            }
                        }
                    }
                }
            }

            return Error;
        }
        #endregion 更新历史采购单

        #region 提交SRM
        /// <summary>
        /// 
        /// </summary>
        /// <param name="head"></param>
        /// <returns></returns>
        public static UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData SubmitSRMPO(UFIDA.U9.PM.PO.PurchaseOrder head)
        {
            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData(); result.Status = "";
            result.Data = "";
            result.Msg = "";
            result.Status = "0";
            result.DocNo = head.DocNo;
            result.ID = head.ID.ToString();
            string Result = string.Empty;
            DateTime timeB = DateTime.Now;
            decimal TaxRate = head.TaxRate;
            if (head.TaxSchedule != null && head.TaxSchedule.TaxScheduleTaxs.Count > 0)
            {
                TaxRate = head.TaxSchedule.TaxScheduleTaxs[0].Tax.TaxRate;
            }
            if (!head.IsInitOrder && Tools.GetDocType("Z0035", head.DocumentType.Code))
            {
                if (head.Status.Value >= 2 || (!string.IsNullOrWhiteSpace(head.CancelApprovedBy) && (head.Status.Value < 2)))
                {
                    #region 采购单ToSRM
                    Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "plannedOrder");
                    if (DV.Effective.IsEffective)
                    {
                        string FullName = "采购单ToSRM";
                        string InterfaceCode = "PurchaseOrder";
                        string InterfaceName = "SRM-ERP 采购订单";
                        IDictionary<string, object> Body = new Dictionary<string, object>();
                        //拼接请求Ur 10.1.13.240:9997/ 

                        string Url = Tools.ReplaceUrl(DV.Description);
                        //string Url = string.Format("{0}/erp/srm/mq/send", Tools.GetToSRMUrl());
                        try
                        {
                            Body.Add("serviceName", InterfaceName);//接口名称
                            Body.Add("serviceCode", InterfaceCode);//接口编码
                            Body.Add("type", "0");// 

                            IDictionary<string, object> data = new Dictionary<string, object>();
                            data.Add("poType", "standardOrder"); //采购单类型   standardOrder-标准订单  plannedOrder - 计划订单 
                            data.Add("purcharOrderType", head.DocumentType.Name);//单据名称
                            data.Add("poNum", head.DocNo);//单号
                            data.Add("department", head.Org.Code);//部门
                            data.Add("purchaseDate", head.BusinessDate.ToString("yyyy-MM-dd HH:mm:00")); //订单日期  
                            data.Add("supplier", !string.IsNullOrWhiteSpace(head.Supplier.Supplier.DescFlexField.PrivateDescSeg11) ? head.Supplier.Supplier.DescFlexField.PrivateDescSeg11 : head.Supplier.Supplier.Code); //供应商编码  SRM主编码
                            data.Add("currency", head.TC.Code); //币种  
                            data.Add("exchangeRate", FunSV.uDouble(head.TCToACExchRate)); //汇率  
                            data.Add("priceDetail", ""); //价格说明  
                            data.Add("remark", head.POMemos.Count > 0 ? head.POMemos[0].Description : ""); //备注  
                            data.Add("plant", "01"); //工厂 
                            data.Add("buyer", head.PurOper != null ? head.PurOper.Code : ""); //采购员编码  
                            data.Add("buyerName", head.PurOper != null ? head.PurOper.Name : ""); //采购员名称  
                            data.Add("deliveryTerm", ""); //运输方式  
                            data.Add("taxType", "1"); //税种   
                            data.Add("amount", FunSV.uDouble(head.TotalMnyTC)); //采购金额  
                            data.Add("tax", FunSV.uDouble(head.TotalTaxMnyTC)); //税额  
                            data.Add("deliveryAddress", Tools.GetDefineValueName("Z0025", head.DescFlexField.PrivateDescSeg2)); //送货地址
                            data.Add("billDate", head.BusinessDate.ToString("yyyy-MM-dd HH:mm:00")); //单据日期  
                            data.Add("taxRate", FunSV.uDoubleF4(TaxRate)); //增值税率 
                            data.Add("payConditionId", head.POLines[0].ConfirmTerm != null ? head.POLines[0].ConfirmTerm.Code : ""); //付款条件编号  
                            data.Add("projectNo", head.POLines[0].DescFlexSegments.PubDescSeg13); //项目编码  
                            data.Add("erpSupplier", head.Supplier.Supplier.Code); //erp供应商编码  
                            data.Add("erpSupplierName", head.Supplier.Supplier.Name); //erp供应商名称  
                            data.Add("closed", head.Status.Value > 2 ? "Y" : "N"); //单据状态 Y/N 

                            Supplier supplier = Supplier.FindByCode(head.Org, !string.IsNullOrWhiteSpace(head.Supplier.Supplier.DescFlexField.PrivateDescSeg11) ? head.Supplier.Supplier.DescFlexField.PrivateDescSeg11 : head.Supplier.Supplier.Code);
                            if (supplier != null && !string.IsNullOrWhiteSpace(supplier.DescFlexField.PrivateDescSeg5))
                            {
                                data.Add("eMail", FunSV.uStr(supplier.DescFlexField.PrivateDescSeg5)); //邮箱
                            }
                            else
                            {
                                data.Add("eMail", FunSV.uStr(head.Supplier.Supplier.DescFlexField.PrivateDescSeg5)); //邮箱
                            }


                            data.Add("createTime", head.CreatedOn.ToString("yyyy-MM-dd HH:mm:00")); //创建时间  
                            data.Add("modifyTime", head.ModifiedOn.ToString("yyyy-MM-dd HH:mm:00")); //修改时间  
                            data.Add("modifer", head.ApprovedBy); //修改人  
                            data.Add("creator", head.CreatedBy); //创建人  
                                                                 //data.Add("action", "A"); //操作动作，A新增 D删除 U更新  
                            data.Add("action", head.Status.Value > 1 ? "A" : "revoke"); //撤审时，状态为revoke；审核时，状态为A   

                            List<IDictionary<string, object>> LinesList = new List<IDictionary<string, object>>();
                            foreach (POLine line in head.POLines)
                            {
                                decimal TotalRecievedQtyTU = 0;
                                foreach (POShipLine shipline in line.POShiplines)
                                {
                                    TotalRecievedQtyTU += shipline.TotalRecievedQtyTU;
                                }
                                IDictionary<string, object> Lines = new Dictionary<string, object>();
                                Lines.Add("poNum", head.DocNo); //单号 
                                Lines.Add("seqNo", FunSV.uStr(line.DocLineNo)); //行号 
                                Lines.Add("itemNo", FunSV.uStr(line.ItemInfo.ItemCode)); //品号 
                                Lines.Add("itemName", FunSV.uStr(line.ItemInfo.ItemName)); //品名   
                                Lines.Add("spec", FunSV.uStr(line.ItemInfo.ItemID.SPECS)); //规格  
                                Lines.Add("warehouse", line.POShiplines[0].Wh != null ? line.POShiplines[0].Wh.Code + "-" + line.POShiplines[0].Wh.Name : ""); //仓库   
                                Lines.Add("purchaseQty", FunSV.uDouble(line.SupplierConfirmQtyTU)); //采购数量   
                                Lines.Add("unit", FunSV.uStr(line.TradeUOM.Name)); //单位    
                                Lines.Add("unitPrice", FunSV.uDouble(line.FinallyPriceTC)); //单价   
                                Lines.Add("amount", FunSV.uDouble(line.TotalMnyTC)); //金额   
                                Lines.Add("planDeliveryDate", line.POShiplines[0].DeliveryDate.ToLongDateString()); //送货日期   
                                Lines.Add("deliveriedQty", FunSV.uDouble(TotalRecievedQtyTU)); //已交数量
                                Lines.Add("priceQty", FunSV.uDouble(line.SupplierConfirmQtyPU)); //计价数量 
                                Lines.Add("priceUnit", FunSV.uStr(line.PriceUOM.Name)); //计价单位 
                                Lines.Add("closed", line.Status.Value > 2 ? "Y" : "N"); //单据状态 Y/N
                                Lines.Add("projectNo", line.DescFlexSegments.PubDescSeg13); //项目编码
                                Lines.Add("taxRate", FunSV.uDoubleF4(TaxRate)); //税率
                                Lines.Add("manufacturer", line.Mfc != null ? line.Mfc.Code : ""); //制造商
                                Lines.Add("mFShortName", line.Mfc != null ? line.Mfc.ShortName : ""); //制造商简称
                                Lines.Add("approvedModel", line.DescFlexSegments.PrivateDescSeg6); //认可型号
                                Lines.Add("preTaxAmount", FunSV.uDouble(line.NetMnyTC)); //税前金额
                                Lines.Add("tax", FunSV.uDouble(line.TotalTaxTC)); //税额

                                Lines.Add("largressQty", line.IsPresent ? FunSV.uDouble(line.SupplierConfirmQtyTU) : "0"); //赠备品数量
                                Lines.Add("deliveriedLargressQty", line.IsPresent ? FunSV.uDouble(TotalRecievedQtyTU) : "0"); //赠备品已交数量
                                Lines.Add("createTime", line.CreatedOn.ToString("yyyy-MM-dd HH:mm:00")); //创建时间
                                Lines.Add("modifyTime", line.ModifiedOn.ToString("yyyy-MM-dd HH:mm:00")); //修改时间
                                Lines.Add("creator", head.ApprovedBy); //创建人
                                Lines.Add("modifier", line.ModifiedBy); //修改人

                                if (Tools.GetDocType("Z0032", head.DocumentType.Code))
                                {
                                    Lines.Add("remark", line.DescFlexSegments.PrivateDescSeg4); //备注 
                                }
                                else
                                {
                                    //采购订单同步给SRM 行备注字段remark；
                                    //不在Z0032值集的采购单类型需要把行私有字段2需求说明字段和行私有字段4供应商备注字段合并在一起传给remark字段

                                    if (!string.IsNullOrWhiteSpace(line.DescFlexSegments.PrivateDescSeg2) && !string.IsNullOrWhiteSpace(line.DescFlexSegments.PrivateDescSeg4))
                                    {
                                        Lines.Add("remark", line.DescFlexSegments.PrivateDescSeg2 + "-" + line.DescFlexSegments.PrivateDescSeg4); //备注 
                                    }
                                    else
                                    {
                                        Lines.Add("remark", line.DescFlexSegments.PrivateDescSeg2 + line.DescFlexSegments.PrivateDescSeg4); //备注 
                                    }
                                }
                                LinesList.Add(Lines);
                            }

                            data.Add("lines", LinesList);

                            //List<IDictionary<string, object>> dataList = new List<IDictionary<string, object>>();
                            //dataList.Add(data);
                            Body.Add("data", data);


                            //发起请求
                            Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                            Tools.WriteLogs(timeB, "推送日志", FullName, Url, JsonConvert.SerializeObject(Body), "", Result);
                            //转换返回参数
                            APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                            if (FunSV.uBool(msg.success))
                            {
                                result.Data = Result;
                                result.Msg = FunSV.uStr(msg.data);
                                result.Status = "1";
                            }
                            else if (!string.IsNullOrWhiteSpace(FunSV.uStr(msg.data)))
                            {
                                //响应失败消息
                                throw new Exception(FunSV.uStr(msg.data));
                            }
                            else
                            {
                                //响应消息
                                throw new Exception(Result);
                            }
                        }
                        catch (Exception ex)
                        {
                            Tools.WriteLogs(timeB, "推送日志", FullName, Url, JsonConvert.SerializeObject(Body), ex.StackTrace, Result);
                            result.Data = Result;
                            result.Msg = ex.Message;
                            result.Status = "0";
                        }
                    }
                    #endregion
                }
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="head"></param>
        /// <returns></returns>
        public static UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData SubmitSRMRcv(Receivement head)
        {
            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData(); result.Status = "";
            result.Data = "";
            result.Msg = "";
            result.Status = "0";
            result.DocNo = head.DocNo;
            result.ID = head.ID.ToString();
            string Result = string.Empty;

            DateTime timeB = DateTime.Now;
            if (!head.IsInitEvaluation && Tools.GetDocType("Z0035", head.RcvDocType.Code))
            {
                decimal TaxRate = head.TaxRate;
                if (head.TaxSchedule != null && head.TaxSchedule.TaxScheduleTaxs.Count > 0)
                {
                    TaxRate = head.TaxSchedule.TaxScheduleTaxs[0].Tax.TaxRate;
                }
                bool Approved = false;
                foreach (RcvLine line in head.RcvLines)
                {
                    if (line.Status.Value > 3 || (!string.IsNullOrWhiteSpace(line.CancelAuditMan) && line.Status.Value <= 3))
                    {
                        Approved = true;
                    }
                }
                //采购收货单 
                if (Approved && head.ReceivementType == UFIDA.U9.CBO.SCM.Enums.ReceivementTypeEnum.RCV)
                {
                    #region 收货单ToSRM
                    Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "Receivement");
                    if (DV.Effective.IsEffective)
                    {
                        string FullName = "收货单ToSRM";

                        string InterfaceCode = "ReceiptRecord";
                        string InterfaceName = "SRM进货单";
                        IDictionary<string, object> Body = new Dictionary<string, object>();
                        string Url = Tools.ReplaceUrl(DV.Description);
                        try
                        {
                            Body.Add("serviceName", InterfaceName);//接口名称
                            Body.Add("serviceCode", InterfaceCode);//接口编码
                            Body.Add("type", "0");// 密

                            IDictionary<string, object> data = new Dictionary<string, object>();
                            data.Add("receiptRecordId", head.DocNo);//进货单号
                            data.Add("orgId", head.Org.Code);//组织ID
                            data.Add("vendorId", !string.IsNullOrWhiteSpace(head.Supplier.Supplier.DescFlexField.PrivateDescSeg11) ? head.Supplier.Supplier.DescFlexField.PrivateDescSeg11 : head.Supplier.Supplier.Code); //供应商编码  SRM主编码
                            //data.Add("vendorId", head.Supplier.Code);//供应商编码
                            data.Add("vendorName", head.Supplier.Name);//供应商名称
                            data.Add("noteDate", head.BusinessDate.ToString("yyyy-MM-dd HH:mm:00")); //单据日期   
                            data.Add("deliveryRecordId", head.DeliverBillNo); //送货单号
                            data.Add("currency", head.TC.Code); //币种
                            data.Add("taxType", "1"); //税种   
                            //data.Add("taxRate", FunSV.uDoubleF4(TaxRate)); //增值税率 
                            data.Add("taxRate", head.TaxSchedule != null ? head.TaxSchedule.Code : ""); //增值税率 
                            data.Add("exchangeRate", FunSV.uDouble(head.TCToACExRate)); //汇率  
                            data.Add("factory", "01"); //工厂 
                            data.Add("payConditionId", head.RcvLines[0].ConfirmTerm != null ? head.RcvLines[0].ConfirmTerm.Code : ""); //付款条件编号  
                            data.Add("invoiceType", "S"); //发票种类 
                            data.Add("createTime", head.ModifiedOn.ToString("yyyy-MM-dd HH:mm:00")); //创建时间  
                            data.Add("modifyTime", head.ModifiedOn.ToString("yyyy-MM-dd HH:mm:00")); //修改时间  
                            data.Add("modifier", head.ModifiedBy); //修改人     
                            data.Add("creator", head.CreatedBy); //创建人   
                            string action = "A";//操作动作，A新增 D删除 U更新 
                            List<IDictionary<string, object>> LinesList = new List<IDictionary<string, object>>();
                            foreach (RcvLine line in head.RcvLines)
                            {
                                if (line.Status.Value > 3 || (!string.IsNullOrWhiteSpace(line.CancelAuditMan) && (line.Status.Value < 3)))
                                {
                                    if ((!string.IsNullOrWhiteSpace(line.CancelAuditMan) && (line.Status.Value < 3)))
                                    {
                                        action = "revoke";//操作动作，A新增 D删除 U更新
                                    }
                                    IDictionary<string, object> Lines = new Dictionary<string, object>();
                                    Lines.Add("receiptRecordId", head.DocNo); //退货单号 
                                    Lines.Add("receiptRecordlineNo", FunSV.uStr(line.DocLineNo)); //行号 
                                    POLine poL = POLine.Finder.FindByID(line.SrcDoc.SrcDocLine.EntityID);
                                    Lines.Add("purchaseOrderId", poL != null ? poL.PurchaseOrder.DocNo : ""); //采购单号 
                                    Lines.Add("purchaseOrderLineNo", poL != null ? FunSV.uStr(poL.DocLineNo) : ""); //采购单行号  
                                    Lines.Add("materialId", FunSV.uStr(line.ItemInfo.ItemCode)); //品号 
                                    Lines.Add("materialName", FunSV.uStr(line.ItemInfo.ItemName)); //品名   
                                    Lines.Add("modelSpecification", FunSV.uStr(line.ItemInfo.ItemID.SPECS)); //规格描述  
                                    Lines.Add("deliveryCount", FunSV.uDouble(line.ArriveQtyTU)); //进货数量   
                                    Lines.Add("receiptCount", FunSV.uDouble(line.EyeballingQtyTU)); //验收数量   
                                    Lines.Add("receiptDate", line.ConfirmDate != null ? line.ConfirmDate.ToLongDateString() : line.CreatedOn.ToLongDateString()); //验收日期   
                                    Lines.Add("rejectedCount", FunSV.uDouble(line.RtnFillQtyTU)); //验退数量    
                                    Lines.Add("unit", FunSV.uStr(line.TradeUOM.Name)); //单位    
                                    Lines.Add("unitPrice", FunSV.uDouble(line.FinallyPriceTC)); //原币单位单价 
                                    Lines.Add("batchNumber", !string.IsNullOrWhiteSpace(line.DescFlexSegments.PrivateDescSeg5) ? FunSV.uStr(line.DescFlexSegments.PrivateDescSeg5) : FunSV.uStr(line.InvLotCode)); //批次号  
                                    Lines.Add("programeNo", line.DescFlexSegments.PubDescSeg13); //项目编码  
                                    Lines.Add("payAmount", FunSV.uDouble(line.RcvQtyPU)); //计价数量     
                                    Lines.Add("payUnit", FunSV.uStr(line.PriceUOM.Name)); //计价单位    
                                    Lines.Add("costWithoutTax", FunSV.uDouble(line.TotalNetMnyTC)); //原币税前金额     
                                    Lines.Add("costOfTax", FunSV.uDouble(line.TotalTaxTC)); //原币税额  
                                    Lines.Add("desDepot", line.Wh != null ? FunSV.uStr(line.Wh.Code + "-" + line.Wh.Name) : ""); //仓库编码    
                                    Lines.Add("remark", FunSV.uStr(line.Memo)); //备注 
                                    Lines.Add("isBilling", ""); //开票码  
                                    Lines.Add("createTime", line.ModifiedOn.ToString("yyyy-MM-dd HH:mm:00")); //创建时间
                                    Lines.Add("modifyTime", line.ModifiedOn.ToString("yyyy-MM-dd HH:mm:00")); //修改时间
                                    Lines.Add("creator", line.CreatedBy); //创建人
                                    Lines.Add("modifier", line.ModifiedBy); //修改人   

                                    LinesList.Add(Lines);
                                }
                            }

                            data.Add("action", action); //操作动作，A新增 D删除 U更新 撤审时，状态为revoke；审核时，状态为A
                            data.Add("lines", LinesList);

                            //List<IDictionary<string, object>> dataList = new List<IDictionary<string, object>>();
                            //dataList.Add(data);
                            Body.Add("data", data);


                            //发起请求
                            Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                            Tools.WriteLogs(timeB, "推送日志", FullName, Url, JsonConvert.SerializeObject(Body), "", Result);
                            //转换返回参数
                            APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                            if (FunSV.uBool(msg.success))
                            {
                                result.Data = Result;
                                result.Msg = FunSV.uStr(msg.data);
                                result.Status = "1";
                            }
                            else if (!string.IsNullOrWhiteSpace(FunSV.uStr(msg.data)))
                            {
                                //响应失败消息
                                throw new Exception(FunSV.uStr(msg.data));
                            }
                            else
                            {
                                //响应消息
                                throw new Exception(Result);
                            }
                        }
                        catch (Exception ex)
                        {
                            Tools.WriteLogs(timeB, "推送日志", FullName, Url, JsonConvert.SerializeObject(Body), ex.StackTrace, Result);
                            result.Data = Result;
                            result.Msg = ex.Message;
                            result.Status = "0";
                        }
                    }
                    #endregion 收货单ToSRM
                }

                //采购退货单
                if (head.ReceivementType == UFIDA.U9.CBO.SCM.Enums.ReceivementTypeEnum.PurReturn)
                {
                    if (head.Status.Value > 3 || (!string.IsNullOrWhiteSpace(head.UnApprovedBy) && (head.Status.Value < 3)))
                    {
                        #region 退货单ToSRM
                        Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "PurReturn");
                        if (DV.Effective.IsEffective)
                        {
                            string FullName = "退货单ToSRM";

                            string InterfaceCode = "RejectedRecord";
                            string InterfaceName = "SRM 退货单";
                            IDictionary<string, object> Body = new Dictionary<string, object>();
                            //拼接请求Ur 10.1.13.240:9997
                            string Url = Tools.ReplaceUrl(DV.Description);
                            try
                            {
                                Body.Add("serviceName", InterfaceName);//接口名称
                                Body.Add("serviceCode", InterfaceCode);//接口编码
                                Body.Add("type", "0");// 

                                IDictionary<string, object> data = new Dictionary<string, object>();
                                data.Add("rejectedRecordId", head.DocNo);//退货单号
                                data.Add("orgId", head.Org.Code);//组织ID
                                data.Add("vendorId", !string.IsNullOrWhiteSpace(head.Supplier.Supplier.DescFlexField.PrivateDescSeg11) ? head.Supplier.Supplier.DescFlexField.PrivateDescSeg11 : head.Supplier.Supplier.Code); //供应商编码  SRM主编码
                                //data.Add("vendorId", head.Supplier.Code);//供应商编码
                                data.Add("vendorName", head.Supplier.Name);//供应商名称
                                data.Add("rejectedDate", head.ApprovedOn.ToString("yyyy-MM-dd HH:mm:00")); //单据日期   
                                data.Add("deliveryRecordId", head.DeliverBillNo); //送货单号
                                data.Add("currency", head.TC.Code); //币种
                                data.Add("taxType", "1"); //税种   
                                //data.Add("taxRate", FunSV.uDoubleF4(TaxRate)); //增值税率 
                                data.Add("taxRate", head.TaxSchedule != null ? head.TaxSchedule.Code : ""); //增值税率 
                                data.Add("exchangeRate", FunSV.uDouble(head.TCToACExRate)); //汇率  
                                data.Add("factory", "01"); //工厂 
                                data.Add("payConditionId", head.RcvLines[0].ConfirmTerm != null ? head.RcvLines[0].ConfirmTerm.Code : ""); //付款条件编号  
                                data.Add("invoiceType", "S"); //发票种类 
                                data.Add("createTime", head.CreatedOn.ToString("yyyy-MM-dd HH:mm:00")); //创建时间  
                                data.Add("modifyTime", head.ModifiedOn.ToString("yyyy-MM-dd HH:mm:00")); //修改时间  
                                data.Add("modifier", head.ModifiedBy); //修改人     
                                data.Add("creator", head.CreatedBy); //创建人   
                                data.Add("action", head.Status.Value > 3 ? "A" : "revoke"); //撤审时，状态为revoke；审核时，状态为A   


                                List<IDictionary<string, object>> LinesList = new List<IDictionary<string, object>>();
                                foreach (RcvLine line in head.RcvLines)
                                {
                                    IDictionary<string, object> Lines = new Dictionary<string, object>();
                                    Lines.Add("rejectedRecordId", head.DocNo); //退货单号 
                                    Lines.Add("rejectedRecordLineNo", FunSV.uStr(line.DocLineNo)); //行号 

                                    RcvLine rcvL = RcvLine.Finder.FindByID(line.SrcDoc.SrcDocLine.EntityID);
                                    POLine poL = null;
                                    if (rcvL != null)
                                    {
                                        poL = POLine.Finder.FindByID(rcvL.SrcDoc.SrcDocLine.EntityID);
                                    }
                                    Lines.Add("purchaseOrderId", poL != null ? poL.PurchaseOrder.DocNo : ""); //采购单号 
                                    Lines.Add("purchaseOrderLineNo", poL != null ? FunSV.uStr(poL.DocLineNo) : ""); //采购单行号  
                                    Lines.Add("materialId", FunSV.uStr(line.ItemInfo.ItemCode)); //品号 
                                    Lines.Add("materialName", FunSV.uStr(line.ItemInfo.ItemName)); //品名   
                                    Lines.Add("modelSpecification", FunSV.uStr(line.ItemInfo.ItemID.SPECS)); //规格描述  
                                    Lines.Add("rejectedType", "1"); //退货类型   1.退货 2.折让 
                                    Lines.Add("rejectedAmount", FunSV.uDouble(line.RejectQtyTU)); //退货数量
                                    Lines.Add("rejectedDepot", line.Wh != null ? FunSV.uStr(line.Wh.Code + "-" + line.Wh.Name) : ""); //退货仓库编码 
                                    //Lines.Add("batchNumber", FunSV.uStr(line.InvLotCode)); //批号
                                    Lines.Add("batchNumber", !string.IsNullOrWhiteSpace(line.DescFlexSegments.PrivateDescSeg5) ? FunSV.uStr(line.DescFlexSegments.PrivateDescSeg5) : FunSV.uStr(line.InvLotCode)); //批次号     
                                    Lines.Add("receiptRecordId", rcvL != null ? rcvL.Receivement.DocNo : ""); //原进货单号 
                                    Lines.Add("receiptRecordLineNo", rcvL != null ? FunSV.uStr(rcvL.DocLineNo) : ""); //原进货序号  
                                    Lines.Add("unit", FunSV.uStr(line.TradeUOM.Name)); //单位   
                                    Lines.Add("unitPrice", FunSV.uDouble(line.FinallyPriceTC)); //原币单位单价
                                    Lines.Add("payAmount", FunSV.uDouble(line.RejectQtyPU)); //退货数量     
                                    Lines.Add("payUnit", FunSV.uStr(line.PriceUOM.Name)); //计价单位   
                                    Lines.Add("costWithoutTax", FunSV.uDouble(line.RejectNetMnyTC)); //原币税前金额     
                                    Lines.Add("costOfTax", FunSV.uDouble(line.RejectTaxMnyTC)); //原币税额  
                                    Lines.Add("isBilling", ""); //开票码  
                                    Lines.Add("createTime", line.CreatedOn.ToString("yyyy-MM-dd HH:mm:00")); //创建时间
                                    Lines.Add("modifyTime", line.ModifiedOn.ToString("yyyy-MM-dd HH:mm:00")); //修改时间
                                    Lines.Add("creator", line.CreatedBy); //创建人
                                    Lines.Add("modifier", line.ModifiedBy); //修改人 

                                    LinesList.Add(Lines);
                                }

                                data.Add("lines", LinesList);


                                Body.Add("data", data);

                                //发起请求
                                Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                                Tools.WriteLogs(timeB, "推送日志", FullName, Url, JsonConvert.SerializeObject(Body), "", Result);

                                //转换返回参数
                                APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);

                                if (FunSV.uBool(msg.success))
                                {
                                    result.Data = Result;
                                    result.Msg = FunSV.uStr(msg.data);
                                    result.Status = "1";
                                }
                                else if (!string.IsNullOrWhiteSpace(FunSV.uStr(msg.data)))
                                {
                                    //响应失败消息
                                    throw new Exception(FunSV.uStr(msg.data));
                                }
                                else
                                {
                                    //响应消息
                                    throw new Exception(Result);
                                }
                            }
                            catch (Exception ex)
                            {
                                Tools.WriteLogs(timeB, "推送日志", FullName, Url, JsonConvert.SerializeObject(Body), ex.StackTrace, Result);
                                result.Data = Result;
                                result.Msg = ex.Message;
                                result.Status = "0";
                            }
                        }
                        #endregion 退货单ToSRM
                    }
                }
            }
            return result;
        }

        #endregion 提交SRM
    }
}
