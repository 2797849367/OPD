using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.CBO.SCM.Warehouse;
using UFIDA.U9.MO.MO;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;
using UFSoft.UBF.Util.DataAccess;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    /// <summary>
    /// 生产订单 新增Inserting
    /// </summary>
    public class MOInsertingExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.MO.MO.MO head = key.GetEntity() as UFIDA.U9.MO.MO.MO;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;
                if (head.Department != null)
                {
                    head.DescFlexField.PrivateDescSeg1 = head.Department.Code;
                } 
            }
        }
    }
    /// <summary>
    /// 生产订单 修改Updating
    /// </summary>
    public class MOUpdatingExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.MO.MO.MO head = key.GetEntity() as UFIDA.U9.MO.MO.MO;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name; 
                if (head.Department != null && head.DescFlexField.PrivateDescSeg1 != head.Department.Code)
                {
                    head.DescFlexField.PrivateDescSeg1 = head.Department.Code;
                    foreach (MOPickList list in head.MOPickLists)
                    {
                        using (ISession session = Session.Open())
                        {
                            Warehouse SupplyWh = Warehouse.FindByCode(head.Org, head.Department.DescFlexField.PrivateDescSeg3);
                            if (SupplyWh != null)
                            {
                                list.SupplyWh = SupplyWh;
                            }
                            else if (list.ItemMaster.InventoryInfo.Warehouse != null)
                            {
                                list.SupplyWh = list.ItemMaster.InventoryInfo.Warehouse;
                            }
                            session.Commit();
                        }
                    }
                }
                else if (head.Department == null)
                {
                    head.DescFlexField.PrivateDescSeg1 = "";
                }

                //if (head.DocState == UFIDA.U9.MO.Enums.MOStateEnum.Approving && head.ItemMaster != null && string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg2))
                //{
                //    throw new Exception("客开校验：生产订单线别不能为空!");
                //}
            }
        }
    }
    /// <summary>
    /// 生产订单(MO)新增/修改同步到OA
    /// </summary>
    public class MOUpdatedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.MO.MO.MO head = key.GetEntity() as UFIDA.U9.MO.MO.MO;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;
                if (head.Department != null)
                {
                    head.DescFlexField.PrivateDescSeg1 = head.Department.Code;
                }

                if (head.IsMRPorMPS)
                {
                    //if ((head.DocState == UFIDA.U9.MO.Enums.MOStateEnum.Approving || head.DocState == UFIDA.U9.MO.Enums.MOStateEnum.Approved) && head.ItemMaster != null && string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg2))
                    //{
                    //    throw new Exception("客开校验：生产订单线别不能为空!");
                    //}
                    if (head.DocState == UFIDA.U9.MO.Enums.MOStateEnum.Released || head.DocState == UFIDA.U9.MO.Enums.MOStateEnum.Complete
                        || head.OriginalData.DocState == UFIDA.U9.MO.Enums.MOStateEnum.Released)
                    {
                        //if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg2))
                        //{
                        //    throw new Exception("客开校验：生产订单线别不能为空!");
                        //}
                        //else
                        {
                            CreateOrUpdate(head);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 生产订单接口
        /// </summary>
        /// <param name="head"></param>
        public void CreateOrUpdate(MO.MO.MO head)
        {
            #region 生产订单接口 
            DateTime timeB = DateTime.Now;
           // TimeSpan ts1 = new TimeSpan(timeB.Ticks - Tools.uMinDateTime(head.DescFlexField.PrivateDescSeg1).Ticks);

            #region 生产订单
            Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "MO");
            if (DV.Effective.IsEffective)
            {
                string FullName = "生产订单";
                IDictionary<string, object> Body = new Dictionary<string, object>();
                //拼接请求Url
                string Url = Tools.ReplaceUrl(DV.Description);
                //string Url = string.Format("{0}/u9/oa/sync/moBom/createOrUpdate", Tools.GetOAUrl());
                string Result = string.Empty;
                try
                {

                    Body.Add("createBy", Tools.GetUserCode(head.CreatedBy));//创建人或修改人工号
                    Body.Add("factoryCode", head.Org.Code); //组织编码(字段修改时，需要同步)
                    Body.Add("factoryName", head.Org.Name); //组织名称
                    Body.Add("moCode", head.DocNo); //工单号(字段修改时，需要同步)
                    Body.Add("fd_project_no", head.DescFlexField.PubDescSeg5); //工单号(字段修改时，需要同步)
                    //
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
                    Body.Add("lineName", CHelper.GetDefineValueName("Z0026", head.DescFlexField.PrivateDescSeg2));//线别名称
                    Body.Add("planQty", head.TotalStartQty.ToString()); //生产数量(字段修改时，需要同步)
                    Body.Add("erpStockInQty", head.TotalRcvQty.ToString()); //ERP已入库量(字段修改时，需要同步)
                    Body.Add("scrapQty", head.TotalScrapQty.ToString()); //已报废量(字段修改时，需要同步) 

                    Body.Add("moStatus", head.TotalStartQty > 0 ? (head.DocState == UFIDA.U9.MO.Enums.MOStateEnum.Released ? "2" : "3") : "Y"); //工单状态 2 生产中 3 已完工(字段修改时，需要同步)

                    Body.Add("remark", head.MOMemos.Count > 0 ? head.MOMemos[0].Description : ""); //备注(字段修改时，需要同步)  
                    Body.Add("workDeptCode", head.Department != null ? head.Department.Code : "");  //生产部门编码(字段修改时，需要同步)

                    Body.Add("demandCode", head.DemandCode.Value);//demandCode  需求分类编码
                    Body.Add("demandName", CHelper.GetGetEnumName("UFIDA.U9.CBO.Enums.DemandCodeEnum", Tools.uStr(head.DemandCode.Value)));// demandName 需求分类名称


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
                            Lines.Add("techName", CHelper.GetDefineValueName("GYTZ", item.DescFlexField.PrivateDescSeg3)); //工艺名称(字段修改时，需要同步) 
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

                    //string QueueName = Tools.Getmd5Encrypt(Body) + head.ModifiedOn.ToString("yyyy-MM-dd HH:mm:00");
                    //if (!QueueName.Equals(Tools.GetQueueName(QueueName)))
                    //{
                    //    string InterfaceCode = "MO";
                    //    string InterfaceName = "OA-ERP 生产订单";
                    //    //发起请求 
                    //    Result = Tools.HttpPostU9("U9ERP", "OA", QueueName, InterfaceCode, InterfaceName, Url, head.DocNo, JsonConvert.SerializeObject(Body), "N", "", 0, "", "");
                    //    Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(Result), "", Result, Tools.uStr(head.DocNo), Tools.uStr(head.ID));

                    //}

                    //发起请求
                    Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));
                    //转换返回参数
                    Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                    if (Tools.uBool(msg.success) && msg.data != null)
                    {
                        if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                        {
                            //DataSet ds1 = new DataSet();
                            //string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg1='{0}' FROM MO_MO AS A Where A.ID = {1}", DateTime.Now.ToString(), head.ID);
                            //DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                        }
                        Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, Tools.uStr(head.DocNo), Tools.uStr(head.ID));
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
                    Tools.InsertU9Log(timeB, head.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head.DocNo), Tools.uStr(head.ID));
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
            Tools.SetLog("调用OA接口【生产订单】单号: " + head.DocNo + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);

            #endregion 生产订单接口
        }
    }
}
