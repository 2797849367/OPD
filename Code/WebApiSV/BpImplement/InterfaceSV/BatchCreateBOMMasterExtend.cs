namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Base;
    using Base.Organization;
    using Base.UOM;
    using CBO.MFG.BOM;
    using CBO.Pub.Controller;
    using CBO.SCM.Item;
    using ISV.MFG.BOM;
    using Newtonsoft.Json;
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
    /// BatchCreateBOMMaster partial 
    /// </summary>	
    public partial class BatchCreateBOMMaster 
	{	
		internal BaseStrategy Select()
		{
			return new BatchCreateBOMMasterImpementStrategy();	
		}		
	}
	
	#region  implement strategy	
	/// <summary>
	/// Impement Implement
	/// 
	/// </summary>	
	internal partial class BatchCreateBOMMasterImpementStrategy : BaseStrategy
	{
		public BatchCreateBOMMasterImpementStrategy() { }

		public override object Do(object obj)
		{						
			BatchCreateBOMMaster bpObj = (BatchCreateBOMMaster)obj;

            List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> resultList = new List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData>();
            long orgID = UFIDA.U9.Base.Context.LoginOrg.ID;
            string orgCode = UFIDA.U9.Base.Context.LoginOrg.Code;
            string userCode = UFIDA.U9.Base.Context.LoginUser;
            Organization org = Organization.Finder.FindByID(FunSV.uLong(orgID));
            string guid1 = Guid.NewGuid().ToString();
            DateTime timeB = DateTime.Now;
            string StackTrace = "";
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[创建BOM档案],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());
            #region 创建BOM档案服务

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<BatchCreateBOMMaster>(bpObj);

                    if (!FunSV.uIsNull(chkFields))
                    {
                        throw new Exception(chkFields);
                    }
                    #endregion 检查字段缺

                    #region 创建BOM档案  
                    foreach (UFIDA.U9.Cust.HanYu.InterfaceSV.BOMMasterMDTOData data in bpObj.Data)
                    {
                        #region 创建BOM档案服务
                        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
                        result.Status = "";
                        result.Msg = "";
                        result.DocNo = "";
                        result.ID = "0";
                        result.SrcID = data.SrcID;

                        try
                        {
                            #region 检查字段缺
                            chkFields = FunSV.ForeachClassProperties<BOMMasterMDTOData>(data);

                            if (!FunSV.uIsNull(chkFields))
                            {
                                throw new Exception(chkFields);
                            }
                            if (data.Lines == null || data.Lines.Count <= 0)
                            {
                                throw new Exception("传入行数据为空!");
                            }
                            #endregion 检查字段缺

                            #region 创建BOM档案  
                            string guid0 = Guid.NewGuid().ToString();
                            string sqlDel = "";
                            int cnt1 = 0, cnt2 = 0, cnt3 = 0;

                            List<ISV.MFG.BOM.BOMMasterDTO4CreateSvData> bomMasterDTOs1 = new List<ISV.MFG.BOM.BOMMasterDTO4CreateSvData>();  //1.新增
                            List<ISV.MFG.BOM.BOMMasterDTO4CreateSvData> bomMasterDTOs2 = new List<ISV.MFG.BOM.BOMMasterDTO4CreateSvData>();  //2.修改


                            #region Bom母项
                            result.DocNo = data.ItemCode;
                            string BOMVersionCode = "0001";
                            if (!string.IsNullOrWhiteSpace(data.BOMVersionCode))
                            {
                                BOMVersionCode = data.BOMVersionCode;
                            }
                            else
                            {
                                UFIDA.U9.CBO.MFG.BOM.BOMMaster.EntityList bomMEL = UFIDA.U9.CBO.MFG.BOM.BOMMaster.Finder.FindAll("Org.Code = @OrgCode and ItemMaster.Code = @ItemCode", new OqlParam(orgCode), new OqlParam(data.ItemCode));
                                if (bomMEL.Count > 0)
                                {
                                    string Version = (bomMEL.Count + 1).ToString();
                                    int ver = Version.Length;
                                    for (int i = 4; i > ver; i--)
                                    {
                                        Version = "0" + Version;
                                    }
                                    //Console.WriteLine(Version);
                                    BOMVersionCode = Version;
                                }
                            }


                            UFIDA.U9.CBO.MFG.BOM.BOMMaster bomMasrter = UFIDA.U9.CBO.MFG.BOM.BOMMaster.Finder.Find("Org.Code = @OrgCode and ItemMaster.Code = @ItemCode and BOMVersionCode = @BOMVersionCode and AlternateType = @AlternateType",
                                new OqlParam(orgCode), new OqlParam(data.ItemCode), new OqlParam(data.BOMVersionCode), new OqlParam(data.AlternateType));

                            bool isAdd = (bomMasrter == null);  //是否新增 

                            ISV.MFG.BOM.BOMMasterDTO4CreateSvData bomDTO = new ISV.MFG.BOM.BOMMasterDTO4CreateSvData();
                            bomDTO.ItemMaster = new CommonArchiveDataDTOData();
                            ItemMaster Item = QueryEntity.GetItemMaster(org, data.ItemCode);
                            bomDTO.ItemMaster.ID = Item.ID;
                            bomDTO.ItemMaster.Code = Item.Code;
                            bomDTO.BOMVersionCode = BOMVersionCode;
                            if (!string.IsNullOrEmpty(data.Lot))
                            {
                                bomDTO.Lot = FunSV.uInt(data.Lot);
                            }
                            else
                            {
                                bomDTO.Lot = 1;
                            }

                            if (!string.IsNullOrEmpty(data.IsPrimaryLot))
                            {
                                bomDTO.IsPrimaryLot = data.IsPrimaryLot == "1" ? true : false;
                            }
                            else
                            {
                                bomDTO.IsPrimaryLot = true;
                            }

                            bomDTO.AlternateType = FunSV.uInt(data.AlternateType);
                            if (!string.IsNullOrEmpty(data.ProductUOM))
                            {
                                bomDTO.ProductUOM = new CommonArchiveDataDTOData();
                                bomDTO.ProductUOM.Code = data.ProductUOM;
                            }
                            bomDTO.Org = new CommonArchiveDataDTOData();  //组织
                            bomDTO.Org.ID = orgID;
                            bomDTO.Org.Code = orgCode;

                            bomDTO.BOMType = 0;
                            bomDTO.EffectiveDate = FunSV.uDateTime(data.EffectiveDate);
                            bomDTO.DisableDate = FunSV.uDateTime(data.DisableDate);
                            bomDTO.BOMSort = -1;
                            bomDTO.PriceStyle = -1;

                            #region 等级品产出比例
                            if (data.DegreePercents != null && data.DegreePercents.Count > 0)
                            {
                                bomDTO.DegreePercents = new List<ISV.MFG.BOM.DegreePercentDTO4CreateSvData>();
                                foreach (DegreePercentMDTOData line in data.DegreePercents)
                                {
                                    ISV.MFG.BOM.DegreePercentDTO4CreateSvData dtoDataL = new ISV.MFG.BOM.DegreePercentDTO4CreateSvData();
                                    //行号 
                                    if (!string.IsNullOrEmpty(line.LineNum))
                                        dtoDataL.LineNum = FunSV.uInt(line.LineNum);
                                    //产出类型
                                    if (!string.IsNullOrEmpty(line.ProductType))
                                        dtoDataL.ProductType = FunSV.uInt(line.ProductType);
                                    //料品号
                                    if (!string.IsNullOrEmpty(line.ItemCode))
                                    {
                                        ItemMaster Item0 = QueryEntity.GetItemMaster(org, line.ItemCode);
                                        dtoDataL.ItemMaster = new CommonArchiveDataDTOData();
                                        dtoDataL.ItemMaster.Code = FunSV.uStr(line.ItemCode);
                                        dtoDataL.ItemMaster.ID = Item0.ID;
                                    }
                                    //产出数量
                                    if (!string.IsNullOrEmpty(line.ForecastQty))
                                        dtoDataL.ForecastQty = FunSV.uDecimal(line.ForecastQty);

                                    //单位号
                                    if (!string.IsNullOrEmpty(line.UOMCode))
                                    {
                                        dtoDataL.UOM = new CommonArchiveDataDTOData();
                                        dtoDataL.UOM.Code = FunSV.uStr(line.UOMCode);
                                    }
                                    //成本产出比例
                                    if (!string.IsNullOrEmpty(line.CostPercent))
                                    {
                                        dtoDataL.UOM = new CommonArchiveDataDTOData();
                                        dtoDataL.CostPercent = FunSV.uDecimal(line.CostPercent);
                                    }
                                    bomDTO.DegreePercents.Add(dtoDataL);
                                }
                            }
                            #endregion

                            #region 扩展字段

                            bomDTO.DescFlexField = new UFIDA.U9.Base.FlexField.DescFlexField.DescFlexSegmentsData();
                            if (data.DescFlexFieldInfo != null)
                            {
                                #region 公共扩展字段
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg1))
                                    bomDTO.DescFlexField.PubDescSeg1 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg1);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg2))
                                    bomDTO.DescFlexField.PubDescSeg2 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg2);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg3))
                                    bomDTO.DescFlexField.PubDescSeg3 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg3);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg4))
                                    bomDTO.DescFlexField.PubDescSeg4 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg4);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg5))
                                    bomDTO.DescFlexField.PubDescSeg5 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg5);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg6))
                                    bomDTO.DescFlexField.PubDescSeg6 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg6);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg7))
                                    bomDTO.DescFlexField.PubDescSeg7 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg7);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg8))
                                    bomDTO.DescFlexField.PubDescSeg8 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg8);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg9))
                                    bomDTO.DescFlexField.PubDescSeg9 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg9);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg10))
                                    bomDTO.DescFlexField.PubDescSeg10 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg10);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg11))
                                    bomDTO.DescFlexField.PubDescSeg11 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg11);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg12))
                                    bomDTO.DescFlexField.PubDescSeg12 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg12);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg13))
                                    bomDTO.DescFlexField.PubDescSeg13 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg13);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg14))
                                    bomDTO.DescFlexField.PubDescSeg14 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg14);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg15))
                                    bomDTO.DescFlexField.PubDescSeg15 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg15);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg16))
                                    bomDTO.DescFlexField.PubDescSeg16 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg16);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg17))
                                    bomDTO.DescFlexField.PubDescSeg17 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg17);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg18))
                                    bomDTO.DescFlexField.PubDescSeg18 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg18);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg19))
                                    bomDTO.DescFlexField.PubDescSeg19 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg19);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg20))
                                    bomDTO.DescFlexField.PubDescSeg20 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg20);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg21))
                                    bomDTO.DescFlexField.PubDescSeg21 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg21);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg22))
                                    bomDTO.DescFlexField.PubDescSeg22 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg22);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg23))
                                    bomDTO.DescFlexField.PubDescSeg23 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg23);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg24))
                                    bomDTO.DescFlexField.PubDescSeg24 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg24);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg25))
                                    bomDTO.DescFlexField.PubDescSeg25 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg25);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg26))
                                    bomDTO.DescFlexField.PubDescSeg26 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg26);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg27))
                                    bomDTO.DescFlexField.PubDescSeg27 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg27);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg28))
                                    bomDTO.DescFlexField.PubDescSeg28 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg28);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg29))
                                    bomDTO.DescFlexField.PubDescSeg29 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg29);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg30))
                                    bomDTO.DescFlexField.PubDescSeg30 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg30);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg31))
                                    bomDTO.DescFlexField.PubDescSeg31 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg31);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg32))
                                    bomDTO.DescFlexField.PubDescSeg32 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg32);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg33))
                                    bomDTO.DescFlexField.PubDescSeg33 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg33);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg34))
                                    bomDTO.DescFlexField.PubDescSeg34 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg34);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg35))
                                    bomDTO.DescFlexField.PubDescSeg35 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg35);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg36))
                                    bomDTO.DescFlexField.PubDescSeg36 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg36);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg37))
                                    bomDTO.DescFlexField.PubDescSeg37 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg37);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg38))
                                    bomDTO.DescFlexField.PubDescSeg38 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg38);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg39))
                                    bomDTO.DescFlexField.PubDescSeg39 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg39);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg40))
                                    bomDTO.DescFlexField.PubDescSeg40 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg40);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg41))
                                    bomDTO.DescFlexField.PubDescSeg41 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg41);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg42))
                                    bomDTO.DescFlexField.PubDescSeg42 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg42);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg43))
                                    bomDTO.DescFlexField.PubDescSeg43 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg43);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg44))
                                    bomDTO.DescFlexField.PubDescSeg44 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg44);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg45))
                                    bomDTO.DescFlexField.PubDescSeg45 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg45);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg46))
                                    bomDTO.DescFlexField.PubDescSeg46 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg46);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg47))
                                    bomDTO.DescFlexField.PubDescSeg47 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg47);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg48))
                                    bomDTO.DescFlexField.PubDescSeg48 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg48);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg49))
                                    bomDTO.DescFlexField.PubDescSeg49 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg49);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PubDescSeg50))
                                    bomDTO.DescFlexField.PubDescSeg50 = FunSV.uStr(data.DescFlexFieldInfo.U9PubDescSeg50);
                                #endregion 公共扩展字段

                                #region 私有段
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg1))
                                    bomDTO.DescFlexField.PrivateDescSeg1 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg2))
                                    bomDTO.DescFlexField.PrivateDescSeg2 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg2);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg3))
                                    bomDTO.DescFlexField.PrivateDescSeg3 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg3);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg4))
                                    bomDTO.DescFlexField.PrivateDescSeg4 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg4);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg5))
                                    bomDTO.DescFlexField.PrivateDescSeg5 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg5);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg6))
                                    bomDTO.DescFlexField.PrivateDescSeg6 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg6);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg7))
                                    bomDTO.DescFlexField.PrivateDescSeg7 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg7);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg8))
                                    bomDTO.DescFlexField.PrivateDescSeg8 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg8);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg9))
                                    bomDTO.DescFlexField.PrivateDescSeg9 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg9);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg10))
                                    bomDTO.DescFlexField.PrivateDescSeg10 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg10);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg11))
                                    bomDTO.DescFlexField.PrivateDescSeg11 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg11);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg12))
                                    bomDTO.DescFlexField.PrivateDescSeg12 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg12);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg13))
                                    bomDTO.DescFlexField.PrivateDescSeg13 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg13);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg14))
                                    bomDTO.DescFlexField.PrivateDescSeg14 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg14);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg15))
                                    bomDTO.DescFlexField.PrivateDescSeg15 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg15);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg16))
                                    bomDTO.DescFlexField.PrivateDescSeg16 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg16);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg17))
                                    bomDTO.DescFlexField.PrivateDescSeg17 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg17);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg18))
                                    bomDTO.DescFlexField.PrivateDescSeg18 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg18);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg19))
                                    bomDTO.DescFlexField.PrivateDescSeg19 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg19);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg20))
                                    bomDTO.DescFlexField.PrivateDescSeg20 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg20);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg21))
                                    bomDTO.DescFlexField.PrivateDescSeg21 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg21);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg22))
                                    bomDTO.DescFlexField.PrivateDescSeg22 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg22);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg23))
                                    bomDTO.DescFlexField.PrivateDescSeg23 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg23);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg24))
                                    bomDTO.DescFlexField.PrivateDescSeg24 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg24);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg25))
                                    bomDTO.DescFlexField.PrivateDescSeg25 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg25);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg26))
                                    bomDTO.DescFlexField.PrivateDescSeg26 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg26);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg27))
                                    bomDTO.DescFlexField.PrivateDescSeg27 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg27);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg28))
                                    bomDTO.DescFlexField.PrivateDescSeg28 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg28);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg29))
                                    bomDTO.DescFlexField.PrivateDescSeg29 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg29);
                                if (!FunSV.uIsNull(data.DescFlexFieldInfo.U9PrivateDescSeg30))
                                    bomDTO.DescFlexField.PrivateDescSeg30 = FunSV.uStr(data.DescFlexFieldInfo.U9PrivateDescSeg30);
                                #endregion 私有段
                            }
                            bomDTO.DescFlexField.PrivateDescSeg1 = DateTime.Now.ToString(); ;  //BPM流程号
                            #endregion 扩展字段 
                            #endregion

                            #region BOM子项集合
                            bomDTO.BOMComponents = new List<ISV.MFG.BOM.BOMComponentDTO4CreateSvData>();

                            data.Lines.Sort((x, y) => FunSV.uInt(x.Sequence).CompareTo(FunSV.uInt(y.Sequence)));
                            foreach (BOMComponentMDTOData line in data.Lines)
                            {
                                ISV.MFG.BOM.BOMComponentDTO4CreateSvData dtoDataL = new ISV.MFG.BOM.BOMComponentDTO4CreateSvData();

                                #region BOM子项
                                int Sequence = FunSV.uInt(line.Sequence);  //件项次 
                                dtoDataL.Sequence = Sequence; 
                                //dtoDataL.SysState = lineIsAdd ? UFSoft.UBF.PL.Engine.ObjectState.Inserted : UFSoft.UBF.PL.Engine.ObjectState.Updated;
                                ItemMaster Item0 = QueryEntity.GetItemMaster(org, line.ItemCode);
                                dtoDataL.ItemMaster = new CommonArchiveDataDTOData();
                                dtoDataL.ItemMaster.ID = Item0.ID;
                                dtoDataL.ItemMaster.Code = Item0.Code;
                                dtoDataL.ComponentType = FunSV.uInt(line.ComponentType);

                                if (!string.IsNullOrEmpty(line.OperationNum))
                                    dtoDataL.OperationNum = line.OperationNum;

                                if (!string.IsNullOrEmpty(line.UsageQtyType))
                                    dtoDataL.UsageQtyType = FunSV.uInt(line.UsageQtyType);
                                if (!string.IsNullOrEmpty(line.UsageQty))
                                    dtoDataL.UsageQty = decimal.Parse(line.UsageQty);
                                if (!string.IsNullOrEmpty(line.ParentQty))
                                    dtoDataL.ParentQty = decimal.Parse(line.ParentQty);

                                if (!string.IsNullOrEmpty(line.IssueStyle))
                                {
                                    dtoDataL.IssueStyle = FunSV.uInt(line.IssueStyle);
                                }
                                else if (FunSV.uInt(Item0.DescFlexField.PrivateDescSeg18) > 0)
                                {
                                    dtoDataL.IssueStyle = FunSV.uInt(Item0.DescFlexField.PrivateDescSeg18);

                                }
                                if (dtoDataL.IssueStyle == 0)
                                {
                                    // 订单完工 
                                    dtoDataL.SetChkAtComplete = true;
                                    // 齐套发料 
                                    dtoDataL.IsWholeSetIssue = true;
                                }

                                if (!string.IsNullOrEmpty(line.SupplyStyle))
                                    dtoDataL.SupplyStyle = FunSV.uInt(line.SupplyStyle);
                                if (!string.IsNullOrEmpty(line.TimeUOM))
                                {
                                    dtoDataL.TimeUOM = new CommonArchiveDataDTOData();
                                    dtoDataL.TimeUOM.Code = line.TimeUOM;
                                }
                                dtoDataL.SubstituteStyle = 0;

                                dtoDataL.IssueOrg = new CommonArchiveDataDTOData();
                                dtoDataL.IssueOrg.ID = org.ID;
                                dtoDataL.IssueOrg.Code = org.Code;
                                dtoDataL.LeadTimeOffSet = 0;
                                if (!string.IsNullOrEmpty(line.CostElementCode))
                                {
                                    dtoDataL.CostElement = new CommonArchiveDataDTOData();
                                    dtoDataL.CostElement.Code = line.CostElementCode;
                                }
                                if (!string.IsNullOrEmpty(line.SubcontractItemSrc))
                                {
                                    dtoDataL.SubcontractItemSrc = FunSV.uInt(line.SubcontractItemSrc);
                                }
                                if (!string.IsNullOrEmpty(line.ConsignProcessItemSrc))
                                {
                                    dtoDataL.ConsignProcessItemSrc = FunSV.uInt(line.ConsignProcessItemSrc);
                                }
                                dtoDataL.IsCharge = true;
                                if (!string.IsNullOrEmpty(line.CostPercent))
                                {
                                    dtoDataL.CostPercent = FunSV.uDecimal(line.CostPercent);
                                }
                                dtoDataL.IsEffective = true;
                                dtoDataL.Remark = FunSV.uStr(line.Remark);

                                if (!string.IsNullOrEmpty(line.IssueUOMCode))
                                {
                                    dtoDataL.IssueUOM = new CommonArchiveDataDTOData();
                                    dtoDataL.IssueUOM.Code = line.IssueUOMCode;//用量单位
                                }

                                //dtoDataL.ScrapType = 0;  //0.单一损耗 1.阶梯损耗 
                                dtoDataL.ScrapType = FunSV.uInt(line.ScrapType);

                                if (!string.IsNullOrEmpty(line.Scrap))
                                {
                                    dtoDataL.Scrap = FunSV.uDecimal(line.Scrap);//变动损耗
                                }

                                if (!string.IsNullOrEmpty(line.FixedScrap))
                                {
                                    dtoDataL.FixedScrap = FunSV.uDecimal(line.FixedScrap);//固定损耗
                                }
                                #endregion


                                #region 扩展字段    
                                dtoDataL.DescFlexField = new Base.FlexField.DescFlexField.DescFlexSegmentsData();
                                if (line.DescFlexFieldInfo != null)
                                {
                                    #region 公共扩展字段
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg1))
                                        dtoDataL.DescFlexField.PubDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg1);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg2))
                                        dtoDataL.DescFlexField.PubDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg2);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg3))
                                        dtoDataL.DescFlexField.PubDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg3);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg4))
                                        dtoDataL.DescFlexField.PubDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg4);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg5))
                                        dtoDataL.DescFlexField.PubDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg5);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg6))
                                        dtoDataL.DescFlexField.PubDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg6);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg7))
                                        dtoDataL.DescFlexField.PubDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg7);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg8))
                                        dtoDataL.DescFlexField.PubDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg8);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg9))
                                        dtoDataL.DescFlexField.PubDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg9);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg10))
                                        dtoDataL.DescFlexField.PubDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg10);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg11))
                                        dtoDataL.DescFlexField.PubDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg11);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg12))
                                        dtoDataL.DescFlexField.PubDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg12);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg13))
                                        dtoDataL.DescFlexField.PubDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg13);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg14))
                                        dtoDataL.DescFlexField.PubDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg14);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg15))
                                        dtoDataL.DescFlexField.PubDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg15);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg16))
                                        dtoDataL.DescFlexField.PubDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg16);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg17))
                                        dtoDataL.DescFlexField.PubDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg17);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg18))
                                        dtoDataL.DescFlexField.PubDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg18);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg19))
                                        dtoDataL.DescFlexField.PubDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg19);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg20))
                                        dtoDataL.DescFlexField.PubDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg20);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg21))
                                        dtoDataL.DescFlexField.PubDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg21);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg22))
                                        dtoDataL.DescFlexField.PubDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg22);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg23))
                                        dtoDataL.DescFlexField.PubDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg23);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg24))
                                        dtoDataL.DescFlexField.PubDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg24);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg25))
                                        dtoDataL.DescFlexField.PubDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg25);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg26))
                                        dtoDataL.DescFlexField.PubDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg26);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg27))
                                        dtoDataL.DescFlexField.PubDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg27);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg28))
                                        dtoDataL.DescFlexField.PubDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg28);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg29))
                                        dtoDataL.DescFlexField.PubDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg29);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg30))
                                        dtoDataL.DescFlexField.PubDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg30);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg31))
                                        dtoDataL.DescFlexField.PubDescSeg31 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg31);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg32))
                                        dtoDataL.DescFlexField.PubDescSeg32 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg32);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg33))
                                        dtoDataL.DescFlexField.PubDescSeg33 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg33);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg34))
                                        dtoDataL.DescFlexField.PubDescSeg34 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg34);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg35))
                                        dtoDataL.DescFlexField.PubDescSeg35 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg35);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg36))
                                        dtoDataL.DescFlexField.PubDescSeg36 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg36);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg37))
                                        dtoDataL.DescFlexField.PubDescSeg37 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg37);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg38))
                                        dtoDataL.DescFlexField.PubDescSeg38 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg38);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg39))
                                        dtoDataL.DescFlexField.PubDescSeg39 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg39);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg40))
                                        dtoDataL.DescFlexField.PubDescSeg40 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg40);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg41))
                                        dtoDataL.DescFlexField.PubDescSeg41 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg41);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg42))
                                        dtoDataL.DescFlexField.PubDescSeg42 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg42);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg43))
                                        dtoDataL.DescFlexField.PubDescSeg43 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg43);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg44))
                                        dtoDataL.DescFlexField.PubDescSeg44 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg44);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg45))
                                        dtoDataL.DescFlexField.PubDescSeg45 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg45);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg46))
                                        dtoDataL.DescFlexField.PubDescSeg46 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg46);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg47))
                                        dtoDataL.DescFlexField.PubDescSeg47 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg47);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg48))
                                        dtoDataL.DescFlexField.PubDescSeg48 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg48);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg49))
                                        dtoDataL.DescFlexField.PubDescSeg49 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg49);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg50))
                                        dtoDataL.DescFlexField.PubDescSeg50 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg50);
                                    #endregion 公共扩展字段

                                    #region 私有段
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg1))
                                        dtoDataL.DescFlexField.PrivateDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg2))
                                        dtoDataL.DescFlexField.PrivateDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg2);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg3))
                                        dtoDataL.DescFlexField.PrivateDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg3);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg4))
                                        dtoDataL.DescFlexField.PrivateDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg4);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg5))
                                        dtoDataL.DescFlexField.PrivateDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg5);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg6))
                                        dtoDataL.DescFlexField.PrivateDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg6);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg7))
                                        dtoDataL.DescFlexField.PrivateDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg7);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg8))
                                        dtoDataL.DescFlexField.PrivateDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg8);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg9))
                                        dtoDataL.DescFlexField.PrivateDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg9);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg10))
                                        dtoDataL.DescFlexField.PrivateDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg10);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg11))
                                        dtoDataL.DescFlexField.PrivateDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg11);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg12))
                                        dtoDataL.DescFlexField.PrivateDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg12);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg13))
                                        dtoDataL.DescFlexField.PrivateDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg13);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg14))
                                        dtoDataL.DescFlexField.PrivateDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg14);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg15))
                                        dtoDataL.DescFlexField.PrivateDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg15);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg16))
                                        dtoDataL.DescFlexField.PrivateDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg16);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg17))
                                        dtoDataL.DescFlexField.PrivateDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg17);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg18))
                                        dtoDataL.DescFlexField.PrivateDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg18);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg19))
                                        dtoDataL.DescFlexField.PrivateDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg19);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg20))
                                        dtoDataL.DescFlexField.PrivateDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg20);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg21))
                                        dtoDataL.DescFlexField.PrivateDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg21);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg22))
                                        dtoDataL.DescFlexField.PrivateDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg22);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg23))
                                        dtoDataL.DescFlexField.PrivateDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg23);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg24))
                                        dtoDataL.DescFlexField.PrivateDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg24);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg25))
                                        dtoDataL.DescFlexField.PrivateDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg25);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg26))
                                        dtoDataL.DescFlexField.PrivateDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg26);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg27))
                                        dtoDataL.DescFlexField.PrivateDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg27);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg28))
                                        dtoDataL.DescFlexField.PrivateDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg28);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg29))
                                        dtoDataL.DescFlexField.PrivateDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg29);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg30))
                                        dtoDataL.DescFlexField.PrivateDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg30);
                                    #endregion 私有段
                                    #region 公共扩展字段
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg1))
                                         dtoDataL.DescFlexField_PubDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg1);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg2))
                                         dtoDataL.DescFlexField_PubDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg2);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg3))
                                         dtoDataL.DescFlexField_PubDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg3);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg4))
                                         dtoDataL.DescFlexField_PubDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg4);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg5))
                                         dtoDataL.DescFlexField_PubDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg5);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg6))
                                         dtoDataL.DescFlexField_PubDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg6);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg7))
                                         dtoDataL.DescFlexField_PubDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg7);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg8))
                                         dtoDataL.DescFlexField_PubDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg8);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg9))
                                         dtoDataL.DescFlexField_PubDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg9);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg10))
                                         dtoDataL.DescFlexField_PubDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg10);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg11))
                                         dtoDataL.DescFlexField_PubDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg11);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg12))
                                         dtoDataL.DescFlexField_PubDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg12);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg13))
                                         dtoDataL.DescFlexField_PubDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg13);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg14))
                                         dtoDataL.DescFlexField_PubDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg14);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg15))
                                         dtoDataL.DescFlexField_PubDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg15);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg16))
                                         dtoDataL.DescFlexField_PubDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg16);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg17))
                                         dtoDataL.DescFlexField_PubDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg17);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg18))
                                         dtoDataL.DescFlexField_PubDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg18);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg19))
                                         dtoDataL.DescFlexField_PubDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg19);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg20))
                                         dtoDataL.DescFlexField_PubDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg20);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg21))
                                         dtoDataL.DescFlexField_PubDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg21);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg22))
                                         dtoDataL.DescFlexField_PubDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg22);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg23))
                                         dtoDataL.DescFlexField_PubDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg23);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg24))
                                         dtoDataL.DescFlexField_PubDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg24);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg25))
                                         dtoDataL.DescFlexField_PubDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg25);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg26))
                                         dtoDataL.DescFlexField_PubDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg26);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg27))
                                         dtoDataL.DescFlexField_PubDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg27);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg28))
                                         dtoDataL.DescFlexField_PubDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg28);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg29))
                                         dtoDataL.DescFlexField_PubDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg29);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg30))
                                         dtoDataL.DescFlexField_PubDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg30);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg31))
                                         dtoDataL.DescFlexField_PubDescSeg31 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg31);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg32))
                                         dtoDataL.DescFlexField_PubDescSeg32 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg32);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg33))
                                         dtoDataL.DescFlexField_PubDescSeg33 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg33);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg34))
                                         dtoDataL.DescFlexField_PubDescSeg34 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg34);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg35))
                                         dtoDataL.DescFlexField_PubDescSeg35 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg35);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg36))
                                         dtoDataL.DescFlexField_PubDescSeg36 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg36);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg37))
                                         dtoDataL.DescFlexField_PubDescSeg37 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg37);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg38))
                                         dtoDataL.DescFlexField_PubDescSeg38 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg38);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg39))
                                         dtoDataL.DescFlexField_PubDescSeg39 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg39);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg40))
                                         dtoDataL.DescFlexField_PubDescSeg40 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg40);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg41))
                                         dtoDataL.DescFlexField_PubDescSeg41 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg41);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg42))
                                         dtoDataL.DescFlexField_PubDescSeg42 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg42);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg43))
                                         dtoDataL.DescFlexField_PubDescSeg43 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg43);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg44))
                                         dtoDataL.DescFlexField_PubDescSeg44 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg44);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg45))
                                         dtoDataL.DescFlexField_PubDescSeg45 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg45);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg46))
                                         dtoDataL.DescFlexField_PubDescSeg46 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg46);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg47))
                                         dtoDataL.DescFlexField_PubDescSeg47 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg47);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg48))
                                         dtoDataL.DescFlexField_PubDescSeg48 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg48);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg49))
                                         dtoDataL.DescFlexField_PubDescSeg49 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg49);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PubDescSeg50))
                                         dtoDataL.DescFlexField_PubDescSeg50 = FunSV.uStr(line.DescFlexFieldInfo.U9PubDescSeg50);
                                    #endregion 公共扩展字段

                                    #region 私有段
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg1))
                                         dtoDataL.DescFlexField_PrivateDescSeg1 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg1);  //BPM流程号
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg2))
                                         dtoDataL.DescFlexField_PrivateDescSeg2 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg2);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg3))
                                         dtoDataL.DescFlexField_PrivateDescSeg3 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg3);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg4))
                                         dtoDataL.DescFlexField_PrivateDescSeg4 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg4);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg5))
                                         dtoDataL.DescFlexField_PrivateDescSeg5 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg5);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg6))
                                         dtoDataL.DescFlexField_PrivateDescSeg6 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg6);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg7))
                                         dtoDataL.DescFlexField_PrivateDescSeg7 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg7);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg8))
                                         dtoDataL.DescFlexField_PrivateDescSeg8 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg8);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg9))
                                         dtoDataL.DescFlexField_PrivateDescSeg9 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg9);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg10))
                                         dtoDataL.DescFlexField_PrivateDescSeg10 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg10);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg11))
                                         dtoDataL.DescFlexField_PrivateDescSeg11 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg11);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg12))
                                         dtoDataL.DescFlexField_PrivateDescSeg12 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg12);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg13))
                                         dtoDataL.DescFlexField_PrivateDescSeg13 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg13);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg14))
                                         dtoDataL.DescFlexField_PrivateDescSeg14 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg14);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg15))
                                         dtoDataL.DescFlexField_PrivateDescSeg15 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg15);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg16))
                                         dtoDataL.DescFlexField_PrivateDescSeg16 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg16);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg17))
                                         dtoDataL.DescFlexField_PrivateDescSeg17 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg17);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg18))
                                         dtoDataL.DescFlexField_PrivateDescSeg18 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg18);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg19))
                                         dtoDataL.DescFlexField_PrivateDescSeg19 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg19);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg20))
                                         dtoDataL.DescFlexField_PrivateDescSeg20 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg20);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg21))
                                         dtoDataL.DescFlexField_PrivateDescSeg21 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg21);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg22))
                                         dtoDataL.DescFlexField_PrivateDescSeg22 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg22);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg23))
                                         dtoDataL.DescFlexField_PrivateDescSeg23 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg23);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg24))
                                         dtoDataL.DescFlexField_PrivateDescSeg24 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg24);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg25))
                                         dtoDataL.DescFlexField_PrivateDescSeg25 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg25);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg26))
                                         dtoDataL.DescFlexField_PrivateDescSeg26 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg26);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg27))
                                         dtoDataL.DescFlexField_PrivateDescSeg27 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg27);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg28))
                                         dtoDataL.DescFlexField_PrivateDescSeg28 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg28);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg29))
                                         dtoDataL.DescFlexField_PrivateDescSeg29 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg29);
                                    if (!FunSV.uIsNull(line.DescFlexFieldInfo.U9PrivateDescSeg30))
                                         dtoDataL.DescFlexField_PrivateDescSeg30 = FunSV.uStr(line.DescFlexFieldInfo.U9PrivateDescSeg30);
                                    #endregion 私有段
                                }
                                dtoDataL.DescFlexField_PrivateDescSeg1 = line.Sequence;
                                #endregion 扩展字段

                                #region 插件位置集合
                                dtoDataL.BOMCompPositions = new List<ISV.MFG.BOM.BOMCompPositionDTO4CreateSvData>();
                                if (line.PositionLine != null && line.PositionLine.Count > 0)
                                {
                                    //控制插件位置 IsControlPosition 
                                    foreach (PositionMDTOData PositionL in line.PositionLine)
                                    {
                                        ISV.MFG.BOM.BOMCompPositionDTO4CreateSvData Position = new ISV.MFG.BOM.BOMCompPositionDTO4CreateSvData();
                                        Position.Position = FunSV.uStr(PositionL.PositionName);
                                        Position.Usage = FunSV.uDecimal(PositionL.UsageQty);
                                        dtoDataL.BOMCompPositions.Add(Position);
                                    }
                                }
                                #endregion 插件位置集合

                                #region 阶梯损耗集合
                                if (FunSV.uInt(line.ScrapType) == 1)
                                {

                                    dtoDataL.BOMCompScalarScraps = new List<ISV.MFG.BOM.BOMCompScalarScrapDTO4CreateSvData>();
                                    if (line.ScalarScrapLine != null && line.ScalarScrapLine.Count > 0)
                                    {
                                        if (dtoDataL.BOMCompScalarScraps.Count > 0)
                                        {
                                            dtoDataL.BOMCompScalarScraps.Clear();
                                        }
                                        foreach (ScalarScrapMDTOData scalarSL in line.ScalarScrapLine)
                                        {
                                            ISV.MFG.BOM.BOMCompScalarScrapDTO4CreateSvData scalarS = new ISV.MFG.BOM.BOMCompScalarScrapDTO4CreateSvData();
                                            if (!string.IsNullOrEmpty(scalarSL.LineNum))
                                                scalarS.LineNum = FunSV.uInt(scalarSL.LineNum);
                                            if (!string.IsNullOrEmpty(scalarSL.FromUsageQty))
                                                scalarS.FromUsageQty = FunSV.uDecimal(scalarSL.FromUsageQty);
                                            if (!string.IsNullOrEmpty(scalarSL.ToUsageQty))
                                                scalarS.ToUsageQty = FunSV.uDecimal(scalarSL.ToUsageQty);
                                            if (!string.IsNullOrEmpty(scalarSL.FixedScrap))
                                                scalarS.FixedScrap = FunSV.uDecimal(scalarSL.FixedScrap);
                                            if (!string.IsNullOrEmpty(scalarSL.Scrap))
                                                scalarS.Scrap = FunSV.uDecimal(scalarSL.Scrap);
                                            dtoDataL.BOMCompScalarScraps.Add(scalarS);
                                        }
                                    }
                                }
                                #endregion 	阶梯损耗集合
                                bomDTO.BOMComponents.Add(dtoDataL);
                            }
                            if (isAdd)
                            {
                                bomMasterDTOs1.Add(bomDTO);
                                cnt1++;
                            }
                            else
                            {
                                bomMasterDTOs2.Add(bomDTO);
                                cnt2++;
                            }
                            #endregion BOM子项集合
                         
                            #region 调用创建BOM档案的服务 
                            using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                            {
                                List<LogDTO4CreateSvData> bomRets = null;

                                UFIDA.U9.ISV.MFG.BOM.Proxy.CreateBOMSvProxy proxy1 = new ISV.MFG.BOM.Proxy.CreateBOMSvProxy();
                                proxy1.BOMMasterDTOList = bomMasterDTOs1;
                                proxy1.TargetOrgCode = Context.LoginOrg.Code;
                                proxy1.TargetOrgName = Context.LoginOrg.Name;
                                bomRets = proxy1.Do();
                                
                                foreach (LogDTO4CreateSvData T in bomRets)
                                {
                                    if (!string.IsNullOrWhiteSpace(T.ErrorMsg))
                                    {
                                        throw new Exception(T.ErrorMsg);
                                    }
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                    if (T.BOMMasterDTO.BOMMasterID <= 0 && bomMasrter != null)
                                    {
                                        T.BOMMasterDTO.BOMMasterID = bomMasrter.ID;
                                    }
                                    bomMasrter = UFIDA.U9.CBO.MFG.BOM.BOMMaster.Finder.FindByID(T.BOMMasterDTO.BOMMasterID);

                                    if (bomMasrter == null)
                                    {
                                        throw new Exception("BOM母件料号:" + data.ItemCode + "生成失败，无法捕捉异常信息,请重试");
                                    }  
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                                    UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                                    using (ISession session = Session.Open())
                                    {
                                        if (bomMasrter != null)
                                        {
                                            if (!string.IsNullOrEmpty(data.IsCostRoll))
                                            {
                                                bomMasrter.IsCostRoll = data.IsCostRoll == "1" ? true : false;
                                            }
                                            else
                                            {
                                                bomMasrter.IsCostRoll = true;
                                            }
                                            bomMasrter.Status = CBO.MFG.Enums.MFGDocStatusEnum.Approved;
                                            bomMasrter.DescFlexField.PrivateDescSeg1 = DateTime.Now.ToString();
                                            
                                            session.InList(bomMasrter);
                                        }
                                        session.Commit();
                                    }
                                    if (!string.IsNullOrWhiteSpace(data.IsSendObj))
                                    {
                                        #region 档案下发SV服务
                                        //SV: 档案下发SV服务 UFIDA::U9::ISV::ControlObjSendSV::ControlObjSendSV UFIDA.U9.ISV.CBO.PubSV.dll
                                        //传入参数ContextDTO下的EntCode企业编码；UserCode用户编码；OrgCode组织编码；传入FromOrg来源组织编码；
                                        //ToOrgList为目标组织编码集合；FullName实体名称，如BOM实体名称为：UFIDA.U9.CBO.SCM.Item.ItemMaster.传入IDs为下发的BOMCode集合。 
                                        if (FunSV.uInt(data.IsSendObj) == 2)
                                        {
                                            Organization.EntityList orglist = Organization.Finder.FindAll
                                                ("Code != @OrgCode and IsPlantOrg = 1 and Effective.IsEffective = 1", new OqlParam(bomMasrter.Org.Code));


                                            List<long> list = new List<long>();

                                            if (orglist != null)
                                            {
                                                foreach (Organization orgE in orglist)
                                                {
                                                    UFIDA.U9.CBO.HR.Common.Proxy.ModuleEnableCheckOperatorProxy Proxy1 = new CBO.HR.Common.Proxy.ModuleEnableCheckOperatorProxy();
                                                    Proxy1.Application = 3021;
                                                    Proxy1.Org = orgE.ID;
                                                    if (Proxy1.Do())
                                                    {
                                                        FunSV.SetLog("调用BOM组织: " + orgE.Name, this.GetType());
                                                        list.Add(orgE.ID);
                                                    }
                                                }
                                                CBO.Pub.Controller.Proxy.ObjSendCoverCompBPProxy objProxy = new CBO.Pub.Controller.Proxy.ObjSendCoverCompBPProxy();
                                                objProxy.EntitySent = new BusinessEntity.EntityKey(bomMasrter.ID, "UFIDA.U9.CBO.MFG.BOM.BOMMaster");
                                                objProxy.FromOrg = bomMasrter.Org.ID;
                                                objProxy.ToOrgList = list;
                                                //Dictionary<string, List<string>> compRecords = (Dictionary<string, List<string>>)base.CurrentState["BatchIssue_ChildEntityIDs"];
                                                //List<SendCompositionDTOData> compositionIDS = IssueUIModelAction.ProcessCompostionDTOS(compRecords);
                                                //objProxy.CompositionIDS = compositionIDS;
                                                objProxy.Do();
                                            }
                                        }
                                        #endregion 档案下发SV服务
                                    }
                                    result.Status = "1"; //1.成功 .0.失败
                                    result.Msg = "";
                                    result.DocNo = bomMasrter.ItemMaster.Code;
                                    result.ID = bomMasrter.ID.ToString();

                                }
                                scope.Commit();
                            }
                            #endregion
                             
                            #endregion
                        }
                        catch (System.Exception ex)
                        {
                            result.Status = "0";
                            result.Msg = "U9服务错误: " + ex.Message;
                            result.ID = "0";
                            StackTrace = ex.StackTrace;

                        }
                        resultList.Add(result);
                        #endregion 创建BOM档案服务

                    }
                    #endregion
                }
            }
            catch (System.Exception ex)
            {
                resultList.Clear();
                UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
                result.Status = "0";
                result.Msg = "U9服务错误: " + ex.Message; 
                result.ID = "0";
                StackTrace = ex.StackTrace;
                resultList.Add(result);
            }
            #endregion 创建BOM档案服务

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            int sec = (int)ts.TotalSeconds;
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + JsonConvert.SerializeObject(resultList) + " ,耗时:" + sec.ToString() + "秒", this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(resultList), this.GetType());
            Tools.WriteLogs("接收日志\\BOM档案", timeB, "创建BOM档案", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(resultList));

            //Tools.WriteLogs("接口日志", "", guid1, JsonConvert.SerializeObject(bpObj), StackTrace, JsonConvert.SerializeObject(resultList));
            //Tools.InsertU9Log(orgCode, "", "创建BOM档案", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return resultList;
        }		
	}

	#endregion
	
	
}