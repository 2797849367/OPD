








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
    public interface ICreateCustomer
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String code, System.String department, System.String name, System.String shortName, System.String customerCategory, System.String saleser, System.String searchCode, System.String status, System.String isCreditCheck, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String tradeCurrency, System.String payCurrency, System.String taxSchedule, System.String shippmentRule, System.String recervalTerm, System.String aRConfirmTerm, System.String supplySource, System.String defaultContact, System.String priceListCode, System.String whCode, System.String stateTaxNo, System.String isSendObj, System.String corpUnifyCode, List<UFIDA.U9.Cust.HanYu.InterfaceSV.CustomerSitesMDTOData> lines, System.String isTaxPrice);
    }

    [Serializable]    
    public class CreateCustomerProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateCustomer
    {
	#region Fields	
				private System.String code ;
						private System.String department ;
						private System.String name ;
						private System.String shortName ;
						private System.String customerCategory ;
						private System.String saleser ;
						private System.String searchCode ;
						private System.String status ;
						private System.String isCreditCheck ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private System.String isEffective ;
						private System.String effectiveDate ;
						private System.String disableDate ;
						private System.String tradeCurrency ;
						private System.String payCurrency ;
						private System.String taxSchedule ;
						private System.String shippmentRule ;
						private System.String recervalTerm ;
						private System.String aRConfirmTerm ;
						private System.String supplySource ;
						private System.String defaultContact ;
						private System.String priceListCode ;
						private System.String whCode ;
						private System.String stateTaxNo ;
						private System.String isSendObj ;
						private System.String corpUnifyCode ;
						private List<UFIDA.U9.Cust.HanYu.InterfaceSV.CustomerSitesMDTOData> lines ;
						private System.String isTaxPrice ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 客户编号 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.客户编号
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
		/// 部门 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.部门
		/// </summary>
		/// <value>System.String</value>
		public System.String Department
		{
			get	
			{	
				return this.department;
			}

			set	
			{	
				this.department = value;	
			}
		}		
						

		/// <summary>
		/// 客户名称 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.客户名称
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
		/// 简称 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.简称
		/// </summary>
		/// <value>System.String</value>
		public System.String ShortName
		{
			get	
			{	
				return this.shortName;
			}

			set	
			{	
				this.shortName = value;	
			}
		}		
						

		/// <summary>
		/// 客户分类 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.客户分类
		/// </summary>
		/// <value>System.String</value>
		public System.String CustomerCategory
		{
			get	
			{	
				return this.customerCategory;
			}

			set	
			{	
				this.customerCategory = value;	
			}
		}		
						

		/// <summary>
		/// 业务员 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.业务员
		/// </summary>
		/// <value>System.String</value>
		public System.String Saleser
		{
			get	
			{	
				return this.saleser;
			}

			set	
			{	
				this.saleser = value;	
			}
		}		
						

		/// <summary>
		/// 搜索码 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.搜索码
		/// </summary>
		/// <value>System.String</value>
		public System.String SearchCode
		{
			get	
			{	
				return this.searchCode;
			}

			set	
			{	
				this.searchCode = value;	
			}
		}		
						

		/// <summary>
		/// 状态 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.状态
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
		/// 信用检查 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.信用检查
		/// </summary>
		/// <value>System.String</value>
		public System.String IsCreditCheck
		{
			get	
			{	
				return this.isCreditCheck;
			}

			set	
			{	
				this.isCreditCheck = value;	
			}
		}		
						

		/// <summary>
		/// SrcID (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.SrcID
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
		/// 创建客户档案服务.Misc.实体扩展字段集合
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
		/// 是否生效 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.是否生效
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
		/// 生效时间 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.生效时间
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
		/// 失效时间 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.失效时间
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
		/// 交易币种 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.交易币种
		/// </summary>
		/// <value>System.String</value>
		public System.String TradeCurrency
		{
			get	
			{	
				return this.tradeCurrency;
			}

			set	
			{	
				this.tradeCurrency = value;	
			}
		}		
						

		/// <summary>
		/// 收款币种 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.收款币种
		/// </summary>
		/// <value>System.String</value>
		public System.String PayCurrency
		{
			get	
			{	
				return this.payCurrency;
			}

			set	
			{	
				this.payCurrency = value;	
			}
		}		
						

		/// <summary>
		/// 税组合 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.税组合
		/// </summary>
		/// <value>System.String</value>
		public System.String TaxSchedule
		{
			get	
			{	
				return this.taxSchedule;
			}

			set	
			{	
				this.taxSchedule = value;	
			}
		}		
						

		/// <summary>
		/// 出货原则 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.出货原则
		/// </summary>
		/// <value>System.String</value>
		public System.String ShippmentRule
		{
			get	
			{	
				return this.shippmentRule;
			}

			set	
			{	
				this.shippmentRule = value;	
			}
		}		
						

		/// <summary>
		/// 收款条件 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.收款条件
		/// </summary>
		/// <value>System.String</value>
		public System.String RecervalTerm
		{
			get	
			{	
				return this.recervalTerm;
			}

			set	
			{	
				this.recervalTerm = value;	
			}
		}		
						

		/// <summary>
		/// 立账条件 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.立账条件
		/// </summary>
		/// <value>System.String</value>
		public System.String ARConfirmTerm
		{
			get	
			{	
				return this.aRConfirmTerm;
			}

			set	
			{	
				this.aRConfirmTerm = value;	
			}
		}		
						

		/// <summary>
		/// 供应来源 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.供应来源
		/// </summary>
		/// <value>System.String</value>
		public System.String SupplySource
		{
			get	
			{	
				return this.supplySource;
			}

			set	
			{	
				this.supplySource = value;	
			}
		}		
						

		/// <summary>
		/// 联系对象 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.联系对象
		/// </summary>
		/// <value>System.String</value>
		public System.String DefaultContact
		{
			get	
			{	
				return this.defaultContact;
			}

			set	
			{	
				this.defaultContact = value;	
			}
		}		
						

		/// <summary>
		/// 价目表编码 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.价目表编码
		/// </summary>
		/// <value>System.String</value>
		public System.String PriceListCode
		{
			get	
			{	
				return this.priceListCode;
			}

			set	
			{	
				this.priceListCode = value;	
			}
		}		
						

		/// <summary>
		/// 存储地点 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.存储地点
		/// </summary>
		/// <value>System.String</value>
		public System.String WhCode
		{
			get	
			{	
				return this.whCode;
			}

			set	
			{	
				this.whCode = value;	
			}
		}		
						

		/// <summary>
		/// 纳税人识别号 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.纳税人识别号
		/// </summary>
		/// <value>System.String</value>
		public System.String StateTaxNo
		{
			get	
			{	
				return this.stateTaxNo;
			}

			set	
			{	
				this.stateTaxNo = value;	
			}
		}		
						

		/// <summary>
		/// 是否下发 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.是否下发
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
		/// 工商注册码 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.工商注册码
		/// </summary>
		/// <value>System.String</value>
		public System.String CorpUnifyCode
		{
			get	
			{	
				return this.corpUnifyCode;
			}

			set	
			{	
				this.corpUnifyCode = value;	
			}
		}		
						

		/// <summary>
		/// 客户位置集合 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.客户位置集合
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.CustomerSitesMDTOData> Lines
		{
			get	
			{	
				return this.lines;
			}

			set	
			{	
				this.lines = value;	
			}
		}		
						

		/// <summary>
		/// 价格含税 (该属性可为空,且无默认值)
		/// 创建客户档案服务.Misc.价格含税
		/// </summary>
		/// <value>System.String</value>
		public System.String IsTaxPrice
		{
			get	
			{	
				return this.isTaxPrice;
			}

			set	
			{	
				this.isTaxPrice = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public CreateCustomerProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateCustomer>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateCustomer>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateCustomer>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateCustomer channel = oChannel as ICreateCustomer;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , code, department, name, shortName, customerCategory, saleser, searchCode, status, isCreditCheck, srcID, descFlexFieldInfo, isEffective, effectiveDate, disableDate, tradeCurrency, payCurrency, taxSchedule, shippmentRule, recervalTerm, aRConfirmTerm, supplySource, defaultContact, priceListCode, whCode, stateTaxNo, isSendObj, corpUnifyCode, lines, isTaxPrice);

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
																																																																																								{
				if (Lines!=null)
				{
					foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.CustomerSitesMDTOData objdata in Lines)
					{
						objdata.DoSerializeKeyList(dict);
					}
				}
			}
							
		}
		#endregion 

    }
}

