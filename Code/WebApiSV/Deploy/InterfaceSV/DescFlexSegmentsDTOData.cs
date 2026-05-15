



using System; 
using System.Collections;
using System.Collections.Generic ;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	/// <summary>
	/// 实体扩展字段数据集合 DTO :REST自定义的数据传输类型 
	/// 
	/// </summary>
	[DataContract(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
	[Serializable]
	public partial class DescFlexSegmentsDTOData  
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public DescFlexSegmentsDTOData()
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
		public DescFlexSegmentsDTOData(  System.String u9PubDescSeg1  , System.String u9PubDescSeg2  , System.String u9PubDescSeg3  , System.String u9PubDescSeg4  , System.String u9PubDescSeg5  , System.String u9PubDescSeg6  , System.String u9PubDescSeg7  , System.String u9PubDescSeg8  , System.String u9PubDescSeg9  , System.String u9PubDescSeg10  , System.String u9PubDescSeg11  , System.String u9PubDescSeg12  , System.String u9PubDescSeg13  , System.String u9PubDescSeg14  , System.String u9PubDescSeg15  , System.String u9PubDescSeg16  , System.String u9PubDescSeg17  , System.String u9PubDescSeg18  , System.String u9PubDescSeg19  , System.String u9PubDescSeg20  , System.String u9PubDescSeg21  , System.String u9PubDescSeg22  , System.String u9PubDescSeg23  , System.String u9PubDescSeg24  , System.String u9PubDescSeg25  , System.String u9PubDescSeg26  , System.String u9PubDescSeg27  , System.String u9PubDescSeg28  , System.String u9PubDescSeg29  , System.String u9PubDescSeg30  , System.String u9PubDescSeg31  , System.String u9PubDescSeg32  , System.String u9PubDescSeg33  , System.String u9PubDescSeg34  , System.String u9PubDescSeg35  , System.String u9PubDescSeg36  , System.String u9PubDescSeg37  , System.String u9PubDescSeg38  , System.String u9PubDescSeg39  , System.String u9PubDescSeg40  , System.String u9PubDescSeg41  , System.String u9PubDescSeg42  , System.String u9PubDescSeg43  , System.String u9PubDescSeg44  , System.String u9PubDescSeg45  , System.String u9PubDescSeg46  , System.String u9PubDescSeg47  , System.String u9PubDescSeg48  , System.String u9PubDescSeg49  , System.String u9PubDescSeg50  , System.String u9PrivateDescSeg1  , System.String u9PrivateDescSeg2  , System.String u9PrivateDescSeg3  , System.String u9PrivateDescSeg4  , System.String u9PrivateDescSeg5  , System.String u9PrivateDescSeg6  , System.String u9PrivateDescSeg7  , System.String u9PrivateDescSeg8  , System.String u9PrivateDescSeg9  , System.String u9PrivateDescSeg10  , System.String u9PrivateDescSeg11  , System.String u9PrivateDescSeg12  , System.String u9PrivateDescSeg13  , System.String u9PrivateDescSeg14  , System.String u9PrivateDescSeg15  , System.String u9PrivateDescSeg16  , System.String u9PrivateDescSeg17  , System.String u9PrivateDescSeg18  , System.String u9PrivateDescSeg19  , System.String u9PrivateDescSeg20  , System.String u9PrivateDescSeg21  , System.String u9PrivateDescSeg22  , System.String u9PrivateDescSeg23  , System.String u9PrivateDescSeg24  , System.String u9PrivateDescSeg25  , System.String u9PrivateDescSeg26  , System.String u9PrivateDescSeg27  , System.String u9PrivateDescSeg28  , System.String u9PrivateDescSeg29  , System.String u9PrivateDescSeg30  )
		{
			initData();
			this.U9PubDescSeg1 = u9PubDescSeg1;
			this.U9PubDescSeg2 = u9PubDescSeg2;
			this.U9PubDescSeg3 = u9PubDescSeg3;
			this.U9PubDescSeg4 = u9PubDescSeg4;
			this.U9PubDescSeg5 = u9PubDescSeg5;
			this.U9PubDescSeg6 = u9PubDescSeg6;
			this.U9PubDescSeg7 = u9PubDescSeg7;
			this.U9PubDescSeg8 = u9PubDescSeg8;
			this.U9PubDescSeg9 = u9PubDescSeg9;
			this.U9PubDescSeg10 = u9PubDescSeg10;
			this.U9PubDescSeg11 = u9PubDescSeg11;
			this.U9PubDescSeg12 = u9PubDescSeg12;
			this.U9PubDescSeg13 = u9PubDescSeg13;
			this.U9PubDescSeg14 = u9PubDescSeg14;
			this.U9PubDescSeg15 = u9PubDescSeg15;
			this.U9PubDescSeg16 = u9PubDescSeg16;
			this.U9PubDescSeg17 = u9PubDescSeg17;
			this.U9PubDescSeg18 = u9PubDescSeg18;
			this.U9PubDescSeg19 = u9PubDescSeg19;
			this.U9PubDescSeg20 = u9PubDescSeg20;
			this.U9PubDescSeg21 = u9PubDescSeg21;
			this.U9PubDescSeg22 = u9PubDescSeg22;
			this.U9PubDescSeg23 = u9PubDescSeg23;
			this.U9PubDescSeg24 = u9PubDescSeg24;
			this.U9PubDescSeg25 = u9PubDescSeg25;
			this.U9PubDescSeg26 = u9PubDescSeg26;
			this.U9PubDescSeg27 = u9PubDescSeg27;
			this.U9PubDescSeg28 = u9PubDescSeg28;
			this.U9PubDescSeg29 = u9PubDescSeg29;
			this.U9PubDescSeg30 = u9PubDescSeg30;
			this.U9PubDescSeg31 = u9PubDescSeg31;
			this.U9PubDescSeg32 = u9PubDescSeg32;
			this.U9PubDescSeg33 = u9PubDescSeg33;
			this.U9PubDescSeg34 = u9PubDescSeg34;
			this.U9PubDescSeg35 = u9PubDescSeg35;
			this.U9PubDescSeg36 = u9PubDescSeg36;
			this.U9PubDescSeg37 = u9PubDescSeg37;
			this.U9PubDescSeg38 = u9PubDescSeg38;
			this.U9PubDescSeg39 = u9PubDescSeg39;
			this.U9PubDescSeg40 = u9PubDescSeg40;
			this.U9PubDescSeg41 = u9PubDescSeg41;
			this.U9PubDescSeg42 = u9PubDescSeg42;
			this.U9PubDescSeg43 = u9PubDescSeg43;
			this.U9PubDescSeg44 = u9PubDescSeg44;
			this.U9PubDescSeg45 = u9PubDescSeg45;
			this.U9PubDescSeg46 = u9PubDescSeg46;
			this.U9PubDescSeg47 = u9PubDescSeg47;
			this.U9PubDescSeg48 = u9PubDescSeg48;
			this.U9PubDescSeg49 = u9PubDescSeg49;
			this.U9PubDescSeg50 = u9PubDescSeg50;
			this.U9PrivateDescSeg1 = u9PrivateDescSeg1;
			this.U9PrivateDescSeg2 = u9PrivateDescSeg2;
			this.U9PrivateDescSeg3 = u9PrivateDescSeg3;
			this.U9PrivateDescSeg4 = u9PrivateDescSeg4;
			this.U9PrivateDescSeg5 = u9PrivateDescSeg5;
			this.U9PrivateDescSeg6 = u9PrivateDescSeg6;
			this.U9PrivateDescSeg7 = u9PrivateDescSeg7;
			this.U9PrivateDescSeg8 = u9PrivateDescSeg8;
			this.U9PrivateDescSeg9 = u9PrivateDescSeg9;
			this.U9PrivateDescSeg10 = u9PrivateDescSeg10;
			this.U9PrivateDescSeg11 = u9PrivateDescSeg11;
			this.U9PrivateDescSeg12 = u9PrivateDescSeg12;
			this.U9PrivateDescSeg13 = u9PrivateDescSeg13;
			this.U9PrivateDescSeg14 = u9PrivateDescSeg14;
			this.U9PrivateDescSeg15 = u9PrivateDescSeg15;
			this.U9PrivateDescSeg16 = u9PrivateDescSeg16;
			this.U9PrivateDescSeg17 = u9PrivateDescSeg17;
			this.U9PrivateDescSeg18 = u9PrivateDescSeg18;
			this.U9PrivateDescSeg19 = u9PrivateDescSeg19;
			this.U9PrivateDescSeg20 = u9PrivateDescSeg20;
			this.U9PrivateDescSeg21 = u9PrivateDescSeg21;
			this.U9PrivateDescSeg22 = u9PrivateDescSeg22;
			this.U9PrivateDescSeg23 = u9PrivateDescSeg23;
			this.U9PrivateDescSeg24 = u9PrivateDescSeg24;
			this.U9PrivateDescSeg25 = u9PrivateDescSeg25;
			this.U9PrivateDescSeg26 = u9PrivateDescSeg26;
			this.U9PrivateDescSeg27 = u9PrivateDescSeg27;
			this.U9PrivateDescSeg28 = u9PrivateDescSeg28;
			this.U9PrivateDescSeg29 = u9PrivateDescSeg29;
			this.U9PrivateDescSeg30 = u9PrivateDescSeg30;
		}
		#region System Fields 
		//--系统字段,目前没有.EntityData上有相应的字段,用于保存相关的实体状态信息,DTO上没有状态信息.	
		#endregion
		
		#region DTO Properties 
	
		

		/// <summary>
		/// 公共扩展字段1
		/// 实体扩展字段数据集合.Misc.公共扩展字段1
		/// </summary>
		private System.String m_u9PubDescSeg1 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg1
		{
			get	
			{	
				return m_u9PubDescSeg1 ;
			}
			set	
			{	
				m_u9PubDescSeg1 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段2
		/// 实体扩展字段数据集合.Misc.公共扩展字段2
		/// </summary>
		private System.String m_u9PubDescSeg2 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg2
		{
			get	
			{	
				return m_u9PubDescSeg2 ;
			}
			set	
			{	
				m_u9PubDescSeg2 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段3
		/// 实体扩展字段数据集合.Misc.公共扩展字段3
		/// </summary>
		private System.String m_u9PubDescSeg3 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg3
		{
			get	
			{	
				return m_u9PubDescSeg3 ;
			}
			set	
			{	
				m_u9PubDescSeg3 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段4
		/// 实体扩展字段数据集合.Misc.公共扩展字段4
		/// </summary>
		private System.String m_u9PubDescSeg4 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg4
		{
			get	
			{	
				return m_u9PubDescSeg4 ;
			}
			set	
			{	
				m_u9PubDescSeg4 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段5
		/// 实体扩展字段数据集合.Misc.公共扩展字段5
		/// </summary>
		private System.String m_u9PubDescSeg5 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg5
		{
			get	
			{	
				return m_u9PubDescSeg5 ;
			}
			set	
			{	
				m_u9PubDescSeg5 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段6
		/// 实体扩展字段数据集合.Misc.公共扩展字段6
		/// </summary>
		private System.String m_u9PubDescSeg6 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg6
		{
			get	
			{	
				return m_u9PubDescSeg6 ;
			}
			set	
			{	
				m_u9PubDescSeg6 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段7
		/// 实体扩展字段数据集合.Misc.公共扩展字段7
		/// </summary>
		private System.String m_u9PubDescSeg7 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg7
		{
			get	
			{	
				return m_u9PubDescSeg7 ;
			}
			set	
			{	
				m_u9PubDescSeg7 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段8
		/// 实体扩展字段数据集合.Misc.公共扩展字段8
		/// </summary>
		private System.String m_u9PubDescSeg8 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg8
		{
			get	
			{	
				return m_u9PubDescSeg8 ;
			}
			set	
			{	
				m_u9PubDescSeg8 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段9
		/// 实体扩展字段数据集合.Misc.公共扩展字段9
		/// </summary>
		private System.String m_u9PubDescSeg9 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg9
		{
			get	
			{	
				return m_u9PubDescSeg9 ;
			}
			set	
			{	
				m_u9PubDescSeg9 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段10
		/// 实体扩展字段数据集合.Misc.公共扩展字段10
		/// </summary>
		private System.String m_u9PubDescSeg10 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg10
		{
			get	
			{	
				return m_u9PubDescSeg10 ;
			}
			set	
			{	
				m_u9PubDescSeg10 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段11
		/// 实体扩展字段数据集合.Misc.公共扩展字段11
		/// </summary>
		private System.String m_u9PubDescSeg11 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg11
		{
			get	
			{	
				return m_u9PubDescSeg11 ;
			}
			set	
			{	
				m_u9PubDescSeg11 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段12
		/// 实体扩展字段数据集合.Misc.公共扩展字段12
		/// </summary>
		private System.String m_u9PubDescSeg12 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg12
		{
			get	
			{	
				return m_u9PubDescSeg12 ;
			}
			set	
			{	
				m_u9PubDescSeg12 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段13
		/// 实体扩展字段数据集合.Misc.公共扩展字段13
		/// </summary>
		private System.String m_u9PubDescSeg13 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg13
		{
			get	
			{	
				return m_u9PubDescSeg13 ;
			}
			set	
			{	
				m_u9PubDescSeg13 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段14
		/// 实体扩展字段数据集合.Misc.公共扩展字段14
		/// </summary>
		private System.String m_u9PubDescSeg14 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg14
		{
			get	
			{	
				return m_u9PubDescSeg14 ;
			}
			set	
			{	
				m_u9PubDescSeg14 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段15
		/// 实体扩展字段数据集合.Misc.公共扩展字段15
		/// </summary>
		private System.String m_u9PubDescSeg15 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg15
		{
			get	
			{	
				return m_u9PubDescSeg15 ;
			}
			set	
			{	
				m_u9PubDescSeg15 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段16
		/// 实体扩展字段数据集合.Misc.公共扩展字段16
		/// </summary>
		private System.String m_u9PubDescSeg16 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg16
		{
			get	
			{	
				return m_u9PubDescSeg16 ;
			}
			set	
			{	
				m_u9PubDescSeg16 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段17
		/// 实体扩展字段数据集合.Misc.公共扩展字段17
		/// </summary>
		private System.String m_u9PubDescSeg17 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg17
		{
			get	
			{	
				return m_u9PubDescSeg17 ;
			}
			set	
			{	
				m_u9PubDescSeg17 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段18
		/// 实体扩展字段数据集合.Misc.公共扩展字段18
		/// </summary>
		private System.String m_u9PubDescSeg18 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg18
		{
			get	
			{	
				return m_u9PubDescSeg18 ;
			}
			set	
			{	
				m_u9PubDescSeg18 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段19
		/// 实体扩展字段数据集合.Misc.公共扩展字段19
		/// </summary>
		private System.String m_u9PubDescSeg19 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg19
		{
			get	
			{	
				return m_u9PubDescSeg19 ;
			}
			set	
			{	
				m_u9PubDescSeg19 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段20
		/// 实体扩展字段数据集合.Misc.公共扩展字段20
		/// </summary>
		private System.String m_u9PubDescSeg20 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg20
		{
			get	
			{	
				return m_u9PubDescSeg20 ;
			}
			set	
			{	
				m_u9PubDescSeg20 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段21
		/// 实体扩展字段数据集合.Misc.公共扩展字段21
		/// </summary>
		private System.String m_u9PubDescSeg21 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg21
		{
			get	
			{	
				return m_u9PubDescSeg21 ;
			}
			set	
			{	
				m_u9PubDescSeg21 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段22
		/// 实体扩展字段数据集合.Misc.公共扩展字段22
		/// </summary>
		private System.String m_u9PubDescSeg22 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg22
		{
			get	
			{	
				return m_u9PubDescSeg22 ;
			}
			set	
			{	
				m_u9PubDescSeg22 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段23
		/// 实体扩展字段数据集合.Misc.公共扩展字段23
		/// </summary>
		private System.String m_u9PubDescSeg23 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg23
		{
			get	
			{	
				return m_u9PubDescSeg23 ;
			}
			set	
			{	
				m_u9PubDescSeg23 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段24
		/// 实体扩展字段数据集合.Misc.公共扩展字段24
		/// </summary>
		private System.String m_u9PubDescSeg24 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg24
		{
			get	
			{	
				return m_u9PubDescSeg24 ;
			}
			set	
			{	
				m_u9PubDescSeg24 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段25
		/// 实体扩展字段数据集合.Misc.公共扩展字段25
		/// </summary>
		private System.String m_u9PubDescSeg25 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg25
		{
			get	
			{	
				return m_u9PubDescSeg25 ;
			}
			set	
			{	
				m_u9PubDescSeg25 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段26
		/// 实体扩展字段数据集合.Misc.公共扩展字段26
		/// </summary>
		private System.String m_u9PubDescSeg26 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg26
		{
			get	
			{	
				return m_u9PubDescSeg26 ;
			}
			set	
			{	
				m_u9PubDescSeg26 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段27
		/// 实体扩展字段数据集合.Misc.公共扩展字段27
		/// </summary>
		private System.String m_u9PubDescSeg27 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg27
		{
			get	
			{	
				return m_u9PubDescSeg27 ;
			}
			set	
			{	
				m_u9PubDescSeg27 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段28
		/// 实体扩展字段数据集合.Misc.公共扩展字段28
		/// </summary>
		private System.String m_u9PubDescSeg28 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg28
		{
			get	
			{	
				return m_u9PubDescSeg28 ;
			}
			set	
			{	
				m_u9PubDescSeg28 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段29
		/// 实体扩展字段数据集合.Misc.公共扩展字段29
		/// </summary>
		private System.String m_u9PubDescSeg29 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg29
		{
			get	
			{	
				return m_u9PubDescSeg29 ;
			}
			set	
			{	
				m_u9PubDescSeg29 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段30
		/// 实体扩展字段数据集合.Misc.公共扩展字段30
		/// </summary>
		private System.String m_u9PubDescSeg30 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg30
		{
			get	
			{	
				return m_u9PubDescSeg30 ;
			}
			set	
			{	
				m_u9PubDescSeg30 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段31
		/// 实体扩展字段数据集合.Misc.公共扩展字段31
		/// </summary>
		private System.String m_u9PubDescSeg31 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg31
		{
			get	
			{	
				return m_u9PubDescSeg31 ;
			}
			set	
			{	
				m_u9PubDescSeg31 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段32
		/// 实体扩展字段数据集合.Misc.公共扩展字段32
		/// </summary>
		private System.String m_u9PubDescSeg32 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg32
		{
			get	
			{	
				return m_u9PubDescSeg32 ;
			}
			set	
			{	
				m_u9PubDescSeg32 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段33
		/// 实体扩展字段数据集合.Misc.公共扩展字段33
		/// </summary>
		private System.String m_u9PubDescSeg33 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg33
		{
			get	
			{	
				return m_u9PubDescSeg33 ;
			}
			set	
			{	
				m_u9PubDescSeg33 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段34
		/// 实体扩展字段数据集合.Misc.公共扩展字段34
		/// </summary>
		private System.String m_u9PubDescSeg34 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg34
		{
			get	
			{	
				return m_u9PubDescSeg34 ;
			}
			set	
			{	
				m_u9PubDescSeg34 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段35
		/// 实体扩展字段数据集合.Misc.公共扩展字段35
		/// </summary>
		private System.String m_u9PubDescSeg35 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg35
		{
			get	
			{	
				return m_u9PubDescSeg35 ;
			}
			set	
			{	
				m_u9PubDescSeg35 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段36
		/// 实体扩展字段数据集合.Misc.公共扩展字段36
		/// </summary>
		private System.String m_u9PubDescSeg36 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg36
		{
			get	
			{	
				return m_u9PubDescSeg36 ;
			}
			set	
			{	
				m_u9PubDescSeg36 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段37
		/// 实体扩展字段数据集合.Misc.公共扩展字段37
		/// </summary>
		private System.String m_u9PubDescSeg37 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg37
		{
			get	
			{	
				return m_u9PubDescSeg37 ;
			}
			set	
			{	
				m_u9PubDescSeg37 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段38
		/// 实体扩展字段数据集合.Misc.公共扩展字段38
		/// </summary>
		private System.String m_u9PubDescSeg38 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg38
		{
			get	
			{	
				return m_u9PubDescSeg38 ;
			}
			set	
			{	
				m_u9PubDescSeg38 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段39
		/// 实体扩展字段数据集合.Misc.公共扩展字段39
		/// </summary>
		private System.String m_u9PubDescSeg39 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg39
		{
			get	
			{	
				return m_u9PubDescSeg39 ;
			}
			set	
			{	
				m_u9PubDescSeg39 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段40
		/// 实体扩展字段数据集合.Misc.公共扩展字段40
		/// </summary>
		private System.String m_u9PubDescSeg40 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg40
		{
			get	
			{	
				return m_u9PubDescSeg40 ;
			}
			set	
			{	
				m_u9PubDescSeg40 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段41
		/// 实体扩展字段数据集合.Misc.公共扩展字段41
		/// </summary>
		private System.String m_u9PubDescSeg41 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg41
		{
			get	
			{	
				return m_u9PubDescSeg41 ;
			}
			set	
			{	
				m_u9PubDescSeg41 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段42
		/// 实体扩展字段数据集合.Misc.公共扩展字段42
		/// </summary>
		private System.String m_u9PubDescSeg42 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg42
		{
			get	
			{	
				return m_u9PubDescSeg42 ;
			}
			set	
			{	
				m_u9PubDescSeg42 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段43
		/// 实体扩展字段数据集合.Misc.公共扩展字段43
		/// </summary>
		private System.String m_u9PubDescSeg43 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg43
		{
			get	
			{	
				return m_u9PubDescSeg43 ;
			}
			set	
			{	
				m_u9PubDescSeg43 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段44
		/// 实体扩展字段数据集合.Misc.公共扩展字段44
		/// </summary>
		private System.String m_u9PubDescSeg44 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg44
		{
			get	
			{	
				return m_u9PubDescSeg44 ;
			}
			set	
			{	
				m_u9PubDescSeg44 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段45
		/// 实体扩展字段数据集合.Misc.公共扩展字段45
		/// </summary>
		private System.String m_u9PubDescSeg45 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg45
		{
			get	
			{	
				return m_u9PubDescSeg45 ;
			}
			set	
			{	
				m_u9PubDescSeg45 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段46
		/// 实体扩展字段数据集合.Misc.公共扩展字段46
		/// </summary>
		private System.String m_u9PubDescSeg46 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg46
		{
			get	
			{	
				return m_u9PubDescSeg46 ;
			}
			set	
			{	
				m_u9PubDescSeg46 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段47
		/// 实体扩展字段数据集合.Misc.公共扩展字段47
		/// </summary>
		private System.String m_u9PubDescSeg47 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg47
		{
			get	
			{	
				return m_u9PubDescSeg47 ;
			}
			set	
			{	
				m_u9PubDescSeg47 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段48
		/// 实体扩展字段数据集合.Misc.公共扩展字段48
		/// </summary>
		private System.String m_u9PubDescSeg48 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg48
		{
			get	
			{	
				return m_u9PubDescSeg48 ;
			}
			set	
			{	
				m_u9PubDescSeg48 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段49
		/// 实体扩展字段数据集合.Misc.公共扩展字段49
		/// </summary>
		private System.String m_u9PubDescSeg49 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg49
		{
			get	
			{	
				return m_u9PubDescSeg49 ;
			}
			set	
			{	
				m_u9PubDescSeg49 = value ;	
			}
		}
			
		

		/// <summary>
		/// 公共扩展字段50
		/// 实体扩展字段数据集合.Misc.公共扩展字段50
		/// </summary>
		private System.String m_u9PubDescSeg50 ;
		[DataMember(IsRequired=false)]
		public System.String U9PubDescSeg50
		{
			get	
			{	
				return m_u9PubDescSeg50 ;
			}
			set	
			{	
				m_u9PubDescSeg50 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段1
		/// 实体扩展字段数据集合.Misc.私有段1
		/// </summary>
		private System.String m_u9PrivateDescSeg1 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg1
		{
			get	
			{	
				return m_u9PrivateDescSeg1 ;
			}
			set	
			{	
				m_u9PrivateDescSeg1 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段2
		/// 实体扩展字段数据集合.Misc.私有段2
		/// </summary>
		private System.String m_u9PrivateDescSeg2 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg2
		{
			get	
			{	
				return m_u9PrivateDescSeg2 ;
			}
			set	
			{	
				m_u9PrivateDescSeg2 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段3
		/// 实体扩展字段数据集合.Misc.私有段3
		/// </summary>
		private System.String m_u9PrivateDescSeg3 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg3
		{
			get	
			{	
				return m_u9PrivateDescSeg3 ;
			}
			set	
			{	
				m_u9PrivateDescSeg3 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段4
		/// 实体扩展字段数据集合.Misc.私有段4
		/// </summary>
		private System.String m_u9PrivateDescSeg4 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg4
		{
			get	
			{	
				return m_u9PrivateDescSeg4 ;
			}
			set	
			{	
				m_u9PrivateDescSeg4 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段5
		/// 实体扩展字段数据集合.Misc.私有段5
		/// </summary>
		private System.String m_u9PrivateDescSeg5 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg5
		{
			get	
			{	
				return m_u9PrivateDescSeg5 ;
			}
			set	
			{	
				m_u9PrivateDescSeg5 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段6
		/// 实体扩展字段数据集合.Misc.私有段6
		/// </summary>
		private System.String m_u9PrivateDescSeg6 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg6
		{
			get	
			{	
				return m_u9PrivateDescSeg6 ;
			}
			set	
			{	
				m_u9PrivateDescSeg6 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段7
		/// 实体扩展字段数据集合.Misc.私有段7
		/// </summary>
		private System.String m_u9PrivateDescSeg7 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg7
		{
			get	
			{	
				return m_u9PrivateDescSeg7 ;
			}
			set	
			{	
				m_u9PrivateDescSeg7 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段8
		/// 实体扩展字段数据集合.Misc.私有段8
		/// </summary>
		private System.String m_u9PrivateDescSeg8 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg8
		{
			get	
			{	
				return m_u9PrivateDescSeg8 ;
			}
			set	
			{	
				m_u9PrivateDescSeg8 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段9
		/// 实体扩展字段数据集合.Misc.私有段9
		/// </summary>
		private System.String m_u9PrivateDescSeg9 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg9
		{
			get	
			{	
				return m_u9PrivateDescSeg9 ;
			}
			set	
			{	
				m_u9PrivateDescSeg9 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段10
		/// 实体扩展字段数据集合.Misc.私有段10
		/// </summary>
		private System.String m_u9PrivateDescSeg10 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg10
		{
			get	
			{	
				return m_u9PrivateDescSeg10 ;
			}
			set	
			{	
				m_u9PrivateDescSeg10 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段11
		/// 实体扩展字段数据集合.Misc.私有段11
		/// </summary>
		private System.String m_u9PrivateDescSeg11 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg11
		{
			get	
			{	
				return m_u9PrivateDescSeg11 ;
			}
			set	
			{	
				m_u9PrivateDescSeg11 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段12
		/// 实体扩展字段数据集合.Misc.私有段12
		/// </summary>
		private System.String m_u9PrivateDescSeg12 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg12
		{
			get	
			{	
				return m_u9PrivateDescSeg12 ;
			}
			set	
			{	
				m_u9PrivateDescSeg12 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段13
		/// 实体扩展字段数据集合.Misc.私有段13
		/// </summary>
		private System.String m_u9PrivateDescSeg13 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg13
		{
			get	
			{	
				return m_u9PrivateDescSeg13 ;
			}
			set	
			{	
				m_u9PrivateDescSeg13 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段14
		/// 实体扩展字段数据集合.Misc.私有段14
		/// </summary>
		private System.String m_u9PrivateDescSeg14 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg14
		{
			get	
			{	
				return m_u9PrivateDescSeg14 ;
			}
			set	
			{	
				m_u9PrivateDescSeg14 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段15
		/// 实体扩展字段数据集合.Misc.私有段15
		/// </summary>
		private System.String m_u9PrivateDescSeg15 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg15
		{
			get	
			{	
				return m_u9PrivateDescSeg15 ;
			}
			set	
			{	
				m_u9PrivateDescSeg15 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段16
		/// 实体扩展字段数据集合.Misc.私有段16
		/// </summary>
		private System.String m_u9PrivateDescSeg16 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg16
		{
			get	
			{	
				return m_u9PrivateDescSeg16 ;
			}
			set	
			{	
				m_u9PrivateDescSeg16 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段17
		/// 实体扩展字段数据集合.Misc.私有段17
		/// </summary>
		private System.String m_u9PrivateDescSeg17 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg17
		{
			get	
			{	
				return m_u9PrivateDescSeg17 ;
			}
			set	
			{	
				m_u9PrivateDescSeg17 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段18
		/// 实体扩展字段数据集合.Misc.私有段18
		/// </summary>
		private System.String m_u9PrivateDescSeg18 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg18
		{
			get	
			{	
				return m_u9PrivateDescSeg18 ;
			}
			set	
			{	
				m_u9PrivateDescSeg18 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段19
		/// 实体扩展字段数据集合.Misc.私有段19
		/// </summary>
		private System.String m_u9PrivateDescSeg19 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg19
		{
			get	
			{	
				return m_u9PrivateDescSeg19 ;
			}
			set	
			{	
				m_u9PrivateDescSeg19 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段20
		/// 实体扩展字段数据集合.Misc.私有段20
		/// </summary>
		private System.String m_u9PrivateDescSeg20 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg20
		{
			get	
			{	
				return m_u9PrivateDescSeg20 ;
			}
			set	
			{	
				m_u9PrivateDescSeg20 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段21
		/// 实体扩展字段数据集合.Misc.私有段21
		/// </summary>
		private System.String m_u9PrivateDescSeg21 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg21
		{
			get	
			{	
				return m_u9PrivateDescSeg21 ;
			}
			set	
			{	
				m_u9PrivateDescSeg21 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段22
		/// 实体扩展字段数据集合.Misc.私有段22
		/// </summary>
		private System.String m_u9PrivateDescSeg22 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg22
		{
			get	
			{	
				return m_u9PrivateDescSeg22 ;
			}
			set	
			{	
				m_u9PrivateDescSeg22 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段23
		/// 实体扩展字段数据集合.Misc.私有段23
		/// </summary>
		private System.String m_u9PrivateDescSeg23 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg23
		{
			get	
			{	
				return m_u9PrivateDescSeg23 ;
			}
			set	
			{	
				m_u9PrivateDescSeg23 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段24
		/// 实体扩展字段数据集合.Misc.私有段24
		/// </summary>
		private System.String m_u9PrivateDescSeg24 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg24
		{
			get	
			{	
				return m_u9PrivateDescSeg24 ;
			}
			set	
			{	
				m_u9PrivateDescSeg24 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段25
		/// 实体扩展字段数据集合.Misc.私有段25
		/// </summary>
		private System.String m_u9PrivateDescSeg25 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg25
		{
			get	
			{	
				return m_u9PrivateDescSeg25 ;
			}
			set	
			{	
				m_u9PrivateDescSeg25 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段26
		/// 实体扩展字段数据集合.Misc.私有段26
		/// </summary>
		private System.String m_u9PrivateDescSeg26 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg26
		{
			get	
			{	
				return m_u9PrivateDescSeg26 ;
			}
			set	
			{	
				m_u9PrivateDescSeg26 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段27
		/// 实体扩展字段数据集合.Misc.私有段27
		/// </summary>
		private System.String m_u9PrivateDescSeg27 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg27
		{
			get	
			{	
				return m_u9PrivateDescSeg27 ;
			}
			set	
			{	
				m_u9PrivateDescSeg27 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段28
		/// 实体扩展字段数据集合.Misc.私有段28
		/// </summary>
		private System.String m_u9PrivateDescSeg28 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg28
		{
			get	
			{	
				return m_u9PrivateDescSeg28 ;
			}
			set	
			{	
				m_u9PrivateDescSeg28 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段29
		/// 实体扩展字段数据集合.Misc.私有段29
		/// </summary>
		private System.String m_u9PrivateDescSeg29 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg29
		{
			get	
			{	
				return m_u9PrivateDescSeg29 ;
			}
			set	
			{	
				m_u9PrivateDescSeg29 = value ;	
			}
		}
			
		

		/// <summary>
		/// 私有段30
		/// 实体扩展字段数据集合.Misc.私有段30
		/// </summary>
		private System.String m_u9PrivateDescSeg30 ;
		[DataMember(IsRequired=false)]
		public System.String U9PrivateDescSeg30
		{
			get	
			{	
				return m_u9PrivateDescSeg30 ;
			}
			set	
			{	
				m_u9PrivateDescSeg30 = value ;	
			}
		}
			
		#endregion	

		#region Multi_Fields
																																																																																																																																																																
		#endregion 
	} 	
}
