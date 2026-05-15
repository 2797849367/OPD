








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
    public interface ICreateRecBillHead
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String docNo, System.String businessDate, System.String status, System.String receiver, System.String rC, System.String recObjType, System.String cust, System.String supp, System.String dept, System.String transactor, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.RecBillLineMDTOData> lines, System.String postPeriod, System.String suppSite, System.String custSite, System.String recDate);
    }

    [Serializable]    
    public class CreateRecBillHeadProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateRecBillHead
    {
	#region Fields	
				private System.String docTypeCode ;
						private System.String docNo ;
						private System.String businessDate ;
						private System.String status ;
						private System.String receiver ;
						private System.String rC ;
						private System.String recObjType ;
						private System.String cust ;
						private System.String supp ;
						private System.String dept ;
						private System.String transactor ;
						private System.String memo ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private List<UFIDA.U9.Cust.HanYu.InterfaceSV.RecBillLineMDTOData> lines ;
						private System.String postPeriod ;
						private System.String suppSite ;
						private System.String custSite ;
						private System.String recDate ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 单据类型编码 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.单据类型编码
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
		/// 新增收款单服务.Misc.单号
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
		/// 新增收款单服务.Misc.单据日期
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
		/// 新增收款单服务.Misc.状态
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
		/// 收款员 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.收款员
		/// </summary>
		/// <value>System.String</value>
		public System.String Receiver
		{
			get	
			{	
				return this.receiver;
			}

			set	
			{	
				this.receiver = value;	
			}
		}		
						

		/// <summary>
		/// 收款币种 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.收款币种
		/// </summary>
		/// <value>System.String</value>
		public System.String RC
		{
			get	
			{	
				return this.rC;
			}

			set	
			{	
				this.rC = value;	
			}
		}		
						

		/// <summary>
		/// 收款对象【客户 0,供应商 1】 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.收款对象【客户 0,供应商 1】
		/// </summary>
		/// <value>System.String</value>
		public System.String RecObjType
		{
			get	
			{	
				return this.recObjType;
			}

			set	
			{	
				this.recObjType = value;	
			}
		}		
						

		/// <summary>
		/// 客户 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.客户
		/// </summary>
		/// <value>System.String</value>
		public System.String Cust
		{
			get	
			{	
				return this.cust;
			}

			set	
			{	
				this.cust = value;	
			}
		}		
						

		/// <summary>
		/// 供应商 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.供应商
		/// </summary>
		/// <value>System.String</value>
		public System.String Supp
		{
			get	
			{	
				return this.supp;
			}

			set	
			{	
				this.supp = value;	
			}
		}		
						

		/// <summary>
		/// 部门 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.部门
		/// </summary>
		/// <value>System.String</value>
		public System.String Dept
		{
			get	
			{	
				return this.dept;
			}

			set	
			{	
				this.dept = value;	
			}
		}		
						

		/// <summary>
		/// 业务员 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.业务员
		/// </summary>
		/// <value>System.String</value>
		public System.String Transactor
		{
			get	
			{	
				return this.transactor;
			}

			set	
			{	
				this.transactor = value;	
			}
		}		
						

		/// <summary>
		/// 备注 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.备注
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
		/// 新增收款单服务.Misc.SrcID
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
		/// 新增收款单服务.Misc.实体扩展字段集合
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
		/// 收款单表行 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.收款单表行
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.RecBillLineMDTOData> Lines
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
		/// 记账期间 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.记账期间
		/// </summary>
		/// <value>System.String</value>
		public System.String PostPeriod
		{
			get	
			{	
				return this.postPeriod;
			}

			set	
			{	
				this.postPeriod = value;	
			}
		}		
						

		/// <summary>
		/// 供应商位置 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.供应商位置
		/// </summary>
		/// <value>System.String</value>
		public System.String SuppSite
		{
			get	
			{	
				return this.suppSite;
			}

			set	
			{	
				this.suppSite = value;	
			}
		}		
						

		/// <summary>
		/// 客户位置 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.客户位置
		/// </summary>
		/// <value>System.String</value>
		public System.String CustSite
		{
			get	
			{	
				return this.custSite;
			}

			set	
			{	
				this.custSite = value;	
			}
		}		
						

		/// <summary>
		/// 收款日期 (该属性可为空,且无默认值)
		/// 新增收款单服务.Misc.收款日期
		/// </summary>
		/// <value>System.String</value>
		public System.String RecDate
		{
			get	
			{	
				return this.recDate;
			}

			set	
			{	
				this.recDate = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public CreateRecBillHeadProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateRecBillHead>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateRecBillHead>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateRecBillHead>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateRecBillHead channel = oChannel as ICreateRecBillHead;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , docTypeCode, docNo, businessDate, status, receiver, rC, recObjType, cust, supp, dept, transactor, memo, srcID, descFlexFieldInfo, lines, postPeriod, suppSite, custSite, recDate);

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
					foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.RecBillLineMDTOData objdata in Lines)
					{
						objdata.DoSerializeKeyList(dict);
					}
				}
			}
																						
		}
		#endregion 

    }
}

