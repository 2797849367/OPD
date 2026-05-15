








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
    public interface ITestInterface
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String data, List<UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData> descFlexField, System.String sql);
    }

    [Serializable]    
    public class TestInterfaceProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ITestInterface
    {
	#region Fields	
				private System.String data ;
						private List<UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData> descFlexField ;
						private System.String sql ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 传递数据 (该属性可为空,且无默认值)
		/// 测试接口服务.Misc.传递数据
		/// </summary>
		/// <value>System.String</value>
		public System.String Data
		{
			get	
			{	
				return this.data;
			}

			set	
			{	
				this.data = value;	
			}
		}		
						

		/// <summary>
		/// 实体扩展字段数据集合 (该属性可为空,且无默认值)
		/// 测试接口服务.Misc.实体扩展字段数据集合
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData> DescFlexField
		{
			get	
			{	
				return this.descFlexField;
			}

			set	
			{	
				this.descFlexField = value;	
			}
		}		
						

		/// <summary>
		/// SQL (该属性可为空,且无默认值)
		/// 测试接口服务.Misc.SQL
		/// </summary>
		/// <value>System.String</value>
		public System.String Sql
		{
			get	
			{	
				return this.sql;
			}

			set	
			{	
				this.sql = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public TestInterfaceProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ITestInterface>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ITestInterface>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ITestInterface>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ITestInterface channel = oChannel as ITestInterface;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , data, descFlexField, sql);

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
				if (DescFlexField!=null)
				{
					foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData objdata in DescFlexField)
					{
						objdata.DoSerializeKeyList(dict);
					}
				}
			}
							
		}
		#endregion 

    }
}

