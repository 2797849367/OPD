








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
    public interface IDocRetFromMRP
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docClass, System.String docNo, System.String approvalStatus, System.String approvalMsg, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String approvedBy, System.String approvedOn);
    }

    [Serializable]    
    public class DocRetFromMRPProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IDocRetFromMRP
    {
	#region Fields	
				private System.String docClass ;
						private System.String docNo ;
						private System.String approvalStatus ;
						private System.String approvalMsg ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private System.String approvedBy ;
						private System.String approvedOn ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 单据种类 (该属性可为空,且无默认值)
		/// 单据状态回传服务.Misc.单据种类
		/// </summary>
		/// <value>System.String</value>
		public System.String DocClass
		{
			get	
			{	
				return this.docClass;
			}

			set	
			{	
				this.docClass = value;	
			}
		}		
						

		/// <summary>
		/// 单号 (该属性可为空,且无默认值)
		/// 单据状态回传服务.Misc.单号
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
		/// 审核状态 (该属性可为空,且无默认值)
		/// 单据状态回传服务.Misc.审核状态
		/// </summary>
		/// <value>System.String</value>
		public System.String ApprovalStatus
		{
			get	
			{	
				return this.approvalStatus;
			}

			set	
			{	
				this.approvalStatus = value;	
			}
		}		
						

		/// <summary>
		/// 审核信息 (该属性可为空,且无默认值)
		/// 单据状态回传服务.Misc.审核信息
		/// </summary>
		/// <value>System.String</value>
		public System.String ApprovalMsg
		{
			get	
			{	
				return this.approvalMsg;
			}

			set	
			{	
				this.approvalMsg = value;	
			}
		}		
						

		/// <summary>
		/// SrcID (该属性可为空,且无默认值)
		/// 单据状态回传服务.Misc.SrcID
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
		/// 单据状态回传服务.Misc.实体扩展字段集合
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
		/// 审核人 (该属性可为空,且无默认值)
		/// 单据状态回传服务.Misc.审核人
		/// </summary>
		/// <value>System.String</value>
		public System.String ApprovedBy
		{
			get	
			{	
				return this.approvedBy;
			}

			set	
			{	
				this.approvedBy = value;	
			}
		}		
						

		/// <summary>
		/// 审核日期 (该属性可为空,且无默认值)
		/// 单据状态回传服务.Misc.审核日期
		/// </summary>
		/// <value>System.String</value>
		public System.String ApprovedOn
		{
			get	
			{	
				return this.approvedOn;
			}

			set	
			{	
				this.approvedOn = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public DocRetFromMRPProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IDocRetFromMRP>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IDocRetFromMRP>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IDocRetFromMRP>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            IDocRetFromMRP channel = oChannel as IDocRetFromMRP;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , docClass, docNo, approvalStatus, approvalMsg, srcID, descFlexFieldInfo, approvedBy, approvedOn);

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

