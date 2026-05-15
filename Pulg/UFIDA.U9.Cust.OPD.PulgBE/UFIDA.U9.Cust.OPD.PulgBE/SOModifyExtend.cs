using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.CBO.HR.Operator;
using UFIDA.U9.SM.SO;
using UFIDA.U9.SM.SOModify;
using UFIDA.U9.SPR.SalePriceAdjustment;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;
using UFSoft.UBF.PL;
using UFSoft.UBF.Util.DataAccess;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    /// <summary>
    /// 销售订单变更单默认值
    /// </summary>
    public class SOModifySetDefaultValueExtend : UFSoft.UBF.Eventing.IEventSubscriber
    {
        public void Notify(params object[] args)
        {
            if (args == null || args.Length == 0 || !(args[0] is UFSoft.UBF.Business.EntityEvent))
                return;
            BusinessEntity.EntityKey key = ((UFSoft.UBF.Business.EntityEvent)args[0]).EntityKey;

            if (key == null)
                return;
            UFIDA.U9.SM.SOModify.SOModify head = key.GetEntity() as UFIDA.U9.SM.SOModify.SOModify;
            if (head != null)
            {
                if (head.SysState == UFSoft.UBF.PL.Engine.ObjectState.Inserted)
                { 
                    #region 新增默认值 
                    if (!string.IsNullOrWhiteSpace(head.DescFlexField.PubDescSeg16))
                    {
                        head.DescFlexField.PubDescSeg16 = "";
                        head.DescFlexField.PrivateDescSeg1 = "";
                    }
                    if (string.IsNullOrWhiteSpace(head.DescFlexField.PubDescSeg17) || head.SysState == UFSoft.UBF.PL.Engine.ObjectState.Inserted)
                    {
                        string User = head.CreatedBy.Split('_')[0];
                        Operators Seller =  Tools.UserCodeGetOperators(User);
                        if (Seller != null)
                        {
                            head.DescFlexField.PubDescSeg17 = Seller.Dept.Code;
                            foreach (SOModifyLine line in head.SOModifyLines)
                            {
                                line.DescFlexField.PubDescSeg17 = Seller.Dept.Code;
                            }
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
    /// 销售订单变更单
    /// </summary>
    public class SOModifyUpdatedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.SM.SOModify.SOModify head = key.GetEntity() as UFIDA.U9.SM.SOModify.SOModify;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                DateTime timeB = DateTime.Now;

                if (head.Status == SOModifyStatusEnum.Approving)
                { 
                    if (CHelper.GetDocType("Z0022", head.DocumentType.Code))
                    {
                        if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg1))
                        {
                            #region 销售订单变更单
                            string FullName = "销售订单变更单";

                            Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "SOModify");
                            if (DV.Effective.IsEffective)
                            {
                                IDictionary<string, object> Body = new Dictionary<string, object>();
                                //拼接请求Url
                                string Url = Tools.ReplaceUrl(DV.Description);
                                //string Url = string.Format("{0}/u9/ekp/listen/hy/sales/order/change", Tools.GetERPOAUrl());
                                string Result = string.Empty;
                                try
                                {
                                    Body.Add("createCode", Tools.GetUserCode(head.CreatedBy));
                                    Body.Add("orgCode", head.Org.Code);
                                    Body.Add("createDate", head.CreatedOn.ToString());
                                    #region 单头数据 

                                    IDictionary<string, object> formObject = new Dictionary<string, object>();
                                    //取组织编码-名称
                                    formObject.Add("fd_org_data", head.SO.Org.Code + "-" + head.SO.Org.Name);
                                    //组织编码
                                    formObject.Add("fd_org_code", head.SO.Org.Code);
                                    //组织名称
                                    formObject.Add("fd_org_name", head.SO.Org.Name);
                                    if (head.SO.Seller != null)
                                    {
                                        //业务经理
                                        formObject.Add("fd_old_sales_data", head.SO.Seller.Code + "-" + head.SO.Seller.Name);
                                        //业务经理工号
                                        formObject.Add("fd_old_sales_code", head.SO.Seller.Code);
                                        //业务经理名称
                                        formObject.Add("fd_old_sales_name", head.SO.Seller.Name);
                                    }
                                    else
                                    {
                                        //业务经理
                                        formObject.Add("fd_old_sales_data", UFSoft.UBF.Util.Context.PlatformContext.Current.UserCode + "-" + UFSoft.UBF.Util.Context.PlatformContext.Current.UserName);
                                        //业务经理工号
                                        formObject.Add("fd_old_sales_code", UFSoft.UBF.Util.Context.PlatformContext.Current.UserCode);
                                        //业务经理名称
                                        formObject.Add("fd_old_sales_name", UFSoft.UBF.Util.Context.PlatformContext.Current.UserName);
                                    }
                                    //订单单号
                                    formObject.Add("fd_erp_doc_no", head.DocNo);
                                    //单别名称
                                    formObject.Add("fd_document_type", head.SO.DocumentType.Name);
                                    //变更类型
                                    formObject.Add("fd_change_type", head.DocumentType.Name);
                                    //客户信息
                                    formObject.Add("fd_customer_data", head.SO.OrderBy.Code + "-" + head.SO.OrderBy.Name);
                                    //ERP客户编码
                                    formObject.Add("fd_customer_code", head.SO.OrderBy.Code);
                                    //ERP客户名称
                                    formObject.Add("fd_customer_name", head.SO.OrderBy.Name);
                                    //变更版本号
                                    formObject.Add("fd_change_vision", head.ModifyCountTH.ToString());
                                    //变更原因
                                    formObject.Add("fd_change_reason", head.ModifyReason);
                                    //ERP单据日期
                                    formObject.Add("fd_doc_date", Tools.uShortDate(head.SO.BusinessDate));
                                    //变更日期
                                    formObject.Add("fd_change_date", Tools.uShortDate(head.BusinessDate));
                                    //整张结束
                                    formObject.Add("fd_is_finish", string.Empty);

                                    //新业务员 
                                    string Seller = head.SO.Seller != null ? head.SO.Seller.Code + "-" + head.SO.Seller.Name : string.Empty;
                                    string SellerCode = head.SO.Seller != null ? head.SO.Seller.Code : string.Empty;
                                    string SellerName = head.SO.Seller != null ? head.SO.Seller.Name : string.Empty;
                                    //新部门信息 
                                    string Dept = head.SO.SaleDepartment != null ? head.SO.SaleDepartment.Code + "-" + head.SO.SaleDepartment.Name : string.Empty;
                                    string DeptCode = head.SO.SaleDepartment != null ? head.SO.SaleDepartment.Code : string.Empty;
                                    string DeptName = head.SO.SaleDepartment != null ? head.SO.SaleDepartment.Name : string.Empty;
                                    foreach (SOModifyLine soML in head.SOModifyLines)
                                    {
                                        if (soML.ModifyDataItem.Equals("Seller"))
                                        {
                                            Seller = soML.NewCode + "-" + soML.NewName;
                                            SellerCode = soML.NewCode;
                                            SellerName = soML.NewName;
                                        }
                                        if (soML.ModifyDataItem.Equals("SaleDepartment"))
                                        {
                                            Dept = soML.NewCode + "-" + soML.NewName;
                                            DeptCode = soML.NewCode;
                                            DeptName = soML.NewName;
                                        }

                                    }
                                    //新业务员
                                    formObject.Add("fd_new_sales_data", Seller);
                                    //新业务员工号
                                    formObject.Add("fd_new_sales_code", SellerCode);
                                    //新业务员姓名
                                    formObject.Add("fd_new_sales_name", SellerName);
                                    //新部门信息
                                    formObject.Add("fd_new_dept_data", Dept);
                                    //新部门编码
                                    formObject.Add("fd_new_dept_code", DeptCode);
                                    //新部门名称
                                    formObject.Add("fd_new_dept_name", DeptName);

                                    //新出货工厂
                                    //formObject.Add("fd_new_out_factory", string.Empty);
                                    //新价格说明
                                    //formObject.Add("fd_new_price_desc", string.Empty);
                                    //付款条件描述
                                    formObject.Add("fd_payment_desc", head.SO.ConfirmTerm != null ? head.SO.ConfirmTerm.Code + "-" + head.SO.ConfirmTerm.Name : string.Empty);

                                    //新客户单号
                                    formObject.Add("fd_new_doc_no", head.SO.CustomerPONo);
                                    //交易币种
                                    formObject.Add("fd_new_currency", head.SO.TC.Code);
                                    //新汇率
                                    formObject.Add("fd_new_exchange_rate", Tools.uDouble(head.SO.TCToACExchRate));
                                    //税种
                                    formObject.Add("fd_tax_type", head.SO.TaxSchedule != null ? head.SO.TaxSchedule.Name : "");
                                    //送货地址一
                                    formObject.Add("fd_shipping_address", string.Empty);
                                    //备注
                                    formObject.Add("fd_remark", head.SO.Memo);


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
                                    //原数量
                                    soLineObject.Add("fd_details.fd_old_num", new JArray());
                                    //新订单数量
                                    soLineObject.Add("fd_details.fd_new_num", new JArray());
                                    //原已交数量
                                    soLineObject.Add("fd_details.fd_old_finish_num", new JArray());
                                    //取消数量
                                    soLineObject.Add("fd_details.fd_cancel_num", new JArray());
                                    //新单价
                                    soLineObject.Add("fd_details.fd_price_new", new JArray());
                                    //新金额
                                    soLineObject.Add("fd_details.fd_new_money", new JArray());
                                    //新预交货日
                                    soLineObject.Add("fd_details.fd_new_delivery_date", new JArray());
                                    //新客户品号
                                    soLineObject.Add("fd_details.fd_new_customer_product_code", new JArray());
                                    //整行取消
                                    soLineObject.Add("fd_details.fd_line_cancel", new JArray());
                                    //新赠品量
                                    //soLineObject.Add("fd_details.fd_new_gift_num", new JArray());
                                    //税率
                                    soLineObject.Add("fd_details.fd_tax_rate", new JArray());
                                    //税前金额
                                    soLineObject.Add("fd_details.fd_net_money", new JArray());
                                    //税额
                                    soLineObject.Add("fd_details.fd_tax_money", new JArray());
                                    //变更原因
                                    soLineObject.Add("fd_details.fd_line_change_reason", new JArray());
                                    //原品号
                                    //soLineObject.Add("fd_details.fd_old_product_code", new JArray());
                                    //原品名
                                    //soLineObject.Add("fd_details.fd_old_product_name", new JArray());
                                    //原单价
                                    soLineObject.Add("fd_details.fd_old_price", new JArray());
                                    //原预交货日期
                                    soLineObject.Add("fd_details.fd_old_delivery_date", new JArray());
                                    //增加这个字段取免费品类型，转换为名称，为空就为正常订单
                                    soLineObject.Add("fd_details.fd_gift_type", new JArray());

                                    if (head.SOModifySOLine != null && head.SOModifySOLine.Count > 0)
                                    {
                                        foreach (SOModifySOLine soLM in head.SOModifySOLine)
                                        {
                                            SOLine sol = SOLine.Finder.FindByID(soLM.SrcID);
                                            if (sol == null)
                                            {

                                            }
                                            //原单序号
                                            soLineObject["fd_details.fd_line_no"].Value<JArray>().Add(soLM.DocLineNo.ToString());
                                            //新品号
                                            soLineObject["fd_details.fd_new_product_code"].Value<JArray>().Add(soLM.ItemInfo.ItemCode);
                                            //新品名
                                            soLineObject["fd_details.fd_new_product_name"].Value<JArray>().Add(soLM.ItemInfo.ItemName);
                                            //新规格
                                            soLineObject["fd_details.fd_new_product_desc"].Value<JArray>().Add(soLM.ItemInfo.ItemID.SPECS);

                                            //原数量
                                            soLineObject["fd_details.fd_old_num"].Value<JArray>().Add(sol == null ? string.Empty : Tools.uDouble(sol.OrderByQtyTU));
                                            //新订单数量
                                            decimal Amount = soLM.DescFlexField.PrivateDescSeg3.Equals("true") ? Tools.uDecimal(soLM.DescFlexField.PrivateDescSeg5) : soLM.OrderByQtyTU;
                                            //未税金额
                                            decimal NoTaxMoney = soLM.FinallyPriceTC * Amount;
                                            //税额
                                            decimal TaxMoney = NoTaxMoney * soLM.TaxRate;
                                            //总金额
                                            decimal TotalMoneyTC = NoTaxMoney + TaxMoney;

                                            soLineObject["fd_details.fd_new_num"].Value<JArray>().Add(Amount);
                                            //原已交数量
                                            soLineObject["fd_details.fd_old_finish_num"].Value<JArray>().Add(Tools.uDouble(0));
                                            //取消数量
                                            soLineObject["fd_details.fd_cancel_num"].Value<JArray>().Add(soLM.DescFlexField.PrivateDescSeg3.Equals("true") ? Tools.uDouble(soLM.OrderByQtyTU - Tools.uDecimal(soLM.DescFlexField.PrivateDescSeg5)) : (sol == null ? string.Empty : Tools.uDouble(soLM.OrderByQtyTU - sol.OrderByQtyTU)));
                                            //新单价
                                            soLineObject["fd_details.fd_price_new"].Value<JArray>().Add(Tools.uDouble(soLM.FinallyPriceTC));
                                            //新金额
                                            soLineObject["fd_details.fd_new_money"].Value<JArray>().Add(Tools.uDouble(TotalMoneyTC));
                                            //新预交货日
                                            DateTime newRequireDate = head.SO.BusinessDate;
                                            DateTime oldRequireDate = head.SO.BusinessDate;
                                            if (sol != null)
                                            {
                                                oldRequireDate = sol.SO.BusinessDate;

                                                foreach (SOShipline sOShipline in sol.SOShiplines)
                                                {
                                                    if (soLM.SrcID == sOShipline.SOLine.ID)
                                                    {
                                                        oldRequireDate = sOShipline.RequireDate;
                                                        newRequireDate = sOShipline.RequireDate;
                                                    }
                                                }
                                                foreach (SOModifySOShipline sOModifySOShipline in head.SOModifySOShipline)
                                                {
                                                    if (soLM.SrcID == sOModifySOShipline.SOLineID)
                                                    {
                                                        newRequireDate = sOModifySOShipline.RequireDate;
                                                    }
                                                }
                                            }
                                            soLineObject["fd_details.fd_new_delivery_date"].Value<JArray>().Add(Tools.uShortDate(newRequireDate));
                                            //新客户品号
                                            soLineObject["fd_details.fd_new_customer_product_code"].Value<JArray>().Add(soLM.CustomerItemNo);
                                            //整行取消
                                            soLineObject["fd_details.fd_line_cancel"].Value<JArray>().Add(string.Empty);
                                            //新赠品量
                                            //soLineObject["fd_details.fd_new_gift_num"].Value<JArray>().Add(string.Empty);
                                            //税率
                                            soLineObject["fd_details.fd_tax_rate"].Value<JArray>().Add(soLM.TaxSchedule != null ? soLM.TaxSchedule.Name : "");
                                            //税前金额
                                            soLineObject["fd_details.fd_net_money"].Value<JArray>().Add(Tools.uDouble(NoTaxMoney));
                                            //税额
                                            soLineObject["fd_details.fd_tax_money"].Value<JArray>().Add(Tools.uDouble(TaxMoney));
                                            //变更原因
                                            soLineObject["fd_details.fd_line_change_reason"].Value<JArray>().Add(string.Empty);
                                            //原品号
                                            //soLineObject["fd_details.fd_old_product_code"].Value<JArray>().Add(soLM.ItemInfo.ItemCode);
                                            //原品名
                                            //soLineObject["fd_details.fd_old_product_name"].Value<JArray>().Add(soLM.ItemInfo.ItemName);
                                            //原单价
                                            soLineObject["fd_details.fd_old_price"].Value<JArray>().Add(sol == null ? string.Empty : Tools.uDouble(sol.FinallyPriceTC));
                                            //原预交货日期
                                            soLineObject["fd_details.fd_old_delivery_date"].Value<JArray>().Add(Tools.uShortDate(oldRequireDate));

                                            //增加这个字段取免费品类型，转换为名称，
                                            string FreeType = Tools.GetGetEnumName("UFIDA.U9.CBO.SCM.Enums.FreeTypeEnum", Tools.uInt(soLM.FreeType.Value));
                                            if (string.IsNullOrWhiteSpace(FreeType))
                                            {
                                                FreeType = "正常订单";
                                            }
                                            soLineObject["fd_details.fd_gift_type"].Value<JArray>().Add(FreeType);
                                        }
                                    }
                                    else
                                    if (head.SOModifySOShipline != null && head.SOModifySOShipline.Count > 0)
                                    {
                                        foreach (SOModifySOShipline sOModifySO in head.SOModifySOShipline)
                                        {
                                            SOShipline oShipline = SOShipline.Finder.FindByID(sOModifySO.SrcID);
                                            SOLine soLM = null;
                                            if (soLM == null && oShipline != null)
                                            {
                                                soLM = oShipline.SOLine;

                                            }
                                            else
                                            {
                                                soLM = sOModifySO.SOLine;
                                            }
                                            //原单序号
                                            soLineObject["fd_details.fd_line_no"].Value<JArray>().Add(soLM.DocLineNo.ToString());
                                            //新品号
                                            soLineObject["fd_details.fd_new_product_code"].Value<JArray>().Add(soLM.ItemInfo.ItemCode);
                                            //新品名
                                            soLineObject["fd_details.fd_new_product_name"].Value<JArray>().Add(soLM.ItemInfo.ItemName);
                                            //新规格
                                            soLineObject["fd_details.fd_new_product_desc"].Value<JArray>().Add(soLM.ItemInfo.ItemID.SPECS);

                                            //原数量
                                            soLineObject["fd_details.fd_old_num"].Value<JArray>().Add(soLM == null ? string.Empty : Tools.uDouble(soLM.OrderByQtyTU));
                                            //新订单数量
                                            decimal Amount = soLM.DescFlexField.PrivateDescSeg3.Equals("true") ? Tools.uDecimal(soLM.DescFlexField.PrivateDescSeg5) : soLM.OrderByQtyTU;
                                            //未税金额
                                            decimal NoTaxMoney = soLM.FinallyPriceTC * Amount;
                                            //税额
                                            decimal TaxMoney = NoTaxMoney * soLM.TaxRate;
                                            //总金额
                                            decimal TotalMoneyTC = NoTaxMoney + TaxMoney;

                                            soLineObject["fd_details.fd_new_num"].Value<JArray>().Add(Amount);
                                            //原已交数量
                                            soLineObject["fd_details.fd_old_finish_num"].Value<JArray>().Add(Tools.uDouble(0));
                                            //取消数量
                                            soLineObject["fd_details.fd_cancel_num"].Value<JArray>().Add(soLM.DescFlexField.PrivateDescSeg3.Equals("true") ? Tools.uDouble(soLM.OrderByQtyTU - Tools.uDecimal(soLM.DescFlexField.PrivateDescSeg5)) : (soLM == null ? string.Empty : Tools.uDouble(soLM.OrderByQtyTU - soLM.OrderByQtyTU)));
                                            //新单价
                                            soLineObject["fd_details.fd_price_new"].Value<JArray>().Add(Tools.uDouble(soLM.FinallyPriceTC));
                                            //新金额
                                            soLineObject["fd_details.fd_new_money"].Value<JArray>().Add(Tools.uDouble(TotalMoneyTC));
                                            //新预交货日
                                            DateTime newRequireDate = sOModifySO.RequireDate;

                                            soLineObject["fd_details.fd_new_delivery_date"].Value<JArray>().Add(Tools.uShortDate(newRequireDate));
                                            //新客户品号
                                            soLineObject["fd_details.fd_new_customer_product_code"].Value<JArray>().Add(soLM.CustomerItemNo);
                                            //整行取消
                                            soLineObject["fd_details.fd_line_cancel"].Value<JArray>().Add(string.Empty);
                                            //新赠品量
                                            //soLineObject["fd_details.fd_new_gift_num"].Value<JArray>().Add(string.Empty);
                                            //税率
                                            soLineObject["fd_details.fd_tax_rate"].Value<JArray>().Add(soLM.TaxSchedule != null ? soLM.TaxSchedule.Name : "");
                                            //税前金额
                                            soLineObject["fd_details.fd_net_money"].Value<JArray>().Add(Tools.uDouble(NoTaxMoney));
                                            //税额
                                            soLineObject["fd_details.fd_tax_money"].Value<JArray>().Add(Tools.uDouble(TaxMoney));
                                            //变更原因
                                            soLineObject["fd_details.fd_line_change_reason"].Value<JArray>().Add(string.Empty);
                                            //原品号
                                            //soLineObject["fd_details.fd_old_product_code"].Value<JArray>().Add(soLM.ItemInfo.ItemCode);
                                            //原品名
                                            //soLineObject["fd_details.fd_old_product_name"].Value<JArray>().Add(soLM.ItemInfo.ItemName);
                                            //原单价
                                            soLineObject["fd_details.fd_old_price"].Value<JArray>().Add(soLM == null ? string.Empty : Tools.uDouble(soLM.FinallyPriceTC));
                                            //原预交货日期
                                            DateTime oldRequireDate = soLM.SO.BusinessDate;
                                            foreach (SOShipline sOShipline in soLM.SOShiplines)
                                            {
                                                oldRequireDate = sOShipline.RequireDate;
                                            }
                                            soLineObject["fd_details.fd_old_delivery_date"].Value<JArray>().Add(Tools.uShortDate(oldRequireDate));

                                            //增加这个字段取免费品类型，转换为名称，
                                            string FreeType = Tools.GetGetEnumName("UFIDA.U9.CBO.SCM.Enums.FreeTypeEnum", Tools.uInt(soLM.FreeType.Value));
                                            if (string.IsNullOrWhiteSpace(FreeType))
                                            {
                                                FreeType = "正常订单";
                                            }
                                            soLineObject["fd_details.fd_gift_type"].Value<JArray>().Add(FreeType);
                                        }
                                    }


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
	                                 FROM SM_SOModify AS A Where A.ID = {1}", Tools.uStr(msg.data), head.ID);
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
                            #endregion 销售订单变更单
                            DateTime timeE = DateTime.Now;
                            TimeSpan ts = timeE.Subtract(timeB);
                            int sec = (int)ts.TotalSeconds;
                            Tools.SetLog("调用OA接口【销售订单变更单】单号: " + head.DocNo + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);

                        }
                    }
                }
                else if (head.Status == SOModifyStatusEnum.Openend && head.OriginalData.Status != SOModifyStatusEnum.Openend)
                {
                    DataSet ds1 = new DataSet();
                    string sql = string.Format(@"UPDATE A SET  A.DescFlexField_PubDescSeg16 = '',A.DescFlexField_PrivateDescSeg1='' 
	                                 FROM SM_SOModify AS A Where A.ID = {0}", head.ID);
                    DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                }
            }
        }
    }
}
