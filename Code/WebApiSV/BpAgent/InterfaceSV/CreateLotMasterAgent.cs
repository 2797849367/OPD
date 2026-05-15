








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
    public interface ICreateLotMaster
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String usingOrg, System.String itemCode, System.String lotCode, System.String lotCodingRule, System.String wHCode, System.String supplierCode, System.String validDate, System.String effectiveDatetime, System.String invalidTime, System.String customerCode, System.String description, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String srcID);
    }

    [Serializable]    
    public class CreateLotMasterProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateLotMaster
    {
	#region Fields	
				private System.String usingOrg ;
						private System.String itemCode ;
						private System.String lotCode ;
						private System.String lotCodingRule ;
						private System.String wHCode ;
						private System.String supplierCode ;
						private System.String validDate ;
						private System.String effectiveDatetime ;
						private System.String invalidTime ;
						private System.String customerCode ;
						private System.String description ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private System.String srcID ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 使用组织 (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.使用组织
		/// </summary>
		/// <value>System.String</value>
		public System.String UsingOrg
		{
			get	
			{	
				return this.usingOrg;
			}

			set	
			{	
				this.usingOrg = value;	
			}
		}		
						

		/// <summary>
		/// 料号 (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.料号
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
		/// 批号 (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.批号
		/// </summary>
		/// <value>System.String</value>
		public System.String LotCode
		{
			get	
			{	
				return this.lotCode;
			}

			set	
			{	
				this.lotCode = value;	
			}
		}		
						

		/// <summary>
		/// 编码原则 (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.编码原则
		/// </summary>
		/// <value>System.String</value>
		public System.String LotCodingRule
		{
			get	
			{	
				return this.lotCodingRule;
			}

			set	
			{	
				this.lotCodingRule = value;	
			}
		}		
						

		/// <summary>
		/// 存储地点编码 (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.存储地点编码
		/// </summary>
		/// <value>System.String</value>
		public System.String WHCode
		{
			get	
			{	
				return this.wHCode;
			}

			set	
			{	
				this.wHCode = value;	
			}
		}		
						

		/// <summary>
		/// 供应商编码 (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.供应商编码
		/// </summary>
		/// <value>System.String</value>
		public System.String SupplierCode
		{
			get	
			{	
				return this.supplierCode;
			}

			set	
			{	
				this.supplierCode = value;	
			}
		}		
						

		/// <summary>
		/// 有效期天数 (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.有效期天数
		/// </summary>
		/// <value>System.String</value>
		public System.String ValidDate
		{
			get	
			{	
				return this.validDate;
			}

			set	
			{	
				this.validDate = value;	
			}
		}		
						

		/// <summary>
		/// 生效日期 (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.生效日期
		/// </summary>
		/// <value>System.String</value>
		public System.String EffectiveDatetime
		{
			get	
			{	
				return this.effectiveDatetime;
			}

			set	
			{	
				this.effectiveDatetime = value;	
			}
		}		
						

		/// <summary>
		/// 失效日期 (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.失效日期
		/// </summary>
		/// <value>System.String</value>
		public System.String InvalidTime
		{
			get	
			{	
				return this.invalidTime;
			}

			set	
			{	
				this.invalidTime = value;	
			}
		}		
						

		/// <summary>
		/// 客户编码 (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.客户编码
		/// </summary>
		/// <value>System.String</value>
		public System.String CustomerCode
		{
			get	
			{	
				return this.customerCode;
			}

			set	
			{	
				this.customerCode = value;	
			}
		}		
						

		/// <summary>
		/// 描述 (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.描述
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
		/// 实体扩展字段数据集合 (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.实体扩展字段数据集合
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
		/// SrcID (该属性可为空,且无默认值)
		/// 创建批号主档服务.Misc.SrcID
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
			
	#endregion	


	#region Constructors
        public CreateLotMasterProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateLotMaster>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateLotMaster>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateLotMaster>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateLotMaster channel = oChannel as ICreateLotMaster;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , usingOrg, itemCode, lotCode, lotCodingRule, wHCode, supplierCode, validDate, effectiveDatetime, invalidTime, customerCode, description, descFlexFieldInfo, srcID);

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

