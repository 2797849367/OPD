using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.CBO.SCM.Customer;
using UFIDA.U9.CBO.SCM.Item;
using UFIDA.U9.CBO.SCM.Supplier;
using UFIDA.U9.Cust.HanYu.InterfaceLogBP;
using UFIDA.U9.PPR.PurPriceList;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;
using UFSoft.UBF.PL;
using UFSoft.UBF.Util.DataAccess;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    /// <summary>
    /// 供应商新增
    /// </summary>
    public class SupplierInsertedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.CBO.SCM.Supplier.Supplier head = key.GetEntity() as UFIDA.U9.CBO.SCM.Supplier.Supplier;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;
                DateTime timeB = DateTime.Now;

                if (head.MasterOrg != null)
                {
                    Supplier SrcHead = Supplier.Finder.Find("Org = @Org and Code = @Code", new OqlParam(head.MasterOrg.ID), new OqlParam(head.Code));
                    if (SrcHead != null)
                    {
                        if (head.Purchaser == null && SrcHead.Purchaser != null)
                        {
                            DataSet ds1 = new DataSet();
                            string sql = string.Format(@"UPDATE A SET A.Purchaser=isnull((select D.ID FROM CBO_Operators D WHERE D.Code='{0}' and D.Org=A.Org),0) FROM CBO_Supplier A where A.Code='{1}'", SrcHead.Purchaser != null ? SrcHead.Purchaser.Code : "0", head.Code);
                            DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                        }
                        if (head.Department == null && head.Department != null)
                        {
                            DataSet ds1 = new DataSet();
                            string sql = string.Format(@"UPDATE A SET A.Department=isnull((select D.ID FROM CBO_Department D WHERE D.Code='{0}' and D.Org=A.Org),0) FROM CBO_Supplier A where A.Code='{1}'", SrcHead.Department != null ? SrcHead.Department.Code : "0", head.Code);
                            DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                        }
                    }
                }
                //string Code = head.Code.Replace("-", "").Replace("~", "").Replace(".", "");
                //if (!head.Code.Equals(Code))
                //{
                //    Tools.SetLog("组织号: " + head.Org.Code + ",旧供应商编号: " + head.Code + ", 新供应商编号: " + Code, head.GetType().FullName);
                //    DataSet ds1 = new DataSet();
                //    string sql = string.Format(@"UPDATE A SET A.Code='{0}' FROM CBO_Supplier AS A Where A.ID = {1}", Code, head.ID);
                //    DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                //}
                if (string.IsNullOrWhiteSpace(head.PriceListCode))
                {
                    #region 创建厂商价表 
                    #region 厂商价表
                    List<ISV.PM.PurPriceListDTOData> dtoList = new List<ISV.PM.PurPriceListDTOData>();
                    ISV.PM.PurPriceListDTOData dto = new ISV.PM.PurPriceListDTOData();
                    dto.Name = head.Name;
                    dto.Status = 2;
                    dto.IsIncludeTax = false;

                    //	客户
                    dto.Supplier = new Base.DTOs.IDCodeNameDTOData();
                    dto.Supplier.ID = head.ID;
                    dto.Supplier.Code = head.Code;
                    dto.Supplier.Name = head.Name;
                    UFIDA.U9.Base.Currency.Currency currency = UFIDA.U9.Base.Currency.Currency.FindByCode("CNY");
                    if (head.TradeCurrency != null)
                    {
                        currency = head.TradeCurrency;
                    }
                    dto.Currency = new Base.DTOs.IDCodeNameDTOData();
                    dto.Currency.ID = currency.ID;
                    dto.Currency.Code = currency.Code;
                    dto.Currency.Name = currency.Name;
                    dto.Discription = "";
                    #endregion 厂商价表

                    #region 厂商价表行
                    dto.PurPriceLines = new List<ISV.PM.PurPriceLineDTOData>();
                    ISV.PM.PurPriceLineDTOData dtoDataL = new ISV.PM.PurPriceLineDTOData();
                    dtoDataL.DocLineNo = 10;
                    //料品 
                    ItemMaster item = ItemMaster.Finder.Find("Org = @Org and Code = @Code", new OqlParam(head.Org.ID), new OqlParam("99"));
                    if (item == null)
                    {
                        throw new Exception("编号:" + head.Org.Code + "组织找不到编号:99的料品!");
                    }
                    dtoDataL.ItemInfo = new ItemInfoData();
                    dtoDataL.ItemInfo.ItemID = item.ID;
                    dtoDataL.ItemInfo.ItemCode = item.Code;
                    dtoDataL.ItemInfo.ItemName = item.Name;
                    //计价单位 
                    dtoDataL.Uom = new Base.DTOs.IDCodeNameDTOData();
                    dtoDataL.Uom.ID = item.PriceUOM.ID;
                    dtoDataL.Uom.Code = item.PriceUOM.Code;
                    dtoDataL.Uom.Name = item.PriceUOM.Name;
                    //价格
                    dtoDataL.Price = 1;
                    //生效日期
                    dtoDataL.FromDate = Tools.uDateTime("2021-01-01");
                    //失效日期
                    dtoDataL.ToDate = Tools.uDateTime("9999-12-31");

                    dto.PurPriceLines.Add(dtoDataL);
                    dtoList.Add(dto);
                    #endregion 厂商价表行

                    #region 创建厂商价表 
                    UFIDA.U9.ISV.PM.Proxy.CreatePurPriceListSRVProxy Proxy = new ISV.PM.Proxy.CreatePurPriceListSRVProxy();
                    Proxy.PurPriceLists = dtoList;
                    Proxy.TargetOrgCode = head.Org.Code;
                    List<Base.DTOs.IDCodeNameDTOData> rRetList = Proxy.Do(head.Org.ID);
                    if (rRetList != null)
                    {
                        foreach (Base.DTOs.IDCodeNameDTOData rList in rRetList)
                        {
                            PurPriceList salePL = PurPriceList.Finder.FindByID(rList.ID);
                            if (salePL != null)
                            {
                                ////价目表可改
                                //head.IsPriceListModify = true;
                                ////价目表
                                //head.PriceListID = rList.ID;
                                ////价目表编码
                                //head.PriceListCode = rList.Code;
                                ////价目表名称
                                //head.PriceListName = rList.Name;
                                Tools.SetLog("组织号: " + head.Org.Code + ",厂商价表号: " + salePL.Code + ", 厂商价表名称: " + salePL.Name, head.GetType().FullName);

                                DataSet ds1 = new DataSet();
                                string sql = string.Format(@"UPDATE A SET A.PriceListID='{0}',A.PriceListCode='{1}',A.PriceListName='{2}' FROM CBO_Supplier AS A Where A.ID = {3}",
                                    salePL.ID, salePL.Code, salePL.Name, head.ID);
                                DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                            }
                        }
                    }
                    #endregion
                    #endregion 创建厂商价表 
                }

                if (head.MasterOrg != null)
                { 
                    if (head.State == UFIDA.U9.CBO.SCM.Supplier.SupplierStateEnum.Verified)
                    {
                        #region 供应商
                        Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "Supplier");
                        if (DV.Effective.IsEffective)
                        {
                            string FullName = "供应商";

                            IDictionary<string, object> Body = new Dictionary<string, object>();

                            string Url = Tools.ReplaceUrl(DV.Description);
                            string Result = string.Empty;
                            try
                            {
                                Body.Add("createCode", Tools.GetUserCode(head.CreatedBy));
                                Body.Add("orgCode", head.Org.Code);
                                Body.Add("supplierCode", head.Code);
                                Body.Add("createDate", head.CreatedOn.ToString());
                                //发起请求
                                Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                                //转换返回参数
                                Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                                if (Tools.uBool(msg.success))
                                {
                                    if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                    {
                                        //  DataSet ds1 = new DataSet();
                                        //  string sql = string.Format(@"UPDATE A SET  A.DescFlexField_PubDescSeg16 = '核准中',A.DescFlexField_PrivateDescSeg1='{0}' 
                                        //FROM SPR_SalePriceAdjustment AS A Where A.ID = {1}", Tools.uStr(msg.data), head.ID);
                                        //  DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                                    }
                                    Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, Tools.uStr(head.Code), Tools.uStr(head.ID));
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
                                Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.Code), Tools.uStr(head.ID));
                                Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                                Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                                Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                                throw new Exception("OA接口请求错误：" + ex.Message);
                            }
                        }
                        #endregion 供应商
                        DateTime timeE = DateTime.Now;
                        TimeSpan ts = timeE.Subtract(timeB);
                        int sec = (int)ts.TotalSeconds;
                        Tools.SetLog("调用OA接口【供应商】单号: " + head.Code + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);
                    }
                }
            }
        }

    }



    /// <summary>
    /// 供应商Updated
    public class SupplierUpdatedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.CBO.SCM.Supplier.Supplier head = key.GetEntity() as UFIDA.U9.CBO.SCM.Supplier.Supplier;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;
                DateTime timeB = DateTime.Now; 
                //if (head.MasterOrg == null)
                {

                    if (head.State == UFIDA.U9.CBO.SCM.Supplier.SupplierStateEnum.Verified)
                    {
                        #region 供应商
                        Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "Supplier");
                        if (DV.Effective.IsEffective)
                        {
                            string FullName = "供应商";

                            IDictionary<string, object> Body = new Dictionary<string, object>();

                            string Url = Tools.ReplaceUrl(DV.Description);
                            string Result = string.Empty;
                            try
                            {
                                Body.Add("createCode", Tools.GetUserCode(head.CreatedBy));
                                Body.Add("orgCode", head.Org.Code);
                                Body.Add("supplierCode", head.Code);
                                Body.Add("createDate", head.CreatedOn.ToString());
                                //发起请求
                                Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                                //转换返回参数
                                Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                                if (Tools.uBool(msg.success))
                                {
                                    if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                    {
                                        //  DataSet ds1 = new DataSet();
                                        //  string sql = string.Format(@"UPDATE A SET  A.DescFlexField_PubDescSeg16 = '核准中',A.DescFlexField_PrivateDescSeg1='{0}' 
                                        //FROM SPR_SalePriceAdjustment AS A Where A.ID = {1}", Tools.uStr(msg.data), head.ID);
                                        //  DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                                    }
                                    Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, Tools.uStr(head.Code), Tools.uStr(head.ID));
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
                                Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.Code), Tools.uStr(head.ID));
                                Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                                Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                                Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                                throw new Exception("OA接口请求错误：" + ex.Message);
                            }
                        }
                        #endregion 供应商 
                    }
                }
                DateTime timeE = DateTime.Now;
                TimeSpan ts = timeE.Subtract(timeB);
                int sec = (int)ts.TotalSeconds;
                Tools.SetLog("调用WMS接口生产【客户】单号: " + head.Code + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);
            }
        }
    }
}
