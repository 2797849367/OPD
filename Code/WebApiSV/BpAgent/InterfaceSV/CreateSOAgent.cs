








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
    public interface ICreateSO
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String docNo, System.String businessDate, System.String status, System.String customerCode, System.String tCCode, System.String aCCode, System.String operCode, System.String deptCode, System.String srcDocType, System.String customerPONo, System.String tradePathCode, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.SOLineMDTOData> lines, System.String isTaxPrice);
    }

    [Serializable]    
    public class CreateSOProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateSO
    {
	#region Fields	
				private System.String docTypeCode ;
						private System.String docNo ;
						private System.String businessDate ;
						private System.String status ;
						private System.String customerCode ;
						private System.String tCCode ;
						private System.String aCCode ;
						private System.String operCode ;
						private System.String deptCode ;
						private System.String srcDocType ;
						private System.String customerPONo ;
						private System.String tradePathCode ;
						private System.String memo ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private List<UFIDA.U9.Cust.HanYu.InterfaceSV.SOLineMDTOData> lines ;
						private System.String isTaxPrice ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 单据类型编码 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.单据类型编码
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
		/// 新增销售订单服务.Misc.单号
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
		/// 单据日期 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.单据日期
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
		/// 状态 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.状态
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
		/// 客户编码 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.客户编码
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
		/// 交易币编码 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.交易币编码
		/// </summary>
		/// <value>System.String</value>
		public System.String TCCode
		{
			get	
			{	
				return this.tCCode;
			}

			set	
			{	
				this.tCCode = value;	
			}
		}		
						

		/// <summary>
		/// 核币编码 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.核币编码
		/// </summary>
		/// <value>System.String</value>
		public System.String ACCode
		{
			get	
			{	
				return this.aCCode;
			}

			set	
			{	
				this.aCCode = value;	
			}
		}		
						

		/// <summary>
		/// 业务员编码 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.业务员编码
		/// </summary>
		/// <value>System.String</value>
		public System.String OperCode
		{
			get	
			{	
				return this.operCode;
			}

			set	
			{	
				this.operCode = value;	
			}
		}		
						

		/// <summary>
		/// 部门编码 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.部门编码
		/// </summary>
		/// <value>System.String</value>
		public System.String DeptCode
		{
			get	
			{	
				return this.deptCode;
			}

			set	
			{	
				this.deptCode = value;	
			}
		}		
						

		/// <summary>
		/// 来源类别 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.来源类别
		/// </summary>
		/// <value>System.String</value>
		public System.String SrcDocType
		{
			get	
			{	
				return this.srcDocType;
			}

			set	
			{	
				this.srcDocType = value;	
			}
		}		
						

		/// <summary>
		/// 客户采购订单号 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.客户采购订单号
		/// </summary>
		/// <value>System.String</value>
		public System.String CustomerPONo
		{
			get	
			{	
				return this.customerPONo;
			}

			set	
			{	
				this.customerPONo = value;	
			}
		}		
						

		/// <summary>
		/// 贸易路径 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.贸易路径
		/// </summary>
		/// <value>System.String</value>
		public System.String TradePathCode
		{
			get	
			{	
				return this.tradePathCode;
			}

			set	
			{	
				this.tradePathCode = value;	
			}
		}		
						

		/// <summary>
		/// 备注 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.备注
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
		/// 新增销售订单服务.Misc.SrcID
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
		/// 新增销售订单服务.Misc.实体扩展字段集合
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
		/// 销售订单行 (该属性可为空,且无默认值)
		/// 新增销售订单服务.Misc.销售订单行
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.SOLineMDTOData> Lines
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
		/// 新增销售订单服务.Misc.价格含税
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
        public CreateSOProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateSO>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateSO>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateSO>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateSO channel = oChannel as ICreateSO;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , docTypeCode, docNo, businessDate, status, customerCode, tCCode, aCCode, operCode, deptCode, srcDocType, customerPONo, tradePathCode, memo, srcID, descFlexFieldInfo, lines, isTaxPrice);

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
					foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.SOLineMDTOData objdata in Lines)
					{
						objdata.DoSerializeKeyList(dict);
					}
				}
			}
							
		}
		#endregion 

    }
}

