using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;
using UFSoft.UBF.PL;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    /// <summary>
    /// 料品分类新增
    /// </summary>
    public class ItemCategoryInsertedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.CBO.SCM.Item.ItemCategory head = key.GetEntity() as UFIDA.U9.CBO.SCM.Item.ItemCategory;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;
                DateTime timeB = DateTime.Now;

                ////7   保质期天数
                //if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg6))
                //{
                //    head.DescFlexField.PrivateDescSeg7 = "";
                //}
                //else if (Tools.uInt(head.DescFlexField.PrivateDescSeg7) <= 0)
                //{
                //    UFIDA.U9.CBO.SCM.Lot.LotParam lotP = UFIDA.U9.CBO.SCM.Lot.LotParam.Finder.Find("Code = @Code", new OqlParam(head.DescFlexField.PrivateDescSeg6));
                //    if (lotP != null && lotP.LotPOVType != UFIDA.U9.CBO.SCM.Lot.LotPOVTypeEnum.NoCharge)
                //    {
                //        //head.DescFlexField.PrivateDescSeg7 = "0";
                //        throw new Exception("客开错误：料品分类批号参数控制必须填保质期天数大于0！");
                //    }
                //}
                //if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg21) || Tools.uInt(head.DescFlexField.PrivateDescSeg21) < 1)
                //{
                //    throw new Exception("客开错误：料品分类流水号控制必须且大于1！");
                //}

                #region 料品分类
                if (head.CategorySystem.IsStock)
                {
                    Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "ItemCategory");
                    if (DV.Effective.IsEffective)
                    {
                        string FullName = "料品分类";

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
                            Body.Add("categoryCode", head.Code);
                            if (0 < head.Code.Length && head.Code.Length <= 2)
                            {
                                Body.Add("categoryLevel", 1);
                            }
                            else if (2 < head.Code.Length && head.Code.Length <= 3)
                            {
                                Body.Add("categoryLevel", 2);
                            }
                            else if (3 < head.Code.Length && head.Code.Length <= 5)
                            {
                                Body.Add("categoryLevel", 3);
                            }
                            else
                            {
                                Body.Add("categoryLevel", 4);
                            }
                            Body.Add("categoryName", head.Name);
                            Body.Add("isEnable", "Y");
                            //发起请求
                            Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));

                            //转换返回参数
                            Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                            if (Tools.uBool(msg.success))
                            {
                                //if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                //{
                                //    DataSet ds1 = new DataSet();
                                //    string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg1='{0}' 
                                //      FROM SM_SOModify AS A Where A.ID = {1}", Tools.uStr(msg.data), head.ID);
                                //    DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                                //}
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
                }
                #endregion 料品分类
            }
        }
    }
    /// <summary>
    /// 料品分类更新
    /// </summary>
    public class ItemCategoryUpdatedExtend : IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.CBO.SCM.Item.ItemCategory head = key.GetEntity() as UFIDA.U9.CBO.SCM.Item.ItemCategory;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name;

                DateTime timeB = DateTime.Now;
                ////7   保质期天数
                //if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg6))
                //{
                //    head.DescFlexField.PrivateDescSeg7 = "";
                //}
                //else if (Tools.uInt(head.DescFlexField.PrivateDescSeg7) <= 0)
                //{
                //    UFIDA.U9.CBO.SCM.Lot.LotParam lotP = UFIDA.U9.CBO.SCM.Lot.LotParam.Finder.Find("Code = @Code", new OqlParam(head.DescFlexField.PrivateDescSeg6));
                //    if (lotP != null && lotP.LotPOVType != UFIDA.U9.CBO.SCM.Lot.LotPOVTypeEnum.NoCharge)
                //    {
                //        //head.DescFlexField.PrivateDescSeg7 = "0";
                //        throw new Exception("客开错误：料品分类批号参数控制必须填保质期天数大于0！");
                //    }
                //    //head.DescFlexField.PrivateDescSeg7 = "0";
                //    //throw new Exception("客开错误：料品分类批号参数控制必须填保质期天数大于0！");
                //}
                //if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg21)|| Tools.uInt(head.DescFlexField.PrivateDescSeg21)<1)
                //{ 
                //    throw new Exception("客开错误：料品分类流水号控制必须且大于1！");
                //}
                add(Tools.uInt(head.DescFlexField.PrivateDescSeg7), head.CategorySystem.ID);
                #region 料品分类
                if (head.CategorySystem.IsStock)
                {
                    Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "ItemCategory");
                    if (DV.Effective.IsEffective)
                    {
                        string FullName = "料品分类";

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
                            Body.Add("categoryCode", head.Code);
                            if (0 < head.Code.Length && head.Code.Length <= 2)
                            {
                                Body.Add("categoryLevel", 1);
                            }
                            else if (2 < head.Code.Length && head.Code.Length <= 3)
                            {
                                Body.Add("categoryLevel", 2);
                            }
                            else if (3 < head.Code.Length && head.Code.Length <= 5)
                            {
                                Body.Add("categoryLevel", 3);
                            }
                            else
                            {
                                Body.Add("categoryLevel", 4);
                            }
                            Body.Add("categoryName", head.Name);
                            Body.Add("isEnable", "Y");
                            //发起请求
                            Result = Tools.HttpPost(Url, JsonConvert.SerializeObject(Body));

                            //转换返回参数
                            Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                            if (Tools.uBool(msg.success))
                            {
                                //if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                //{
                                //    DataSet ds1 = new DataSet();
                                //    string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg1='{0}' 
                                //      FROM SM_SOModify AS A Where A.ID = {1}", Tools.uStr(msg.data), head.ID);
                                //    DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                                //}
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
                }
                #endregion 料品分类
            }
        }
        public void add(int i, long ID)
        {

            try
            {
                #region 料品分类

                DateTime timeB = DateTime.Now;
                UFIDA.U9.CBO.SCM.Item.ItemCategory.EntityList headEL = CBO.SCM.Item.ItemCategory.Finder.FindAll("");
                foreach (UFIDA.U9.CBO.SCM.Item.ItemCategory head1 in headEL)
                {
                    if (head1.CategorySystem.IsStock && head1.Code.Length == i)
                    {
                        Base.FlexField.ValueSet.DefineValue DV = Tools.GetDefineValueUrls("OAURLSM", "ItemCategory");
                        if (DV.Effective.IsEffective)
                        {
                            string FullName = "料品分类1";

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
                                Model.APIPackModel msg = JsonConvert.DeserializeObject<Model.APIPackModel>(Result);
                                if (Tools.uBool(msg.success))
                                {
                                    //if (!string.IsNullOrWhiteSpace(Tools.uStr(msg.data)))
                                    //{
                                    //    DataSet ds1 = new DataSet();
                                    //    string sql = string.Format(@"UPDATE A SET A.DescFlexField_PrivateDescSeg1='{0}' 
                                    //      FROM SM_SOModify AS A Where A.ID = {1}", Tools.uStr(msg.data), head1.ID);
                                    //    DataAccessor.RunSQL(DataAccessor.GetConn(), sql, null, out ds1);
                                    //}
                                    Tools.InsertU9Log(timeB, head1.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 1, Tools.uStr(msg.data), "", Result, Tools.uStr(head1.Code), Tools.uStr(head1.ID));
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
                                Tools.InsertU9Log(timeB, head1.Org.Code, Url, FullName, Base.Context.LoginUser, JsonConvert.SerializeObject(Body), "", 0, ex.Message, ex.StackTrace, Result, Tools.uStr(head1.Code), Tools.uStr(head1.ID));
                                Tools.SetLog("OA请求地址：" + Url, head1.GetType().FullName);
                                Tools.SetLog("OA请求json：" + JsonConvert.SerializeObject(Body), head1.GetType().FullName);
                                Tools.SetLog("OA接口请求错误：" + ex.Message, head1.GetType().FullName);
                                //throw new Exception("OA接口请求错误：" + ex.Message);
                            }
                        }
                    }
                }
                #endregion 料品分类
            }
            catch (Exception)
            {
            }
        }

    }
}
