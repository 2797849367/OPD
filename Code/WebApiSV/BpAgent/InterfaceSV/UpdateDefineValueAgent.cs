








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
    public interface IUpdateDefineValue
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String code, System.String name, System.String validateType, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String srcID, List<UFIDA.U9.Cust.HanYu.InterfaceSV.DefineValuLineMDOTData> lines);
    }

    [Serializable]    
    public class UpdateDefineValueProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IUpdateDefineValue
    {
	#region Fields	
				private System.String code ;
						private System.String name ;
						private System.String validateType ;
						private System.String isEffective ;
						private System.String effectiveDate ;
						private System.String disableDate ;
						private System.String srcID ;
						private List<UFIDA.U9.Cust.HanYu.InterfaceSV.DefineValuLineMDOTData> lines ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 编码 (该属性可为空,且无默认值)
		/// 修改集值集定义服务.Misc.编码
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
		/// 名称 (该属性可为空,且无默认值)
		/// 修改集值集定义服务.Misc.名称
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
		/// 类型 (该属性可为空,但有默认值)
		/// 修改集值集定义服务.Misc.类型
		/// </summary>
		/// <value>System.String</value>
		public System.String ValidateType
		{
			get	
			{	
				return this.validateType;
			}

			set	
			{	
				this.validateType = value;	
			}
		}		
						

		/// <summary>
		/// 生效 (该属性可为空,但有默认值)
		/// 修改集值集定义服务.Misc.生效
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
		/// 生效日期 (该属性可为空,但有默认值)
		/// 修改集值集定义服务.Misc.生效日期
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
		/// 失效日期 (该属性可为空,但有默认值)
		/// 修改集值集定义服务.Misc.失效日期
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
		/// SrcID (该属性可为空,且无默认值)
		/// 修改集值集定义服务.Misc.SrcID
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
		/// 值集值定义行数据 (该属性可为空,且无默认值)
		/// 修改集值集定义服务.Misc.值集值定义行数据
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.DefineValuLineMDOTData> Lines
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
			
	#endregion	


	#region Constructors
        public UpdateDefineValueProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IUpdateDefineValue>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IUpdateDefineValue>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IUpdateDefineValue>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            IUpdateDefineValue channel = oChannel as IUpdateDefineValue;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , code, name, validateType, isEffective, effectiveDate, disableDate, srcID, lines);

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
				if (Lines!=null)
				{
					foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.DefineValuLineMDOTData objdata in Lines)
					{
						objdata.DoSerializeKeyList(dict);
					}
				}
			}
		
		}
		#endregion 

    }
}

