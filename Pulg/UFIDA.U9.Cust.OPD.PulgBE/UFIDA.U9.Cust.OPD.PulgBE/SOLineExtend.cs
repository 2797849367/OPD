using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.SM.ForecastOrder;
using UFIDA.U9.SM.SO;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;
using UFSoft.UBF.Util.DataAccess;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    /// <summary>
    /// 销售订单行
    /// </summary>
    public class SOLineUpdatedExtend : IEventSubscriber
    {
        private static String LogModuleNM = "UFIDA.U9.Safor.SCM.RebatePlugBE.BeforeDefaultValue";
        private UFSoft.UBF.Util.Log.ILogger logger = UFSoft.UBF.Util.Log.LoggerManager.GetLogger(LogModuleNM);
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.SM.SO.SOLine head = key.GetEntity() as UFIDA.U9.SM.SO.SOLine;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;
                if (head != null)
                {
                    #region 回写预测订单
                    UFIDA.U9.SM.SO.SO doc = head.SO;
                    string sql1, sql2, createdBy = UFIDA.U9.Base.Context.LoginUser;
                    long orgID = head.Org.ID;
                    string orgCode = head.Org.Code;
                    string docTypeCode = doc.DocumentType.Code;
                    string custCode = doc.OrderBy.Code;
                    long custID = doc.OrderBy.Customer.ID;
                    long itemID = head.ItemInfo.ItemID.ID;
                    string itemCode = head.ItemInfo.ItemCode;
                    int _Way1 = 0;   //1. 审核 -1.弃审


                    bool _Pass1 = true;
                    if (_Pass1)
                    {
                        //0: 草稿  1: 开立  2: 核准中  3: 已核准 
                        if ((head.OriginalData.Status.Value < 3) && (head.Status.Value >= 3))
                        {
                            _Way1 = 1;
                        }
                        else if ((head.Status.Value < 3) && (head.OriginalData.Status.Value >= 3))
                        {
                            _Way1 = -1;
                        }
                    }

                    //0: 草稿  1: 开立  2: 核准中  3: 已核准 
                    if (_Way1 == 1)
                    {
                        #region A. 审核订单自动冲销预测单 
                        if (head.SrcDocType == SOSourceTypeEnum.ForecastOrder)
                        {
                            #region 1.预测订单来源
                            ForecastOrderLine FOLine = ForecastOrderLine.Finder.FindByID(head.SrcDocLine);
                            if (FOLine != null)
                            {
                                #region 1. 增加匹配明细表
                                sql1 = string.Format(@"INSERT INTO [dbo].[Inter_SOWriteOffFO]([CreatedOn],[CreatedBy],[OrgCode],[ItemCode],[CustCode],[FO],[FO_DocNo],[FOLine],[FOLineNo],[Num],[SO],[SO_DocNo],[SOLine],[SOLineNo],[OrderByQty],[WriteOffQty],[Note])
                                    select [CreatedOn] = getdate(),[CreatedBy] = '{0}' ,[OrgCode] = '{1}',[ItemCode] = '{2}',[CustCode] = '{3}',[FO] = {4},[FO_DocNo] = '{5}',[FOLine] = {6},[FOLineNo] = '{7}',[Num] = {8},[SO] = {9},[SO_DocNo] = '{10}',[SOLine] = {11},[SOLineNo] = '{12}',[OrderByQty] = {13},[WriteOffQty] = {14},[Note] = ''",
                                        createdBy,
                                        orgCode,
                                        itemCode,
                                        custCode,
                                        FOLine.ForecastOrder.ID,
                                        FOLine.ForecastOrder.DocNo,
                                        FOLine.ID,
                                        FOLine.DocLineNo,
                                        FOLine.Num,
                                        head.SO.ID,
                                        head.SO.DocNo,
                                        head.ID,
                                        head.DocLineNo,
                                        head.OrderByQtyTU,
                                        head.OrderByQtyTU);

                                DataSet ds2 = new DataSet();
                                DataAccessor.RunSQL(DataAccessor.GetConn(), sql1, null, out ds2);

                                #endregion
                            }

                            #endregion 1.预测订单来源
                        }
                        else
                        {
                            #region 1. 增加匹配明细表
                            DataSet ds2 = new DataSet();
                            sql2 = string.Format(@"select FO=B.ID, B.Customer_Customer,B.BusinessDate,FO_DocNo = B.DocNo,BalanceQty =(A.Num - A.SumPreUsedQtyTU),
                                                    FOLine = A.ID, FOLineNo = A.DocLineNo,A.Num,A.SumUsedQtyTU,A.SumPreUsedQtyTU
                                                    from SM_ForecastOrderLine A left join SM_ForecastOrder B On B.ID = A.ForecastOrder
                                                    Where A.Status = 2 and (A.Num - A.SumPreUsedQtyTU)>0 and A.DescFlexField_PrivateDescSeg2='True'
                                                    and (B.Customer_Customer is NULL OR B.Customer_Customer={0}) and B.Org = {1} and A.ItemInfo_ItemID= {2} 
                                                    Order by B.Customer_Customer DESC,B.BusinessDate ASC", custID, orgID, itemID);


                            decimal OrderByQty = head.OrderByQtyTU; //销售数量
                            decimal qty1, balanceQty;
                            if (OrderByQty > 0)
                            {
                                DataAccessor.RunSQL(DataAccessor.GetConn(), sql2, null, out ds2);
                                if (ds2 != null && ds2.Tables.Count > 0)
                                {
                                    foreach (DataRow row1 in ds2.Tables[0].Rows)
                                    {
                                        balanceQty = decimal.Parse(row1["BalanceQty"].ToString());
                                        qty1 = Math.Min(OrderByQty, balanceQty);

                                        if (qty1 > 0)
                                        {
                                            #region 1. 增加匹配明细表
                                            sql1 = string.Format(@"INSERT INTO [dbo].[Inter_SOWriteOffFO]([CreatedOn],[CreatedBy],[OrgCode],[ItemCode],[CustCode],[FO],[FO_DocNo],[FOLine],[FOLineNo],[Num],[SO],[SO_DocNo],[SOLine],[SOLineNo],[OrderByQty],[WriteOffQty],[Note])
                                    select [CreatedOn] = getdate(),[CreatedBy] = '{0}' ,[OrgCode] = '{1}',[ItemCode] = '{2}',[CustCode] = '{3}',[FO] = {4},[FO_DocNo] = '{5}',[FOLine] = {6},[FOLineNo] = '{7}',[Num] = {8},[SO] = {9},[SO_DocNo] = '{10}',[SOLine] = {11},[SOLineNo] = '{12}',[OrderByQty] = {13},[WriteOffQty] = {14},[Note] = ''",
                                                    createdBy,
                                                    orgCode,
                                                    itemCode,
                                                    custCode,
                                                    row1["FO"].ToString(),
                                                    row1["FO_DocNo"].ToString(),
                                                    row1["FOLine"].ToString(),
                                                    row1["FOLineNo"].ToString(),
                                                    row1["Num"].ToString(),
                                                    head.SO.ID,
                                                    head.SO.DocNo,
                                                    head.ID,
                                                    head.DocLineNo,
                                                    head.OrderByQtyTU,
                                                    qty1);
                                            DataSet ds1 = new DataSet();
                                            DataAccessor.RunSQL(DataAccessor.GetConn(), sql1, null, out ds1);

                                            #endregion

                                            #region 2. 修改预测订单数量及状态
                                            //using (ISession session = Session.Open())
                                            //{
                                            //    ForecastOrderLine foLine1 = ForecastOrderLine.Finder.FindByID(row1["FOLine"]);

                                            //    foLine1.SumPreUsedQtyTU = foLine1.SumPreUsedQtyTU + qty1;
                                            //    foLine1.SumUsedQtyTU = foLine1.SumUsedQtyTU + qty1;

                                            //    if (foLine1.Num <= foLine1.SumUsedQtyTU)
                                            //    {
                                            //        foLine1.Status = ForecastOrderStatusEnum.Closed;
                                            //    }
                                            //    session.Commit();
                                            //}

                                            DataSet ds3 = new DataSet();
                                            string sql3 = string.Format(@"UPDATE SM_ForecastOrderLine SET SumPreUsedQtyTU = {0},SumUsedQtyTU = {1} ",
                                                decimal.Parse(row1["SumPreUsedQtyTU"].ToString()) + qty1, decimal.Parse(row1["SumUsedQtyTU"].ToString()) + qty1);

                                            if (decimal.Parse(row1["Num"].ToString()) <= decimal.Parse(row1["SumUsedQtyTU"].ToString()) + qty1)
                                            {
                                                sql3 = sql3 + string.Format(@",Status = 3 ");
                                            }
                                            sql3 = sql3 + string.Format(@"WHERE ID = {0} ", row1["FOLine"].ToString());
                                            logger.Error("【销售单号】: " + head.SO.DocNo + ",sql3:【" + sql3 + "】");
                                            DataAccessor.RunSQL(DataAccessor.GetConn(), sql3, null, out ds3);
                                            #endregion

                                            #region 3.修改剩余数
                                            OrderByQty -= qty1;
                                            #endregion 3 
                                        }

                                        if (OrderByQty <= 0)
                                        {
                                            break;
                                        }
                                    }
                                }
                            }
                            #endregion 
                        }
                        #endregion A. 审核订单自动冲销预测单 
                    }
                    else if (_Way1 == -1)
                    {
                        #region B. 弃审核时逆操作

                        sql1 = string.Format(@"select * from [dbo].[Inter_SOWriteOffFO] Where SOLine = {0}", head.ID);
                        DataSet ds1 = new DataSet();
                        DataAccessor.RunSQL(DataAccessor.GetConn(), sql1, null, out ds1);
                        if (ds1 != null && ds1.Tables.Count > 0)
                        {
                            decimal qty1;

                            #region 1. 删除匹配明细表

                            foreach (DataRow row1 in ds1.Tables[0].Rows)
                            {
                                if (head.SrcDocType != SOSourceTypeEnum.ForecastOrder)
                                {
                                    qty1 = decimal.Parse(row1["WriteOffQty"].ToString());
                                    #region 2. 修改预测订单数量及状态 
                                    DataSet ds3 = new DataSet();
                                    string sql3 = string.Format(@"UPDATE SM_ForecastOrderLine SET SumPreUsedQtyTU = SumPreUsedQtyTU-{0},SumUsedQtyTU = SumUsedQtyTU-{1},Status = 2  WHERE ID = {2} ",
                                        decimal.Parse(row1["qty1"].ToString()) + qty1, decimal.Parse(row1["qty1"].ToString()), row1["FOLine"].ToString());

                                    logger.Error("【销售单号】: " + head.SO.DocNo + ",sql3:【" + sql3 + "】");
                                    DataAccessor.RunSQL(DataAccessor.GetConn(), sql3, null, out ds3);
                                    #endregion
                                }
                                DataSet ds2 = new DataSet();
                                sql2 = string.Format(@"delete from [dbo].[Inter_SOWriteOffFO] Where ID = {0}", row1["ID"].ToString());
                                DataAccessor.RunSQL(DataAccessor.GetConn(), sql2, null, out ds2);
                            }
                            #endregion
                            //using (ISession session = Session.Open())
                            //{
                            //    #region 1. 删除匹配明细表
                            //    DataSet ds2 = new DataSet();
                            //    sql2 = string.Format(@"delete from [dbo].[Inter_SOWriteOffFO] Where SOLine = {0}", head.ID);
                            //    DataAccessor.RunSQL(DataAccessor.GetConn(), sql2, null, out ds2);

                            //    #endregion

                            //    if (head.SrcDocType != SOSourceTypeEnum.ForecastOrder)
                            //    {
                            //        foreach (DataRow row1 in ds1.Tables[0].Rows)
                            //        {
                            //            qty1 = decimal.Parse(row1["WriteOffQty"].ToString());
                            //            #region 2. 修改预测订单数量及状态
                            //            ForecastOrderLine foLine1 = ForecastOrderLine.Finder.FindByID(long.Parse(row1["FOLine"].ToString()));
                            //            if (foLine1 != null)
                            //            {
                            //                foLine1.SumPreUsedQtyTU = foLine1.SumPreUsedQtyTU - qty1;
                            //                foLine1.SumUsedQtyTU = foLine1.SumUsedQtyTU - qty1;

                            //                if (foLine1.Num > foLine1.SumUsedQtyTU && foLine1.Status == ForecastOrderStatusEnum.Closed)
                            //                {
                            //                    foLine1.Status = ForecastOrderStatusEnum.Approved;
                            //                }
                            //            }
                            //            #endregion
                            //        }
                            //    }
                            //    session.Commit();
                            //}
                        }
                        #endregion B. 弃审核时逆操作
                    }
                    #endregion 
                }
            }
        }
    }
}
