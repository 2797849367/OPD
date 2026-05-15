



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 返回结果 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class ResultDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public ResultDTOData()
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
	        	        	        	        	        	        
		}
		#endregion 
		/// <summary>
		/// Constructor Full Argument
		/// </summary>
		public ResultDTOData(  System.String status  , System.String msg  , System.String docNo  , System.String data  , System.String iD  , System.String srcID  )
		{
			initData();
			this.Status = status;
			this.Msg = msg;
			this.DocNo = docNo;
			this.Data = data;
			this.ID = iD;
			this.SrcID = srcID;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 返回状态
		/// 返回结果.Misc.返回状态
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
		/// 返回信息
		/// 返回结果.Misc.返回信息
		/// </summary>
		private System.String m_msg ;
		[DataMember(IsRequired=false)]
		public System.String Msg
		{
			get	
			{	
				return m_msg ;
			}
			set	
			{	
				m_msg = value ;	
			}
		}
			
		

		/// <summary>
		/// 返回编号
		/// 返回结果.Misc.返回编号
		/// </summary>
		private System.String m_docNo ;
		[DataMember(IsRequired=false)]
		public System.String DocNo
		{
			get	
			{	
				return m_docNo ;
			}
			set	
			{	
				m_docNo = value ;	
			}
		}
			
		

		/// <summary>
		/// 返回数据
		/// 返回结果.Misc.返回数据
		/// </summary>
		private System.String m_data ;
		[DataMember(IsRequired=false)]
		public System.String Data
		{
			get	
			{	
				return m_data ;
			}
			set	
			{	
				m_data = value ;	
			}
		}
			
		

		/// <summary>
		/// 返回ID
		/// 返回结果.Misc.返回ID
		/// </summary>
		private System.String m_iD ;
		[DataMember(IsRequired=false)]
		public System.String ID
		{
			get	
			{	
				return m_iD ;
			}
			set	
			{	
				m_iD = value ;	
			}
		}
			
		

		/// <summary>
		/// SrcID
		/// 返回结果.Misc.SrcID
		/// </summary>
		private System.String m_srcID ;
		[DataMember(IsRequired=false)]
		public System.String SrcID
		{
			get	
			{	
				return m_srcID ;
			}
			set	
			{	
				m_srcID = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
												
		#endregion 
	} 	
}
