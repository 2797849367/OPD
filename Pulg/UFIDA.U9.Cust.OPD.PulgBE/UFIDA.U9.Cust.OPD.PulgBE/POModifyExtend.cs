using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.CBO.HR.Operator;
using UFIDA.U9.PM.PO;
using UFIDA.U9.PM.POChange;
using UFIDA.U9.PPR.PurPriceAdjustment;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;
using UFSoft.UBF.PL;
using UFSoft.UBF.Util.DataAccess;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    /// <summary>
    /// PO变更单默认值
    /// </summary>
    public class POModifySetDefaultValueExtend : UFSoft.UBF.Eventing.IEventSubscriber
    {
        public void Notify(params object[] args)
        {
            if (args == null || args.Length == 0 || !(args[0] is UFSoft.UBF.Business.EntityEvent))
                return;
            BusinessEntity.EntityKey key = ((UFSoft.UBF.Business.EntityEvent)args[0]).EntityKey;

            if (key == null)
                return;
            UFIDA.U9.PM.POChange.POModify head = key.GetEntity() as UFIDA.U9.PM.POChange.POModify;
            if (head != null)
            {
                //1、采购订单来源是手工创建、请购单保存的时候将创建人对应的业务员保存到公共段25，单头和行都需要；
                //2、采购订单来源是销售订单保存的时候将供应商档案对应的业务员保存到公共段25，单头和行都需要；
                // 采购单、采购变更单、厂商价格调整单  厂商折扣单

                if (head.PO != null)
                {
                    foreach (POLine line in head.PO.POLines)
                    {
                        if (line.SrcDocType == UFIDA.U9.PM.Enums.POSrcDocTypeEnum.SO)
                        {
                            if (head.PO.Supplier.Supplier.Purchaser != null)
                            {
                                head.DescFlexField.PubDescSeg25 = head.PO.Supplier.Supplier.Purchaser.Code;
                            }
                        }
                        else
                        {
                            string User = head.CreatedBy.Split('_')[0];
                            Operators Seller =  Tools.UserCodeGetOperators(User);
                            if (Seller != null)
                            {
                                head.DescFlexField.PubDescSeg25 = Seller.Code;
                            }
                            else
                            {
                                //throw new Exception("当前制单人:【" + User + "】没有找到对应的业务员！");
                            }
                        }
                    }
                }
                if (head.SysState == UFSoft.UBF.PL.Engine.ObjectState.Inserted)
                {
                    if (head.PO != null && head.PO.TradePath == null)
                    {
                        foreach (POLine line in head.PO.POLines)
                        {
                            //更新历史采购单 
                            PurPriceAdjustLine SPAline = PurPriceAdjustLine.Finder.Find("PurPriceAdjustment.PriceList.IsIncludeTax= @IsTax and PurPriceAdjustment.Supplier.Code= @Supplie and ItemInfo.ItemID.ID= @ItemID and PurPriceAdjustment.Status=1 and PurPriceAdjustment.DescFlexField.PrivateDescSeg3='True'"
                        , new OqlParam(head.PO.IsPriceIncludeTax), new OqlParam(head.PO.Supplier.Code), new OqlParam(line.ItemInfo.ItemID.ID));

                            if (SPAline != null)
                            {
                                throw new Exception("料号：[" + line.ItemInfo.ItemCode + "]存在未审核的调价单:[" + SPAline.PurPriceAdjustment.DocNo + "],请先审核采购调价单,再审核采购变更单！");
                            }
                        }
                    }
                    #region 新增默认值 
                    if (string.IsNullOrWhiteSpace(head.DescFlexField.PubDescSeg17) || head.SysState == UFSoft.UBF.PL.Engine.ObjectState.Inserted)
                    {
                        string User = head.CreatedBy.Split('_')[0];
                        Operators Seller =  Tools.UserCodeGetOperators(User);
                        if (Seller != null)
                        {
                            head.DescFlexField.PubDescSeg17 = Seller.Dept.Code;
                        }
                        else
                        {
                            throw new Exception("当前制单人:【" + User + "】没有找到对应的部门！");
                        }
                    }
                    #endregion 新增默认值
                }
            }
        }
    }

    /// <summary>
    /// PO变更单
    /// </summary>
    public class POModifyUpdatedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.PM.POChange.POModify head = key.GetEntity() as UFIDA.U9.PM.POChange.POModify;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                DateTime timeB = DateTime.Now;

                if (head.Status == UFIDA.U9.PM.POChange.POChangeListStatusEnum.Approving)
                { 
                    if (CHelper.GetDocType("Z0022", head.DocumentType.Code))
                    {
                        if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg1))
                        {

                            #region PO变更单
                            Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "POModify");
                            if (DV.Effective.IsEffective)
                            {
                                string FullName = "PO变更单";

                                IDictionary<string, object> Body = new Dictionary<string, object>();
                                //拼接请求Url
                                string Url = Tools.ReplaceUrl(DV.Description);
                                //string Url = string.Format("{0}/u9/ekp/listen/hy/purchase/order/change", Tools.GetERPOAUrl());
                                string Result = string.Empty;
                                try
                                {
                                    Body.Add("createCode", Tools.GetUserCode(head.CreatedBy));
                                    Body.Add("orgCode", head.Org.Code);
                                    Body.Add("createDate", head.CreatedOn.ToString());
                                    #region 单头数据 
                                    IDictionary<string, object> formObject = new Dictionary<string, object>();
                                    //采购单号
                                    formObject.Add("fd_erp_doc_no", head.DocNo);
                                    //采购单别
                                    formObject.Add("fd_erp_doc_type", head.PO.DocumentType.Name);
                                    //单据类型
                                    formObject.Add("fd_document_type", head.DocumentType.Name);
                                    //变更日期
                                    formObject.Add("fd_change_date", Tools.uShortDate(head.BusinessDate));
                                    //供应商
                                    formObject.Add("fd_supplier_data", head.PO.Supplier.Code + "-" + head.PO.Supplier.Name);
                                    //ERP供应商编码
                                    formObject.Add("fd_supplier_code", head.PO.Supplier.Code);
                                    //ERP供应商简称
                                    formObject.Add("fd_supplier_name", head.PO.Supplier.ShortName);
                                    //变更版本号
                                    formObject.Add("fd_change_vision", head.ModifyIndex.ToString());
                                    //变更原因
                                    formObject.Add("fd_change_reason", head.DescFlexField.PrivateDescSeg2);

                                    if (head.PO.PurOper != null)
                                    {
                                        //采购员
                                        formObject.Add("fd_buy_data", head.PO.PurOper.Code + "-" + head.PO.PurOper.Name);
                                        //采购员工号
                                        formObject.Add("fd_buy_code", head.PO.PurOper.Code);
                                        //采购员姓名
                                        formObject.Add("fd_buy_name", head.PO.PurOper.Name);
                                    }
                                    else
                                    {
                                        //采购员
                                        formObject.Add("fd_buy_data", UFSoft.UBF.Util.Context.PlatformContext.Current.UserCode + "-" + UFSoft.UBF.Util.Context.PlatformContext.Current.UserName);
                                        //采购员工号
                                        formObject.Add("fd_buy_code", UFSoft.UBF.Util.Context.PlatformContext.Current.UserCode);
                                        //采购员姓名
                                        formObject.Add("fd_buy_name", UFSoft.UBF.Util.Context.PlatformContext.Current.UserName);
                                    }
                                    //价格说明
                                    formObject.Add("fd_price_desc", string.Empty);
                                    //交易币种
                                    formObject.Add("fd_currency", head.PO.TC.Code);

                                    //付款条件
                                    formObject.Add("fd_payment", head.PO.ConfirmTerm != null ? head.PO.ConfirmTerm.Name : string.Empty);
                                    //汇率
                                    formObject.Add("fd_exchange_rate", Tools.uDouble(head.PO.TCToACExchRate));
                                    //税种
                                    formObject.Add("fd_tax_type", Tools.uDouble(head.PO.TaxRate));
                                    //工厂
                                    formObject.Add("fd_factory", string.Empty);
                                    //送货地址一
                                    formObject.Add("fd_shipping_address", string.Empty);
                                    //备注
                                    formObject.Add("fd_remark", string.Empty);

                                    //ERP单据所属组织
                                    formObject.Add("fd_org_data", head.Org.Code + "-" + head.Org.Name);
                                    //组织编码
                                    formObject.Add("fd_org_code", head.Org.Code);
                                    //组织名称
                                    formObject.Add("fd_org_name", head.Org.Name);

                                    #endregion 单头数据
                                    #region 行表数据
                                    JObject soLineObject = new JObject();
                                    //原单序号
                                    soLineObject.Add("fd_details.fd_line_no", new JArray());
                                    //新品号
                                    soLineObject.Add("fd_details.fd_new_product_code", new JArray());
                                    //新品名
                                    soLineObject.Add("fd_details.fd_new_product_name", new JArray());
                                    //新规格
                                    soLineObject.Add("fd_details.fd_new_product_desc", new JArray());
                                    //新仓库
                                    soLineObject.Add("fd_details.fd_new_stockroom", new JArray());
                                    //新采购量
                                    soLineObject.Add("fd_details.fd_new_num", new JArray());
                                    //原已交数量
                                    soLineObject.Add("fd_details.fd_finish_num", new JArray());
                                    //新单价
                                    soLineObject.Add("fd_details.fd_new_price", new JArray());
                                    //新金额
                                    soLineObject.Add("fd_details.fd_new_money", new JArray());
                                    //计价单位
                                    soLineObject.Add("fd_details.fd_price_uom", new JArray());
                                    //新预交货日
                                    soLineObject.Add("fd_details.fd_new_delivery_date", new JArray());
                                    //新结束码
                                    soLineObject.Add("fd_details.fd_new_close_mark", new JArray());
                                    //税率
                                    soLineObject.Add("fd_details.fd_tax_rate", new JArray());
                                    //税前金额
                                    soLineObject.Add("fd_details.fd_net_money", new JArray());
                                    //税额
                                    soLineObject.Add("fd_details.fd_tax_money", new JArray());
                                    //变更原因
                                    soLineObject.Add("fd_details.fd_line_change_reason", new JArray());
                                    //原品号
                                    soLineObject.Add("fd_details.fd_old_product_code", new JArray());
                                    //原品名
                                    soLineObject.Add("fd_details.fd_old_product_name", new JArray());
                                    //原订单数量
                                    soLineObject.Add("fd_details.fd_old_num", new JArray());
                                    //原单价
                                    soLineObject.Add("fd_details.fd_old_price", new JArray());
                                    //原预交货日期
                                    soLineObject.Add("fd_details.fd_old_delivery_date", new JArray());

                                    decimal TotalNetMnyTC = 0;
                                    decimal TotalTaxMnyTC = 0;
                                    decimal TotalMnyTC = 0;
                                    decimal SupplierConfirmQtyTU = 0;
                                    foreach (POLineModify poLM in head.POLineModify)
                                    {
                                        POLine pol = POLine.Finder.FindByID(poLM.SrcID);
                                        if (pol == null)
                                        {

                                        }
                                        TotalNetMnyTC += poLM.NetMnyTC;
                                        TotalTaxMnyTC += poLM.TotalTaxTC;
                                        TotalMnyTC += poLM.TotalMnyTC;
                                        SupplierConfirmQtyTU += poLM.SupplierConfirmQtyTU;
                                        //原单序号
                                        soLineObject["fd_details.fd_line_no"].Value<JArray>().Add(poLM.DocLineNo.ToString());
                                        //新品号
                                        soLineObject["fd_details.fd_new_product_code"].Value<JArray>().Add(poLM.ItemInfo.ItemCode);
                                        //新品名
                                        soLineObject["fd_details.fd_new_product_name"].Value<JArray>().Add(poLM.ItemInfo.ItemName);
                                        //新规格
                                        soLineObject["fd_details.fd_new_product_desc"].Value<JArray>().Add(poLM.ItemInfo.ItemID.SPECS);
                                        //新仓库
                                        soLineObject["fd_details.fd_new_stockroom"].Value<JArray>().Add(string.Empty);
                                        //新采购量
                                        soLineObject["fd_details.fd_new_num"].Value<JArray>().Add(Tools.uDouble(poLM.SupplierConfirmQtyPU));
                                        //原已交数量  
                                        soLineObject["fd_details.fd_finish_num"].Value<JArray>().Add(pol == null ? string.Empty : Tools.uDouble(pol.TotalRecievedQtyPU));
                                        //新单价
                                        soLineObject["fd_details.fd_new_price"].Value<JArray>().Add(Tools.uDouble(poLM.FinallyPriceTC));
                                        //新金额
                                        soLineObject["fd_details.fd_new_money"].Value<JArray>().Add(Tools.uDouble(poLM.TotalMnyTC));
                                        //计价单位
                                        soLineObject["fd_details.fd_price_uom"].Value<JArray>().Add(poLM.PriceUOM.Name);
                                        //新预交货日 
                                        soLineObject["fd_details.fd_new_delivery_date"].Value<JArray>().Add(Tools.uShortDate(poLM.MaturityDate));
                                        //新结束码
                                        soLineObject["fd_details.fd_new_close_mark"].Value<JArray>().Add(string.Empty);
                                        //税率
                                        soLineObject["fd_details.fd_tax_rate"].Value<JArray>().Add(Tools.uDouble(poLM.TaxRate));
                                        //税前金额
                                        soLineObject["fd_details.fd_net_money"].Value<JArray>().Add(Tools.uDouble(poLM.NetMnyTC));
                                        //税额
                                        soLineObject["fd_details.fd_tax_money"].Value<JArray>().Add(Tools.uDouble(poLM.TotalTaxTC));
                                        //变更原因
                                        soLineObject["fd_details.fd_line_change_reason"].Value<JArray>().Add(string.Empty);
                                        //原品号
                                        soLineObject["fd_details.fd_old_product_code"].Value<JArray>().Add(poLM.ItemInfo.ItemCode);
                                        //原品名
                                        soLineObject["fd_details.fd_old_product_name"].Value<JArray>().Add(poLM.ItemInfo.ItemName);
                                        //原订单数量
                                        soLineObject["fd_details.fd_old_num"].Value<JArray>().Add(pol == null ? string.Empty : Tools.uDouble(pol.SupplierConfirmQtyPU));
                                        //原单价
                                        soLineObject["fd_details.fd_old_price"].Value<JArray>().Add(pol == null ? string.Empty : Tools.uDouble(pol.FinallyPriceTC));
                                        //原预交货日期
                                        soLineObject["fd_details.fd_old_delivery_date"].Value<JArray>().Add(pol == null ? string.Empty : Tools.uDouble(pol.MaturityDate));
                                    }
                                    //未税总金额
                                    formObject.Add("fd_net_total", Tools.uDouble(TotalNetMnyTC));
                                    //总税额
                                    formObject.Add("fd_tax_total", Tools.uDouble(TotalTaxMnyTC));
                                    //含税总金额
                                    formObject.Add("fd_money_total", Tools.uDouble(TotalMnyTC));
                                    //采购总数量
                                    formObject.Add("fd_buy_total", Tools.uDouble(SupplierConfirmQtyTU));


                                    formObject.Add("fd_details", soLineObject);
                                    Body.Add("data", formObject);
                                    #endregion 行表数据 

                                    //发起请求
                                    Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                                    //转换返回参数
                                    Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                                    if (Tools.uBool(msg.success))
                                    {
                                        if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                        {
                                            DataSet ds1 = new DataSet();
                                            string sql = string.Format(@"UPDATE A SET  A.DescFlexField_PubDescSeg16 = '核准中',A.DescFlexField_PrivateDescSeg1='{0}'
	                                 FROM PM_POModify AS A Where A.ID = {1}", Tools.uStr(msg.data), head.ID);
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
                            #endregion PO变更单
                            DateTime timeE = DateTime.Now;
                            TimeSpan ts = timeE.Subtract(timeB);
                            int sec = (int)ts.TotalSeconds;
                            Tools.SetLog("调用OA接口【PO变更单】单号: " + head.DocNo + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);
                        }
                    }
                }
            }
        }
    }
}
