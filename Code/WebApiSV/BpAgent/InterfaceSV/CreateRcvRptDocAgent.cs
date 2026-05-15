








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
    public interface ICreateRcvRptDoc
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docTypeCode, System.String docNo, System.String status, System.String businessDate, System.String direction, System.String rcvDep, System.String rcvPerson, System.String actualRcvTime, System.String memo, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.RcvRptDocLineMDOTData> lines, System.String srcDocType);
    }

    [Serializable]    
    public class CreateRcvRptDocProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateRcvRptDoc
    {
	#region Fields	
				private System.String docTypeCode ;
						private System.String docNo ;
						private System.String status ;
						private System.String businessDate ;
						private System.String direction ;
						private System.String rcvDep ;
						private System.String rcvPerson ;
						private System.String actualRcvTime ;
						private System.String memo ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private List<UFIDA.U9.Cust.HanYu.InterfaceSV.RcvRptDocLineMDOTData> lines ;
						private System.String srcDocType ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 单据类型编码 (该属性可为空,且无默认值)
		/// 创建入库单服务.Misc.单据类型编码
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
		/// 创建入库单服务.Misc.单号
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
		/// 状态 (该属性可为空,且无默认值)
		/// 创建入库单服务.Misc.状态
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
		/// 单据日期 (该属性可为空,且无默认值)
		/// 创建入库单服务.Misc.单据日期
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
		/// 收发类型 (该属性可为空,且无默认值)
		/// 创建入库单服务.Misc.收发类型
		/// </summary>
		/// <value>System.String</value>
		public System.String Direction
		{
			get	
			{	
				return this.direction;
			}

			set	
			{	
				this.direction = value;	
			}
		}		
						

		/// <summary>
		/// 入库部门 (该属性可为空,且无默认值)
		/// 创建入库单服务.Misc.入库部门
		/// </summary>
		/// <value>System.String</value>
		public System.String RcvDep
		{
			get	
			{	
				return this.rcvDep;
			}

			set	
			{	
				this.rcvDep = value;	
			}
		}		
						

		/// <summary>
		/// 入库人 (该属性可为空,且无默认值)
		/// 创建入库单服务.Misc.入库人
		/// </summary>
		/// <value>System.String</value>
		public System.String RcvPerson
		{
			get	
			{	
				return this.rcvPerson;
			}

			set	
			{	
				this.rcvPerson = value;	
			}
		}		
						

		/// <summary>
		/// 入库时间 (该属性可为空,且无默认值)
		/// 创建入库单服务.Misc.入库时间
		/// </summary>
		/// <value>System.String</value>
		public System.String ActualRcvTime
		{
			get	
			{	
				return this.actualRcvTime;
			}

			set	
			{	
				this.actualRcvTime = value;	
			}
		}		
						

		/// <summary>
		/// 备注 (该属性可为空,且无默认值)
		/// 创建入库单服务.Misc.备注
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
		/// 创建入库单服务.Misc.SrcID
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
		/// 创建入库单服务.Misc.实体扩展字段集合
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
		/// 入库单单行数据 (该属性可为空,且无默认值)
		/// 创建入库单服务.Misc.入库单单行数据
		/// </summary>
		/// <value></value>
		public List<UFIDA.U9.Cust.HanYu.InterfaceSV.RcvRptDocLineMDOTData> Lines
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
		/// 创建入库单服务.Misc.来源类别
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
			
	#endregion	


	#region Constructors
        public CreateRcvRptDocProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateRcvRptDoc>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateRcvRptDoc>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateRcvRptDoc>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateRcvRptDoc channel = oChannel as ICreateRcvRptDoc;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , docTypeCode, docNo, status, businessDate, direction, rcvDep, rcvPerson, actualRcvTime, memo, srcID, descFlexFieldInfo, lines, srcDocType);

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
					foreach(UFIDA.U9.Cust.HanYu.InterfaceSV.RcvRptDocLineMDOTData objdata in Lines)
					{
						objdata.DoSerializeKeyList(dict);
					}
				}
			}
							
		}
		#endregion 

    }
}

