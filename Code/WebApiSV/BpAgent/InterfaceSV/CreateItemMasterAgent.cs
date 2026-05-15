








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
    public interface ICreateItemMaster
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String code, System.String mainItemCategory, System.String name, System.String sPECS, System.String code1, System.String inventoryUOM, System.String isEffective, System.String disableDate, System.String effectiveDate, System.String description, System.String status, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String itemFormAttribute, System.String isSendObj, System.String assetCategory, System.String costCategory, System.String creditCategory, System.String mRPCategory, System.String priceCategory, System.String productionCategory, System.String purchaseCategory, System.String saleCategory);
    }

    [Serializable]    
    public class CreateItemMasterProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateItemMaster
    {
	#region Fields	
				private System.String code ;
						private System.String mainItemCategory ;
						private System.String name ;
						private System.String sPECS ;
						private System.String code1 ;
						private System.String inventoryUOM ;
						private System.String isEffective ;
						private System.String disableDate ;
						private System.String effectiveDate ;
						private System.String description ;
						private System.String status ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private System.String itemFormAttribute ;
						private System.String isSendObj ;
						private System.String assetCategory ;
						private System.String costCategory ;
						private System.String creditCategory ;
						private System.String mRPCategory ;
						private System.String priceCategory ;
						private System.String productionCategory ;
						private System.String purchaseCategory ;
						private System.String saleCategory ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 料品编号 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.料品编号
		/// </summary>
		/// <value>System.String</value>
		public System.String Code
		{
			get	
			{	
				return this.code;
			}

			set	
			{	
				this.code = value;	
			}
		}		
						

		/// <summary>
		/// 主分类编码 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.主分类编码
		/// </summary>
		/// <value>System.String</value>
		public System.String MainItemCategory
		{
			get	
			{	
				return this.mainItemCategory;
			}

			set	
			{	
				this.mainItemCategory = value;	
			}
		}		
						

		/// <summary>
		/// 料品名称 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.料品名称
		/// </summary>
		/// <value>System.String</value>
		public System.String Name
		{
			get	
			{	
				return this.name;
			}

			set	
			{	
				this.name = value;	
			}
		}		
						

		/// <summary>
		/// 规格型号 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.规格型号
		/// </summary>
		/// <value>System.String</value>
		public System.String SPECS
		{
			get	
			{	
				return this.sPECS;
			}

			set	
			{	
				this.sPECS = value;	
			}
		}		
						

		/// <summary>
		/// 参考料号 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.参考料号
		/// </summary>
		/// <value>System.String</value>
		public System.String Code1
		{
			get	
			{	
				return this.code1;
			}

			set	
			{	
				this.code1 = value;	
			}
		}		
						

		/// <summary>
		/// 基本单位编码 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.基本单位编码
		/// </summary>
		/// <value>System.String</value>
		public System.String InventoryUOM
		{
			get	
			{	
				return this.inventoryUOM;
			}

			set	
			{	
				this.inventoryUOM = value;	
			}
		}		
						

		/// <summary>
		/// 生效 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.生效
		/// </summary>
		/// <value>System.String</value>
		public System.String IsEffective
		{
			get	
			{	
				return this.isEffective;
			}

			set	
			{	
				this.isEffective = value;	
			}
		}		
						

		/// <summary>
		/// 失效日期 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.失效日期
		/// </summary>
		/// <value>System.String</value>
		public System.String DisableDate
		{
			get	
			{	
				return this.disableDate;
			}

			set	
			{	
				this.disableDate = value;	
			}
		}		
						

		/// <summary>
		/// 生效日期 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.生效日期
		/// </summary>
		/// <value>System.String</value>
		public System.String EffectiveDate
		{
			get	
			{	
				return this.effectiveDate;
			}

			set	
			{	
				this.effectiveDate = value;	
			}
		}		
						

		/// <summary>
		/// 描述 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.描述
		/// </summary>
		/// <value>System.String</value>
		public System.String Description
		{
			get	
			{	
				return this.description;
			}

			set	
			{	
				this.description = value;	
			}
		}		
						

		/// <summary>
		/// 状态 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.状态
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
		/// SrcID (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.SrcID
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
		/// 实体扩展字段集合 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.实体扩展字段集合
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
		/// 料品形态属性 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.料品形态属性
		/// </summary>
		/// <value>System.String</value>
		public System.String ItemFormAttribute
		{
			get	
			{	
				return this.itemFormAttribute;
			}

			set	
			{	
				this.itemFormAttribute = value;	
			}
		}		
						

		/// <summary>
		/// 是否下发 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.是否下发
		/// </summary>
		/// <value>System.String</value>
		public System.String IsSendObj
		{
			get	
			{	
				return this.isSendObj;
			}

			set	
			{	
				this.isSendObj = value;	
			}
		}		
						

		/// <summary>
		/// 财务分类编码 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.财务分类编码
		/// </summary>
		/// <value>System.String</value>
		public System.String AssetCategory
		{
			get	
			{	
				return this.assetCategory;
			}

			set	
			{	
				this.assetCategory = value;	
			}
		}		
						

		/// <summary>
		/// 成本分类编码 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.成本分类编码
		/// </summary>
		/// <value>System.String</value>
		public System.String CostCategory
		{
			get	
			{	
				return this.costCategory;
			}

			set	
			{	
				this.costCategory = value;	
			}
		}		
						

		/// <summary>
		/// 信用分类编码 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.信用分类编码
		/// </summary>
		/// <value>System.String</value>
		public System.String CreditCategory
		{
			get	
			{	
				return this.creditCategory;
			}

			set	
			{	
				this.creditCategory = value;	
			}
		}		
						

		/// <summary>
		/// MRP分类编码 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.MRP分类编码
		/// </summary>
		/// <value>System.String</value>
		public System.String MRPCategory
		{
			get	
			{	
				return this.mRPCategory;
			}

			set	
			{	
				this.mRPCategory = value;	
			}
		}		
						

		/// <summary>
		/// 价格分类编码 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.价格分类编码
		/// </summary>
		/// <value>System.String</value>
		public System.String PriceCategory
		{
			get	
			{	
				return this.priceCategory;
			}

			set	
			{	
				this.priceCategory = value;	
			}
		}		
						

		/// <summary>
		/// 生产分类编码 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.生产分类编码
		/// </summary>
		/// <value>System.String</value>
		public System.String ProductionCategory
		{
			get	
			{	
				return this.productionCategory;
			}

			set	
			{	
				this.productionCategory = value;	
			}
		}		
						

		/// <summary>
		/// 采购分类编码 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.采购分类编码
		/// </summary>
		/// <value>System.String</value>
		public System.String PurchaseCategory
		{
			get	
			{	
				return this.purchaseCategory;
			}

			set	
			{	
				this.purchaseCategory = value;	
			}
		}		
						

		/// <summary>
		/// 销售分类编码 (该属性可为空,且无默认值)
		/// 创建料品档案服务.Misc.销售分类编码
		/// </summary>
		/// <value>System.String</value>
		public System.String SaleCategory
		{
			get	
			{	
				return this.saleCategory;
			}

			set	
			{	
				this.saleCategory = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public CreateItemMasterProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateItemMaster>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateItemMaster>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateItemMaster>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateItemMaster channel = oChannel as ICreateItemMaster;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , code, mainItemCategory, name, sPECS, code1, inventoryUOM, isEffective, disableDate, effectiveDate, description, status, srcID, descFlexFieldInfo, itemFormAttribute, isSendObj, assetCategory, costCategory, creditCategory, mRPCategory, priceCategory, productionCategory, purchaseCategory, saleCategory);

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

