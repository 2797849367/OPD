using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.CBO.SCM.Item;
using UFIDA.U9.CBO.SCM.RcvBy;
using UFIDA.U9.CBO.SCM.Supplier;
using UFIDA.U9.CBO.SCM.Warehouse;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;
using UFSoft.UBF.PL;
using UFSoft.UBF.Util.DataAccess;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    /// <summary>
    /// 料品默认值
    /// </summary>
    public class ItemMasterSetDefaltValueExtend : UFSoft.UBF.Eventing.IEventSubscriber
    {
        public void Notify(params object[] args)
        {
            if (args == null || args.Length == 0 || !(args[0] is UFSoft.UBF.Business.EntityEvent))
                return;
            BusinessEntity.EntityKey key = ((UFSoft.UBF.Business.EntityEvent)args[0]).EntityKey;
            if (key == null)
                return;
            UFIDA.U9.CBO.SCM.Item.ItemMaster head = key.GetEntity() as UFIDA.U9.CBO.SCM.Item.ItemMaster;
            if (head == null)
                return;
            #region 三、料品下发时自动带料品分类值插件：
            if (head.SysState == UFSoft.UBF.PL.Engine.ObjectState.Inserted)
            {
                head.PurchaseInfo.ReceiptMode = ReceiptModeEnum.ArriveConfirm;
                head.MrpInfo.IsTraceRequirement = true;
                
                //欧佩德料品档案：  
                //10组织收货原则默认 SHYZ001
                //20组织收货原则默认 SHYZ
                if (head.Org.Code.Equals("10"))
                {
                    RcvBy rcvBy = RcvBy.Finder.Find("Code = @Code and Org.Code=@orgCode", new OqlParam("SHYZ001"), new OqlParam(head.Org.Code));
                    head.PurchaseInfo.ReceiptRule = rcvBy;
                }
                if (head.Org.Code.Equals("20"))
                {
                    RcvBy rcvBy = RcvBy.Finder.Find("Code = @Code and Org.Code=@orgCode", new OqlParam("SHYZ"), new OqlParam(head.Org.Code));
                    head.PurchaseInfo.ReceiptRule = rcvBy;
                }
                if (head.MainItemCategory != null)
                {
                    #region 默认料号存储地点 
                    if (head.Org.Code.Equals("10"))
                    {
                        //分类的开头默认料号存储地点，组织：10 欧佩德组织
                        Warehouse Wh = head.InventoryInfo.Warehouse;
                        //成品
                        if (head.MainItemCategory.Code.StartsWith("101"))
                        {
                            Wh = Warehouse.FindByCode(head.Org, "03");
                        }
                        else
                        if (head.MainItemCategory.Code.StartsWith("102"))
                        {
                            Wh = Warehouse.FindByCode(head.Org, "04");
                        }
                        else
                        if (head.MainItemCategory.Code.StartsWith("103") || head.MainItemCategory.Code.StartsWith("104")
                            || head.MainItemCategory.Code.StartsWith("106") || head.MainItemCategory.Code.StartsWith("107")
                            || head.MainItemCategory.Code.StartsWith("108") || head.MainItemCategory.Code.StartsWith("109"))
                        {
                            Wh = Warehouse.FindByCode(head.Org, "01");
                        }
                        head.InventoryInfo.Warehouse = Wh;
                    }
                    #endregion
                    #region 新增料品的时候按照规则自动生成财务分类  
                    string itemCategoryCode = "";
                    if (head.MainItemCategory.Code.StartsWith("201"))
                    {
                        //主分类 201开头的料品，财务分类编码为 201405
                        itemCategoryCode="201405";
                    }
                    else
                    if (head.MainItemCategory.Code.StartsWith("202"))
                    {
                        //主分类 202开头的料品，财务分类编码为201409
                        itemCategoryCode = "201409"; 
                    }
                    else
                    if (head.MainItemCategory.Code.StartsWith("203"))
                    {
                        //主分类 203开头的料品，财务分类编码为201403
                        itemCategoryCode = "201403"; 
                    }
                    else
                    if (head.MainItemCategory.Code.StartsWith("204") || head.MainItemCategory.Code.StartsWith("205") || head.MainItemCategory.Code.StartsWith("206"))
                    {
                        //主分类 204、205开头的料品，财务分类编码为201411
                        //主分类 204、205、206开头的料品，财务分类编码为201411 
                        itemCategoryCode = "201411"; 
                    }
                    else
                    if (head.MainItemCategory.Code.StartsWith("101"))
                    {
                        //主分类 101开头的料品，财务分类编码为101405
                        itemCategoryCode = "101405"; 
                    }
                    else
                    if (head.MainItemCategory.Code.StartsWith("102"))
                    {
                        //主分类 102开头的料品，财务分类编码为101409
                        itemCategoryCode = "101409"; 
                    }
                    else
                    if (head.MainItemCategory.Code.StartsWith("103") || head.MainItemCategory.Code.StartsWith("104") || head.MainItemCategory.Code.StartsWith("106") || head.MainItemCategory.Code.StartsWith("107"))
                    {
                        //主分类 103、 104、 106、 107开头的料品，料品形态属性为采购件的财务分类编码为101403，其他形态属性的财务分类编码为101409
                        if (head.ItemFormAttribute == ItemTypeAttributeEnum.PurchasePart)
                        {
                            itemCategoryCode = "101403"; 
                        }
                        else
                        {
                            itemCategoryCode = "101409"; 
                        }
                    }
                    else
                    if (head.MainItemCategory.Code.StartsWith("108") || head.MainItemCategory.Code.StartsWith("109"))
                    {
                        itemCategoryCode = "101411";
                        //主分类 108、109开头的料品，财务分类编码为101411 
                    }
                    else
                    if (head.MainItemCategory.Code.StartsWith("401"))
                    {
                        itemCategoryCode = "401405";
                        //主分类 401开头的料品，财务分类编码为 401405 
                    }
                    else
                    if (head.MainItemCategory.Code.StartsWith("402"))
                    {
                        itemCategoryCode = "401409";
                        //主分类 402开头的料品，财务分类编码为401409 
                    }
                    else
                    if (head.MainItemCategory.Code.StartsWith("403"))
                    {
                        itemCategoryCode = "401403";
                        //主分类 403开头的料品，财务分类编码为401403 
                    }
                    else
                    if (head.MainItemCategory.Code.StartsWith("404") || head.MainItemCategory.Code.StartsWith("405") || head.MainItemCategory.Code.StartsWith("406"))
                    {
                        itemCategoryCode = "401411";
                        //主分类 404、405、406开头的料品，财务分类编码为401411 
                    }
                    ItemCategory itemCategory = ItemCategory.Finder.Find("Code='" + itemCategoryCode + "' and Org='" + head.Org.ID.ToString() + "'");
                    if (itemCategory != null)
                    {
                        head.AssetCategory = itemCategory;
                    }
                    //head.AssetCategory = ItemC;
                    //ItemCategoryCross ItemCCross= ItemCategoryCross.Finder.Find(
                    //        "Item = @Item and Code = '@Code'", new OqlParam(head.ID), new OqlParam("101411"));
                    //if ()
                    //{

                    //}

                    #endregion
                    if (head.MasterOrg != null)
                    { 
                    }
                }
            }


            //17  超入比例
            //head.MfgInfo.OverFinishType = OverFinishTypeEnum.Rate;
            //head.MfgInfo.OverRate = Tools.uDecimal(head.MainItemCategory.DescFlexField.PrivateDescSeg17);

            #endregion 
        }
    }


    /// <summary>
    /// 料品新增
    /// </summary>
    public class ItemMasterInsertedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.CBO.SCM.Item.ItemMaster head = key.GetEntity() as UFIDA.U9.CBO.SCM.Item.ItemMaster;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                CreateItemMaster(head);

            }
        }

        #region 料品接口 
        /// <summary>
        /// 料品接口
        /// </summary>
        /// <param name="head"></param>
        public void CreateItemMaster(ItemMaster head)
        {
            #region 料品接口 
            DateTime timeB = DateTime.Now;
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
                    Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                    if (Tools.uBool(msg.success) && msg.data != null)
                    {
                        if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                        {
                            DataSet ds1 = new DataSet();
                            string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg6='{0}' FROM CBO_ItemMaster AS A Where A.ID = {1}", DateTime.Now.ToString(), head.ID);
                            DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                        }
                        Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, Tools.uStr(head.Code), Tools.uStr(head.ID));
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
                    Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.Code), Tools.uStr(head.ID));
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

            #endregion 料品接口
        }
        #endregion 料品接口
         


    }

    /// <summary>
    /// 料品修改
    /// </summary>
    public class ItemMasterUpdatedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.CBO.SCM.Item.ItemMaster head = key.GetEntity() as UFIDA.U9.CBO.SCM.Item.ItemMaster;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;
                 

                if (head.MasterOrg != null)
                {
                    if (head.InventoryInfo.Warehouse != head.InventoryInfo.OriginalData.Warehouse
                        || head.DescFlexField.PrivateDescSeg7 != head.OriginalData.DescFlexField.PrivateDescSeg7
                        || head.DescFlexField.PrivateDescSeg9 != head.OriginalData.DescFlexField.PrivateDescSeg8
                        || head.DescFlexField.PrivateDescSeg9 != head.OriginalData.DescFlexField.PrivateDescSeg9
                        || head.DescFlexField.PrivateDescSeg10 != head.OriginalData.DescFlexField.PrivateDescSeg10 
                        || head.DescFlexField.PrivateDescSeg11 != head.OriginalData.DescFlexField.PrivateDescSeg11
                        || head.MrpInfo.Planer != head.MrpInfo.OriginalData.Planer
                        || head.PurchaseInfo.Buyer != head.PurchaseInfo.OriginalData.Buyer
                        || head.SaleInfo.SalesPerson != head.SaleInfo.OriginalData.SalesPerson

                        || head.MfgInfo.OverRate != head.MfgInfo.OriginalData.OverRate
                        || head.PurchaseInfo.ReceiptRule != head.PurchaseInfo.OriginalData.ReceiptRule)
                    {
                        ItemMaster item = ItemMaster.Finder.Find("Code = @Code and Org.Code = @OrgCode", new OqlParam(head.Code), new OqlParam(head.MasterOrg.Code));
                        if (item != null)
                            CreateOrUpdate(item);
                    }
                }
                else
                {
                    CreateOrUpdate(head);
                }
            }
        }
        /// <summary>
        /// 料品接口
        /// </summary>
        /// <param name="head"></param>
        public void CreateOrUpdate(ItemMaster head)
        {
            #region 料品接口 
            DateTime timeB = DateTime.Now;
            TimeSpan ts1 = new TimeSpan(timeB.Ticks - Tools.uMinDateTime(head.DescFlexField.PrivateDescSeg6).Ticks);

            if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg6) || ts1.TotalSeconds > 3)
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
                        Body.Add("isZeroCost", Tools.uBool(head.DescFlexField.PrivateDescSeg11) ? "Y" : "N"); //私有字段21 是否零成本  同步给OA isZeroCost  (Y  N)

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
                        Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                        if (Tools.uBool(msg.success) && msg.data != null)
                        {
                            if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                            {
                                DataSet ds1 = new DataSet();
                                string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg6='{0}' FROM CBO_ItemMaster AS A Where A.ID = {1}", DateTime.Now.ToString(), head.ID);
                                DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                            }
                            Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, Tools.uStr(head.Code), Tools.uStr(head.ID));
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
                        Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.Code), Tools.uStr(head.ID));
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
    }

    /// <summary>
    /// 料品修改
    /// </summary>
    public class ItemMasterDeletingExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.CBO.SCM.Item.ItemMaster head = key.GetEntity() as UFIDA.U9.CBO.SCM.Item.ItemMaster;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                CreateOrUpdate(head);
            }
        }
        #region 料品接口
        /// <summary>
        /// 料品接口
        /// </summary>
        /// <param name="head"></param>
        public void CreateOrUpdate(ItemMaster head)
        {
            #region 料品接口 
            DateTime timeB = DateTime.Now;
            TimeSpan ts1 = new TimeSpan(timeB.Ticks - Tools.uMinDateTime(head.DescFlexField.PrivateDescSeg6).Ticks);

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
                    ItemInvInfo InvInS = ItemInvInfo.Finder.FindByID(head.InventoryInfoKey.ID);

                    bool IsDelet = true;
                    try
                    {
                        IsDelet = head.InventoryInfo != null;
                    }
                    catch (Exception ex)
                    {
                        IsDelet = false;
                    }


                    Body.Add("userId", Tools.GetUserCode(UFIDA.U9.Base.Context.LoginUser));//修改或创建人工号
                    Body.Add("factoryCode", head.Org.Code); //组织编码
                    Body.Add("factoryName", head.Org.Name); //组织名称  
                    Body.Add("productCode", head.Code); //产品编码
                    Body.Add("productName", head.Name); //产品名称
                    Body.Add("productDesc", head.SPECS); //产品描述
                    Body.Add("productUom", head.InventoryUOM.Code); //单位
                    Body.Add("categoryCode2", head.MainItemCategory.Code); //产品主分类编码
                    Body.Add("productAttribute", head.ItemFormAttribute.Value); //属性
                    Body.Add("isBatch", InvInS.LotParam != null ? "Y" : "N"); //批号管理
                    Body.Add("isCoreMaterial", head.DescFlexField.PrivateDescSeg7.Equals("True") ? "Y" : "N"); //是否关健物料
                    Body.Add("isEnable", head.Effective.IsEffective ? "Y" : "N"); //Y生效 N失效
                    Body.Add("isZeroCost", Tools.uBool(head.DescFlexField.PrivateDescSeg11) ? "Y" : "N"); //私有字段11 是否零成本  同步给OA isZeroCost  (Y  N)


                    List<IDictionary<string, object>> LinesList = new List<IDictionary<string, object>>();
                    ItemMaster.EntityList itemEL = ItemMaster.Finder.FindAll("Code = @Code", new OqlParam(head.Code));
                    if (IsDelet && itemEL != null)
                    {
                        foreach (ItemMaster item in itemEL)
                        {
                            if (item.MasterOrg != null)
                            {
                                IDictionary<string, object> Lines = new Dictionary<string, object>();
                                ItemInvInfo InvInfo = ItemInvInfo.Finder.FindByID(item.InventoryInfoKey.ID);
                                ItemMFGInfo mfgInfo = ItemMFGInfo.Finder.FindByID(item.MfgInfoKey.ID);
                                ItemPurchaseInfo purcInfo = ItemPurchaseInfo.Finder.FindByID(item.PurchaseInfoKey.ID);
                                IsDelet = true;
                                try
                                {
                                    IsDelet = item.InventoryInfo != null;
                                }
                                catch (Exception ex)
                                {
                                    IsDelet = false;
                                }

                                if (InvInfo != null && mfgInfo != null && purcInfo != null)
                                {
                                    Lines.Add("stockroomCode", InvInfo.Warehouse != null ? Tools.uStr(InvInfo.Warehouse.Code) : ""); //默认仓库编码
                                    Lines.Add("stockroomName", InvInfo.Warehouse != null ? Tools.uStr(InvInfo.Warehouse.Name) : ""); //默认仓库名称
                                    Lines.Add("orgCode", item.Org != null ? Tools.uStr(item.Org.Code) : ""); //组织编码
                                    Lines.Add("orgName", item.Org != null ? Tools.uStr(item.Org.Name) : ""); //组织名称
                                    Lines.Add("isScanning", item.DescFlexField.PrivateDescSeg8.Equals("True") ? "Y" : "N"); //是否扫描条码
                                    Lines.Add("overflowRate", Tools.uStr(mfgInfo.OverRate)); //生产超入率
                                    Lines.Add("operateFlag", IsDelet ? "U" : "D"); //操作标识 D-删除  U-更新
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
                    }
                    else
                    {
                        List<CBO.Pub.Controller.OrgRefData> orglist;
                        CBO.Pub.Controller.Proxy.GetSendOrglistProxy getSendOrglistProxy = new CBO.Pub.Controller.Proxy.GetSendOrglistProxy();
                        getSendOrglistProxy.FromOrg = head.Org.ID;
                        getSendOrglistProxy.EntityType = "UFIDA.U9.CBO.SCM.Item.ItemMaster";
                        orglist = getSendOrglistProxy.Do();
                        List<long> list = new List<long>();
                        if (orglist != null)
                        {
                            foreach (CBO.Pub.Controller.OrgRefData orgE in orglist)
                            {
                                if (orgE.Code != "99")
                                {
                                    IDictionary<string, object> Lines = new Dictionary<string, object>();
                                    Lines.Add("stockroomCode", ""); //默认仓库编码
                                    Lines.Add("stockroomName", ""); //默认仓库名称
                                    Lines.Add("orgCode", Tools.uStr(orgE.Code)); //组织编码
                                    Lines.Add("orgName", Tools.uStr(orgE.Name)); //组织名称
                                    Lines.Add("isScanning", head.DescFlexField.PrivateDescSeg8.Equals("True") ? "Y" : "N"); //是否扫描条码
                                    Lines.Add("overflowRate", "0"); //生产超入率
                                    Lines.Add("operateFlag", "D"); //操作标识 D-删除  U-更新
                                    Lines.Add("warrantyDays", "0"); //保质期天数 
                                    Lines.Add("isFreeInspection", head.DescFlexField.PrivateDescSeg9); //是否免税 Y是 N否 
                                    Lines.Add("overIncomingRateText", Tools.uStr(0.ToString("P"))); //采购超入率 3%
                                    Lines.Add("overIncomingRateValue", Tools.uStr(0)); //采购超入率值 0.03
                                    LinesList.Add(Lines);
                                }
                            }
                        }
                    }
                    Body.Add("lines", LinesList);

                     
                    //发起请求
                    Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                    //转换返回参数
                    Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                    if (Tools.uBool(msg.success) && msg.data != null)
                    {
                        if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                        {
                            //DataSet ds1 = new DataSet();
                            //string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg6='{0}' FROM CBO_ItemMaster AS A Where A.ID = {1}", DateTime.Now.ToString(), head.ID);
                            //DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                        }
                        Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, Tools.uStr(head.Code), Tools.uStr(head.ID));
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
                    Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.Code), Tools.uStr(head.ID));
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

            #endregion 料品接口
        }
        #endregion 料品接口
    }
}
