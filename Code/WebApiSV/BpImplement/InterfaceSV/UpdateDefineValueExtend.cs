namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Base;
    using Base.FlexField.ValueSet;
    using Base.Organization;
    using CBO.HR.Department;
    using CBO.HR.Operator;
    using CBO.Pub.Controller;
    using CBO.SCM.Customer;
    using CBO.SCM.Item;
    using Newtonsoft.Json;
    using SM.ForecastOrder;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using UFSoft.UBF.AopFrame;
    using UFSoft.UBF.Business;
    using UFSoft.UBF.PL;
    using UFSoft.UBF.Transactions;
    using UFSoft.UBF.Util.Context;
    using WebApiSV.InterfaceSV;


    /// <summary>
    /// UpdateDefineValue partial 
    /// </summary>	
    public partial class UpdateDefineValue
    {
        internal BaseStrategy Select()
        {
            return new UpdateDefineValueImpementStrategy();
        }
    }

    #region  implement strategy	
    /// <summary>
    /// Impement Implement
    /// 
    /// </summary>	
    internal partial class UpdateDefineValueImpementStrategy : BaseStrategy
    {
        public UpdateDefineValueImpementStrategy() { }

        public override object Do(object obj)
        {
            UpdateDefineValue bpObj = (UpdateDefineValue)obj;

            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            result.Status = "";
            result.Msg = "";
            result.DocNo = "";
            result.ID = "0";
            result.SrcID = bpObj.SrcID;
            long orgID = UFIDA.U9.Base.Context.LoginOrg.ID;
            string orgCode = UFIDA.U9.Base.Context.LoginOrg.Code;
            string userCode = UFIDA.U9.Base.Context.LoginUser;
            Organization org = Organization.Finder.FindByID(FunSV.uLong(orgID));
            string guid1 = Guid.NewGuid().ToString();
            DateTime timeB = DateTime.Now;
            string StackTrace = "";
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[修改集值集定义],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());
            #region 修改集值集定义

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<UpdateDefineValue>(bpObj);

                    if (!FunSV.uIsNullOrEmpty(chkFields))
                    {
                        throw new Exception(chkFields);
                    }
                    if (bpObj.Lines == null)
                    {
                        throw new Exception("行数据为null");
                    }
                    if (bpObj.Lines.Count > 0)
                    {
                        chkFields = FunSV.ForeachClassProperties<DefineValuLineMDOTData>(bpObj.Lines[0]);

                        if (!FunSV.uIsNullOrEmpty(chkFields))
                        {
                            throw new Exception(chkFields);
                        }
                    }
                    #endregion 检查字段缺

                    ValueSetDef SrcDoc = null;
                    if (!string.IsNullOrWhiteSpace(bpObj.Code))
                    {
                        SrcDoc = ValueSetDef.FindByCode(bpObj.Code);
                        if (SrcDoc == null)
                        {
                            throw new Exception("找不到编号:" + bpObj.Code + "的值集!");
                        }

                        #region 调用修改集值集定义服务 
                        using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                        {
                            foreach (DefineValuLineMDOTData line in bpObj.Lines)
                            {
                                if (string.IsNullOrWhiteSpace(line.Code))
                                {
                                    throw new Exception("值集值定义编号不能为空!");
                                }
                                using (ISession session = Session.Open())
                                {
                                    DefineValue docLine = DefineValue.FindByCode(SrcDoc, line.Code);
                                    if (docLine != null)
                                    {
                                        //名称
                                        if (!string.IsNullOrWhiteSpace(line.Name))
                                        {
                                            docLine.Name = line.Name;
                                        }
                                        //简称
                                        if (!string.IsNullOrWhiteSpace(line.ShortName))
                                        {
                                            docLine.ShortName = line.ShortName;
                                        }
                                        //描述
                                        if (!string.IsNullOrWhiteSpace(line.Description))
                                        {
                                            docLine.Description = line.Description;
                                        }
                                        //生效
                                        if (!string.IsNullOrWhiteSpace(line.IsEffective))
                                        {
                                            docLine.Effective.IsEffective = line.IsEffective == "1" ? true : false;
                                        }
                                        //生效日期
                                        if (!string.IsNullOrWhiteSpace(line.EffectiveDate))
                                        {
                                            docLine.Effective.EffectiveDate = FunSV.uDateTime(line.EffectiveDate);
                                        }
                                        //失效日期
                                        if (!string.IsNullOrWhiteSpace(line.DisableDate))
                                        {
                                            docLine.Effective.DisableDate = FunSV.uDateTime(line.DisableDate);
                                        }
                                        //依赖关系
                                        if (SrcDoc.IsDependant)
                                        {
                                            //依赖值
                                            if (!string.IsNullOrWhiteSpace(line.DependantCode))
                                            {
                                                docLine.DependantCode = line.DependantCode;
                                            }
                                            else
                                            {
                                                throw new Exception("当前值集:[" + bpObj.Code + "]是依赖关系,值集值的依赖值不可为空!");
                                            }
                                        }
                                        session.Modify(docLine);
                                    }
                                    else
                                    {
                                        docLine = DefineValue.Create();
                                        docLine.Code = line.Code;
                                        docLine.ValueSetDef = SrcDoc;
                                        //名称
                                        docLine.Name = FunSV.uStr(line.Name);
                                        //简称
                                        docLine.ShortName = FunSV.uStr(line.ShortName);
                                        //描述 
                                        docLine.Description = FunSV.uStr(line.Description);
                                        //生效 
                                        docLine.Effective.IsEffective = line.IsEffective == "1" ? true : false;
                                        //生效日期 
                                        docLine.Effective.EffectiveDate = FunSV.uDateTime(line.EffectiveDate);
                                        //失效日期 
                                        docLine.Effective.DisableDate = FunSV.uDateTime(line.DisableDate);
                                        //依赖关系
                                        if (SrcDoc.IsDependant)
                                        {
                                            //依赖值
                                            if (!string.IsNullOrWhiteSpace(line.DependantCode))
                                            {
                                                docLine.DependantCode = line.DependantCode;
                                            }
                                            else
                                            {
                                                throw new Exception("当前值集:[" + bpObj.Code + "]是依赖关系,值集值的依赖值不可为空!");
                                            }
                                        }
                                    }
                                    session.Commit();
                                }
                            }

                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            result.Status = "1"; //1.成功 .0.失败
                            result.Msg = "";
                            result.DocNo = string.Format(SrcDoc.Code);
                            result.ID = string.Format(FunSV.uStr(SrcDoc.ID));
                            List<IDictionary<string, string>> RetList = new List<IDictionary<string, string>>();
                            DefineValue.EntityList docLineEL = DefineValue.Finder.FindAll("ValueSetDef=@ValueSetDef", new OqlParam(SrcDoc.ID));
                            if (docLineEL.Count > 0)
                            {
                                foreach (DefineValue lin in docLineEL)
                                {
                                    IDictionary<string, string> Lines = new Dictionary<string, string>();
                                    Lines.Add("Code", lin.Code);
                                    Lines.Add("Name", lin.Name);
                                    Lines.Add("ShortName", lin.ShortName);
                                    Lines.Add("Description", lin.Description);
                                    Lines.Add("DisableDate", lin.Effective.DisableDate.ToString());
                                    Lines.Add("EffectiveDate", lin.Effective.EffectiveDate.ToString());
                                    Lines.Add("IsEffective", lin.Effective.IsEffective.ToString());
                                    RetList.Add(Lines);

                                }
                            }
                            result.Data = JsonConvert.SerializeObject(RetList);

                            scope.Commit();
                        }
                        #endregion

                    }
                    else
                    {
                        throw new Exception("值集编号不能为空!");
                    }

                }
            }
            catch (System.Exception ex)
            {
                ForecastOrder doc = ForecastOrder.Finder.FindByID(FunSV.uLong(result.ID));
                if (doc != null)
                {
                }
                result.Status = "0";
                result.Msg = "U9服务错误: " + ex.Message;
                result.DocNo = "";
                result.ID = "0";
                StackTrace = ex.StackTrace;

            }
            #endregion 修改集值集定义

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            string sec = "\r\n【耗时】:" + ts.TotalSeconds.ToString() + "秒";
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + sec, this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            //Tools.InsertU9Log(orgCode, "", "修改集值集定义", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace+sec, JsonConvert.SerializeObject(result), result.DocNo, result.ID);
            Tools.WriteLogs("接收日志\\集值集定义", timeB, "修改集值集定义", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));

            return result;
        }
    }

    #endregion


}