namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using UFSoft.UBF.AopFrame;
    using UFSoft.UBF.Util.Context;
    using System.Data;
    using System.Linq;
    using System.Threading.Tasks;
    using UFIDA.U9.CBO.Pub.Controller;
    using UFIDA.U9.CBO.SCM.Customer;
    using UFIDA.U9.CBO.SCM.Item;
    using UFSoft.UBF.Business;
    using UFSoft.UBF.Eventing;
    using UFSoft.UBF.PL;
    using UFIDA.U9.Cust.HanYu.HanYuBP.InterfaceLogBP;
    using UFIDA.U9.CBO.MFG.BOM;
    using UFIDA.U9.CBO.MFG.Enums;
    using CBO.SCM.Warehouse;
    using PM.Rcv;
    using PM.PO;

    /// <summary>
    /// SubmitDataBP partial 
    /// </summary>	
    public partial class SubmitDataBP
    {
        internal BaseStrategy Select()
        {
            return new SubmitDataBPImpementStrategy();
        }
    }

    #region  implement strategy	
    /// <summary>
    /// Impement Implement
    /// 
    /// </summary>	
    internal partial class SubmitDataBPImpementStrategy : BaseStrategy
    {
        public SubmitDataBPImpementStrategy() { }

        public override object Do(object obj)
        {
            SubmitDataBP bpObj = (SubmitDataBP)obj;
            DateTime timeB = DateTime.Now;
            string err = "True";
            int i = 0;
            if (string.IsNullOrWhiteSpace(bpObj.EntityType))
            {

            }
            else if (bpObj.EntityType.Equals("AllItemMaster"))
            {
                #region All料品 
                Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "ItemMaster");
                if (DV.Effective.IsEffective)
                {
                    string FullName = "料品";
                    //拼接请求Url

                    string Url = Tools.ReplaceUrl(DV.Description); 
                    //string Url = string.Format("{0}/u9/oa/sync/material/createOrUpdate", Tools.GetOAUrl());
                    string Result = string.Empty;
                    ItemMaster.EntityList headEL = ItemMaster.Finder.FindAll("MasterOrg is null and DescFlexField.PrivateDescSeg30!='Y'");
                    foreach (ItemMaster head in headEL)
                    {
                        #region 料品接口    
                        IDictionary<string, object> Body = new Dictionary<string, object>();
                        try
                        {
                            i = i + 1;

                            Body.Add("userId", Tools.GetUserCode(UFIDA.U9.Base.Context.LoginUser));//修改或创建人工号
                            Body.Add("factoryCode", head.Org.Code); //组织编码
                            Body.Add("factoryName", head.Org.Name); //组织名称  
                            Body.Add("productCode", head.Code); //产品编码
                            Body.Add("productName", head.Name); //产品名称
                            Body.Add("productDesc", head.SPECS); //产品描述
                            Body.Add("productUom", head.InventoryUOM.Code); //单位
                            Body.Add("categoryCode2", head.MainItemCategory.Code); //产品主分类编码
                            Body.Add("productAttribute", head.ItemFormAttribute.Value); //属性
                            Body.Add("isBatch", head.InventoryInfo.LotParam != null ? "Y" : "N"); //批号管理
                            Body.Add("isCoreMaterial", head.DescFlexField.PrivateDescSeg7.Equals("True") ? "Y" : "N"); //是否关健物料
                            Body.Add("isEnable", head.Effective.IsEffective ? "Y" : "N"); //Y生效 N失效
                            Body.Add("isZeroCost", Tools.uBool(head.DescFlexField.PrivateDescSeg11) ? "Y" : "N"); //私有字段21 是否零成本  同步给OA isZeroCost  (Y  N)


                            #region MyRegion
                            //List<IDictionary<string, object>> LinesList = new List<IDictionary<string, object>>();

                            //List<CBO.Pub.Controller.OrgRefData> orglist;
                            //CBO.Pub.Controller.Proxy.GetSendOrglistProxy getSendOrglistProxy = new CBO.Pub.Controller.Proxy.GetSendOrglistProxy();
                            //getSendOrglistProxy.FromOrg = head.Org.ID;
                            //getSendOrglistProxy.EntityType = "UFIDA.U9.CBO.SCM.Item.ItemMaster";
                            //orglist = getSendOrglistProxy.Do();
                            //List<long> list = new List<long>();
                            //if (orglist != null)
                            //{
                            //    foreach (CBO.Pub.Controller.OrgRefData orgE in orglist)
                            //    {
                            //        IDictionary<string, object> Lines = new Dictionary<string, object>();

                            //        UFIDA.U9.Base.Organization.Organization srcOrg = UFIDA.U9.Base.Organization.Organization.FindByCode(orgE.Code);
                            //        UFIDA.U9.CBO.SCM.Item.ItemCategory ItemC = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.Find("Code = @Code and Org.Code=@orgCode", new OqlParam(head.MainItemCategory.Code), new OqlParam(srcOrg.Code));

                            //        Warehouse Wh = null;
                            //        if (ItemC == null)
                            //        {
                            //            ItemC = head.MainItemCategory;
                            //        }
                            //        Wh = Warehouse.FindByCode(srcOrg, ItemC.DescFlexField.PrivateDescSeg1);
                            //        if (Wh == null)
                            //        {
                            //        }
                            //        Lines.Add("stockroomCode", Wh != null ? Tools.uStr(Wh.Code) : ""); //默认仓库编码
                            //        Lines.Add("stockroomName", Wh != null ? Tools.uStr(Wh.Name) : ""); //默认仓库名称
                            //        Lines.Add("orgCode", Tools.uStr(srcOrg.Code)); //组织编码
                            //        Lines.Add("orgName", Tools.uStr(srcOrg.Name)); //组织名称
                            //        Lines.Add("isScanning", ItemC.DescFlexField.PrivateDescSeg3.Equals("True") ? "Y" : "N"); //是否扫描条码
                            //        Lines.Add("overflowRate", Tools.uStr(ItemC.DescFlexField.PrivateDescSeg6)); //生产超入率
                            //        Lines.Add("operateFlag", "U"); //操作标识 D-删除  U-更新
                            //        Lines.Add("warrantyDays", Tools.uStr(ItemC.DescFlexField.PrivateDescSeg5)); //保质期天数  
                            //        Lines.Add("isFreeInspection", ItemC.DescFlexField.PrivateDescSeg7); //检验方式

                            //        //超收比例
                            //        decimal PerOfOvertop = 0;
                            //        if (head.PurchaseInfo.ReceiptRule != null)
                            //        {
                            //            PerOfOvertop = head.PurchaseInfo.ReceiptRule.PerOfOvertop;
                            //        }
                            //        Lines.Add("overIncomingRateText", Tools.uStr(PerOfOvertop.ToString("P"))); //采购超入率 3%
                            //        Lines.Add("overIncomingRateValue", Tools.uStr(PerOfOvertop)); //采购超入率值 0.03


                            //        LinesList.Add(Lines);
                            //    }

                            //}

                            //Body.Add("lines", LinesList); 
                            #endregion

                            List<IDictionary<string, object>> LinesList = new List<IDictionary<string, object>>();
                            ItemMaster.EntityList itemEL = ItemMaster.Finder.FindAll("Code = @Code", new OqlParam(head.Code));
                            foreach (ItemMaster item in itemEL)
                            {
                                if (item.MasterOrg != null)
                                {
                                    IDictionary<string, object> Lines = new Dictionary<string, object>();
                                    Lines.Add("stockroomCode", item.InventoryInfo.Warehouse != null ? Tools.uStr(item.InventoryInfo.Warehouse.Code) : ""); //默认仓库编码
                                    Lines.Add("stockroomName", item.InventoryInfo.Warehouse != null ? Tools.uStr(item.InventoryInfo.Warehouse.Name) : ""); //默认仓库名称
                                    Lines.Add("orgCode", item.Org != null ? Tools.uStr(item.Org.Code) : ""); //组织编码
                                    Lines.Add("orgName", item.Org != null ? Tools.uStr(item.Org.Name) : ""); //组织名称
                                    Lines.Add("isScanning", item.DescFlexField.PrivateDescSeg8.Equals("True") ? "Y" : "N"); //是否扫描条码
                                    Lines.Add("overflowRate", Tools.uStr(item.MfgInfo.OverRate)); //生产超入率
                                    Lines.Add("operateFlag", "U"); //操作标识 D-删除  U-更新 
                                    Lines.Add("warrantyDays", item.DescFlexField.PrivateDescSeg10); //保质期天数  
                                    Lines.Add("isFreeInspection", item.DescFlexField.PrivateDescSeg9); //是否免税 Y是 N否 
                                                                                                       //超收比例
                                    decimal PerOfOvertop = 0;
                                    if (item.PurchaseInfo.ReceiptRule != null)
                                    {
                                        PerOfOvertop = item.PurchaseInfo.ReceiptRule.PerOfOvertop;
                                    }
                                    Lines.Add("overIncomingRateText", Tools.uStr(PerOfOvertop.ToString("P"))); //采购超入率 3%
                                    Lines.Add("overIncomingRateValue", Tools.uStr(PerOfOvertop)); //采购超入率值 0.03
                                    LinesList.Add(Lines);
                                }
                            }
                            Body.Add("lines", LinesList);


                            //发起请求
                            Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                            //转换返回参数
                            APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                            if (HanYuBP.InterfaceLogBP.Tools.uBool(msg.success) && msg.data != null)
                            {
                                if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                {
                                    DataSet ds1 = new DataSet();
                                    string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg30='Y' FROM CBO_ItemMaster AS A Where A.ID = {0}", head.ID);
                                    UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                                }
                                //Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, Tools.uStr(head.Code), Tools.uStr(head.ID));
                            }
                            //else if (msg.data != null && !string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                            //{
                            //    //响应失败消息
                            //    throw new Exception(Tools.uStr(msg.data));
                            //}
                            //else
                            //{
                            //    //响应消息
                            //    throw new Exception(Result);
                            //}
                            //Tools.SetLog("OA接口返回请求：" +  Result, head.GetType().FullName);

                            Tools.WriteLogs(timeB, "推送日志", FullName, Url, JsonConvert.SerializeObject(Body), headEL.Count + "/" + i + "", Result);
                        }
                        catch (Exception ex)
                        {
                            //Tools.WriteLogs(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.Code), Tools.uStr(head.ID));

                            Tools.WriteLogs(timeB, "推送日志", FullName, Url, JsonConvert.SerializeObject(Body), headEL.Count + "/" + i + ex.Message, Result);
                            //Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                            //Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                            //Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                            //throw new Exception("OA接口请求错误：" + ex.Message);
                        }
                        #endregion 料品接口
                    }
                    err = err + i;
                }
                #endregion All料品
            }
            else if (bpObj.EntityType.Equals("ItemMaster"))
            {
                #region 料品接口 
                ItemMaster head = ItemMaster.Finder.FindByID(bpObj.EntityID);

                if (head.MasterOrg != null)
                {
                    head = ItemMaster.Finder.Find("Code = @Code and Org.Code = @OrgCode", new OqlParam(head.Code), new OqlParam(head.MasterOrg.Code));
                    if (head == null)
                        head = ItemMaster.Finder.FindByID(bpObj.EntityID);
                }
                //if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg6))
                {
                    #region 料品接口  
                    TimeSpan ts1 = new TimeSpan(timeB.Ticks - Tools.uMinDateTime(head.DescFlexField.PrivateDescSeg6).Ticks);

                    if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg6) || ts1.TotalSeconds > 2)
                    {
                        //if (head.State == ItemStateEnum.) 

                        #region 料品
                        Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "ItemMaster");
                        if (DV.Effective.IsEffective)
                        {
                            string FullName = "料品";
                            IDictionary<string, object> Body = new Dictionary<string, object>();
                            //拼接请求Url

                            string Url = Tools.ReplaceUrl(DV.Description); 
                            //string Url = string.Format("{0}/u9/oa/sync/material/createOrUpdate", Tools.GetOAUrl());
                            string Result = string.Empty;
                            try
                            {

                                Body.Add("userId", Tools.GetUserCode(UFIDA.U9.Base.Context.LoginUser));//修改或创建人工号
                                Body.Add("factoryCode", head.Org.Code); //组织编码
                                Body.Add("factoryName", head.Org.Name); //组织名称  
                                Body.Add("productCode", head.Code); //产品编码
                                Body.Add("productName", head.Name); //产品名称
                                Body.Add("productDesc", head.SPECS); //产品描述
                                Body.Add("productUom", head.InventoryUOM.Code); //单位
                                Body.Add("categoryCode2", head.MainItemCategory.Code); //产品主分类编码
                                Body.Add("productAttribute", head.ItemFormAttribute.Value); //属性
                                Body.Add("isBatch", head.InventoryInfo.LotParam != null ? "Y" : "N"); //批号管理
                                Body.Add("isCoreMaterial", head.DescFlexField.PrivateDescSeg7.Equals("True") ? "Y" : "N"); //是否关健物料
                                Body.Add("isEnable", head.Effective.IsEffective ? "Y" : "N"); //Y生效 N失效
                                Body.Add("isZeroCost", Tools.uBool(head.DescFlexField.PrivateDescSeg11) ? "Y" : "N"); //私有字段11 是否零成本  同步给OA isZeroCost  (Y  N)

                                List<IDictionary<string, object>> LinesList = new List<IDictionary<string, object>>();
                                ItemMaster.EntityList itemEL = ItemMaster.Finder.FindAll("Code = @Code", new OqlParam(head.Code));
                                foreach (ItemMaster item in itemEL)
                                {
                                    if (item.MasterOrg != null)
                                    {
                                        IDictionary<string, object> Lines = new Dictionary<string, object>();
                                        ItemInvInfo InvInfo = ItemInvInfo.Finder.FindByID(item.InventoryInfoKey.ID);
                                        ItemMFGInfo mfgInfo = ItemMFGInfo.Finder.FindByID(item.MfgInfoKey.ID);
                                        ItemPurchaseInfo purcInfo = ItemPurchaseInfo.Finder.FindByID(item.PurchaseInfoKey.ID);
                                 

                                        if (InvInfo != null && mfgInfo != null && purcInfo != null)
                                        {
                                            Lines.Add("stockroomCode", InvInfo.Warehouse != null ? Tools.uStr(InvInfo.Warehouse.Code) : ""); //默认仓库编码
                                            Lines.Add("stockroomName", InvInfo.Warehouse != null ? Tools.uStr(InvInfo.Warehouse.Name) : ""); //默认仓库名称
                                            Lines.Add("orgCode", item.Org != null ? Tools.uStr(item.Org.Code) : ""); //组织编码
                                            Lines.Add("orgName", item.Org != null ? Tools.uStr(item.Org.Name) : ""); //组织名称
                                            Lines.Add("isScanning", item.DescFlexField.PrivateDescSeg8.Equals("True") ? "Y" : "N"); //是否扫描条码
                                            Lines.Add("overflowRate", Tools.uStr(mfgInfo.OverRate)); //生产超入率
                                            Lines.Add("operateFlag",   "U"  ); //操作标识 D-删除  U-更新
                                            Lines.Add("warrantyDays", item.DescFlexField.PrivateDescSeg10); //保质期天数  
                                            Lines.Add("isFreeInspection", item.DescFlexField.PrivateDescSeg9); //是否免税 Y是 N否 

                                            //超收比例
                                            decimal PerOfOvertop = 0;
                                            if (purcInfo.ReceiptRule != null)
                                            {
                                                PerOfOvertop = purcInfo.ReceiptRule.PerOfOvertop;
                                            }
                                            Lines.Add("overIncomingRateText", Tools.uStr(PerOfOvertop.ToString("P"))); //采购超入率 3%
                                            Lines.Add("overIncomingRateValue", Tools.uStr(PerOfOvertop)); //采购超入率值 0.03
                                        }
                                        else
                                        {
                                            Lines.Add("stockroomCode", ""); //默认仓库编码
                                            Lines.Add("stockroomName", ""); //默认仓库名称
                                            Lines.Add("orgCode", item.Org != null ? Tools.uStr(item.Org.Code) : ""); //组织编码
                                            Lines.Add("orgName", item.Org != null ? Tools.uStr(item.Org.Name) : ""); //组织名称
                                            Lines.Add("isScanning", item.DescFlexField.PrivateDescSeg8.Equals("True") ? "Y" : "N"); //是否扫描条码
                                            Lines.Add("overflowRate", "0"); //生产超入率
                                            Lines.Add("operateFlag", "D"); //操作标识 D-删除  U-更新
                                            Lines.Add("warrantyDays", "0"); //保质期天数 
                                            Lines.Add("isFreeInspection", item.DescFlexField.PrivateDescSeg9); //是否免税 Y是 N否 
                                            Lines.Add("overIncomingRateText", Tools.uStr(0.ToString("P"))); //采购超入率 3%
                                            Lines.Add("overIncomingRateValue", Tools.uStr(0)); //采购超入率值 0.03
                                        }

                                        LinesList.Add(Lines);
                                    }
                                }
                                Body.Add("lines", LinesList);


                                //发起请求
                                Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                                //转换返回参数
                                APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                                if (Tools.uBool(msg.success) && msg.data != null)
                                {
                                    if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                    {
                                        DataSet ds1 = new DataSet();
                                        string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg6='{0}' FROM CBO_ItemMaster AS A Where A.ID = {1}", DateTime.Now.ToString(), head.ID);
                                        UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                                    }
                                    Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, FunSV.uStr(head.Code), FunSV.uStr(head.ID));
                                }
                                else if (msg.data != null && !string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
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
                                Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, FunSV.uStr(head.Code), FunSV.uStr(head.ID));
                                Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                                Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                                Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                                throw new Exception("OA接口请求错误：" + ex.Message);
                            }
                        }
                        #endregion
                        DateTime timeE = DateTime.Now;
                        TimeSpan ts = timeE.Subtract(timeB);
                        int sec = (int)ts.TotalSeconds;
                        Tools.SetLog("调用OA接口【料品】单号: " + head.Code + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);
                    }
                    #endregion 料品接口
                }
                #endregion 料品接口
            }
            else if (bpObj.EntityType.Equals("InsertedCustomer"))
            {
                #region 客户接口 
                UFIDA.U9.CBO.SCM.Customer.Customer head = UFIDA.U9.CBO.SCM.Customer.Customer.Finder.FindByID(bpObj.EntityID);

                if (head.State != CustomerStatesEnum.VerifiedCustomer)
                {
                    #region 客户
                    string FullName = "客户";

                    IDictionary<string, object> Body = new Dictionary<string, object>();
                    //拼接请求Url

                    Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "InsertedCustomer");
                    if (DV.Effective.IsEffective)
                    {
                        string Url = Tools.ReplaceUrl(DV.Description); 
                        //string Url = string.Format("{0}/u9/ekp/listen/hy/base/customer/create", Tools.GetERPOAUrl()); 
                        string Result = string.Empty;
                        try
                        {
                            Body.Add("createCode", Tools.GetUserCode(Base.Context.LoginUser));
                            Body.Add("orgCode", head.Org.Code);
                            Body.Add("docNo", head.ID);
                            Body.Add("createDate", head.CreatedOn);

                            //发起请求
                            Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                            //转换返回参数
                            APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                            if (Tools.uBool(msg.success) && msg.data != null)
                            {
                                if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                {
                                    DataSet ds1 = new DataSet();
                                    string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg1='{0}' FROM CBO_Customer AS A Where A.ID = {1}", Tools.uStr(msg.data), head.ID);
                                    UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                                }
                                Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, FunSV.uStr(head.Code), FunSV.uStr(head.ID));
                            }
                            else if (msg.data != null && !string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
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
                            Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, FunSV.uStr(head.Code), FunSV.uStr(head.ID));
                            Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                            Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                            Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                            throw new Exception("OA接口请求错误：" + ex.Message);
                        }
                    }
                    #endregion
                    DateTime timeE = DateTime.Now;
                    TimeSpan ts = timeE.Subtract(timeB);
                    int sec = (int)ts.TotalSeconds;
                    Tools.SetLog("调用OA接口【客户】单号: " + head.Code + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);
                }
                #endregion 客户接口
            }
            else if (bpObj.EntityType.Equals("Customer"))
            {
                #region 客户接口 
                UFIDA.U9.CBO.SCM.Customer.Customer head = UFIDA.U9.CBO.SCM.Customer.Customer.Finder.FindByID(bpObj.EntityID);
                if (head.MasterOrg == null)
                {
                    //TimeSpan ts1 = new TimeSpan(DateTime.Now.Ticks - head.CreatedOn.Ticks);

                    //if (ts1.TotalSeconds > 2)
                    //{
                    if (head.State == CustomerStatesEnum.VerifiedCustomer)
                    {
                        #region 客户
                        Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "Customer");
                        if (DV.Effective.IsEffective)
                        {
                            string FullName = "客户";

                            IDictionary<string, object> Body = new Dictionary<string, object>();
                            //拼接请求Url

                            string Url = Tools.ReplaceUrl(DV.Description); 
                            //string Url = string.Format("{0}/u9/oa/sync/customer/createOrUpdate", Tools.GetOAUrl());
                            string Result = string.Empty;
                            try
                            {
                                List<IDictionary<string, object>> LinesList = new List<IDictionary<string, object>>();
                                foreach (CustomerSite line in head.CustomerSites)
                                {
                                    IDictionary<string, object> data = new Dictionary<string, object>();

                                    data.Add("userId", Tools.GetUserCode(UFIDA.U9.Base.Context.LoginUser));//修改或创建人工号 
                                    data.Add("customerCode", line.Code); //客户位置编码
                                    data.Add("customerShortName", line.Name); //客户简称
                                    data.Add("customerFullName", head.Name); //客户全称
                                    data.Add("salesmanCode", head.Saleser != null ? head.Saleser.Code : ""); //业务员工号
                                    data.Add("salesmanName", head.Saleser != null ? head.Saleser.Name : ""); //业务员姓名
                                    data.Add("taxNo", head.StateTaxNo); //统一社会信用代码
                                    Customer cust = Customer.FindByCode(head.Org, head.DescFlexField.PrivateDescSeg10);
                                    data.Add("companyName", cust != null ? cust.Name : ""); //所属集团
                                    data.Add("contactUser", head.DescFlexField.PubDescSeg2); //联系人
                                    data.Add("email", head.DescFlexField.PrivateDescSeg9); //电子邮箱，比如 example@qq.com
                                    data.Add("contactTel", head.DescFlexField.PubDescSeg3); //联系电话
                                    data.Add("tradeCurrency", head.TradeCurrency != null ? head.TradeCurrency.Code : ""); //交易币种
                                    data.Add("collectionTerm", head.ARConfirmTerm != null ? head.ARConfirmTerm.Name : ""); //应收立账条件
                                    data.Add("taxType", head.TaxSchedule != null ? head.TaxSchedule.Name : ""); //税组合
                                    UFIDA.U9.CBO.FI.SettlementMethod.SettlementMethod SettM = UFIDA.U9.CBO.FI.SettlementMethod.SettlementMethod.FindByCode(head.DescFlexField.PrivateDescSeg14);
                                    data.Add("checkType", SettM != null ? SettM.Name : ""); //结算方式
                                    UFIDA.U9.Base.Location.Country country = UFIDA.U9.Base.Location.Country.FindByCode(head.DescFlexField.PrivateDescSeg11);
                                    data.Add("countryName", country != null ? country.Name : ""); //国家
                                    UFIDA.U9.Base.Location.Province province = UFIDA.U9.Base.Location.Province.FindByCode(head.DescFlexField.PrivateDescSeg12);
                                    data.Add("stateName", province != null ? province.Name : ""); //省
                                    UFIDA.U9.Base.Location.City city = UFIDA.U9.Base.Location.City.FindByCode(head.DescFlexField.PrivateDescSeg13);
                                    data.Add("cityName", city != null ? city.Name : ""); //市 
                                    data.Add("industry", head.TradeCategory != null && head.TradeCategory.Value >= 0 ? UFIDA.U9.CBO.Enums.TradeCategoriesEnum.EnumRes.GetResource(head.TradeCategory.Name) : ""); //行业
                                    data.Add("registeredCapital", head.RegisterCapital.ToString("F0")); //资本额 
                                    data.Add("turnover", head.Turnover.ToString("F0")); //营业额   
                                    data.Add("registeredAddress", head.DescFlexField.PrivateDescSeg7); //注册地址
                                    data.Add("invoiceAddress", head.DescFlexField.PrivateDescSeg4); //发票地址
                                    data.Add("shipAddress", head.DescFlexField.PrivateDescSeg1); //送货地址 
                                    data.Add("isEnable", head.Effective.IsEffective ? "Y" : "N"); //是否生效 
                                    data.Add("erpCustomerCode", head.Code); //客户编码  
                                    LinesList.Add(data);
                                }

                                Body.Add("data", LinesList);//修改或创建人工号 

                                //发起请求
                                Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                                //转换返回参数
                                APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                                if (Tools.uBool(msg.success) && msg.data != null)
                                {
                                    if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                    {
                                        //DataSet ds1 = new DataSet();
                                        //string sql = string.Format(@"UPDATE A SET A.DescFlexField_PubDescSeg10='已审核' FROM CBO_Customer AS A Where A.ID = {0}", head.ID);
                                        //UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                                    }
                                    Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, FunSV.uStr(head.Code), FunSV.uStr(head.ID));
                                }
                                else if (msg.data != null && !string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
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
                                Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, FunSV.uStr(head.Code), FunSV.uStr(head.ID));
                                Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                                Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                                Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                                throw new Exception("OA接口请求错误：" + ex.Message);
                            }
                        }
                        #endregion
                        DateTime timeE = DateTime.Now;
                        TimeSpan ts = timeE.Subtract(timeB);
                        int sec = (int)ts.TotalSeconds;
                        Tools.SetLog("调用OA接口【客户】单号: " + head.Code + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);
                    }
                    //}
                }
                #endregion 客户接口
            }
            else if (bpObj.EntityType.Equals("Receivement"))
            {
                #region 收货单接口 
                err = "False";
                Receivement head = Receivement.Finder.FindByID(bpObj.EntityID);
                if (head != null)
                { 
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
                            Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "DocRetFromMRP");
                            if (DV.Effective.IsEffective)
                            {
                                string FullName = "收货单ToSRM";

                                string InterfaceCode = "ReceiptRecord";
                                string InterfaceName = "批量更新SRM进货单";
                                IDictionary<string, object> Body = new Dictionary<string, object>();
                                string Url = Tools.ReplaceUrl(DV.Description);
                                string Result = string.Empty;
                                try
                                {
                                    IDictionary<string, object> Context = new Dictionary<string, object>();
                                    //语言
                                    Context.Add("CultureName", "zh-CN");
                                    //企业编号
                                    Context.Add("EntCode", UFSoft.UBF.Util.Context.PlatformContext.Current.EnterpriseID);
                                    //组织编号
                                    Context.Add("OrgCode", UFSoft.UBF.Util.Context.PlatformContext.Current.OrgCode);
                                    //U9用户Code
                                    Context.Add("UserCode", UFSoft.UBF.Util.Context.PlatformContext.Current.UserCode);
                                    Body.Add("context", Context);
                                    Body.Add("docClass", "提交SRM收货单");
                                    Body.Add("docNo", head.DocNo);
                                    Body.Add("approvalStatus", "2");
                                    Body.Add("approvalMsg", FullName);
                                    Body.Add("srcID", InterfaceName);
                                    string QueueName = Tools.Getmd5Encrypt(Body) + head.ModifiedOn.ToString("yyyy-MM-dd HH:mm:00");
                                    //if (!QueueName.Equals(Tools.GetQueueName(QueueName)))
                                    {
                                        //发起请求 
                                        Result = Tools.HttpPostU9("U9ERP", "DocRetFromMRP", QueueName, InterfaceCode, InterfaceName, Url, head.DocNo, JsonConvert.SerializeObject(Body), "N", "", 0, "", "");
                                        Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(Result), "", Result, Tools.uStr(head.DocNo), Tools.uStr(head.ID));

                                        err = "True";
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.DocNo), Tools.uStr(head.ID));
                                    Tools.SetLog("SRM请求地址：" + Url, head.GetType().FullName);
                                    Tools.SetLog("SRM请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                                    Tools.SetLog("SRM接口请求错误：" + ex.Message, head.GetType().FullName);
                                    //throw new Exception("SRM接口请求错误：" + ex.Message);
                                }
                            }
                            #endregion 收货单ToSRM
                        }

                        //采购退货单
                        if (head.ReceivementType == UFIDA.U9.CBO.SCM.Enums.ReceivementTypeEnum.PurReturn)
                        {
                            if (head.Status.Value > 3 || (!string.IsNullOrWhiteSpace(head.UnApprovedBy) && (head.Status.Value <= 3)))
                            {
                                #region 退货单ToSRM
                                Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "DocRetFromMRP");
                                if (DV.Effective.IsEffective)
                                {
                                    string FullName = "退货单ToSRM";

                                    string InterfaceCode = "RejectedRecord";
                                    string InterfaceName = "SRM 退货单";
                                    IDictionary<string, object> Body = new Dictionary<string, object>();
                                    //拼接请求Ur 10.1.13.240:9997
                                    string Url = Tools.ReplaceUrl(DV.Description);
                                    //string Url = string.Format("{0}/erp/srm/mq/send", Tools.GetToSRMUrl());
                                    string Result = string.Empty;
                                    try
                                    {
                                        IDictionary<string, object> Context = new Dictionary<string, object>();
                                        //语言
                                        Context.Add("CultureName", "zh-CN");
                                        //企业编号
                                        Context.Add("EntCode", UFSoft.UBF.Util.Context.PlatformContext.Current.EnterpriseID);
                                        //组织编号
                                        Context.Add("OrgCode", UFSoft.UBF.Util.Context.PlatformContext.Current.OrgCode);
                                        //U9用户Code
                                        Context.Add("UserCode", UFSoft.UBF.Util.Context.PlatformContext.Current.UserCode);
                                        Body.Add("context", Context);
                                        Body.Add("docClass", "提交SRM收货单");
                                        Body.Add("docNo", head.DocNo);
                                        Body.Add("approvalStatus", "2");
                                        Body.Add("approvalMsg", FullName);
                                        Body.Add("srcID", InterfaceName);
                                        string QueueName = Tools.Getmd5Encrypt(Body) + head.ModifiedOn.ToString("yyyy-MM-dd HH:mm:00");
                                        //if (!QueueName.Equals(Tools.GetQueueName(QueueName)))
                                        {
                                            //发起请求 
                                            Result = Tools.HttpPostU9("U9ERP", "DocRetFromMRP", QueueName, InterfaceCode, InterfaceName, Url, head.DocNo, JsonConvert.SerializeObject(Body), "N", "", 0, "", "");
                                            Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(Result), "", Result, Tools.uStr(head.DocNo), Tools.uStr(head.ID));

                                            err = "True";
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.DocNo), Tools.uStr(head.ID));
                                        Tools.SetLog("SRM请求地址：" + Url, head.GetType().FullName);
                                        Tools.SetLog("SRM请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                                        Tools.SetLog("SRM接口请求错误：" + ex.Message, head.GetType().FullName);
                                        //throw new Exception("SRM接口请求错误：" + ex.Message); 
                                    }
                                }
                                #endregion 退货单ToSRM
                            }
                        }

                        DateTime timeE = DateTime.Now;
                        TimeSpan ts = timeE.Subtract(timeB);
                        Tools.SetLog("调用OA接口【收货单】单号: " + head.DocNo + ", 耗时: " + ts.TotalSeconds.ToString() + "秒", head.GetType().FullName);
                    } 
                }
                #endregion 收货单接口
            }
            else if (bpObj.EntityType.Equals("HYBOMMaster"))
            {
                #region 工程变更单 
                Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "BOMMaster");
                if (DV.Effective.IsEffective)
                {
                    string FullName = "工程变更单";
                    string Url = Tools.ReplaceUrl(DV.Description);
                    UFIDA.U9.CBO.MFG.BOM.BOMMaster head1 = UFIDA.U9.CBO.MFG.BOM.BOMMaster.Finder.FindByID(bpObj.EntityID);
                    if (head1 == null)
                    {
                        #region 当月数据

                        //string All = "Status=2 and DisableDate>='9999-12-31' and Org.Code='99' and  ModifiedOn>='" + DateTime.Now.ToString("yyyy-MM-01") + "'";
                        string All = "Status=2 and DisableDate>='9999-12-31' and Org.Code='99' and datediff(month, ModifiedOn,GETDATE())<2";
                        UFIDA.U9.CBO.MFG.BOM.BOMMaster.EntityList headEL = UFIDA.U9.CBO.MFG.BOM.BOMMaster.Finder.FindAll(All);
                        foreach (UFIDA.U9.CBO.MFG.BOM.BOMMaster head in headEL)
                        {

                            TimeSpan ts1 = new TimeSpan(timeB.Ticks - Tools.uMinDateTime(head.DescFlexField.PrivateDescSeg1).Ticks);

                            if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg1) || (ts1.TotalSeconds > 10 && head.ModifiedOn > Tools.uMinDateTime(head.DescFlexField.PrivateDescSeg1)))
                            {
                                i = i + 1;
                                #region 工程变更单 
                                IDictionary<string, object> Body = new Dictionary<string, object>();
                                //string.Format("{0}/u9_ekp/flow/req_product/create", Tools.GetOAUrl());
                                string Result = string.Empty;
                                try
                                {
                                    IDictionary<string, object> data = new Dictionary<string, object>();

                                    #region 主表 master
                                    //List<IDictionary<string, object>> masterList = new List<IDictionary<string, object>>();
                                    IDictionary<string, string> master = new Dictionary<string, string>();
                                    string ItemCode = string.Empty;
                                    string ForecastQty = string.Empty;
                                    string ForecastRate = string.Empty;
                                    foreach (DegreePercent Degr in head.DegreePercents)
                                    {
                                        //副产品
                                        if (Degr.ProductType == UFIDA.U9.CBO.MFG.Enums.ProductTypeEnum.ByProduct)
                                        {
                                            ItemCode = Degr.ItemMaster.Code;
                                            ForecastQty = Tools.uDouble(Degr.ForecastQty);
                                            ForecastRate = Tools.uDouble(Degr.CostPercent);
                                        }
                                    }
                                    //创建人
                                    master.Add("CreateOn", Tools.GetUserCode(head.CreatedBy));
                                    //创建日期
                                    master.Add("CreateDate", Tools.uDateTime(head.ModifiedOn).ToString());
                                    //BOM编码
                                    master.Add("PartCode", head.ItemMaster.Code);
                                    //副产品编码
                                    master.Add("ItemCode", ItemCode);
                                    //副产品数量
                                    master.Add("ForecastQty", ForecastQty);
                                    //副产品成本分摊比例
                                    master.Add("ForecastRate", ForecastRate);
                                    master.Add("BomVersion", head.BOMVersionCode);

                                    data.Add("master", master);
                                    #endregion 主表 master

                                    #region 工程变更BOM子项 item
                                    List<IDictionary<string, string>> itemList = new List<IDictionary<string, string>>();
                                    #region MyRegion
                                    foreach (BOMComponent ecnBOMC in head.BOMComponents)
                                    {
                                        //DisableDate 失效日期    9999 - 12 - 31  否 是   否 否   有效性 System.Date
                                        //EffectiveDate   生效日期
                                        // 生效
                                        //子项类型

                                        if (ecnBOMC.IsEffective && ecnBOMC.DisableDate >= Tools.uDateTime("9999-12-30") && ecnBOMC.ACDType != UFIDA.U9.CBO.MFG.Enums.ACDTypeEnum.Disable)
                                        {
                                            if (ecnBOMC.ComponentType == UFIDA.U9.CBO.MFG.Enums.ComponentTypeEnum.StandardComp)
                                            { 
                                                IDictionary<string, string> item = new Dictionary<string, string>();
                                                //创建人
                                                item.Add("CreateOn", Tools.GetUserCode(head.CreatedBy));
                                                //创建日期
                                                item.Add("CreateDate", Tools.uDateTime(ecnBOMC.ModifiedOn).ToString());
                                                //元件序号
                                                item.Add("ItemNo", ecnBOMC.Sequence.ToString());
                                                //元件品号
                                                item.Add("Code", ecnBOMC.ItemMaster.Code);
                                                //元件品
                                                item.Add("Name", ecnBOMC.ItemMaster.Name);
                                                //元件规格
                                                item.Add("Stand", ecnBOMC.ItemMaster.SPECS);
                                                //用量
                                                item.Add("CompQuantity", Tools.uDouble(ecnBOMC.UsageQty));
                                                //损耗率
                                                item.Add("WasteRate", Tools.uDouble(ecnBOMC.Scrap));
                                                //底数
                                                item.Add("BaseQuantity", Tools.uDouble(ecnBOMC.ParentQty));
                                                //插件位置
                                                item.Add("Position", ecnBOMC.Remark);
                                                //单位
                                                item.Add("Unit", ecnBOMC.IssueUOM.Name);
                                                //备注
                                                item.Add("Remark", ecnBOMC.DescFlexField.PrivateDescSeg3);
                                                //材料类型，U9齐套控制为Y,则材料类型为1，齐套控制为N,材料类型为4 
                                                item.Add("Style", ecnBOMC.IsWholeSetIssue ? "1" : "4");
                                                //工艺编号
                                                item.Add("Other1", ecnBOMC.DescFlexField.PrivateDescSeg2);
                                                itemList.Add(item);
                                            }
                                        }
                                    }
                                    #endregion

                                    data.Add("item", itemList);
                                    #endregion 工程变更BOM子项 item

                                    Body.Add("data", data);

                                    //发起请求
                                    Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                                    //转换返回参数
                                    APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                                    if (Tools.uBool(msg.success) && msg.data != null)
                                    {
                                        if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                        {
                                            DataSet ds1 = new DataSet();
                                            string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg1='{0}' FROM CBO_BOMMaster AS A Where A.ID = {1}"
                                            , Tools.uStr(DateTime.Now), head.ID);
                                            UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                                        }
                                        Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, Tools.uStr(head.ItemMaster.Code), Tools.uStr(head.ID));
                                    }
                                    else if (msg.data != null && !string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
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
                                    Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.ItemMaster.Code), Tools.uStr(head.ID));
                                    Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                                    Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                                    Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                                    throw new Exception("OA接口请求错误：" + ex.Message);
                                }
                                #endregion 工程变更单
                            }
                            DateTime timeE = DateTime.Now;
                            TimeSpan ts = timeE.Subtract(timeB);
                            int sec = (int)ts.TotalSeconds;
                            Tools.SetLog("调用OA接口【工程变更单】料号: " + head.ItemMaster.Code + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);
                        }
                        #endregion
                    }
                    else
                    {
                        #region 当前数据

                        string All = "Status=2 and DisableDate>='9999-12-31' and Org.Code='99' and ItemMaster.Code='" + head1.ItemMaster.Code + "'";
                        UFIDA.U9.CBO.MFG.BOM.BOMMaster.EntityList headEL = UFIDA.U9.CBO.MFG.BOM.BOMMaster.Finder.FindAll(All);
                        foreach (UFIDA.U9.CBO.MFG.BOM.BOMMaster head in headEL)
                        {

                            i = i + 1;
                            #region 工程变更单 
                            IDictionary<string, object> Body = new Dictionary<string, object>();
                            //string.Format("{0}/u9_ekp/flow/req_product/create", Tools.GetOAUrl());
                            string Result = string.Empty;
                            try
                            {
                                IDictionary<string, object> data = new Dictionary<string, object>();

                                #region 主表 master
                                //List<IDictionary<string, object>> masterList = new List<IDictionary<string, object>>();
                                IDictionary<string, string> master = new Dictionary<string, string>();
                                string ItemCode = string.Empty;
                                string ForecastQty = string.Empty;
                                string ForecastRate = string.Empty;
                                foreach (DegreePercent Degr in head.DegreePercents)
                                {
                                    //副产品
                                    if (Degr.ProductType == UFIDA.U9.CBO.MFG.Enums.ProductTypeEnum.ByProduct)
                                    {
                                        ItemCode = Degr.ItemMaster.Code;
                                        ForecastQty = Tools.uDouble(Degr.ForecastQty);
                                        ForecastRate = Tools.uDouble(Degr.CostPercent);
                                    }
                                }
                                //创建人
                                master.Add("CreateOn", Tools.GetUserCode(head.CreatedBy));
                                //创建日期
                                master.Add("CreateDate", Tools.uDateTime(head.ModifiedOn).ToString());
                                //BOM编码
                                master.Add("PartCode", head.ItemMaster.Code);
                                //副产品编码
                                master.Add("ItemCode", ItemCode);
                                //副产品数量
                                master.Add("ForecastQty", ForecastQty);
                                //副产品成本分摊比例
                                master.Add("ForecastRate", ForecastRate);
                                master.Add("BomVersion", head.BOMVersionCode);

                                data.Add("master", master);
                                #endregion 主表 master

                                #region 工程变更BOM子项 item
                                List<IDictionary<string, string>> itemList = new List<IDictionary<string, string>>();
                                #region MyRegion
                                foreach (BOMComponent ecnBOMC in head.BOMComponents)
                                {
                                    //DisableDate 失效日期    9999 - 12 - 31  否 是   否 否   有效性 System.Date
                                    //EffectiveDate   生效日期
                                    // 生效
                                    //子项类型
                                    if (ecnBOMC.IsEffective && ecnBOMC.DisableDate >= Tools.uDateTime("9999-12-30") && ecnBOMC.ACDType != UFIDA.U9.CBO.MFG.Enums.ACDTypeEnum.Disable)
                                    {
                                        if (ecnBOMC.ComponentType == UFIDA.U9.CBO.MFG.Enums.ComponentTypeEnum.StandardComp)
                                        {
                                            IDictionary<string, string> item = new Dictionary<string, string>();
                                            //创建人
                                            item.Add("CreateOn", Tools.GetUserCode(head.CreatedBy));
                                            //创建日期
                                            item.Add("CreateDate", Tools.uDateTime(ecnBOMC.ModifiedOn).ToString());
                                            //元件序号
                                            item.Add("ItemNo", ecnBOMC.Sequence.ToString());
                                            //元件品号
                                            item.Add("Code", ecnBOMC.ItemMaster.Code);
                                            //元件品
                                            item.Add("Name", ecnBOMC.ItemMaster.Name);
                                            //元件规格
                                            item.Add("Stand", ecnBOMC.ItemMaster.SPECS);
                                            //用量
                                            item.Add("CompQuantity", Tools.uDouble(ecnBOMC.UsageQty));
                                            //损耗率
                                            item.Add("WasteRate", Tools.uDouble(ecnBOMC.Scrap));
                                            //底数
                                            item.Add("BaseQuantity", Tools.uDouble(ecnBOMC.ParentQty));
                                            //插件位置
                                            item.Add("Position", ecnBOMC.Remark);
                                            //单位
                                            item.Add("Unit", ecnBOMC.IssueUOM.Name);
                                            //备注
                                            item.Add("Remark", ecnBOMC.DescFlexField.PrivateDescSeg3);
                                            //材料类型，U9齐套控制为Y,则材料类型为1，齐套控制为N,材料类型为4 
                                            item.Add("Style", ecnBOMC.IsWholeSetIssue ? "1" : "4");
                                            //工艺编号
                                            item.Add("Other1", ecnBOMC.DescFlexField.PrivateDescSeg2);
                                            itemList.Add(item);
                                        }
                                    }
                                }
                                #endregion

                                data.Add("item", itemList);
                                #endregion 工程变更BOM子项 item

                                Body.Add("data", data);

                                //发起请求
                                Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                                //转换返回参数
                                APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                                if (Tools.uBool(msg.success) && msg.data != null)
                                {
                                    if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                    {
                                        DataSet ds1 = new DataSet();
                                        string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg1='{0}' FROM CBO_BOMMaster AS A Where A.ID = {1}"
                                        , Tools.uStr(DateTime.Now), head.ID);
                                        UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                                    }
                                    Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, Tools.uStr(head.ItemMaster.Code), Tools.uStr(head.ID));
                                }
                                else if (msg.data != null && !string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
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
                                Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.ItemMaster.Code), Tools.uStr(head.ID));
                                Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                                Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                                Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                                throw new Exception("OA接口请求错误：" + ex.Message);
                            }
                            #endregion 工程变更单 
                            DateTime timeE = DateTime.Now;
                            TimeSpan ts = timeE.Subtract(timeB);
                            int sec = (int)ts.TotalSeconds;
                            Tools.SetLog("调用OA接口【工程变更单】料号: " + head.ItemMaster.Code + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);
                        }
                        #endregion
                    }
                    err = err + i;

                }
                #endregion 工程变更单 
            }
            else if (bpObj.EntityType.Equals("BOMMaster"))
            {
                #region BOM母项 
                string FullName = "BOM母项";
                string All = "Status=2 and DisableDate>='9999-12-31' and Org.Code='99' and ModifiedOn>='" + DateTime.Now.ToShortDateString() + "'";
                UFIDA.U9.CBO.MFG.BOM.BOMMaster.EntityList headEL = UFIDA.U9.CBO.MFG.BOM.BOMMaster.Finder.FindAll(All);
                foreach (UFIDA.U9.CBO.MFG.BOM.BOMMaster head in headEL)
                {

                    TimeSpan ts1 = new TimeSpan(timeB.Ticks - Tools.uMinDateTime(head.DescFlexField.PrivateDescSeg1).Ticks);

                    if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg1) || (ts1.TotalSeconds > 10 && head.ModifiedOn > Tools.uMinDateTime(head.DescFlexField.PrivateDescSeg1)))
                    {
                        #region BOM母项 
                        //拼接请求Url 
                        //FLD正式环境bom变更接口：http://10.1.69.225:9002/fld/plm_u9/doc/bom/update；
                        //OPD正式环境bom变更接口：http://10.1.69.225:9001/opd/plm_u9/doc/bom/update
                        //                        http://10.1.69.225:9998/opd/plm_u9/doc/bom/update 
                        //string Url = "http://10.1.69.225:9002/fld/plm_u9/doc/bom/update";

                        //if (head.ItemMaster.MainItemCategory.Code.StartsWith("99"))
                        //{
                        //    Url = string.Format("{0}/plm_u9/doc/bom/update", Tools.GetUrl("FldUrl"));
                        //    //Url = "http://10.1.69.225:9002/fld/plm_u9/doc/bom/update";
                        //}
                        //else
                        //if (head.ItemMaster.MainItemCategory.Code.StartsWith("10"))
                        //{
                        //    Url = string.Format("{0}/plm_u9/doc/bom/update", Tools.GetUrl("OpdUrl"));
                        //    //Url = "http://10.1.69.225:9001/opd/plm_u9/doc/bom/update";
                        //}

                        string Url = string.Format("{0}/plm_u9/doc/bom/update", Tools.GetUrl("FldUrl"));
                        //"http://10.1.69.225:9002/fld/plm_u9/doc/bom/update";

                        if (head.ItemMaster.MainItemCategory.Code.StartsWith("20"))
                        {
                            Url = string.Format("{0}/plm_u9/doc/bom/update", Tools.GetUrl("FldUrl"));
                            //Url = "http://10.1.69.225:9002/fld/plm_u9/doc/bom/update";
                        }
                        else
                        if (head.ItemMaster.MainItemCategory.Code.StartsWith("10"))
                        {
                            Url = string.Format("{0}/plm_u9/doc/bom/update", Tools.GetUrl("OpdUrl"));
                            //Url = "http://10.1.69.225:9001/opd/plm_u9/doc/bom/update";
                        }
                        IDictionary<string, object> Body = new Dictionary<string, object>();
                        //string.Format("{0}/u9_ekp/flow/req_product/create", Tools.GetOAUrl());
                        string Result = string.Empty;
                        try
                        {
                            IDictionary<string, object> data = new Dictionary<string, object>();

                            #region 主表 master
                            //List<IDictionary<string, object>> masterList = new List<IDictionary<string, object>>();
                            IDictionary<string, string> master = new Dictionary<string, string>();
                            string ItemCode = string.Empty;
                            string ForecastQty = string.Empty;
                            string ForecastRate = string.Empty;
                            foreach (DegreePercent Degr in head.DegreePercents)
                            {
                                //副产品
                                if (Degr.ProductType == UFIDA.U9.CBO.MFG.Enums.ProductTypeEnum.ByProduct)
                                {
                                    ItemCode = Degr.ItemMaster.Code;
                                    ForecastQty = Tools.uDouble(Degr.ForecastQty);
                                    ForecastRate = Tools.uDouble(Degr.CostPercent);
                                }
                            }
                            //BOM编码
                            master.Add("PartCode", head.ItemMaster.Code);
                            //副产品编码
                            master.Add("ItemCode", ItemCode);
                            //副产品数量
                            master.Add("ForecastQty", ForecastQty);
                            //副产品成本分摊比例
                            master.Add("ForecastRate", ForecastRate);
                            master.Add("BomVersion", head.BOMVersionCode);

                            data.Add("master", master);
                            #endregion 主表 master

                            #region BOM子项 item
                            List<IDictionary<string, string>> itemList = new List<IDictionary<string, string>>();

                            foreach (BOMComponent ecnBOMC in head.BOMComponents)
                            {
                                if (ecnBOMC.IsEffective && ecnBOMC.DisableDate >= Tools.uDateTime("9999-12-30"))
                                {
                                    if (ecnBOMC.ComponentType == UFIDA.U9.CBO.MFG.Enums.ComponentTypeEnum.StandardComp)
                                    {
                                        IDictionary<string, string> item = new Dictionary<string, string>();

                                        //创建人
                                        item.Add("CreateOn", Tools.GetUserCode(UFIDA.U9.Base.Context.LoginUser));
                                        //创建日期
                                        item.Add("CreateDate", Tools.uDateTime(ecnBOMC.ModifiedOn).ToString());
                                        //用量
                                        item.Add("Quantity", Tools.uDouble(ecnBOMC.UsageQty));
                                        //工艺特征
                                        item.Add("IsCurrent", "1");
                                        //子项类型
                                        item.Add("ComponentType", ecnBOMC.ComponentType.Value == 0 ? "1" : "2");
                                        //生效日期
                                        item.Add("EffectiveDate", Tools.uDateTime(ecnBOMC.EffectiveDate).ToString());
                                        //失效日期
                                        item.Add("DisableDate", Tools.uDateTime(ecnBOMC.DisableDate).ToString());

                                        //元件序号
                                        item.Add("ItemNo", ecnBOMC.Sequence.ToString());
                                        //元件品号
                                        item.Add("Code", ecnBOMC.ItemMaster.Code);
                                        //元件品
                                        item.Add("Name", ecnBOMC.ItemMaster.Name);
                                        //元件规格
                                        item.Add("Stand", ecnBOMC.ItemMaster.SPECS);
                                        //用量
                                        item.Add("CompQuantity", Tools.uDouble(ecnBOMC.UsageQty));
                                        //损耗率
                                        item.Add("WasteRate", Tools.uDouble(ecnBOMC.Scrap));
                                        //底数
                                        item.Add("BaseQuantity", Tools.uDouble(ecnBOMC.ParentQty));
                                        //插件位置
                                        item.Add("Position", ecnBOMC.Remark);
                                        //单位
                                        item.Add("Unit", ecnBOMC.IssueUOM.Name);
                                        //备注
                                        item.Add("Remark", ecnBOMC.DescFlexField.PrivateDescSeg3);
                                        //材料类型，U9齐套控制为Y,则材料类型为1，齐套控制为N,材料类型为4 
                                        item.Add("Style", ecnBOMC.IsWholeSetIssue ? "1" : "4");
                                        //工艺编号
                                        item.Add("Other1", ecnBOMC.DescFlexField.PrivateDescSeg2);
                                        if (ecnBOMC.IsEffective)
                                            itemList.Add(item);
                                    }
                                }
                            }
                            data.Add("item", itemList);
                            #endregion BOM子项 item
                            Body.Add("data", data);

                            //发起请求
                            Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                            //转换返回参数
                            APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                            if (msg.success && msg.data != null)
                            {
                                if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                {
                                    DataSet ds1 = new DataSet();
                                    string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg1='{0}' FROM CBO_BOMMaster AS A Where A.ID = {1}"
                                    , DateTime.Now.ToString(), head.ID);
                                    UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                                }
                                Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, FunSV.uStr(head.ItemMaster.Code), FunSV.uStr(head.ID));
                            }
                            else if (msg.data != null && !string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                            {
                                //响应失败消息
                                throw new Exception(Tools.uStr(msg.data));
                            }
                            else
                            {
                                //响应消息
                                throw new Exception(Result);
                            }

                            err += "BOM母项:【" + head.ItemMaster.Code + "】提交成功!\r\n";
                        }
                        catch (Exception ex)
                        {
                            Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, FunSV.uStr(head.ItemMaster.Code), FunSV.uStr(head.ID));
                            Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                            Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                            Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                            //throw new Exception("OA接口请求错误：" + ex.Message);
                            err += "BOM母项:【" + head.ItemMaster.Code + "】请求报误:" + ex.Message + "\r\n";
                        }
                        #endregion BOM母项 
                    }
                    DateTime timeE = DateTime.Now;
                    TimeSpan ts = timeE.Subtract(timeB);
                    int sec = (int)ts.TotalSeconds;
                    Tools.SetLog("调用OA接口【BOM母项】料号: " + head.ItemMaster.Code + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);
                }
                #endregion BOM母项
            }
            else if (bpObj.EntityType.Equals("ItemCategory"))
            {
                #region 料品分类
                try
                {
                    UFIDA.U9.CBO.SCM.Item.ItemCategory.EntityList headEL = UFIDA.U9.CBO.SCM.Item.ItemCategory.Finder.FindAll("MasterOrg is null");
                    foreach (UFIDA.U9.CBO.SCM.Item.ItemCategory head1 in headEL)
                    {
                        if (head1.CategorySystem.IsStock && head1.Code.Length == 2)
                        { 
                            #region 料品分类2
                            Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "ItemCategory");
                            if (DV.Effective.IsEffective)
                            {
                                string FullName = "料品分类2";

                                IDictionary<string, object> Body = new Dictionary<string, object>();
                                //拼接请求Url

                                string Url = Tools.ReplaceUrl(DV.Description);
                                //string Url = string.Format("{0}/u9/oa/sync/materialCategory/createOrUpdate", Tools.GetOAUrl());
                                string Result = string.Empty;
                                try
                                {
                                    //"userId": "601279", //修改或创建人工号
                                    //"categoryCode": "H01", //分类编码
                                    //"categoryLevel": "1", //分类层级 1 以及分类 2 二级分类 3 三级分类
                                    //"categoryName": "洗涤泵", //分类名称
                                    //"isEnable": "Y" //是否生效
                                    Body.Add("userId", Tools.GetUserCode(UFIDA.U9.Base.Context.LoginUser));
                                    Body.Add("categoryCode", head1.Code);
                                    if (0 < head1.Code.Length && head1.Code.Length <= 2)
                                    {
                                        Body.Add("categoryLevel", 1);
                                    }
                                    else if (2 < head1.Code.Length && head1.Code.Length <= 3)
                                    {
                                        Body.Add("categoryLevel", 2);
                                    }
                                    else if (3 < head1.Code.Length && head1.Code.Length <= 5)
                                    {
                                        Body.Add("categoryLevel", 3);
                                    }
                                    else
                                    {
                                        Body.Add("categoryLevel", 4);
                                    }
                                    Body.Add("categoryName", head1.Name);
                                    Body.Add("isEnable", "Y");
                                    //发起请求
                                    Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));

                                    //转换返回参数
                                    APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                                    if (Tools.uBool(msg.success))
                                    {
                                        Tools.InsertU9Log(DateTime.Now, head1.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, FunSV.uStr(head1.Code), FunSV.uStr(head1.ID));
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
                                    Tools.InsertU9Log(DateTime.Now, head1.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, FunSV.uStr(head1.Code), FunSV.uStr(head1.ID));
                                    Tools.SetLog("OA请求地址：" + Url, head1.GetType().FullName);
                                    Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head1.GetType().FullName);
                                    Tools.SetLog("OA接口请求错误：" + ex.Message, head1.GetType().FullName);
                                    //throw new Exception("OA接口请求错误：" + ex.Message);
                                    err += ex.Message;
                                }
                            }
                            #endregion
                        }
                    }
                    foreach (UFIDA.U9.CBO.SCM.Item.ItemCategory head1 in headEL)
                    {
                        if (head1.CategorySystem.IsStock && head1.Code.Length == 3)
                        {
                            #region 料品分类2
                            Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "ItemCategory");
                            if (DV.Effective.IsEffective)
                            {
                                string FullName = "料品分类4";

                                IDictionary<string, object> Body = new Dictionary<string, object>();
                                //拼接请求Url

                                string Url = Tools.ReplaceUrl(DV.Description); 
                                //string Url = string.Format("{0}/u9/oa/sync/materialCategory/createOrUpdate", Tools.GetOAUrl());
                                string Result = string.Empty;
                                try
                                {
                                    //"userId": "601279", //修改或创建人工号
                                    //"categoryCode": "H01", //分类编码
                                    //"categoryLevel": "1", //分类层级 1 以及分类 2 二级分类 3 三级分类
                                    //"categoryName": "洗涤泵", //分类名称
                                    //"isEnable": "Y" //是否生效
                                    Body.Add("userId", Tools.GetUserCode(UFIDA.U9.Base.Context.LoginUser));
                                    Body.Add("categoryCode", head1.Code);
                                    if (0 < head1.Code.Length && head1.Code.Length <= 2)
                                    {
                                        Body.Add("categoryLevel", 1);
                                    }
                                    else if (2 < head1.Code.Length && head1.Code.Length <= 3)
                                    {
                                        Body.Add("categoryLevel", 2);
                                    }
                                    else if (3 < head1.Code.Length && head1.Code.Length <= 5)
                                    {
                                        Body.Add("categoryLevel", 3);
                                    }
                                    else
                                    {
                                        Body.Add("categoryLevel", 4);
                                    }
                                    Body.Add("categoryName", head1.Name);
                                    Body.Add("isEnable", "Y");
                                    //发起请求
                                    Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));

                                    //转换返回参数
                                    APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                                    if (Tools.uBool(msg.success))
                                    {
                                        Tools.InsertU9Log(DateTime.Now, head1.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, FunSV.uStr(head1.Code), FunSV.uStr(head1.ID));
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
                                    Tools.InsertU9Log(DateTime.Now, head1.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, FunSV.uStr(head1.Code), FunSV.uStr(head1.ID));
                                    Tools.SetLog("OA请求地址：" + Url, head1.GetType().FullName);
                                    Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head1.GetType().FullName);
                                    Tools.SetLog("OA接口请求错误：" + ex.Message, head1.GetType().FullName);
                                    //throw new Exception("OA接口请求错误：" + ex.Message);
                                    err += ex.Message;
                                }
                            }
                            #endregion
                        }
                    }
                    foreach (UFIDA.U9.CBO.SCM.Item.ItemCategory head1 in headEL)
                    {
                        if (head1.CategorySystem.IsStock && head1.Code.Length == 5)
                        {
                            #region 料品分类7
                            Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "ItemCategory");
                            if (DV.Effective.IsEffective)
                            {
                                string FullName = "料品分类7";

                                IDictionary<string, object> Body = new Dictionary<string, object>();
                                //拼接请求Url

                                string Url = Tools.ReplaceUrl(DV.Description); 
                                //string Url = string.Format("{0}/u9/oa/sync/materialCategory/createOrUpdate", Tools.GetOAUrl());
                                string Result = string.Empty;
                                try
                                {
                                    //"userId": "601279", //修改或创建人工号
                                    //"categoryCode": "H01", //分类编码
                                    //"categoryLevel": "1", //分类层级 1 以及分类 2 二级分类 3 三级分类
                                    //"categoryName": "洗涤泵", //分类名称
                                    //"isEnable": "Y" //是否生效
                                    Body.Add("userId", Tools.GetUserCode(UFIDA.U9.Base.Context.LoginUser));
                                    Body.Add("categoryCode", head1.Code);
                                    if (0 < head1.Code.Length && head1.Code.Length <= 2)
                                    {
                                        Body.Add("categoryLevel", 1);
                                    }
                                    else if (2 < head1.Code.Length && head1.Code.Length <= 3)
                                    {
                                        Body.Add("categoryLevel", 2);
                                    }
                                    else if (3 < head1.Code.Length && head1.Code.Length <= 5)
                                    {
                                        Body.Add("categoryLevel", 3);
                                    }
                                    else
                                    {
                                        Body.Add("categoryLevel", 4);
                                    }
                                    Body.Add("categoryName", head1.Name);
                                    Body.Add("isEnable", "Y");
                                    //发起请求
                                    Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));

                                    //转换返回参数
                                    APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                                    if (Tools.uBool(msg.success))
                                    {
                                        Tools.InsertU9Log(DateTime.Now, head1.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, FunSV.uStr(head1.Code), FunSV.uStr(head1.ID));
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
                                    Tools.InsertU9Log(DateTime.Now, head1.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, FunSV.uStr(head1.Code), FunSV.uStr(head1.ID));
                                    Tools.SetLog("OA请求地址：" + Url, head1.GetType().FullName);
                                    Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head1.GetType().FullName);
                                    Tools.SetLog("OA接口请求错误：" + ex.Message, head1.GetType().FullName);
                                    //throw new Exception("OA接口请求错误：" + ex.Message);
                                    err += ex.Message;
                                }
                            }
                            #endregion
                        }
                    }
                    foreach (UFIDA.U9.CBO.SCM.Item.ItemCategory head1 in headEL)
                    {
                        if (head1.CategorySystem.IsStock && head1.Code.Length >5)
                        {
                            #region 料品分类7
                            Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "ItemCategory");
                            if (DV.Effective.IsEffective)
                            {
                                string FullName = "料品分类7";

                                IDictionary<string, object> Body = new Dictionary<string, object>();
                                //拼接请求Url

                                string Url = Tools.ReplaceUrl(DV.Description);
                                //string Url = string.Format("{0}/u9/oa/sync/materialCategory/createOrUpdate", Tools.GetOAUrl());
                                string Result = string.Empty;
                                try
                                {
                                    //"userId": "601279", //修改或创建人工号
                                    //"categoryCode": "H01", //分类编码
                                    //"categoryLevel": "1", //分类层级 1 以及分类 2 二级分类 3 三级分类
                                    //"categoryName": "洗涤泵", //分类名称
                                    //"isEnable": "Y" //是否生效
                                    Body.Add("userId", Tools.GetUserCode(UFIDA.U9.Base.Context.LoginUser));
                                    Body.Add("categoryCode", head1.Code);
                                    if (0 < head1.Code.Length && head1.Code.Length <= 2)
                                    {
                                        Body.Add("categoryLevel", 1);
                                    }
                                    else if (2 < head1.Code.Length && head1.Code.Length <= 3)
                                    {
                                        Body.Add("categoryLevel", 2);
                                    }
                                    else if (3 < head1.Code.Length && head1.Code.Length <= 5)
                                    {
                                        Body.Add("categoryLevel", 3);
                                    }
                                    else
                                    {
                                        Body.Add("categoryLevel", 4);
                                    }
                                    Body.Add("categoryName", head1.Name);
                                    Body.Add("isEnable", "Y");
                                    //发起请求
                                    Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));

                                    //转换返回参数
                                    APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                                    if (Tools.uBool(msg.success))
                                    {
                                        Tools.InsertU9Log(DateTime.Now, head1.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, FunSV.uStr(head1.Code), FunSV.uStr(head1.ID));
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
                                    Tools.InsertU9Log(DateTime.Now, head1.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, FunSV.uStr(head1.Code), FunSV.uStr(head1.ID));
                                    Tools.SetLog("OA请求地址：" + Url, head1.GetType().FullName);
                                    Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head1.GetType().FullName);
                                    Tools.SetLog("OA接口请求错误：" + ex.Message, head1.GetType().FullName);
                                    //throw new Exception("OA接口请求错误：" + ex.Message);
                                    err += ex.Message;
                                }
                            }
                            #endregion
                        }
                    }
                }
                catch (Exception)
                {
                }
                #endregion 料品分类
            }
            else if (bpObj.EntityType.Equals("Warehouse"))
            {
                #region 存储地点
                try
                {
                    Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "Warehouse");
                    if (DV.Effective.IsEffective)
                    {
                        UFIDA.U9.CBO.SCM.Warehouse.Warehouse.EntityList headEL = UFIDA.U9.CBO.SCM.Warehouse.Warehouse.Finder.FindAll("DescFlexField.PrivateDescSeg30!='true'");
                        foreach (CBO.SCM.Warehouse.Warehouse head in headEL)
                        {
                            #region 存储地点 
                            string FullName = "存储地点";

                            IDictionary<string, object> Body = new Dictionary<string, object>();
                            //拼接请求Url

                            string Url = Tools.ReplaceUrl(DV.Description);
                            //string Url = string.Format("{0}/u9/oa/sync/warehouse/createOrUpdate", Tools.GetOAUrl());
                            string Result = string.Empty;
                            try
                            {
                                Body.Add("createId", Tools.GetUserCode(UFIDA.U9.Base.Context.LoginUser));
                                Body.Add("factoryCode", head.Org.Code);
                                Body.Add("factoryName", head.Org.Name);
                                Body.Add("stockroomCode", head.Code);
                                Body.Add("stockroomName", head.Name);
                                Body.Add("keeperCode", head.Manager != null ? head.Manager.Code : "");
                                Body.Add("keeperName", head.Manager != null ? head.Manager.Name : "");
                                Body.Add("isBatch", head.IsLot ? "Y" : "N");
                                Body.Add("isScanning", Tools.uBool(head.DescFlexField.PrivateDescSeg4) ? "Y" : "N");
                                Body.Add("isEnable", head.Effective.IsEffective ? "Y" : "N");
                                Body.Add("stockroomAttr", Tools.uStr(head.DescFlexField.PrivateDescSeg3));
                                //发起请求
                                Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));

                                //转换返回参数
                                APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                                if (Tools.uBool(msg.success))
                                {
                                    Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, head.Code, "");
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
                                Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, head.Code, "");
                                Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                                Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                                Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                                //throw new Exception("OA接口请求错误：" + ex.Message);
                            }
                            #endregion 存储地点
                        }
                    }
                }
                catch (Exception)
                {
                }
                #endregion 存储地点
            }
            else if (bpObj.EntityType.Equals("MO"))
            {
                #region 生产订单
                try
                {
                    Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "MO");
                    if (DV.Effective.IsEffective)
                    {
                        string Result = string.Empty;
                        MO.MO.MO.EntityList headEL =MO.MO.MO.Finder.FindAll("DocState=2 and DescFlexField.PrivateDescSeg30!='true'");
                        foreach (MO.MO.MO head in headEL)
                        {
                            string FullName = "生产订单";
                            IDictionary<string, object> Body = new Dictionary<string, object>();
                            string Url = Tools.ReplaceUrl(DV.Description);
                            try
                            {

                                Body.Add("createBy", Tools.GetUserCode(head.CreatedBy));//创建人或修改人工号
                                Body.Add("factoryCode", head.Org.Code); //组织编码(字段修改时，需要同步)
                                Body.Add("factoryName", head.Org.Name); //组织名称
                                Body.Add("moCode", head.DocNo); //工单号(字段修改时，需要同步)
                                Body.Add("moDate", Tools.uDateTime(head.StartDate).ToString()); //工单日期(字段修改时，需要同步)
                                Body.Add("productCode", head.ItemMaster != null ? head.ItemMaster.Code : ""); //产品编码(字段修改时，需要同步) 
                                Body.Add("productName", head.ItemMaster != null ? head.ItemMaster.Name : ""); //产品名称(字段修改时，需要同步)
                                Body.Add("productDesc", head.ItemMaster != null ? head.ItemMaster.SPECS : ""); //产品描述(字段修改时，需要同步)
                                Body.Add("uom", head.ProductUOM != null ? head.ProductUOM.Code : "");//单位(字段修改时，需要同步)
                                Body.Add("workshopId", head.Department != null ? Tools.uStr(head.Department.ID) : "");//车间记录ID
                                Body.Add("workshopCode", head.Department != null ? head.Department.Code : "");//车间编码
                                Body.Add("workshopName", head.Department != null ? head.Department.Name : "");//车间名称 
                                Body.Add("lineDateId", head.DescFlexField.PrivateDescSeg2);//线别id
                                Body.Add("lineCode", head.DescFlexField.PrivateDescSeg2);//线别编码(字段修改时，需要同步) 
                                Body.Add("lineName", Tools.GetDefineValueName("Z0026", head.DescFlexField.PrivateDescSeg2));//线别名称
                                Body.Add("planQty", head.TotalStartQty.ToString()); //生产数量(字段修改时，需要同步)
                                Body.Add("erpStockInQty", head.TotalRcvQty.ToString()); //ERP已入库量(字段修改时，需要同步)
                                Body.Add("scrapQty", head.TotalScrapQty.ToString()); //已报废量(字段修改时，需要同步) 

                                Body.Add("moStatus", head.TotalStartQty > 0 ? (head.DocState == UFIDA.U9.MO.Enums.MOStateEnum.Released ? "2" : "3") : "Y"); //工单状态 2 生产中 3 已完工(字段修改时，需要同步)

                                Body.Add("remark", head.MOMemos.Count > 0 ? head.MOMemos[0].Description : ""); //备注(字段修改时，需要同步)  
                                Body.Add("workDeptCode", head.Department != null ? head.Department.Code : "");  //生产部门编码(字段修改时，需要同步)


                                List<IDictionary<string, object>> LinesList = new List<IDictionary<string, object>>();
                                foreach (MO.MO.MOPickList item in head.MOPickLists)
                                {
                                    if (!item.IsPhantomPart)
                                    {
                                        IDictionary<string, object> Lines = new Dictionary<string, object>();
                                        Lines.Add("moCode", head.DocNo); //工单号(字段修改时，需要同步) 
                                        Lines.Add("materialType", item.IssueStyle.Value); //物料类型(字段修改时，需要同步) 
                                        Lines.Add("materialCode", item.ItemMaster.Code); //物料编码(字段修改时，需要同步) 
                                        Lines.Add("materialName", item.ItemMaster.Name); //物料名称(字段修改时，需要同步) 
                                        Lines.Add("materialDesc", item.ItemMaster.SPECS); //物料描述(字段修改时，需要同步) 
                                        Lines.Add("materialUom", item.IssueUOM != null ? item.IssueUOM.Code : ""); //单位(字段修改时，需要同步) 
                                        Lines.Add("techCode", item.DescFlexField.PrivateDescSeg3); //工艺编号(字段修改时，需要同步) 
                                        Lines.Add("techName", Tools.GetDefineValueName("GYTZ", item.DescFlexField.PrivateDescSeg3)); //工艺名称(字段修改时，需要同步) 
                                        Lines.Add("requirementQty", item.ActualReqQty); //需领用数量(字段修改时，需要同步) 
                                        Lines.Add("stockroomCode", item.SupplyWh != null ? item.SupplyWh.Code : ""); //仓库编码(字段修改时，需要同步) 
                                        Lines.Add("stockroomName", item.SupplyWh != null ? item.SupplyWh.Name : ""); //仓库名称(字段修改时，需要同步) 
                                        Lines.Add("isUsedQty", item.IssuedQty); //已领用数量(字段修改时，需要同步) 
                                        Lines.Add("minNeedQty", item.STDReqQty); //最少领用量(字段修改时，需要同步) 
                                        Lines.Add("isEnable", "Y"); // 是否启用 Y 启用 N 禁用(字段修改时，需要同步)
                                        Lines.Add("replaceFlag", item.IsSubstitute ? "Y" : "N"); //取替代标识(字段修改时，需要同步) 
                                        Lines.Add("replaceMaterial", item.SubstitutedItem != null ? item.SubstitutedItem.Code : ""); //被取替代物料(字段修改时，需要同步) 
                                        Lines.Add("u9LineNum", Tools.uStr(item.DocLineNO)); //被取替代数量(字段修改时，需要同步)  
                                        LinesList.Add(Lines);
                                    }

                                }
                                Body.Add("lines", LinesList);

                                //发起请求
                                Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));

                                //转换返回参数
                                APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                                if (Tools.uBool(msg.success))
                                {
                                    Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, head.DocNo, "");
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
                                Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, head.DocNo, "");
                                Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                                Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                                Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                                //throw new Exception("OA接口请求错误：" + ex.Message);
                            }
                        }
                    }
                }
                catch (Exception)
                {
                }
                #endregion 生产订单
            }
            else if (bpObj.EntityType.Equals("AllCustItem"))
            {
                #region All客户料品 
                Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "CustomerItem");
                if (DV.Effective.IsEffective)
                {
                    string FullName = "客户-料品交叉";
                    //拼接请求Url

                    string Url = Tools.ReplaceUrl(DV.Description); 
                    //string Url = string.Format("{0}/u9/oa/sync/material/createOrUpdate", Tools.GetOAUrl());
                    string Result = string.Empty;
                    CustomerItem.EntityList headEL = CustomerItem.Finder.FindAll("DescFlexField.PrivateDescSeg1!='Y'");
                    foreach (CustomerItem head in headEL)
                    {
                        #region 客户-料品交叉   
                        IDictionary<string, object> Body = new Dictionary<string, object>();
                        //拼接请求Url
                        Result = string.Empty;
                        try
                        {
                            Body.Add("createCode", Tools.GetUserCode(UFIDA.U9.Base.Context.LoginUser));//修改或创建人工号
                            Body.Add("id", head.ID.ToString()); //ID 
                                                                //发起请求
                            Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                            //转换返回参数
                            APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                            if (Tools.uBool(msg.success) && msg.data != null)
                            {
                                if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                {
                                    DataSet ds1 = new DataSet();
                                    string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg1='{0}' FROM CBO_CustomerItem AS A Where A.ID = {1}", DateTime.Now.ToString(), head.ID);
                                    UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                                }
                                Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, Tools.uStr(head.CustomerItemCode), Tools.uStr(head.ID));
                            }
                            else if (msg.data != null && !string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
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
                            Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.CustomerItemCode), Tools.uStr(head.ID));
                            Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                            Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                            Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                            //throw new Exception("OA接口请求错误：" + ex.Message);
                        }
                        DateTime timeE = DateTime.Now;
                        TimeSpan ts = timeE.Subtract(timeB);
                        int sec = (int)ts.TotalSeconds;
                        Tools.SetLog("调用OA接口【客户-料品交叉】单号: " + head.CustomerItemCode + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);
                        #endregion 客户-料品交叉

                    }
                    err = err + i;
                }
                #endregion All客户料品
            }
            else if (bpObj.EntityType.Equals("AllCust"))
            {
                #region All客户
                Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "Customer");
                if (DV.Effective.IsEffective)
                {
                    string FullName = "客户";
                    //拼接请求Url

                    string Url = Tools.ReplaceUrl(DV.Description); 
                    //string Url = string.Format("{0}/u9/oa/sync/material/createOrUpdate", Tools.GetOAUrl());
                    string Result = string.Empty;
                    Customer.EntityList headEL = Customer.Finder.FindAll("MasterOrg is null");
                    foreach (Customer head in headEL)
                    {
                        #region 客户

                        IDictionary<string, object> Body = new Dictionary<string, object>();
                        //拼接请求Url 
                        Result = string.Empty;
                        try
                        {
                            List<IDictionary<string, object>> LinesList = new List<IDictionary<string, object>>();
                            foreach (CustomerSite line in head.CustomerSites)
                            {
                                IDictionary<string, object> data = new Dictionary<string, object>();

                                data.Add("userId", Tools.GetUserCode(UFIDA.U9.Base.Context.LoginUser));//修改或创建人工号 
                                data.Add("customerCode", line.Code); //客户位置编码
                                data.Add("customerShortName", line.Name); //客户简称
                                data.Add("customerFullName", head.Name); //客户全称
                                data.Add("salesmanCode", head.Saleser != null ? head.Saleser.Code : ""); //业务员工号
                                data.Add("salesmanName", head.Saleser != null ? head.Saleser.Name : ""); //业务员姓名
                                data.Add("taxNo", head.StateTaxNo); //统一社会信用代码
                                Customer cust = Customer.FindByCode(head.Org, head.DescFlexField.PrivateDescSeg10);
                                data.Add("companyName", cust != null ? cust.Name : ""); //所属集团
                                data.Add("contactUser", head.DescFlexField.PubDescSeg2); //联系人
                                data.Add("email", head.DescFlexField.PrivateDescSeg9); //电子邮箱，比如 example@qq.com
                                data.Add("contactTel", head.DescFlexField.PubDescSeg3); //联系电话
                                data.Add("tradeCurrency", head.TradeCurrency != null ? head.TradeCurrency.Code : ""); //交易币种
                                data.Add("collectionTerm", head.ARConfirmTerm != null ? head.ARConfirmTerm.Name : ""); //应收立账条件
                                data.Add("taxType", head.TaxSchedule != null ? head.TaxSchedule.Name : ""); //税组合
                                UFIDA.U9.CBO.FI.SettlementMethod.SettlementMethod SettM = UFIDA.U9.CBO.FI.SettlementMethod.SettlementMethod.FindByCode(head.DescFlexField.PrivateDescSeg14);
                                data.Add("checkType", SettM != null ? SettM.Name : ""); //结算方式
                                UFIDA.U9.Base.Location.Country country = UFIDA.U9.Base.Location.Country.FindByCode(head.DescFlexField.PrivateDescSeg11);
                                data.Add("countryName", country != null ? country.Name : ""); //国家
                                UFIDA.U9.Base.Location.Province province = UFIDA.U9.Base.Location.Province.FindByCode(head.DescFlexField.PrivateDescSeg12);
                                data.Add("stateName", province != null ? province.Name : ""); //省
                                UFIDA.U9.Base.Location.City city = UFIDA.U9.Base.Location.City.FindByCode(head.DescFlexField.PrivateDescSeg13);
                                data.Add("cityName", city != null ? city.Name : ""); //市 
                                data.Add("industry", head.TradeCategory != null && head.TradeCategory.Value >= 0 ? UFIDA.U9.CBO.Enums.TradeCategoriesEnum.EnumRes.GetResource(head.TradeCategory.Name) : ""); //行业
                                data.Add("registeredCapital", head.RegisterCapital.ToString("F0")); //资本额 
                                data.Add("turnover", head.Turnover.ToString("F0")); //营业额   
                                data.Add("registeredAddress", head.DescFlexField.PrivateDescSeg7); //注册地址
                                data.Add("invoiceAddress", head.DescFlexField.PrivateDescSeg4); //发票地址
                                data.Add("shipAddress", head.DescFlexField.PrivateDescSeg1); //送货地址 
                                data.Add("isEnable", head.Effective.IsEffective ? "Y" : "N"); //是否生效 
                                data.Add("erpCustomerCode", head.Code); //客户编码  
                                LinesList.Add(data);
                            }

                            Body.Add("data", LinesList);//修改或创建人工号 

                            //发起请求
                            Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                            //转换返回参数
                            i = i + 1;
                            APIPackModel msg = JsonConvert.DeserializeObject<APIPackModel>(Result);
                            if (Tools.uBool(msg.success) && msg.data != null)
                            {
                                if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                {
                                    //DataSet ds1 = new DataSet();
                                    //string sql = string.Format(@"UPDATE A SET A.DescFlexField_PubDescSeg10='已审核' FROM CBO_Customer AS A Where A.ID = {0}", head.ID);
                                    //UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), sql, null, out ds1);
                                }
                                err = err + "【" + head.Code + "】";
                                Tools.WriteLogs(timeB, "推送日志", FullName, Url, JsonConvert.SerializeObject(Body), headEL.Count + "/" + i + "", Result);
                            }
                            else if (msg.data != null && !string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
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
                            Tools.WriteLogs(timeB, "推送日志", FullName, Url, JsonConvert.SerializeObject(Body), headEL.Count + "/" + i + ex.Message, Result);
                            //Tools.InsertU9Log(DateTime.Now, head.Org.Code, Url, FullName, UFIDA.U9.Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, FunSV.uStr(head.Code), FunSV.uStr(head.ID));
                            //Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                            //Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                            //Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                            //throw new Exception("OA接口请求错误：" + ex.Message);
                        }
                        #endregion
                    }
                }
                #endregion All客户
            }
            else
            {
                throw new Exception("OA接口请求错误：没有这个类型");
            }
            return err;
        }
    }
    #endregion
}