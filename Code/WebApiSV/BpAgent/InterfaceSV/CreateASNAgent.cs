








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
    public interface ICreateASN
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String docNo, System.String businessDate, System.String status, System.String supplierCode, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.ASNLineMDTOData> lines, System.String srcDocType, System.String shipper, System.String shipContact, System.String shipDate, System.String telNum, System.String carNo, System.String boxNo, System.String planArriveDate);
    }

    [Serializable]    
    public class CreateASNProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateASN
    {
	#region Fields	
				private System.String docTypeCode ;
						private System.String docNo ;
						private System.String businessDate ;
						private System.String status ;
						private System.String supplierCode ;
						private System.String memo ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private List<UFIDA.U9.Cust.HanYu.InterfaceSV.ASNLineMDTOData> lines ;
						private System.String srcDocType ;
						private System.String shipper ;
						private System.String shipContact ;
						private System.String shipDate ;
						private System.String telNum ;
						private System.String carNo ;
						private System.String boxNo ;
						private System.String planArriveDate ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 单据类型编码 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.单据类型编码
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
		/// 新增ASN订单服务.Misc.单号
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
		/// 新增ASN订单服务.Misc.单据日期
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
		/// 新增ASN订单服务.Misc.状态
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
		/// 供应商编码 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.供应商编码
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
		/// 备注 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.备注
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
		/// 新增ASN订单服务.Misc.SrcID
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
		/// 实体扩展字段数据集合 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.实体扩展字段数据集合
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
		/// ASN订单行 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.ASN订单行
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.ASNLineMDTOData> Lines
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
		/// 来源类别 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.来源类别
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
		/// 承运人 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.承运人
		/// </summary>
		/// <value>System.String</value>
		public System.String Shipper
		{
			get	
			{	
				return this.shipper;
			}

			set	
			{	
				this.shipper = value;	
			}
		}		
						

		/// <summary>
		/// 发货联系人 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.发货联系人
		/// </summary>
		/// <value>System.String</value>
		public System.String ShipContact
		{
			get	
			{	
				return this.shipContact;
			}

			set	
			{	
				this.shipContact = value;	
			}
		}		
						

		/// <summary>
		/// 发货日期 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.发货日期
		/// </summary>
		/// <value>System.String</value>
		public System.String ShipDate
		{
			get	
			{	
				return this.shipDate;
			}

			set	
			{	
				this.shipDate = value;	
			}
		}		
						

		/// <summary>
		/// 电话 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.电话
		/// </summary>
		/// <value>System.String</value>
		public System.String TelNum
		{
			get	
			{	
				return this.telNum;
			}

			set	
			{	
				this.telNum = value;	
			}
		}		
						

		/// <summary>
		/// 车牌号码 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.车牌号码
		/// </summary>
		/// <value>System.String</value>
		public System.String CarNo
		{
			get	
			{	
				return this.carNo;
			}

			set	
			{	
				this.carNo = value;	
			}
		}		
						

		/// <summary>
		/// 集装箱号 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.集装箱号
		/// </summary>
		/// <value>System.String</value>
		public System.String BoxNo
		{
			get	
			{	
				return this.boxNo;
			}

			set	
			{	
				this.boxNo = value;	
			}
		}		
						

		/// <summary>
		/// 预计送达日期 (该属性可为空,且无默认值)
		/// 新增ASN订单服务.Misc.预计送达日期
		/// </summary>
		/// <value>System.String</value>
		public System.String PlanArriveDate
		{
			get	
			{	
				return this.planArriveDate;
			}

			set	
			{	
				this.planArriveDate = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public CreateASNProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateASN>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateASN>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateASN>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateASN channel = oChannel as ICreateASN;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , docTypeCode, docNo, businessDate, status, supplierCode, memo, srcID, descFlexFieldInfo, lines, srcDocType, shipper, shipContact, shipDate, telNum, carNo, boxNo, planArriveDate);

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
					foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.ASNLineMDTOData objdata in Lines)
					{
						objdata.DoSerializeKeyList(dict);
					}
				}
			}
																																										
		}
		#endregion 

    }
}

