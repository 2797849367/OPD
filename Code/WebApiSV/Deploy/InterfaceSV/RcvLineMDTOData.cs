



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 收货单行数据 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class RcvLineMDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RcvLineMDTOData()
		{
			initData();
		}
		private void initData()
		{
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		
		

			//调用默认值初始化服务进行配置方式初始化
			UFSoft.UBF.Service.DTOService.InitConfigDefault(this);
		}
		[System.Runtime.Serialization.OnDeserializing]
		internal void OnDeserializing(System.Runtime.Serialization.StreamingContext context)
		{
			 initData();
		}
		#region Do SerializeKey -ForDTODataType
		//只为处理集合型EntityKey。原因集合型EntityKey由于使用臫的集合对象，无法实现数据共享.-UBF专用.
		public void DoSerializeKeyList(IDictionary dict)
		{
			if (dict == null ) dict = new Hashtable() ;
			if (dict[this] != null)
				return ;
			dict[this] = this;
	        	        	        	        	        	        	        	        	        	        			if (this.DescFlexFieldInfo != null) 
			{
				this.DescFlexFieldInfo.DoSerializeKeyList(dict);
			}
	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        	        
		}
		#endregion 
		/// <summary>
		/// Constructor Full Argument
		/// </summary>
		public RcvLineMDTOData(  System.String docLineNo  , System.String srcDocNo  , System.String srcDocLineNo  , System.String itemCode  , System.String transQty  , System.String finallyPriceTC  , System.String whCode  , System.String whManCode  , System.String memo  , UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo  , System.String lotCode  , System.String binCode  , System.String eyeballingQtyTU  , System.String rcvQtyTU  , System.String rtnFillQtyTU  , System.String rtnDeductQtyTU  , System.String rejectQtyTU  , System.String freeType  , System.String orderPriceTC  , System.String status  , System.String transQtyPU  , System.String eyeballingQtyPU  , System.String rcvQtyPU  , System.String rtnFillQtyPU  , System.String rtnDeductQtyPU  , System.String rejectQtyPU  , System.String confirmDate  , System.String srcDocSubLineNo  )
		{
			initData();
			this.DocLineNo = docLineNo;
			this.SrcDocNo = srcDocNo;
			this.SrcDocLineNo = srcDocLineNo;
			this.ItemCode = itemCode;
			this.TransQty = transQty;
			this.FinallyPriceTC = finallyPriceTC;
			this.WhCode = whCode;
			this.WhManCode = whManCode;
			this.Memo = memo;
			this.DescFlexFieldInfo = descFlexFieldInfo;
			this.LotCode = lotCode;
			this.BinCode = binCode;
			this.EyeballingQtyTU = eyeballingQtyTU;
			this.RcvQtyTU = rcvQtyTU;
			this.RtnFillQtyTU = rtnFillQtyTU;
			this.RtnDeductQtyTU = rtnDeductQtyTU;
			this.RejectQtyTU = rejectQtyTU;
			this.FreeType = freeType;
			this.OrderPriceTC = orderPriceTC;
			this.Status = status;
			this.TransQtyPU = transQtyPU;
			this.EyeballingQtyPU = eyeballingQtyPU;
			this.RcvQtyPU = rcvQtyPU;
			this.RtnFillQtyPU = rtnFillQtyPU;
			this.RtnDeductQtyPU = rtnDeductQtyPU;
			this.RejectQtyPU = rejectQtyPU;
			this.ConfirmDate = confirmDate;
			this.SrcDocSubLineNo = srcDocSubLineNo;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 行号
		/// 收货单行数据.Misc.行号
		/// </summary>
		private System.String m_docLineNo ;
		[DataMember(IsRequired=false)]
		public System.String DocLineNo
		{
			get	
			{	
				return m_docLineNo ;
			}
			set	
			{	
				m_docLineNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 来源单据号
		/// 收货单行数据.Misc.来源单据号
		/// </summary>
		private System.String m_srcDocNo ;
		[DataMember(IsRequired=false)]
		public System.String SrcDocNo
		{
			get	
			{	
				return m_srcDocNo ;
			}
			set	
			{	
				m_srcDocNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 源单据行号
		/// 收货单行数据.Misc.源单据行号
		/// </summary>
		private System.String m_srcDocLineNo ;
		[DataMember(IsRequired=false)]
		public System.String SrcDocLineNo
		{
			get	
			{	
				return m_srcDocLineNo ;
			}
			set	
			{	
				m_srcDocLineNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 料号
		/// 收货单行数据.Misc.料号
		/// </summary>
		private System.String m_itemCode ;
		[DataMember(IsRequired=false)]
		public System.String ItemCode
		{
			get	
			{	
				return m_itemCode ;
			}
			set	
			{	
				m_itemCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 收货数量
		/// 收货单行数据.Misc.收货数量
		/// </summary>
		private System.String m_transQty ;
		[DataMember(IsRequired=false)]
		public System.String TransQty
		{
			get	
			{	
				return m_transQty ;
			}
			set	
			{	
				m_transQty = value ;	
			}
		}
			
		

		/// <summary>
		/// 最终价
		/// 收货单行数据.Misc.最终价
		/// </summary>
		private System.String m_finallyPriceTC ;
		[DataMember(IsRequired=false)]
		public System.String FinallyPriceTC
		{
			get	
			{	
				return m_finallyPriceTC ;
			}
			set	
			{	
				m_finallyPriceTC = value ;	
			}
		}
			
		

		/// <summary>
		/// 存储地点编码
		/// 收货单行数据.Misc.存储地点编码
		/// </summary>
		private System.String m_whCode ;
		[DataMember(IsRequired=false)]
		public System.String WhCode
		{
			get	
			{	
				return m_whCode ;
			}
			set	
			{	
				m_whCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 库管员编码
		/// 收货单行数据.Misc.库管员编码
		/// </summary>
		private System.String m_whManCode ;
		[DataMember(IsRequired=false)]
		public System.String WhManCode
		{
			get	
			{	
				return m_whManCode ;
			}
			set	
			{	
				m_whManCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 备注
		/// 收货单行数据.Misc.备注
		/// </summary>
		private System.String m_memo ;
		[DataMember(IsRequired=false)]
		public System.String Memo
		{
			get	
			{	
				return m_memo ;
			}
			set	
			{	
				m_memo = value ;	
			}
		}
			
		

		/// <summary>
		/// 实体扩展字段集合
		/// 收货单行数据.Misc.实体扩展字段集合
		/// </summary>
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData m_descFlexFieldInfo ;
		[DataMember(IsRequired=false)]
		public UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData DescFlexFieldInfo
		{
			get	
			{	
				return m_descFlexFieldInfo ;
			}
			set	
			{	
				m_descFlexFieldInfo = value ;	
			}
		}
			
		

		/// <summary>
		/// 批号
		/// 收货单行数据.Misc.批号
		/// </summary>
		private System.String m_lotCode ;
		[DataMember(IsRequired=false)]
		public System.String LotCode
		{
			get	
			{	
				return m_lotCode ;
			}
			set	
			{	
				m_lotCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 库位编码
		/// 收货单行数据.Misc.库位编码
		/// </summary>
		private System.String m_binCode ;
		[DataMember(IsRequired=false)]
		public System.String BinCode
		{
			get	
			{	
				return m_binCode ;
			}
			set	
			{	
				m_binCode = value ;	
			}
		}
			
		

		/// <summary>
		/// 点收数量1
		/// 收货单行数据.Misc.点收数量1
		/// </summary>
		private System.String m_eyeballingQtyTU ;
		[DataMember(IsRequired=false)]
		public System.String EyeballingQtyTU
		{
			get	
			{	
				return m_eyeballingQtyTU ;
			}
			set	
			{	
				m_eyeballingQtyTU = value ;	
			}
		}
			
		

		/// <summary>
		/// 实收数量1
		/// 收货单行数据.Misc.实收数量1
		/// </summary>
		private System.String m_rcvQtyTU ;
		[DataMember(IsRequired=false)]
		public System.String RcvQtyTU
		{
			get	
			{	
				return m_rcvQtyTU ;
			}
			set	
			{	
				m_rcvQtyTU = value ;	
			}
		}
			
		

		/// <summary>
		/// 退补数量1
		/// 收货单行数据.Misc.退补数量1
		/// </summary>
		private System.String m_rtnFillQtyTU ;
		[DataMember(IsRequired=false)]
		public System.String RtnFillQtyTU
		{
			get	
			{	
				return m_rtnFillQtyTU ;
			}
			set	
			{	
				m_rtnFillQtyTU = value ;	
			}
		}
			
		

		/// <summary>
		/// 退扣数量1
		/// 收货单行数据.Misc.退扣数量1
		/// </summary>
		private System.String m_rtnDeductQtyTU ;
		[DataMember(IsRequired=false)]
		public System.String RtnDeductQtyTU
		{
			get	
			{	
				return m_rtnDeductQtyTU ;
			}
			set	
			{	
				m_rtnDeductQtyTU = value ;	
			}
		}
			
		

		/// <summary>
		/// 拒收数量1
		/// 收货单行数据.Misc.拒收数量1
		/// </summary>
		private System.String m_rejectQtyTU ;
		[DataMember(IsRequired=false)]
		public System.String RejectQtyTU
		{
			get	
			{	
				return m_rejectQtyTU ;
			}
			set	
			{	
				m_rejectQtyTU = value ;	
			}
		}
			
		

		/// <summary>
		/// 免费品类型
		/// 收货单行数据.Misc.免费品类型
		/// </summary>
		private System.String m_freeType ;
		[DataMember(IsRequired=false)]
		public System.String FreeType
		{
			get	
			{	
				return m_freeType ;
			}
			set	
			{	
				m_freeType = value ;	
			}
		}
			
		

		/// <summary>
		/// 定价
		/// 收货单行数据.Misc.定价
		/// </summary>
		private System.String m_orderPriceTC ;
		[DataMember(IsRequired=false)]
		public System.String OrderPriceTC
		{
			get	
			{	
				return m_orderPriceTC ;
			}
			set	
			{	
				m_orderPriceTC = value ;	
			}
		}
			
		

		/// <summary>
		/// 状态
		/// 收货单行数据.Misc.状态
		/// </summary>
		private System.String m_status ;
		[DataMember(IsRequired=false)]
		public System.String Status
		{
			get	
			{	
				return m_status ;
			}
			set	
			{	
				m_status = value ;	
			}
		}
			
		

		/// <summary>
		/// 实到数量(计价单位)
		/// 收货单行数据.Misc.实到数量(计价单位)
		/// </summary>
		private System.String m_transQtyPU ;
		[DataMember(IsRequired=false)]
		public System.String TransQtyPU
		{
			get	
			{	
				return m_transQtyPU ;
			}
			set	
			{	
				m_transQtyPU = value ;	
			}
		}
			
		

		/// <summary>
		/// 点收数量(计价单位)
		/// 收货单行数据.Misc.点收数量(计价单位)
		/// </summary>
		private System.String m_eyeballingQtyPU ;
		[DataMember(IsRequired=false)]
		public System.String EyeballingQtyPU
		{
			get	
			{	
				return m_eyeballingQtyPU ;
			}
			set	
			{	
				m_eyeballingQtyPU = value ;	
			}
		}
			
		

		/// <summary>
		/// 实收数量(计价单位)
		/// 收货单行数据.Misc.实收数量(计价单位)
		/// </summary>
		private System.String m_rcvQtyPU ;
		[DataMember(IsRequired=false)]
		public System.String RcvQtyPU
		{
			get	
			{	
				return m_rcvQtyPU ;
			}
			set	
			{	
				m_rcvQtyPU = value ;	
			}
		}
			
		

		/// <summary>
		/// 退补数量(计价单位)
		/// 收货单行数据.Misc.退补数量(计价单位)
		/// </summary>
		private System.String m_rtnFillQtyPU ;
		[DataMember(IsRequired=false)]
		public System.String RtnFillQtyPU
		{
			get	
			{	
				return m_rtnFillQtyPU ;
			}
			set	
			{	
				m_rtnFillQtyPU = value ;	
			}
		}
			
		

		/// <summary>
		/// 退扣数量(计价单位)
		/// 收货单行数据.Misc.退扣数量(计价单位)
		/// </summary>
		private System.String m_rtnDeductQtyPU ;
		[DataMember(IsRequired=false)]
		public System.String RtnDeductQtyPU
		{
			get	
			{	
				return m_rtnDeductQtyPU ;
			}
			set	
			{	
				m_rtnDeductQtyPU = value ;	
			}
		}
			
		

		/// <summary>
		/// 拒收数量(计价单位)
		/// 收货单行数据.Misc.拒收数量(计价单位)
		/// </summary>
		private System.String m_rejectQtyPU ;
		[DataMember(IsRequired=false)]
		public System.String RejectQtyPU
		{
			get	
			{	
				return m_rejectQtyPU ;
			}
			set	
			{	
				m_rejectQtyPU = value ;	
			}
		}
			
		

		/// <summary>
		/// 入库确认日期
		/// 收货单行数据.Misc.入库确认日期
		/// </summary>
		private System.String m_confirmDate ;
		[DataMember(IsRequired=false)]
		public System.String ConfirmDate
		{
			get	
			{	
				return m_confirmDate ;
			}
			set	
			{	
				m_confirmDate = value ;	
			}
		}
			
		

		/// <summary>
		/// 源单据子行号
		/// 收货单行数据.Misc.源单据子行号
		/// </summary>
		private System.String m_srcDocSubLineNo ;
		[DataMember(IsRequired=false)]
		public System.String SrcDocSubLineNo
		{
			get	
			{	
				return m_srcDocSubLineNo ;
			}
			set	
			{	
				m_srcDocSubLineNo = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																																																								
		#endregion 
	} 	
}
