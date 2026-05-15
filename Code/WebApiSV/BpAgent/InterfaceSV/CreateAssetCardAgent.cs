








namespace UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.IO;
	using System.ServiceModel;
	using System.Runtime.Serialization;
	using UFSoft.UBF;
	using UFSoft.UBF.Exceptions;
	using UFSoft.UBF.Util.Context;
	using UFSoft.UBF.Service;
	using UFSoft.UBF.Service.Base ;

    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateAssetCard
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String docNo, System.String status, System.String businessDate, System.String startDate, System.String assetCategoryCode, System.String auditDeptCode, System.String ownerDeptCode, System.String ownerCode, System.String qty, System.String uOMCode, System.String createDate, System.String costWithoutTax, System.String salvageType, System.String salvageRatio, System.String isDepreciate, System.String depreciationMethod, System.String useState, System.String usedLifeYear, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String ownerOrgCode, System.String dpBookCode, System.String accumulateImpairment, System.String assetLocation, System.String usedLifePeriod, System.String accumulateUsedPeriods, System.String accumulateDepreciatedPeriods, System.String itemCode, System.String assetName, System.String assetDescription, System.String project);
    }

    [Serializable]    
    public class CreateAssetCardProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateAssetCard
    {
	#region Fields	
				private System.String docTypeCode ;
						private System.String docNo ;
						private System.String status ;
						private System.String businessDate ;
						private System.String startDate ;
						private System.String assetCategoryCode ;
						private System.String auditDeptCode ;
						private System.String ownerDeptCode ;
						private System.String ownerCode ;
						private System.String qty ;
						private System.String uOMCode ;
						private System.String createDate ;
						private System.String costWithoutTax ;
						private System.String salvageType ;
						private System.String salvageRatio ;
						private System.String isDepreciate ;
						private System.String depreciationMethod ;
						private System.String useState ;
						private System.String usedLifeYear ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private System.String ownerOrgCode ;
						private System.String dpBookCode ;
						private System.String accumulateImpairment ;
						private System.String assetLocation ;
						private System.String usedLifePeriod ;
						private System.String accumulateUsedPeriods ;
						private System.String accumulateDepreciatedPeriods ;
						private System.String itemCode ;
						private System.String assetName ;
						private System.String assetDescription ;
						private System.String project ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 单据类型编码 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.单据类型编码
		/// </summary>
		/// <value>System.String</value>
		public System.String DocTypeCode
		{
			get	
			{	
				return this.docTypeCode;
			}

			set	
			{	
				this.docTypeCode = value;	
			}
		}		
						

		/// <summary>
		/// 单号 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.单号
		/// </summary>
		/// <value>System.String</value>
		public System.String DocNo
		{
			get	
			{	
				return this.docNo;
			}

			set	
			{	
				this.docNo = value;	
			}
		}		
						

		/// <summary>
		/// 状态 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.状态
		/// </summary>
		/// <value>System.String</value>
		public System.String Status
		{
			get	
			{	
				return this.status;
			}

			set	
			{	
				this.status = value;	
			}
		}		
						

		/// <summary>
		/// 单据日期 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.单据日期
		/// </summary>
		/// <value>System.String</value>
		public System.String BusinessDate
		{
			get	
			{	
				return this.businessDate;
			}

			set	
			{	
				this.businessDate = value;	
			}
		}		
						

		/// <summary>
		/// 启用日期 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.启用日期
		/// </summary>
		/// <value>System.String</value>
		public System.String StartDate
		{
			get	
			{	
				return this.startDate;
			}

			set	
			{	
				this.startDate = value;	
			}
		}		
						

		/// <summary>
		/// 资产类别编码 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.资产类别编码
		/// </summary>
		/// <value>System.String</value>
		public System.String AssetCategoryCode
		{
			get	
			{	
				return this.assetCategoryCode;
			}

			set	
			{	
				this.assetCategoryCode = value;	
			}
		}		
						

		/// <summary>
		/// 资产核算部门编码 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.资产核算部门编码
		/// </summary>
		/// <value>System.String</value>
		public System.String AuditDeptCode
		{
			get	
			{	
				return this.auditDeptCode;
			}

			set	
			{	
				this.auditDeptCode = value;	
			}
		}		
						

		/// <summary>
		/// 资产管理部门编码 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.资产管理部门编码
		/// </summary>
		/// <value>System.String</value>
		public System.String OwnerDeptCode
		{
			get	
			{	
				return this.ownerDeptCode;
			}

			set	
			{	
				this.ownerDeptCode = value;	
			}
		}		
						

		/// <summary>
		/// 资产管理部门负责人编码 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.资产管理部门负责人编码
		/// </summary>
		/// <value>System.String</value>
		public System.String OwnerCode
		{
			get	
			{	
				return this.ownerCode;
			}

			set	
			{	
				this.ownerCode = value;	
			}
		}		
						

		/// <summary>
		/// 资产数量 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.资产数量
		/// </summary>
		/// <value>System.String</value>
		public System.String Qty
		{
			get	
			{	
				return this.qty;
			}

			set	
			{	
				this.qty = value;	
			}
		}		
						

		/// <summary>
		/// 单位编码 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.单位编码
		/// </summary>
		/// <value>System.String</value>
		public System.String UOMCode
		{
			get	
			{	
				return this.uOMCode;
			}

			set	
			{	
				this.uOMCode = value;	
			}
		}		
						

		/// <summary>
		/// 建账日期 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.建账日期
		/// </summary>
		/// <value>System.String</value>
		public System.String CreateDate
		{
			get	
			{	
				return this.createDate;
			}

			set	
			{	
				this.createDate = value;	
			}
		}		
						

		/// <summary>
		/// 未税成本 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.未税成本
		/// </summary>
		/// <value>System.String</value>
		public System.String CostWithoutTax
		{
			get	
			{	
				return this.costWithoutTax;
			}

			set	
			{	
				this.costWithoutTax = value;	
			}
		}		
						

		/// <summary>
		/// 残值类型 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.残值类型
		/// </summary>
		/// <value>System.String</value>
		public System.String SalvageType
		{
			get	
			{	
				return this.salvageType;
			}

			set	
			{	
				this.salvageType = value;	
			}
		}		
						

		/// <summary>
		/// 残值率 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.残值率
		/// </summary>
		/// <value>System.String</value>
		public System.String SalvageRatio
		{
			get	
			{	
				return this.salvageRatio;
			}

			set	
			{	
				this.salvageRatio = value;	
			}
		}		
						

		/// <summary>
		/// 计提折旧 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.计提折旧
		/// </summary>
		/// <value>System.String</value>
		public System.String IsDepreciate
		{
			get	
			{	
				return this.isDepreciate;
			}

			set	
			{	
				this.isDepreciate = value;	
			}
		}		
						

		/// <summary>
		/// 折旧方法 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.折旧方法
		/// </summary>
		/// <value>System.String</value>
		public System.String DepreciationMethod
		{
			get	
			{	
				return this.depreciationMethod;
			}

			set	
			{	
				this.depreciationMethod = value;	
			}
		}		
						

		/// <summary>
		/// 使用状况 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.使用状况
		/// </summary>
		/// <value>System.String</value>
		public System.String UseState
		{
			get	
			{	
				return this.useState;
			}

			set	
			{	
				this.useState = value;	
			}
		}		
						

		/// <summary>
		/// 使用年限 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.使用年限
		/// </summary>
		/// <value>System.String</value>
		public System.String UsedLifeYear
		{
			get	
			{	
				return this.usedLifeYear;
			}

			set	
			{	
				this.usedLifeYear = value;	
			}
		}		
						

		/// <summary>
		/// SrcID (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.SrcID
		/// </summary>
		/// <value>System.String</value>
		public System.String SrcID
		{
			get	
			{	
				return this.srcID;
			}

			set	
			{	
				this.srcID = value;	
			}
		}		
						

		/// <summary>
		/// 实体扩展字段数据集合 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.实体扩展字段数据集合
		/// </summary>
		/// <value>UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTO</value>
		public UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData DescFlexFieldInfo
		{
			get	
			{	
				return this.descFlexFieldInfo;
			}

			set	
			{	
				this.descFlexFieldInfo = value;	
			}
		}		
						

		/// <summary>
		/// 货主组织编码 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.货主组织编码
		/// </summary>
		/// <value>System.String</value>
		public System.String OwnerOrgCode
		{
			get	
			{	
				return this.ownerOrgCode;
			}

			set	
			{	
				this.ownerOrgCode = value;	
			}
		}		
						

		/// <summary>
		/// 折旧账簿编码 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.折旧账簿编码
		/// </summary>
		/// <value>System.String</value>
		public System.String DpBookCode
		{
			get	
			{	
				return this.dpBookCode;
			}

			set	
			{	
				this.dpBookCode = value;	
			}
		}		
						

		/// <summary>
		/// 累计减值准备 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.累计减值准备
		/// </summary>
		/// <value>System.String</value>
		public System.String AccumulateImpairment
		{
			get	
			{	
				return this.accumulateImpairment;
			}

			set	
			{	
				this.accumulateImpairment = value;	
			}
		}		
						

		/// <summary>
		/// 资产位置 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.资产位置
		/// </summary>
		/// <value>System.String</value>
		public System.String AssetLocation
		{
			get	
			{	
				return this.assetLocation;
			}

			set	
			{	
				this.assetLocation = value;	
			}
		}		
						

		/// <summary>
		/// 使用期间数 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.使用期间数
		/// </summary>
		/// <value>System.String</value>
		public System.String UsedLifePeriod
		{
			get	
			{	
				return this.usedLifePeriod;
			}

			set	
			{	
				this.usedLifePeriod = value;	
			}
		}		
						

		/// <summary>
		/// 累计使用期间数 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.累计使用期间数
		/// </summary>
		/// <value>System.String</value>
		public System.String AccumulateUsedPeriods
		{
			get	
			{	
				return this.accumulateUsedPeriods;
			}

			set	
			{	
				this.accumulateUsedPeriods = value;	
			}
		}		
						

		/// <summary>
		/// 累计折旧期间数 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.累计折旧期间数
		/// </summary>
		/// <value>System.String</value>
		public System.String AccumulateDepreciatedPeriods
		{
			get	
			{	
				return this.accumulateDepreciatedPeriods;
			}

			set	
			{	
				this.accumulateDepreciatedPeriods = value;	
			}
		}		
						

		/// <summary>
		/// 资产编号 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.资产编号
		/// </summary>
		/// <value>System.String</value>
		public System.String ItemCode
		{
			get	
			{	
				return this.itemCode;
			}

			set	
			{	
				this.itemCode = value;	
			}
		}		
						

		/// <summary>
		/// 资产名称 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.资产名称
		/// </summary>
		/// <value>System.String</value>
		public System.String AssetName
		{
			get	
			{	
				return this.assetName;
			}

			set	
			{	
				this.assetName = value;	
			}
		}		
						

		/// <summary>
		/// 资产描述 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.资产描述
		/// </summary>
		/// <value>System.String</value>
		public System.String AssetDescription
		{
			get	
			{	
				return this.assetDescription;
			}

			set	
			{	
				this.assetDescription = value;	
			}
		}		
						

		/// <summary>
		/// 项目 (该属性可为空,且无默认值)
		/// 新增资产卡片服务.Misc.项目
		/// </summary>
		/// <value>System.String</value>
		public System.String Project
		{
			get	
			{	
				return this.project;
			}

			set	
			{	
				this.project = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public CreateAssetCardProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateAssetCard>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateAssetCard>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateAssetCard>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateAssetCard channel = oChannel as ICreateAssetCard;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , docTypeCode, docNo, status, businessDate, startDate, assetCategoryCode, auditDeptCode, ownerDeptCode, ownerCode, qty, uOMCode, createDate, costWithoutTax, salvageType, salvageRatio, isDepreciate, depreciationMethod, useState, usedLifeYear, srcID, descFlexFieldInfo, ownerOrgCode, dpBookCode, accumulateImpairment, assetLocation, usedLifePeriod, accumulateUsedPeriods, accumulateDepreciatedPeriods, itemCode, assetName, assetDescription, project);

	    }
            return  null;
        }
		#endregion
		
		//处理由于序列化导致的返回值接口变化，而进行返回值的实际类型转换处理．
		private UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData GetRealResult(UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result)
		{

				return result ;
		}
		#region  Init KeyList 
		//初始化SKey集合--由于接口不一样.BP.SV都要处理
		private void InitKeyList()
		{
			System.Collections.Hashtable dict = new System.Collections.Hashtable() ;
																																																																																																										{
				if (DescFlexFieldInfo != null)
				{
					DescFlexFieldInfo.DoSerializeKeyList(dict);
				}
			}
																																																									
		}
		#endregion 

    }
}

