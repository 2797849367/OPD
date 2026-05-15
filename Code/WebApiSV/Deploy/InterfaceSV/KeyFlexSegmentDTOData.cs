



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 编码结构段数据集合 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class KeyFlexSegmentDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public KeyFlexSegmentDTOData()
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
		public KeyFlexSegmentDTOData(  System.String segment1  , System.String segment2  , System.String segment3  , System.String segment4  , System.String segment5  , System.String segment6  , System.String segment7  , System.String segment8  , System.String segment9  , System.String segment10  , System.String segment11  , System.String segment12  , System.String segment13  , System.String segment14  , System.String segment15  , System.String segment16  , System.String segment17  , System.String segment18  , System.String segment19  , System.String segment20  , System.String segment21  , System.String segment22  , System.String segment23  , System.String segment24  , System.String segment25  , System.String segment26  , System.String segment27  , System.String segment28  , System.String segment29  , System.String segment30  )
		{
			initData();
			this.Segment1 = segment1;
			this.Segment2 = segment2;
			this.Segment3 = segment3;
			this.Segment4 = segment4;
			this.Segment5 = segment5;
			this.Segment6 = segment6;
			this.Segment7 = segment7;
			this.Segment8 = segment8;
			this.Segment9 = segment9;
			this.Segment10 = segment10;
			this.Segment11 = segment11;
			this.Segment12 = segment12;
			this.Segment13 = segment13;
			this.Segment14 = segment14;
			this.Segment15 = segment15;
			this.Segment16 = segment16;
			this.Segment17 = segment17;
			this.Segment18 = segment18;
			this.Segment19 = segment19;
			this.Segment20 = segment20;
			this.Segment21 = segment21;
			this.Segment22 = segment22;
			this.Segment23 = segment23;
			this.Segment24 = segment24;
			this.Segment25 = segment25;
			this.Segment26 = segment26;
			this.Segment27 = segment27;
			this.Segment28 = segment28;
			this.Segment29 = segment29;
			this.Segment30 = segment30;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 编码结构段1
		/// 编码结构段数据集合.Misc.编码结构段1
		/// </summary>
		private System.String m_segment1 ;
		[DataMember(IsRequired=false)]
		public System.String Segment1
		{
			get	
			{	
				return m_segment1 ;
			}
			set	
			{	
				m_segment1 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段2
		/// 编码结构段数据集合.Misc.编码结构段2
		/// </summary>
		private System.String m_segment2 ;
		[DataMember(IsRequired=false)]
		public System.String Segment2
		{
			get	
			{	
				return m_segment2 ;
			}
			set	
			{	
				m_segment2 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段3
		/// 编码结构段数据集合.Misc.编码结构段3
		/// </summary>
		private System.String m_segment3 ;
		[DataMember(IsRequired=false)]
		public System.String Segment3
		{
			get	
			{	
				return m_segment3 ;
			}
			set	
			{	
				m_segment3 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段4
		/// 编码结构段数据集合.Misc.编码结构段4
		/// </summary>
		private System.String m_segment4 ;
		[DataMember(IsRequired=false)]
		public System.String Segment4
		{
			get	
			{	
				return m_segment4 ;
			}
			set	
			{	
				m_segment4 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段5
		/// 编码结构段数据集合.Misc.编码结构段5
		/// </summary>
		private System.String m_segment5 ;
		[DataMember(IsRequired=false)]
		public System.String Segment5
		{
			get	
			{	
				return m_segment5 ;
			}
			set	
			{	
				m_segment5 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段6
		/// 编码结构段数据集合.Misc.编码结构段6
		/// </summary>
		private System.String m_segment6 ;
		[DataMember(IsRequired=false)]
		public System.String Segment6
		{
			get	
			{	
				return m_segment6 ;
			}
			set	
			{	
				m_segment6 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段7
		/// 编码结构段数据集合.Misc.编码结构段7
		/// </summary>
		private System.String m_segment7 ;
		[DataMember(IsRequired=false)]
		public System.String Segment7
		{
			get	
			{	
				return m_segment7 ;
			}
			set	
			{	
				m_segment7 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段8
		/// 编码结构段数据集合.Misc.编码结构段8
		/// </summary>
		private System.String m_segment8 ;
		[DataMember(IsRequired=false)]
		public System.String Segment8
		{
			get	
			{	
				return m_segment8 ;
			}
			set	
			{	
				m_segment8 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段9
		/// 编码结构段数据集合.Misc.编码结构段9
		/// </summary>
		private System.String m_segment9 ;
		[DataMember(IsRequired=false)]
		public System.String Segment9
		{
			get	
			{	
				return m_segment9 ;
			}
			set	
			{	
				m_segment9 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段10
		/// 编码结构段数据集合.Misc.编码结构段10
		/// </summary>
		private System.String m_segment10 ;
		[DataMember(IsRequired=false)]
		public System.String Segment10
		{
			get	
			{	
				return m_segment10 ;
			}
			set	
			{	
				m_segment10 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段11
		/// 编码结构段数据集合.Misc.编码结构段11
		/// </summary>
		private System.String m_segment11 ;
		[DataMember(IsRequired=false)]
		public System.String Segment11
		{
			get	
			{	
				return m_segment11 ;
			}
			set	
			{	
				m_segment11 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段12
		/// 编码结构段数据集合.Misc.编码结构段12
		/// </summary>
		private System.String m_segment12 ;
		[DataMember(IsRequired=false)]
		public System.String Segment12
		{
			get	
			{	
				return m_segment12 ;
			}
			set	
			{	
				m_segment12 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段13
		/// 编码结构段数据集合.Misc.编码结构段13
		/// </summary>
		private System.String m_segment13 ;
		[DataMember(IsRequired=false)]
		public System.String Segment13
		{
			get	
			{	
				return m_segment13 ;
			}
			set	
			{	
				m_segment13 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段14
		/// 编码结构段数据集合.Misc.编码结构段14
		/// </summary>
		private System.String m_segment14 ;
		[DataMember(IsRequired=false)]
		public System.String Segment14
		{
			get	
			{	
				return m_segment14 ;
			}
			set	
			{	
				m_segment14 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段15
		/// 编码结构段数据集合.Misc.编码结构段15
		/// </summary>
		private System.String m_segment15 ;
		[DataMember(IsRequired=false)]
		public System.String Segment15
		{
			get	
			{	
				return m_segment15 ;
			}
			set	
			{	
				m_segment15 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段16
		/// 编码结构段数据集合.Misc.编码结构段16
		/// </summary>
		private System.String m_segment16 ;
		[DataMember(IsRequired=false)]
		public System.String Segment16
		{
			get	
			{	
				return m_segment16 ;
			}
			set	
			{	
				m_segment16 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段17
		/// 编码结构段数据集合.Misc.编码结构段17
		/// </summary>
		private System.String m_segment17 ;
		[DataMember(IsRequired=false)]
		public System.String Segment17
		{
			get	
			{	
				return m_segment17 ;
			}
			set	
			{	
				m_segment17 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段18
		/// 编码结构段数据集合.Misc.编码结构段18
		/// </summary>
		private System.String m_segment18 ;
		[DataMember(IsRequired=false)]
		public System.String Segment18
		{
			get	
			{	
				return m_segment18 ;
			}
			set	
			{	
				m_segment18 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段19
		/// 编码结构段数据集合.Misc.编码结构段19
		/// </summary>
		private System.String m_segment19 ;
		[DataMember(IsRequired=false)]
		public System.String Segment19
		{
			get	
			{	
				return m_segment19 ;
			}
			set	
			{	
				m_segment19 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段20
		/// 编码结构段数据集合.Misc.编码结构段20
		/// </summary>
		private System.String m_segment20 ;
		[DataMember(IsRequired=false)]
		public System.String Segment20
		{
			get	
			{	
				return m_segment20 ;
			}
			set	
			{	
				m_segment20 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段21
		/// 编码结构段数据集合.Misc.编码结构段21
		/// </summary>
		private System.String m_segment21 ;
		[DataMember(IsRequired=false)]
		public System.String Segment21
		{
			get	
			{	
				return m_segment21 ;
			}
			set	
			{	
				m_segment21 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段22
		/// 编码结构段数据集合.Misc.编码结构段22
		/// </summary>
		private System.String m_segment22 ;
		[DataMember(IsRequired=false)]
		public System.String Segment22
		{
			get	
			{	
				return m_segment22 ;
			}
			set	
			{	
				m_segment22 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段23
		/// 编码结构段数据集合.Misc.编码结构段23
		/// </summary>
		private System.String m_segment23 ;
		[DataMember(IsRequired=false)]
		public System.String Segment23
		{
			get	
			{	
				return m_segment23 ;
			}
			set	
			{	
				m_segment23 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段24
		/// 编码结构段数据集合.Misc.编码结构段24
		/// </summary>
		private System.String m_segment24 ;
		[DataMember(IsRequired=false)]
		public System.String Segment24
		{
			get	
			{	
				return m_segment24 ;
			}
			set	
			{	
				m_segment24 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段25
		/// 编码结构段数据集合.Misc.编码结构段25
		/// </summary>
		private System.String m_segment25 ;
		[DataMember(IsRequired=false)]
		public System.String Segment25
		{
			get	
			{	
				return m_segment25 ;
			}
			set	
			{	
				m_segment25 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段26
		/// 编码结构段数据集合.Misc.编码结构段26
		/// </summary>
		private System.String m_segment26 ;
		[DataMember(IsRequired=false)]
		public System.String Segment26
		{
			get	
			{	
				return m_segment26 ;
			}
			set	
			{	
				m_segment26 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段27
		/// 编码结构段数据集合.Misc.编码结构段27
		/// </summary>
		private System.String m_segment27 ;
		[DataMember(IsRequired=false)]
		public System.String Segment27
		{
			get	
			{	
				return m_segment27 ;
			}
			set	
			{	
				m_segment27 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段28
		/// 编码结构段数据集合.Misc.编码结构段28
		/// </summary>
		private System.String m_segment28 ;
		[DataMember(IsRequired=false)]
		public System.String Segment28
		{
			get	
			{	
				return m_segment28 ;
			}
			set	
			{	
				m_segment28 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段29
		/// 编码结构段数据集合.Misc.编码结构段29
		/// </summary>
		private System.String m_segment29 ;
		[DataMember(IsRequired=false)]
		public System.String Segment29
		{
			get	
			{	
				return m_segment29 ;
			}
			set	
			{	
				m_segment29 = value ;	
			}
		}
			
		

		/// <summary>
		/// 编码结构段30
		/// 编码结构段数据集合.Misc.编码结构段30
		/// </summary>
		private System.String m_segment30 ;
		[DataMember(IsRequired=false)]
		public System.String Segment30
		{
			get	
			{	
				return m_segment30 ;
			}
			set	
			{	
				m_segment30 = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																																																												
		#endregion 
	} 	
}
