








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
    public interface ICreateAPBillHead
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String docNo, System.String businessDate, System.String supplierCode, System.String supplierSiteCode, System.String invoiceNum, System.String invoiceDate, System.String receiveInvoiceDate, System.String aCCode, System.String accrueDate, System.String accrueTerm, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String status, List<UFIDA.U9.Cust.HanYu.InterfaceSV.APBillLineMDOTData> lines, System.String taxFreeLicense, System.String bizOrg, System.String settleOrg, System.String matchLayer);
    }

    [Serializable]    
    public class CreateAPBillHeadProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateAPBillHead
    {
	#region Fields	
				private System.String docTypeCode ;
						private System.String docNo ;
						private System.String businessDate ;
						private System.String supplierCode ;
						private System.String supplierSiteCode ;
						private System.String invoiceNum ;
						private System.String invoiceDate ;
						private System.String receiveInvoiceDate ;
						private System.String aCCode ;
						private System.String accrueDate ;
						private System.String accrueTerm ;
						private System.String memo ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private System.String status ;
						private List<UFIDA.U9.Cust.HanYu.InterfaceSV.APBillLineMDOTData> lines ;
						private System.String taxFreeLicense ;
						private System.String bizOrg ;
						private System.String settleOrg ;
						private System.String matchLayer ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 单据类型编码 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.单据类型编码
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
		/// 新增应付单表服务.Misc.单号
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
		/// 新增应付单表服务.Misc.单据日期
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
		/// 新增应付单表服务.Misc.供应商编码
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
		/// 供应商位置编码 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.供应商位置编码
		/// </summary>
		/// <value>System.String</value>
		public System.String SupplierSiteCode
		{
			get	
			{	
				return this.supplierSiteCode;
			}

			set	
			{	
				this.supplierSiteCode = value;	
			}
		}		
						

		/// <summary>
		/// 发票号 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.发票号
		/// </summary>
		/// <value>System.String</value>
		public System.String InvoiceNum
		{
			get	
			{	
				return this.invoiceNum;
			}

			set	
			{	
				this.invoiceNum = value;	
			}
		}		
						

		/// <summary>
		/// 发票日期 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.发票日期
		/// </summary>
		/// <value>System.String</value>
		public System.String InvoiceDate
		{
			get	
			{	
				return this.invoiceDate;
			}

			set	
			{	
				this.invoiceDate = value;	
			}
		}		
						

		/// <summary>
		/// 收票日期 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.收票日期
		/// </summary>
		/// <value>System.String</value>
		public System.String ReceiveInvoiceDate
		{
			get	
			{	
				return this.receiveInvoiceDate;
			}

			set	
			{	
				this.receiveInvoiceDate = value;	
			}
		}		
						

		/// <summary>
		/// 核币编码 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.核币编码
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
		/// 立账日期 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.立账日期
		/// </summary>
		/// <value>System.String</value>
		public System.String AccrueDate
		{
			get	
			{	
				return this.accrueDate;
			}

			set	
			{	
				this.accrueDate = value;	
			}
		}		
						

		/// <summary>
		/// 立账条件 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.立账条件
		/// </summary>
		/// <value>System.String</value>
		public System.String AccrueTerm
		{
			get	
			{	
				return this.accrueTerm;
			}

			set	
			{	
				this.accrueTerm = value;	
			}
		}		
						

		/// <summary>
		/// 备注 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.备注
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
		/// 新增应付单表服务.Misc.SrcID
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
		/// 新增应付单表服务.Misc.实体扩展字段集合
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
		/// 新增应付单表服务.Misc.状态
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
		/// 应付单表行数据 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.应付单表行数据
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.APBillLineMDOTData> Lines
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
		/// 免税证号 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.免税证号
		/// </summary>
		/// <value>System.String</value>
		public System.String TaxFreeLicense
		{
			get	
			{	
				return this.taxFreeLicense;
			}

			set	
			{	
				this.taxFreeLicense = value;	
			}
		}		
						

		/// <summary>
		/// 业务组织 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.业务组织
		/// </summary>
		/// <value>System.String</value>
		public System.String BizOrg
		{
			get	
			{	
				return this.bizOrg;
			}

			set	
			{	
				this.bizOrg = value;	
			}
		}		
						

		/// <summary>
		/// 结算组织 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.结算组织
		/// </summary>
		/// <value>System.String</value>
		public System.String SettleOrg
		{
			get	
			{	
				return this.settleOrg;
			}

			set	
			{	
				this.settleOrg = value;	
			}
		}		
						

		/// <summary>
		/// 匹配层级 (该属性可为空,且无默认值)
		/// 新增应付单表服务.Misc.匹配层级
		/// </summary>
		/// <value>System.String</value>
		public System.String MatchLayer
		{
			get	
			{	
				return this.matchLayer;
			}

			set	
			{	
				this.matchLayer = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public CreateAPBillHeadProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateAPBillHead>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateAPBillHead>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateAPBillHead>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateAPBillHead channel = oChannel as ICreateAPBillHead;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , docTypeCode, docNo, businessDate, supplierCode, supplierSiteCode, invoiceNum, invoiceDate, receiveInvoiceDate, aCCode, accrueDate, accrueTerm, memo, srcID, descFlexFieldInfo, status, lines, taxFreeLicense, bizOrg, settleOrg, matchLayer);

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
					foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.APBillLineMDOTData objdata in Lines)
					{
						objdata.DoSerializeKeyList(dict);
					}
				}
			}
																						
		}
		#endregion 

    }
}

