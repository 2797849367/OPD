using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.ECN.ECN;
using UFIDA.U9.ECN.Enums;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;
using UFSoft.UBF.PL;
using UFSoft.UBF.Util.DataAccess;

namespace UFIDA.U9.Cust.OPD.PlugBE
{

    /// <summary>
    /// 工程变更单行
    /// </summary>
    public class ECNItemDetailUpdatedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.ECN.ECN.ECNItemDetail head = key.GetEntity() as UFIDA.U9.ECN.ECN.ECNItemDetail;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                DateTime timeB = DateTime.Now;

                //拼接请求Url 
                string Url = string.Format("{0}/fld/plm_u9/doc/bom/update", Tools.GetUrl(""));

                string FullName = "工程变更单";
                if (head.Status == ECNItemDetailStatusEnum.Implemented)
                {
                    if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg1))
                    {

                        UFIDA.U9.ECN.ECN.ECNBOMMaster ecnBOM = UFIDA.U9.ECN.ECN.ECNBOMMaster.Finder.Find(
                            "ECNItemDetail = @ECNItemDetail", new OqlParam(head.ID));
                        if (ecnBOM != null)
                        {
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
                                foreach (ECNDegreePercent Degr in ecnBOM.ECNDegreePercents)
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
                                master.Add("PartCode", ecnBOM.ItemMaster.Code);
                                //副产品编码
                                master.Add("ItemCode", ItemCode);
                                //副产品数量
                                master.Add("ForecastQty", ForecastQty);
                                //副产品成本分摊比例
                                master.Add("ForecastRate", ForecastRate);
                                master.Add("BomVersion", ecnBOM.BOMVersionCode);

                                data.Add("master", master);
                                #endregion 主表 master

                                #region 工程变更BOM子项 item
                                List<IDictionary<string, string>> itemList = new List<IDictionary<string, string>>();
                                #region MyRegion
                                foreach (ECNBOMComponent ecnBOMC in ecnBOM.ECNBOMComponents)
                                {
                                    if (ecnBOMC.IsEffective && ecnBOMC.DisableDate >= Tools.uDateTime("9999-12-30"))
                                    {
                                        if (ecnBOMC.ComponentType == UFIDA.U9.CBO.MFG.Enums.ComponentTypeEnum.StandardComp)
                                        {
                                            IDictionary<string, string> item = new Dictionary<string, string>();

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
                                Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                                if (msg.success && msg.data != null)
                                {
                                    if (!string.IsNullOrWhiteSpace(msg.data.ToString()))
                                    {
                                        DataSet ds1 = new DataSet();
                                        string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg1='{0}' FROM ECN_ECNItemDetail AS A Where A.ID = {1}"
                                        , msg.data.ToString(), head.ID);
                                        DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                                    }
                                    Tools.InsertU9Log(DateTime.Now, head.ECNDoc.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, msg.data.ToString(), "", Result, CHelper.ConvertToStr(head.ECNDoc.DocNo), CHelper.ConvertToStr(head.ID));
                                }
                                else if (msg.data != null && !string.IsNullOrWhiteSpace(msg.data.ToString()))
                                {
                                    //响应失败消息
                                    throw new Exception(msg.data.ToString());
                                }
                                else
                                {
                                    //响应消息
                                    throw new Exception(Result);
                                }
                            }
                            catch (Exception ex)
                            {
                                Tools.InsertU9Log(DateTime.Now, head.ECNDoc.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, CHelper.ConvertToStr(head.ECNDoc.DocNo), CHelper.ConvertToStr(head.ID));
                                Tools.SetLog("OA请求地址：" + Url, head.GetType().FullName);
                                Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head.GetType().FullName);
                                Tools.SetLog("OA接口请求错误：" + ex.Message, head.GetType().FullName);
                                throw new Exception("OA接口请求错误：" + ex.Message);
                            }
                            #endregion 工程变更单
                        }
                    }
                }
                else if (head.Status != ECNItemDetailStatusEnum.Implemented)
                {
                    if (!string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg1))
                    { 
                        DataSet ds1 = new DataSet();
                        string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg1='' FROM ECN_ECNItemDetail AS A Where A.ID = {0}"
                        , head.ID);
                        DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                    }
                }
                DateTime timeE = DateTime.Now;
                TimeSpan ts = timeE.Subtract(timeB);
                int sec = (int)ts.TotalSeconds;
                Tools.SetLog("调用OA接口【工程变更单】单号: " + head.ECNDoc.DocNo + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);

            }
        }
    }
}