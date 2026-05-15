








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
    public interface ICreateRcv
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String businessDate, System.String supplierCode, System.String tCCode, System.String purOperCode, System.String purDeptCode, System.String srcDocType, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.RcvLineMDTOData> lines, System.String memo, System.String srcID, System.String status, System.String docNo, System.String aCCode, System.String confirmDate, System.String deliverBillNo, System.String rtnCustomerCode, System.String isTaxPrice);
    }

    [Serializable]    
    public class CreateRcvProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateRcv
    {
	#region Fields	
				private System.String docTypeCode ;
						private System.String businessDate ;
						private System.String supplierCode ;
						private System.String tCCode ;
						private System.String purOperCode ;
						private System.String purDeptCode ;
						private System.String srcDocType ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private List<UFIDA.U9.Cust.HanYu.InterfaceSV.RcvLineMDTOData> lines ;
						private System.String memo ;
						private System.String srcID ;
						private System.String status ;
						private System.String docNo ;
						private System.String aCCode ;
						private System.String confirmDate ;
						private System.String deliverBillNo ;
						private System.String rtnCustomerCode ;
						private System.String isTaxPrice ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 单据类型编码 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.单据类型编码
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
		/// 新增收货单服务.Misc.单据日期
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
		/// 供应商编码 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.供应商编码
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
		/// 交易币编码 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.交易币编码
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
		/// 业务员编码 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.业务员编码
		/// </summary>
		/// <value>System.String</value>
		public System.String PurOperCode
		{
			get	
			{	
				return this.purOperCode;
			}

			set	
			{	
				this.purOperCode = value;	
			}
		}		
						

		/// <summary>
		/// 部门编码 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.部门编码
		/// </summary>
		/// <value>System.String</value>
		public System.String PurDeptCode
		{
			get	
			{	
				return this.purDeptCode;
			}

			set	
			{	
				this.purDeptCode = value;	
			}
		}		
						

		/// <summary>
		/// 来源类别 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.来源类别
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
		/// 实体扩展字段集合 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.实体扩展字段集合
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
		/// 收货单行 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.收货单行
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.RcvLineMDTOData> Lines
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
		/// 备注 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.备注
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
		/// 新增收货单服务.Misc.SrcID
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
		/// 状态 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.状态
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
		/// 新增收货单服务.Misc.单号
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
		/// 核币编码 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.核币编码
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
		/// 入库确认日期 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.入库确认日期
		/// </summary>
		/// <value>System.String</value>
		public System.String ConfirmDate
		{
			get	
			{	
				return this.confirmDate;
			}

			set	
			{	
				this.confirmDate = value;	
			}
		}		
						

		/// <summary>
		/// 送货单号 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.送货单号
		/// </summary>
		/// <value>System.String</value>
		public System.String DeliverBillNo
		{
			get	
			{	
				return this.deliverBillNo;
			}

			set	
			{	
				this.deliverBillNo = value;	
			}
		}		
						

		/// <summary>
		/// 退货客户编码 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.退货客户编码
		/// </summary>
		/// <value>System.String</value>
		public System.String RtnCustomerCode
		{
			get	
			{	
				return this.rtnCustomerCode;
			}

			set	
			{	
				this.rtnCustomerCode = value;	
			}
		}		
						

		/// <summary>
		/// 价格含税 (该属性可为空,且无默认值)
		/// 新增收货单服务.Misc.价格含税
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
        public CreateRcvProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateRcv>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateRcv>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateRcv>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateRcv channel = oChannel as ICreateRcv;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , docTypeCode, businessDate, supplierCode, tCCode, purOperCode, purDeptCode, srcDocType, descFlexFieldInfo, lines, memo, srcID, status, docNo, aCCode, confirmDate, deliverBillNo, rtnCustomerCode, isTaxPrice);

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
					foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.RcvLineMDTOData objdata in Lines)
					{
						objdata.DoSerializeKeyList(dict);
					}
				}
			}
																																															
		}
		#endregion 

    }
}

