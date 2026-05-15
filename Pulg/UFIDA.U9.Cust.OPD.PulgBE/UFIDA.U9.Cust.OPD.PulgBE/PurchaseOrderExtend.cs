using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.CBO.HR.Operator;
using UFIDA.U9.PM.PO;
using UFIDA.U9.SM.SO;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;
using UFSoft.UBF.Util.DataAccess;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    /// <summary>
    /// 采购订单默认值
    /// </summary>
    public class PurchaseOrderSetDefaltValueExtend : UFSoft.UBF.Eventing.IEventSubscriber
    {
        public void Notify(params object[] args)
        {
            if (args == null || args.Length == 0 || !(args[0] is UFSoft.UBF.Business.EntityEvent))
                return;
            BusinessEntity.EntityKey key = ((UFSoft.UBF.Business.EntityEvent)args[0]).EntityKey;

            if (key == null)
                return;
            UFIDA.U9.PM.PO.PurchaseOrder head = key.GetEntity() as UFIDA.U9.PM.PO.PurchaseOrder;
            if (head != null)
            {
                #region MyRegion

                //1、采购订单来源是手工创建、请购单保存的时候将创建人对应的业务员保存到公共段25，单头和行都需要；
                //2、采购订单来源是销售订单保存的时候将供应商档案对应的业务员保存到公共段25，单头和行都需要；
                if (string.IsNullOrWhiteSpace(head.DescFlexField.PubDescSeg25) || head.SysState == UFSoft.UBF.PL.Engine.ObjectState.Inserted)
                {
                    foreach (POLine line in head.POLines)
                    {
                        if (line.SrcDocType == UFIDA.U9.PM.Enums.POSrcDocTypeEnum.SO)
                        {
                            if (head.Supplier.Supplier.Purchaser != null)
                            {
                                head.DescFlexField.PubDescSeg18 = head.Supplier.Supplier.Purchaser.Code;
                                line.DescFlexSegments.PubDescSeg18 = head.Supplier.Supplier.Purchaser.Code;
                            }
                        }
                        else
                        {
                            string User = head.CreatedBy.Split('_')[0];
                            Operators Seller = Tools.UserCodeGetOperators(User);
                            if (Seller != null)
                            {
                                head.DescFlexField.PubDescSeg18 = Seller.Code;
                                line.DescFlexSegments.PubDescSeg18 = Seller.Code;

                            }
                            else
                            {
                                //throw new Exception("当前制单人:【" + User + "】没有找到对应的业务员！");
                            }
                        }
                    }

                }

                #endregion
                DateTime timeB = DateTime.Now;
                if (head.SysState == UFSoft.UBF.PL.Engine.ObjectState.Inserted)
                { 
                    #region 新增默认值 
                    if (!string.IsNullOrWhiteSpace(head.DescFlexField.PubDescSeg16))
                    {
                        head.DescFlexField.PubDescSeg16 = "";
                        head.DescFlexField.PrivateDescSeg1 = "";
                    }

                    if (head.POLines.Count > 0 && head.POLines[0].SrcDocType.Value == 7)
                    {
                        foreach (POLine line in head.POLines)
                        {
                            SO srcDoc = SO.Finder.FindByID(line.SrcDocInfo.SrcDoc.EntityID);
                            if (srcDoc != null)
                            {
                                head.DescFlexField.PubDescSeg17 = srcDoc.DescFlexField.PubDescSeg17;
                                line.DescFlexSegments.PubDescSeg17 = srcDoc.DescFlexField.PubDescSeg17;
                            }
                        }
                    }
                    //if (string.IsNullOrWhiteSpace(head.DescFlexField.PubDescSeg17))
                    {
                        string User = head.CreatedBy.Split('_')[0];
                        Operators Seller = Tools.UserCodeGetOperators(User);
                        if (Seller != null)
                        {
                            head.DescFlexField.PubDescSeg17 = Seller.Dept.Code;
                            foreach (POLine line in head.POLines)
                            {
                                line.DescFlexSegments.PubDescSeg17 = Seller.Dept.Code;
                            }
                        }
                        else
                        {
                            throw new Exception("当前制单人:【" + User + "】没有找到对应的部门！");
                        }
                    }
                    #endregion 新增默认值
                }
                else
                if (head.SysState == UFSoft.UBF.PL.Engine.ObjectState.Deleted)
                {
                }

                DateTime timeE = DateTime.Now;
                TimeSpan ts = timeE.Subtract(timeB);
                Tools.SetLog("调用OA接口【采购订单】单号: 【" + head.DocNo + "】, 耗时: " + ts.TotalSeconds.ToString().ToString() + "秒", head.GetType().FullName);
            }
        }
    }


    /// <summary>
    /// 采购订单
    /// </summary>
    public class PurchaseOrderUpdatedExtend : IEventSubscriber
    {
        /// <summary>
        /// 配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        /// </summary>
        /// <param name="args"></param>
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.PM.PO.PurchaseOrder head = key.GetEntity() as UFIDA.U9.PM.PO.PurchaseOrder;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                DateTime timeB = DateTime.Now;
                if (head.POLines[0].SrcDocType != UFIDA.U9.PM.Enums.POSrcDocTypeEnum.SO)
                {  
                    if (CHelper.GetDocType("Z0022", head.DocumentType.Code))
                    {
                        if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg1) && head.Status == UFIDA.U9.PM.PO.PODOCStatusEnum.Approving)
                        {
                            #region 上传OA
                            Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "PurchaseOrder");
                            if (DV.Effective.IsEffective)
                            {
                                string FullName = "采购订单";

                                IDictionary<string, object> Body = new Dictionary<string, object>();
                                //拼接请求Ur 
                                string Url = Tools.ReplaceUrl(DV.Description);
                                //string Url = string.Format("{0}/u9/ekp/listen/hy/purchase/order/create", Tools.GetERPOAUrl());
                                string Result = string.Empty;
                                try
                                {

                                    Body.Add("createCode", Tools.GetUserCode(head.CreatedBy));
                                    Body.Add("orgCode", head.Org.Code);
                                    Body.Add("docNo", head.DocNo);
                                    Body.Add("createDate", head.CreatedOn.ToString());

                                    //发起请求
                                    Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                                    //转换返回参数
                                    Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                                    if (Tools.uBool(msg.success))
                                    {
                                        if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                        {
                                            DataSet ds1 = new DataSet();
                                            string sql = string.Format(@"UPDATE A SET A.DescFlexField_PubDescSeg16 = '核准中',A.DescFlexField_PrivateDescSeg2='{0}' FROM PM_PurchaseOrder AS A Where A.ID = {1}", Tools.uStr(msg.data), head.ID);
                                            DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);

                                        }
                                        Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, Tools.uStr(head.DocNo), Tools.uStr(head.ID));
                                    }
                                    else if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                    {
                                        //响应失败消息
                                        throw new Exception(Tools.uStr(msg.data));
                                    }
                                    else
                                    {
                                        //响应消息
                                        throw new Exception(Result);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.DocNo), Tools.uStr(head.ID));
                                    Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                                    Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                                    Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                                    throw new Exception("OA接口请求错误：" + ex.Message);
                                }
                            }
                            #endregion
                        }
                    }
                     
                    if (!string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg2))
                    {
                        if (head.Status == UFIDA.U9.PM.PO.PODOCStatusEnum.Opened && head.OriginalData.Status != UFIDA.U9.PM.PO.PODOCStatusEnum.Opened)
                        {
                            DataSet ds1 = new DataSet();
                            string sql = string.Format(@"UPDATE A SET  A.DescFlexField_PubDescSeg16 = '',A.DescFlexField_PrivateDescSeg2='' 
	                                 FROM PM_PurchaseOrder AS A Where A.ID = {0}", head.ID);
                            DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                        }
                    }
                }
                DateTime timeE = DateTime.Now;
                TimeSpan ts = timeE.Subtract(timeB);
                Tools.SetLog("调用OA接口【采购订单】单号: 【" + head.DocNo + "】, 耗时: " + ts.TotalSeconds.ToString().ToString() + "秒", head.GetType().FullName);
            }
        }
    }

}
