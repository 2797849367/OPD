using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    /// <summary>
    /// 存储地点新增
    /// </summary>
    public class WarehouseInsertedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.CBO.SCM.Warehouse.Warehouse head = key.GetEntity() as UFIDA.U9.CBO.SCM.Warehouse.Warehouse;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                #region 存储地点 
                Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "Warehouse");
                if (DV.Effective.IsEffective)
                {
                    string FullName = "存储地点";

                    DateTime timeB = DateTime.Now;
                    IDictionary<string, object> Body = new Dictionary<string, object>();
                    //拼接请求Url
                    string Url = Tools.ReplaceUrl(DV.Description);
                    //string Url = string.Format("{0}/u9/oa/sync/warehouse/createOrUpdate", Tools.GetOAUrl());
                    string Result = string.Empty;
                    try
                    {
                        //"createId": "100002", 
                        //"factoryCode": "100002", //组织编码
                        //"factoryName": "10220-202200002", //组织名称
                        //"stockroomCode": "仓管员", //仓库编码
                        //"stockroomName": "正常内销订单", //仓库名称
                        //"keeperCode": "价格变更单", //仓管员工号
                        //"keeperName": "1002201080550078", //仓管员姓名
                        //"isBatch": "N~00005", //批号管理
                        //"isScanning": "惠而浦中国", //是否扫实物条码
                        //"isEnable": "1" //是否生效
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
                        Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                        if (Tools.uBool(msg.success))
                        {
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
                #endregion 存储地点
            }
        }
    }
    /// <summary>
    /// 存储地点更新
    /// </summary>
    public class WarehouseUpdatedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.CBO.SCM.Warehouse.Warehouse head = key.GetEntity() as UFIDA.U9.CBO.SCM.Warehouse.Warehouse;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                #region 存储地点 
                Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "Warehouse");
                if (DV.Effective.IsEffective)
                {
                    string FullName = "存储地点";

                    DateTime timeB = DateTime.Now;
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
                        Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                        if (Tools.uBool(msg.success))
                        {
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
                #endregion 存储地点
            }
        }

    }
}
