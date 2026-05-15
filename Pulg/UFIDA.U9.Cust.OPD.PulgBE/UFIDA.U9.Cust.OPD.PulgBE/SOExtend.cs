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
    /// 销售订单默认值
    /// </summary>
    public class SOSetDefaltValueExtend : UFSoft.UBF.Eventing.IEventSubscriber
    {
        public void Notify(params object[] args)
        {
            if (args == null || args.Length == 0 || !(args[0] is UFSoft.UBF.Business.EntityEvent))
                return;
            BusinessEntity.EntityKey key = ((UFSoft.UBF.Business.EntityEvent)args[0]).EntityKey;

            if (key == null)
                return;
            UFIDA.U9.SM.SO.SO head = key.GetEntity() as UFIDA.U9.SM.SO.SO;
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
                        if (head.SOSrcType.Value == 9)
                        {
                            foreach (SOLine line in head.SOLines)
                            {
                                PurchaseOrder srcDoc = PurchaseOrder.Finder.FindByID(line.SrcDoc);
                                if (srcDoc != null)
                                {
                                    head.DescFlexField.PubDescSeg17 = srcDoc.DescFlexField.PubDescSeg17;
                                    line.DescFlexField.PubDescSeg17 = srcDoc.DescFlexField.PubDescSeg17;
                                }
                            }
                        }
                        if (string.IsNullOrWhiteSpace(head.DescFlexField.PubDescSeg17))
                        {
                            string User = head.CreatedBy.Split('_')[0];
                            Operators Seller =  Tools.UserCodeGetOperators(User);
                            if (Seller != null)
                            {
                                head.DescFlexField.PubDescSeg17 = Seller.Dept.Code;
                                foreach (SOLine line in head.SOLines)
                                {
                                    line.DescFlexField.PubDescSeg17 = Seller.Dept.Code;
                                }
                            }
                            else
                            {
                                throw new Exception("当前制单人:【" + User + "】没有找到对应的部门！");
                            }
                        }
                    }

                    #endregion 新增默认值
                }
            }
        }
    }
    /// <summary>
    /// 销售订单
    /// </summary>
    public class SOUpdatedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.SM.SO.SO head = key.GetEntity() as UFIDA.U9.SM.SO.SO;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                DateTime timeB = DateTime.Now;

                if (CHelper.GetDocType("Z0022", head.DocumentType.Code))
                {
                    if (head.SOSrcType != SOSourceTypeEnum.PO)
                    {
                        if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg1))
                        {
                            if (head.Status == UFIDA.U9.SM.SO.SODocStatusEnum.Approving)
                            {
                                #region 上传OA
                                Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "SO");
                                if (DV.Effective.IsEffective)
                                {
                                    string FullName = "销售订单";

                                    IDictionary<string, object> Body = new Dictionary<string, object>(); 
                                    string Url = Tools.ReplaceUrl(DV.Description); 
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
                                                string sql = string.Format(@"UPDATE A SET  A.DescFlexField_PubDescSeg16 = '核准中',A.DescFlexField_PrivateDescSeg1='{0}'
	                                 FROM SM_SO AS A Where A.ID = {1}", Tools.uStr(msg.data), head.ID);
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
                        else if (head.Status == UFIDA.U9.SM.SO.SODocStatusEnum.Open && head.OriginalData.Status != UFIDA.U9.SM.SO.SODocStatusEnum.Open)
                        {
                            DataSet ds1 = new DataSet();
                            string sql = string.Format(@"UPDATE A SET  A.DescFlexField_PubDescSeg16 = '',A.DescFlexField_PrivateDescSeg1=''
	                                 FROM SM_SO AS A Where A.ID = {0}", head.ID);
                            DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                        }

                        DateTime timeE = DateTime.Now;
                        TimeSpan ts = timeE.Subtract(timeB);
                        int sec = (int)ts.TotalSeconds;
                        Tools.SetLog("调用OA接口【销售订单】单号: " + head.DocNo + ", 耗时: " + sec.ToString() + "秒", head.GetType().FullName);
                    }
                }
            }
        }
    }
}
