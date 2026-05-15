








namespace UFIDA.U9.Cust.HanYu.CreateDocSV.Proxy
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

    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.CreateDocSV")]
    public interface ICreatePMRecedeIssueDoc
    {
		[OperationContract()]
		System.Int32 Do(UFSoft.UBF.Service.ISVContext context ,System.String type);
    }

    [Serializable]    
    public class CreatePMRecedeIssueDocProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.CreateDocSV.Proxy.ICreatePMRecedeIssueDoc
    {
	#region Fields	
				private System.String type ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 类型 (该属性可为空,且无默认值)
		/// 创建委外退料单.Misc.类型
		/// </summary>
		/// <value>System.String</value>
		public System.String Type
		{
			get	
			{	
				return this.type;
			}

			set	
			{	
				this.type = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public CreatePMRecedeIssueDocProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public System.Int32 Do(string targetSite)
        {
  			InitKeyList() ;
			System.Int32 result = (System.Int32)InvokeBySite<UFIDA.U9.Cust.HanYu.CreateDocSV.Proxy.ICreatePMRecedeIssueDoc>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public System.Int32 Do(long targetOrgId)
        {
  			InitKeyList() ;
			System.Int32 result = (System.Int32)InvokeByOrg<UFIDA.U9.Cust.HanYu.CreateDocSV.Proxy.ICreatePMRecedeIssueDoc>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public System.Int32 Do()
        {
  			InitKeyList() ;
 			System.Int32 result = (System.Int32)InvokeAgent<UFIDA.U9.Cust.HanYu.CreateDocSV.Proxy.ICreatePMRecedeIssueDoc>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreatePMRecedeIssueDoc channel = oChannel as ICreatePMRecedeIssueDoc;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , type);

	    }
            return  (System.Int32)0;
        }
		#endregion
		
		//处理由于序列化导致的返回值接口变化，而进行返回值的实际类型转换处理．
		private System.Int32 GetRealResult(System.Int32 result)
		{

				return result ;
		}
		#region  Init KeyList 
		//初始化SKey集合--由于接口不一样.BP.SV都要处理
		private void InitKeyList()
		{
			System.Collections.Hashtable dict = new System.Collections.Hashtable() ;
					
		}
		#endregion 

    }
}

