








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
    public interface ICreateCompleteRpts
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String businessDate, System.String handleDeptCode, System.String handlePersonCode, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String status, System.String docNo, System.String mO, System.String lotCode, System.String completeDate, System.String completeQty, System.String whCode, System.String binCode);
    }

    [Serializable]    
    public class CreateCompleteRptsProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateCompleteRpts
    {
	#region Fields	
				private System.String docTypeCode ;
						private System.String businessDate ;
						private System.String handleDeptCode ;
						private System.String handlePersonCode ;
						private System.String memo ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private System.String status ;
						private System.String docNo ;
						private System.String mO ;
						private System.String lotCode ;
						private System.String completeDate ;
						private System.String completeQty ;
						private System.String whCode ;
						private System.String binCode ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 单据类型编码 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.单据类型编码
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
		/// 单据日期 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.单据日期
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
		/// 入库部门编码 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.入库部门编码
		/// </summary>
		/// <value>System.String</value>
		public System.String HandleDeptCode
		{
			get	
			{	
				return this.handleDeptCode;
			}

			set	
			{	
				this.handleDeptCode = value;	
			}
		}		
						

		/// <summary>
		/// 入库人编码 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.入库人编码
		/// </summary>
		/// <value>System.String</value>
		public System.String HandlePersonCode
		{
			get	
			{	
				return this.handlePersonCode;
			}

			set	
			{	
				this.handlePersonCode = value;	
			}
		}		
						

		/// <summary>
		/// 备注 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.备注
		/// </summary>
		/// <value>System.String</value>
		public System.String Memo
		{
			get	
			{	
				return this.memo;
			}

			set	
			{	
				this.memo = value;	
			}
		}		
						

		/// <summary>
		/// SrcID (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.SrcID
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
		/// 创建完工报告服务.Misc.实体扩展字段集合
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
		/// 状态 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.状态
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
		/// 单号 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.单号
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
		/// 生产订单号 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.生产订单号
		/// </summary>
		/// <value>System.String</value>
		public System.String MO
		{
			get	
			{	
				return this.mO;
			}

			set	
			{	
				this.mO = value;	
			}
		}		
						

		/// <summary>
		/// 批号 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.批号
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
		/// 完工日期 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.完工日期
		/// </summary>
		/// <value>System.String</value>
		public System.String CompleteDate
		{
			get	
			{	
				return this.completeDate;
			}

			set	
			{	
				this.completeDate = value;	
			}
		}		
						

		/// <summary>
		/// 完工数量 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.完工数量
		/// </summary>
		/// <value>System.String</value>
		public System.String CompleteQty
		{
			get	
			{	
				return this.completeQty;
			}

			set	
			{	
				this.completeQty = value;	
			}
		}		
						

		/// <summary>
		/// 存储地点编码 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.存储地点编码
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
		/// 库位编码 (该属性可为空,且无默认值)
		/// 创建完工报告服务.Misc.库位编码
		/// </summary>
		/// <value>System.String</value>
		public System.String BinCode
		{
			get	
			{	
				return this.binCode;
			}

			set	
			{	
				this.binCode = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public CreateCompleteRptsProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateCompleteRpts>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateCompleteRpts>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateCompleteRpts>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateCompleteRpts channel = oChannel as ICreateCompleteRpts;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , docTypeCode, businessDate, handleDeptCode, handlePersonCode, memo, srcID, descFlexFieldInfo, status, docNo, mO, lotCode, completeDate, completeQty, whCode, binCode);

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

