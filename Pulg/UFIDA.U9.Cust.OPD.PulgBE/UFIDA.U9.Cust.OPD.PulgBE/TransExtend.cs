using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.CBO.Pub.Controller;
using UFIDA.U9.Complete.RCVRpt;
using UFIDA.U9.InvDoc.Enums;
using UFIDA.U9.InvDoc.TransferForm;
using UFIDA.U9.ISV.TransferFormISV.Proxy;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;
using UFSoft.UBF.PL;
using UFSoft.UBF.Util.DataAccess;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    /// <summary>
    ///  库存异动明细 TransInsertedExtend
    /// </summary>
    public class TransInsertedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.InvTrans.Trans.Trans head = key.GetEntity() as UFIDA.U9.InvTrans.Trans.Trans;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                if(head.Doc.EntityType.Equals("UFIDA.U9.Complete.RCVRpt.RcvRptDoc"))
                {
                    UFIDA.U9.Complete.RCVRpt.RcvRptDoc RcvRpt = UFIDA.U9.Complete.RCVRpt.RcvRptDoc.Finder.FindByID(head.Doc.EntityID);
                    if (RcvRpt!=null)
                    {
                        #region 自动生成形态转换单
                        //节能销售订单对应的成品入库之后自动生成形态转换单 
                        //组织范围：欧佩德组织（10）
                        if (RcvRpt.Org.Code.Equals("10") && string.IsNullOrWhiteSpace(RcvRpt.DescFlexField.PrivateDescSeg1))
                        {
                            object TFDocNo = "";
                            string TFsql = string.Format(@"SELECT A.DescFlexField_PrivateDescSeg1 as TFDocNo FROM Complete_RcvRptDoc AS A Where A.ID={0}", RcvRpt.ID);
                            DataAccessor.RunSQL(DataAccessor.GetConn(), TFsql, null, out TFDocNo);
                            if (string.IsNullOrWhiteSpace(Tools.uStr(TFDocNo)))
                            {
                                //在总成成品入库单（料号101、102、103、104、105、106开头的料号）审核后根据来源生产订单号对应的需求分类取
                                //  对应销售订单的的节能期数（销售订单行私有字段1）、客户，生成到对应客户的形态转换单（单据类型：TransForm005）
                                // （将入库数量转换成节能期数* 入库数量，存储地点将成品仓转换成对应客户的客户仓）  
                                //成品入库单单头记录生成形态转换单的单号，私有字段1
                                #region 创建料品形态转换单头

                                List<UFIDA.U9.ISV.TransferFormISV.IC_TransferFormDTOData> dtoList = new List<UFIDA.U9.ISV.TransferFormISV.IC_TransferFormDTOData>();

                                UFIDA.U9.ISV.TransferFormISV.IC_TransferFormDTOData dto = new UFIDA.U9.ISV.TransferFormISV.IC_TransferFormDTOData();
                                //单据类型 

                                TransferFormDocType docType = TransferFormDocType.Finder.Find("Org = @Org and Code = @Code", new OqlParam(head.Org.ID), new OqlParam("TransForm005"));
                                if (docType == null)
                                {
                                    throw new Exception("编号:" + head.Org.Code + "组织找不到编号:TransForm005的料品形态转换单单据类型!");
                                }
                                dto.TransferFormTransType = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                                dto.TransferFormTransType.ID = docType.ID;
                                dto.TransferFormTransType.Code = docType.Code;

                                //单号
                                //dto.DocNo = FunSV.uStr(bpObj.DocNo);
                                //单据日期
                                dto.BussinessDate = DateTime.Now;
                                //组织编码
                                dto.Org = new UFIDA.U9.CBO.Pub.Controller.CommonArchiveDataDTOData();
                                dto.Org.ID = head.Org.ID;
                                dto.Org.Code = head.Org.Code;
                                dto.OperationType = 0;
                                //备注
                                dto.Memo = head.DocNo;
                                dto.DescFlexSegments = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                                dto.DescFlexSegments.PrivateDescSeg1 = head.DocNo;
                                #endregion 创建料品形态转换单头

                                #region 创建料品形态转换单行

                                List<ISV.TransferFormISV.IC_TransferFormLDTOData> TransferFormLine = new List<ISV.TransferFormISV.IC_TransferFormLDTOData>();

                                foreach (RcvRptDocLine line in RcvRpt.RcvRptDocLines)
                                {
                                    if (Tools.getValueSetDef(line.Item.Code, "JNL"))
                                    {
                                        if (line.MO.DemandCode != null && line.MO.DemandCode.Value > 0)
                                        {
                                            SM.SO.SOShipline soShipL = SM.SO.SOShipline.Finder.Find("DemandType=@DemandType and SOLine.SO.DocumentType.Code='SO02'", new OqlParam(line.MO.DemandCode.Value));
                                            if (soShipL != null && Tools.uInt(soShipL.SOLine.DescFlexField.PrivateDescSeg1) > 0)
                                            { 
                                                #region 单行 
                                                ISV.TransferFormISV.IC_TransferFormLDTOData dtoDataL = new ISV.TransferFormISV.IC_TransferFormLDTOData();
                                                List<ISV.TransferFormISV.IC_TransferFormSLDTOData> TransferFormSubLine = new List<ISV.TransferFormISV.IC_TransferFormSLDTOData>();

                                                //客户编码
                                                dtoDataL.CustomerInfo = new CBO.SCM.Customer.CustomerMISCInfoData();
                                                dtoDataL.CustomerInfo.Customer = soShipL.SOLine.SO.OrderBy.Customer.ID;
                                                dtoDataL.CustomerInfo.Code = soShipL.SOLine.SO.OrderBy.Customer.Code;

                                                //行号
                                                dtoDataL.DocLineNo = line.LineNum.ToString();

                                                //转换类别	转换后	1 ,转换前 0 
                                                dtoDataL.TransferType = 0;

                                                //料品信息  
                                                CBO.SCM.Item.ItemInfoData itemInfo = new CBO.SCM.Item.ItemInfoData();
                                                itemInfo.ItemID = line.Item.ID;
                                                itemInfo.ItemCode = line.Item.Code;
                                                itemInfo.ItemName = line.Item.Name;
                                                itemInfo.ItemVersion = line.Item.Version;
                                                itemInfo.ItemGrade = -1;  //等级
                                                itemInfo.ItemPotency = -1;  //成分
                                                dtoDataL.ItemInfo = itemInfo;
                                                //成本联动
                                                dtoDataL.IsCostDependent = true;
                                                //影响成本
                                                dtoDataL.IsZeroCost = true;
                                                //库存数量
                                                dtoDataL.StoreUOMQty = line.RcvQtyByWhUOM;
                                                //单价
                                                //dtoDataL.CostPrice = line.Price;
                                                //存储地点
                                                dtoDataL.Wh = new CommonArchiveDataDTOData();
                                                dtoDataL.Wh.ID = line.Wh.ID;
                                                dtoDataL.Wh.Code = line.Wh.Code;
                                                dtoDataL.StoreType = line.Wh.StorageType.Value;
                                                //备注
                                                dtoDataL.Memo = CBO.Enums.DemandCodeEnum.EnumRes.GetResource(line.MO.DemandCode.Name);

                                                #endregion 单行

                                                #region 子行
                                                ISV.TransferFormISV.IC_TransferFormSLDTOData SubLine = new ISV.TransferFormISV.IC_TransferFormSLDTOData();
                                                //子行号
                                                SubLine.DocSubLineNo = "10";

                                                //转换类别	转换后	1 ,转换前 0 
                                                SubLine.TransferType = 1;

                                                //料品信息  
                                                SubLine.ItemInfo = new CBO.SCM.Item.ItemInfoData();
                                                SubLine.ItemInfo.ItemID = line.Item.ID;
                                                SubLine.ItemInfo.ItemCode = line.Item.Code;
                                                SubLine.ItemInfo.ItemName = line.Item.Name;
                                                SubLine.ItemInfo.ItemVersion = line.Item.Version;
                                                //成本联动
                                                //SubLine.IsZeroCost = true; 
                                                //库存数量
                                                SubLine.StoreUOMQty = line.RcvQtyByWhUOM * Tools.uInt(soShipL.SOLine.DescFlexField.PrivateDescSeg1);
                                                //单价
                                                //SubLine.CostPrice = line.Price; 
                                                //存储地点
                                                UFIDA.U9.CBO.SCM.Warehouse.Warehouse wh2 = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.FindByCode(head.Org, soShipL.SOLine.SO.OrderBy.Code);
                                                if (wh2 == null)
                                                {
                                                    throw new Exception("编号:" + head.Org.Code + "组织找不到编码为：" + soShipL.SOLine.SO.OrderBy.Code + "的存储地点");
                                                }
                                                else
                                                {
                                                    SubLine.StoreType = wh2.StorageType.Value;
                                                    SubLine.Wh = new CommonArchiveDataDTOData();
                                                    SubLine.Wh.ID = wh2.ID;
                                                    SubLine.Wh.Code = wh2.Code;
                                                    SubLine.StoreType = wh2.StorageType.Value;
                                                }
                                                //备注
                                                SubLine.Memo = "";
                                                TransferFormSubLine.Add(SubLine);
                                                dtoDataL.TransferFormSubLine = TransferFormSubLine;
                                                TransferFormLine.Add(dtoDataL);
                                                #endregion 子行
                                            }
                                        }
                                    }
                                }
                                dto.TransferFormLine = TransferFormLine;
                                dtoList.Add(dto);
                                #endregion 创建料品形态转换单行

                                #region 调用创建料品形态转换单的服务
                                if (dtoList != null && TransferFormLine != null && TransferFormLine.Count > 0)
                                {
                                    UFIDA.U9.ISV.TransferFormISV.Proxy.CommonCreateTransferFormSRVProxy proxy = new UFIDA.U9.ISV.TransferFormISV.Proxy.CommonCreateTransferFormSRVProxy();
                                    proxy.TransferFormDTOList = dtoList;
                                    proxy.TargetOrgCode = head.Org.Code;
                                    proxy.TargetOrgName = head.Org.Name;
                                    List<CommonArchiveDataDTOData> retDataC = proxy.Do(head.Org.ID);

                                    if (retDataC != null && retDataC.Count > 0)
                                    {
                                        CommonArchiveDataDTOData T = retDataC[0];
                                        TransferForm doc = TransferForm.Finder.FindByID(Tools.uLong(T.ID));
                                        if (doc == null)
                                        {
                                            throw new Exception("单号" + T.Code + "生成失败，无法捕捉异常信息,请重试");
                                        }
                                        try
                                        {
                                            #region 料品形态转换单审核
                                            #region 审核

                                            if (doc.Status == INVDocStatus.Open)
                                            {
                                                using (ISession session = Session.Open())
                                                {
                                                    foreach (TransferFormL tFLs in doc.TransferFormLs)
                                                    {
                                                        tFLs.IsCostDependent = true;
                                                        foreach (TransferFormSL tFSLs in tFLs.TransferFormSLs)
                                                        {
                                                            tFSLs.IsCostDependent = true;
                                                            session.InList(tFSLs);
                                                        }
                                                        session.InList(tFLs);
                                                    }
                                                    session.Commit();
                                                    doc.CurrAction = UFIDA.U9.InvDoc.TransferForm.ActivityEnum.UIUpdate;
                                                    doc.Status = INVDocStatus.Approving;
                                                    session.Commit();
                                                    doc.Status = INVDocStatus.Approved;
                                                    doc.ApprovedBy = UFIDA.U9.Base.Context.LoginUser;
                                                    doc.ApprovedOn = DateTime.Now;
                                                    doc.CancelApprovedBy = null;
                                                    session.Commit();
                                                }
                                            }
                                            #endregion
                                            DataSet ds1 = new DataSet();
                                            string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg1='{0}' FROM Complete_RcvRptDoc AS A Where A.ID={1}", doc.DocNo, RcvRpt.ID);

                                            Tools.SetLog("调用SQL: " + sql, head.GetType().FullName);
                                            DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                            #endregion 料品形态转换单审核 
                                        }
                                        catch (Exception ex)
                                        {
                                            #region 删除料品形态转换单
                                            List<CommonArchiveDataDTOData> QueryDTOList = new List<CommonArchiveDataDTOData>();
                                            CommonArchiveDataDTOData QueDTo = new CommonArchiveDataDTOData();
                                            QueDTo.ID = doc.ID;
                                            QueDTo.Code = doc.DocNo;
                                            QueryDTOList.Add(QueDTo);
                                            CommonDeleteTransferFormSRVProxy auditProxy = new CommonDeleteTransferFormSRVProxy();
                                            auditProxy.QueryList = QueryDTOList;
                                            auditProxy.Do();

                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();

                                            if (doc != null)
                                                doc = TransferForm.Finder.FindByID(doc.ID);
                                            if (doc != null)
                                            {
                                                throw new Exception("编号:" + doc.Org.Code + "组织 ,单号:" + doc.DocNo + "料品形态转换单删除失败!,请重试");
                                            }
                                            throw new Exception(ex.Message);
                                            #endregion 删除料品形态转换单
                                        }
                                    }
                                }
                                #endregion
                            }
                        }
                        #endregion 自动生成形态转换单  
                    }
                }
            }
        }
    }
}
