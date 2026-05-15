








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
    public interface IUpdateFoLineQty
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String docNo, System.String docLineNo, System.String itemCode, System.String num, System.String shipPlanDate, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String status);
    }

    [Serializable]    
    public class UpdateFoLineQtyProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IUpdateFoLineQty
    {
	#region Fields	
				private System.String docNo ;
						private System.String docLineNo ;
						private System.String itemCode ;
						private System.String num ;
						private System.String shipPlanDate ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private System.String status ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 单号 (该属性可为空,且无默认值)
		/// 修改预测订单行数量服务.Misc.单号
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
		/// 行号 (该属性可为空,且无默认值)
		/// 修改预测订单行数量服务.Misc.行号
		/// </summary>
		/// <value>System.String</value>
		public System.String DocLineNo
		{
			get	
			{	
				return this.docLineNo;
			}

			set	
			{	
				this.docLineNo = value;	
			}
		}		
						

		/// <summary>
		/// 料号 (该属性可为空,且无默认值)
		/// 修改预测订单行数量服务.Misc.料号
		/// </summary>
		/// <value>System.String</value>
		public System.String ItemCode
		{
			get	
			{	
				return this.itemCode;
			}

			set	
			{	
				this.itemCode = value;	
			}
		}		
						

		/// <summary>
		/// 数量 (该属性可为空,且无默认值)
		/// 修改预测订单行数量服务.Misc.数量
		/// </summary>
		/// <value>System.String</value>
		public System.String Num
		{
			get	
			{	
				return this.num;
			}

			set	
			{	
				this.num = value;	
			}
		}		
						

		/// <summary>
		/// 交期 (该属性可为空,且无默认值)
		/// 修改预测订单行数量服务.Misc.交期
		/// </summary>
		/// <value>System.String</value>
		public System.String ShipPlanDate
		{
			get	
			{	
				return this.shipPlanDate;
			}

			set	
			{	
				this.shipPlanDate = value;	
			}
		}		
						

		/// <summary>
		/// SrcID (该属性可为空,且无默认值)
		/// 修改预测订单行数量服务.Misc.SrcID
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
		/// 修改预测订单行数量服务.Misc.实体扩展字段集合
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
		/// 修改预测订单行数量服务.Misc.状态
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
			
	#endregion	


	#region Constructors
        public UpdateFoLineQtyProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IUpdateFoLineQty>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IUpdateFoLineQty>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.IUpdateFoLineQty>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            IUpdateFoLineQty channel = oChannel as IUpdateFoLineQty;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , docNo, docLineNo, itemCode, num, shipPlanDate, srcID, descFlexFieldInfo, status);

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

