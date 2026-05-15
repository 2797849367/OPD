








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
    public interface IBatchCreateItemMaster
    {
		[OperationContract()]
		List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> Do(UFSoft.UBF.Service.ISVContext context ,List<UFIDA.U9.Cust.HanYu.InterfaceSV.ItemMasterMDTOData> data, System.String isSendObj);
    }

    [Serializable]    
    public class BatchCreateItemMasterProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IBatchCreateItemMaster
    {
	#region Fields	
				private List<UFIDA.U9.Cust.HanYu.InterfaceSV.ItemMasterMDTOData> data ;
						private System.String isSendObj ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 批量料品档案信息 (该属性可为空,且无默认值)
		/// 批量创建料品档案服务.Misc.批量料品档案信息
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.ItemMasterMDTOData> Data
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
		/// 是否下发 (该属性可为空,且无默认值)
		/// 批量创建料品档案服务.Misc.是否下发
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
			
	#endregion	


	#region Constructors
        public BatchCreateItemMasterProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> Do(string targetSite)
        {
  			InitKeyList() ;
			List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> result = (List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData>)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IBatchCreateItemMaster>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> Do(long targetOrgId)
        {
  			InitKeyList() ;
			List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> result = (List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData>)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IBatchCreateItemMaster>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> Do()
        {
  			InitKeyList() ;
 			List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> result = (List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData>)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IBatchCreateItemMaster>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            IBatchCreateItemMaster channel = oChannel as IBatchCreateItemMaster;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , data, isSendObj);

	    }
            return  null;
        }
		#endregion
		
		//处理由于序列化导致的返回值接口变化，而进行返回值的实际类型转换处理．
		private List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> GetRealResult(List<UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData> result)
		{
								return result ;
			}
		#region  Init KeyList 
		//初始化SKey集合--由于接口不一样.BP.SV都要处理
		private void InitKeyList()
		{
			System.Collections.Hashtable dict = new System.Collections.Hashtable() ;
						{
				if (Data!=null)
				{
					foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.ItemMasterMDTOData objdata in Data)
					{
						objdata.DoSerializeKeyList(dict);
					}
				}
			}
							
		}
		#endregion 

    }
}

