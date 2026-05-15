using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.CBO.HR.Operator;
using UFIDA.U9.CBO.MFG.CO;
using UFIDA.U9.CBO.Pub.Controller;
using UFIDA.U9.CBO.SCM.Customer;
using UFIDA.U9.CBO.SCM.Item;
using UFIDA.U9.CBO.SCM.Supplier;
using UFIDA.U9.CBO.SCM.Warehouse;
using UFIDA.U9.Cust.HanYu.InterfaceLogBP;
using UFIDA.U9.SPR.SalePriceList;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;
using UFSoft.UBF.PL;
using UFSoft.UBF.Util.DataAccess;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    /// <summary>
    /// 客户
    /// </summary>
    public class CustomerInsertedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.CBO.SCM.Customer.Customer head = key.GetEntity() as UFIDA.U9.CBO.SCM.Customer.Customer;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                if (head.MasterOrg != null)
                {
                    Customer SrcHead = Customer.Finder.Find("Org = @Org and Code = @Code", new OqlParam(head.MasterOrg.ID), new OqlParam(head.Code));
                    if (SrcHead != null)
                    {
                        if (head.Saleser == null && SrcHead.Saleser != null)
                        {
                            DataSet ds1 = new DataSet();
                            string sql = string.Format(@"UPDATE A SET A.Saleser=isnull((select D.ID FROM CBO_Operators D WHERE D.Code='{0}' and D.Org=A.Org),0) FROM CBO_Customer A where A.Code='{1}'", SrcHead.Saleser != null ? SrcHead.Saleser.Code : "0", head.Code);
                            DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                        }
                        if (head.Department == null && head.Department != null)
                        {
                            DataSet ds1 = new DataSet();
                            string sql = string.Format(@"UPDATE A SET A.Department=isnull((select D.ID FROM CBO_Department D WHERE D.Code='{0}' and D.Org=A.Org),0) FROM CBO_Customer A where A.Code='{1}'", SrcHead.Department != null ? SrcHead.Department.Code : "0", head.Code);
                            DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                        }
                    }
                }
                if (head.Org.Code.Equals("10") && head.WH == null)
                {
                    #region 客户档案新增自动生成客户仓

                    //3.3 客户档案新增自动生成客户仓 
                    //客户下发到欧佩德组织的时候自动生成对应客户的存储地点
                    //3.3.2 客开逻辑
                    //控制组织：欧佩德组织（组织编码：10）
                    //客户档案下发到欧佩德组织（10）时，自动生成存储地点，存储地点编码、名称与客户编码、名称保持一致，私有字段1默认是（布尔型），将客户写入私有字段2，不启用批号管理，存储类型为收发
                    //将生成的存储地点自动绑定到成本域（100）
                    Warehouse Wh = Warehouse.FindByCode(head.Org, head.Code);
                    if (Wh == null)
                    {
                        using (ISession session = Session.Open())
                        {
                            #region 存储地点
                            Wh = Warehouse.Create();
                            Wh.Org = head.Org;
                            Wh.Code = head.Code;
                            Wh.Name = head.Name;
                            Wh.ShortName = head.ShortName;
                            Wh.Effective = head.Effective;
                            //位置属性
                            Wh.LocationType = UFIDA.U9.CBO.SCM.Warehouse.LocationTypeEnum.Normal;
                            //普通/露天仓
                            Wh.NormalWhType = UFIDA.U9.CBO.SCM.Warehouse.NormalWhTypeEnum.Inventory;
                            //寄外仓
                            //Wh.OutboundType = UFIDA.U9.CBO.SCM.Warehouse.OutboundTypeEnum.ConsignSell;
                            //Customer	默认客户
                            //Wh.Customer = head;
                            //StorageType	存储类型
                            Wh.StorageType = CBO.Enums.StorageTypeEnum.Useable;

                            Wh.IsLot = true;
                            Wh.DescFlexField = new Base.FlexField.DescFlexField.DescFlexSegments();
                            Wh.DescFlexField.PrivateDescSeg1 = "True";
                            Wh.DescFlexField.PrivateDescSeg2 = head.Code;

                            #endregion 存储地点

                            #region 存储地点-存储类型交叉表
                            WhStorageType WhType;
                            //WaitCheck 待检  0
                            WhType = WhStorageType.Create(Wh);
                            //存储类型
                            WhType.StorageType = CBO.Enums.StorageTypeEnum.WaitCheck;
                            //可用类型  None :可收发
                            WhType.NetableType = NetableTypeEnum.None;
                            //可收发
                            WhType.IsCanRcvShip = true;

                            //OnChecking 在检  1
                            WhType = WhStorageType.Create(Wh);
                            //存储类型
                            WhType.StorageType = CBO.Enums.StorageTypeEnum.OnChecking;
                            //可用类型  None :可收发
                            WhType.NetableType = NetableTypeEnum.None;
                            //可收发
                            WhType.IsCanRcvShip = true;

                            //Reject 不合格 2
                            WhType = WhStorageType.Create(Wh);
                            //存储类型
                            WhType.StorageType = CBO.Enums.StorageTypeEnum.Reject;
                            //可用类型  None :可收发
                            WhType.NetableType = NetableTypeEnum.None;
                            //可收发
                            WhType.IsCanRcvShip = true;

                            //Wasted 报废  3
                            WhType = WhStorageType.Create(Wh);
                            //存储类型
                            WhType.StorageType = CBO.Enums.StorageTypeEnum.Wasted;
                            //可用类型  None :可收发
                            WhType.NetableType = NetableTypeEnum.None;
                            //可收发
                            WhType.IsCanRcvShip = true;

                            //Useable 可用  4
                            WhType = WhStorageType.Create(Wh);
                            //存储类型
                            WhType.StorageType = CBO.Enums.StorageTypeEnum.Useable;
                            //可用类型  None :可收发
                            WhType.NetableType = NetableTypeEnum.None;
                            //可收发
                            WhType.IsCanRcvShip = true;

                            //Frozen 冻结  5
                            WhType = WhStorageType.Create(Wh);
                            //存储类型
                            WhType.StorageType = CBO.Enums.StorageTypeEnum.Frozen;
                            //可用类型  None :可收发
                            WhType.NetableType = NetableTypeEnum.None;
                            //可收发
                            WhType.IsCanRcvShip = true;

                            //Returned 退回  6
                            WhType = WhStorageType.Create(Wh);
                            //存储类型
                            WhType.StorageType = CBO.Enums.StorageTypeEnum.Returned;
                            //可用类型  None :可收发
                            WhType.NetableType = NetableTypeEnum.None;
                            //可收发
                            WhType.IsCanRcvShip = true;

                            //WaitReWork 待返工 7
                            WhType = WhStorageType.Create(Wh);
                            //存储类型
                            WhType.StorageType = CBO.Enums.StorageTypeEnum.WaitReWork;
                            //可用类型  None :可收发
                            WhType.NetableType = NetableTypeEnum.None;
                            //可收发
                            WhType.IsCanRcvShip = true;

                            #endregion 存储地点-存储类型交叉表

                            session.Commit();
                        }

                        Wh = Warehouse.FindByCode(head.Org, head.Code);
                        if (Wh != null)
                        {
                            UFIDA.U9.CBO.MFG.CO.CostField CostF = CostField.Finder.Find("Org = @Org and Code = '@Code'", new OqlParam(head.Org.ID), new OqlParam("100"));
                            if (CostF != null)
                            {
                                //using (ISession session = Session.Open())
                                //{
                                //    //成本域 
                                //    CostFieldObject CostFObject = CostF.CostFieldObjects.AddNew();
                                //    //CostFieldObject CostFObject = CostFieldObject.Create(CostF);
                                //    CostFObject.Org = head.Org;
                                //    //CostFObject.OwnerOrg
                                //    //CostFObject.OwnerOrg = head.Org;
                                //    CostFObject.Warehouse = Wh;
                                //    session.Commit();
                                //} 
                                DataSet ds1 = new DataSet();
                                string MaxIDSQL = string.Format(@"select max(ID) as MaxID from CBO_CostFieldObject");
                                object objMaxID = 0;
                                DataAccessor.RunSQL(DataAccessor.GetConn(), MaxIDSQL, null, out objMaxID);
                                object MaxID = Convert.ToInt64(objMaxID) + 1;

                                string sql = string.Format(@"INSERT INTO dbo.CBO_CostFieldObject(ID,CreatedOn,CreatedBy,ModifiedOn,ModifiedBy,SysVersion,Org,OwnerOrg,Warehouse,CostField)VALUES({0},GETDATE(),'{1}',GETDATE(),'{1}',0,{2},NULL,{3},{4})", MaxID, head.CreatedBy, head.Org.ID, Wh.ID, CostF.ID);
                                DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                            }
                        }
                    }
                    if (Wh != null)
                    {
                        DataSet ds1 = new DataSet();
                        string sql = string.Format(@"UPDATE A SET A.WH={0} FROM CBO_Customer AS A Where A.ID={1}", Wh.ID, head.ID);
                        DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                    }
                    #endregion 
                }
                 
                if (string.IsNullOrWhiteSpace(head.PriceListCode))
                {
                    #region 创建销售价表 
                    #region 销售价表
                    List<ISV.SM.SalePriceListDTOData> dtoList = new List<ISV.SM.SalePriceListDTOData>();
                    ISV.SM.SalePriceListDTOData dto = new ISV.SM.SalePriceListDTOData();
                    dto.Org = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                    dto.Org.ID = head.Org.ID;
                    dto.Org.Code = head.Org.Code;
                    dto.Org.Name = head.Org.Name;
                    dto.Name = head.ShortName;
                    dto.Status = 2;
                    dto.IsIncludeTax = false;
                    UFIDA.U9.Base.Currency.Currency currency = UFIDA.U9.Base.Currency.Currency.FindByCode("CNY");
                    if (head.TradeCurrency != null)
                    {
                        currency = head.TradeCurrency;
                    }
                    dto.Currency = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                    dto.Currency.ID = currency.ID;
                    dto.Currency.Code = currency.Code;
                    dto.Currency.Name = currency.Name;
                    dto.Discription = "";
                    dto.DescFlexField = new Base.FlexField.DescFlexField.DescFlexSegmentsData();
                    dto.DescFlexField.PrivateDescSeg1 = head.Code;
                    #endregion 销售价表

                    #region 销售价表行
                    dto.SalePriceLines = new List<ISV.SM.SalePriceLineDTOData>();
                    ISV.SM.SalePriceLineDTOData dtoDataL = new ISV.SM.SalePriceLineDTOData();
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
                    dtoDataL.Uom = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                    dtoDataL.Uom.ID = item.PriceUOM.ID;
                    dtoDataL.Uom.Code = item.PriceUOM.Code;
                    dtoDataL.Uom.Name = item.PriceUOM.Name;
                    //价格
                    dtoDataL.Price = 1;
                    //	客户
                    dtoDataL.Customer = new CBO.Pub.Controller.CommonArchiveDataDTOData();
                    dtoDataL.Customer.ID = head.ID;
                    dtoDataL.Customer.Code = head.Code;
                    dtoDataL.Customer.Name = head.Name;
                    //生效日期
                    dtoDataL.FromDate = Tools.uDateTime("2000-01-01");
                    //失效日期
                    dtoDataL.ToDate = Tools.uDateTime("9999-12-31");

                    dto.SalePriceLines.Add(dtoDataL);
                    dtoList.Add(dto);
                    #endregion 销售价表行

                    #region 创建销售价表 
                    UFIDA.U9.ISV.SM.Proxy.CommonCreateSalePriceListSRVProxy Proxy = new ISV.SM.Proxy.CommonCreateSalePriceListSRVProxy();
                    Proxy.SalePricelistDtos = dtoList;
                    Proxy.TargetOrgCode = head.Org.Code;
                    List<CommonArchiveDataDTOData> rRetList = Proxy.Do(head.Org.ID);
                    if (rRetList != null)
                    {
                        foreach (CommonArchiveDataDTOData rList in rRetList)
                        {
                            SalePriceList salePL = SalePriceList.Finder.FindByID(rList.ID);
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
                                Tools.SetLog("组织号: " + head.Org.Code + ",销售价表号: " + salePL.Code + ", 销售价表名称: " + salePL.Name, head.GetType().FullName);

                                DataSet ds1 = new DataSet();
                                string sql = string.Format(@"UPDATE A SET A.IsTaxPrice=0,A.PriceListID='{0}',A.PriceListCode='{1}',A.PriceListName='{2}' FROM CBO_Customer AS A Where A.ID = {3}",
                                    salePL.ID, salePL.Code, salePL.Name, head.ID);
                                DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                            }
                        }
                    }
                    #endregion
                    #endregion 创建销售价表 
                } 
            }
        }

    }

    /// <summary>
    /// 客户Updated
    /// </summary>
    public class CustomerUpdatedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.CBO.SCM.Customer.Customer head = key.GetEntity() as UFIDA.U9.CBO.SCM.Customer.Customer;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                DateTime timeB = DateTime.Now;
                if (head.MasterOrg == null)
                {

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
                                Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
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