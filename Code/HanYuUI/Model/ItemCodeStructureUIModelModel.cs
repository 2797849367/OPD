#region Using directives

using System;
using System.Collections;
using System.Data;
using UFSoft.UBF.UI.MD.Runtime;
using UFSoft.UBF.UI.MD.Runtime.Implement;

#endregion

namespace UFIDA.U9.Cust.HanYu.HanYuUI.ItemCodeStructureUIModel
{
	[Serializable]
	public partial class ItemCodeStructureUIModelModel : UIModel
	{
		#region Constructor
		public ItemCodeStructureUIModelModel() : base("ItemCodeStructureUIModel")
		{
			InitClass();
			this.SetResourceInfo("a5ed909d-da1c-49b6-90bb-fd9d48392c8b");
            try{
			    AfterInitModel();
            }catch(Exception exception){
              IUIModel model = this;
		      this.ErrorMessage.SetErrorMessage(ref model,exception);
			}
		}

		//just for Clone 
		private ItemCodeStructureUIModelModel(bool isInit) : base("ItemCodeStructureUIModel")
		{}
		protected override IUIModel CreateCloneInstance()
		{
			return new ItemCodeStructureUIModelModel(false);
		}
		#endregion
		#region member
		#region views
		private ItemCodeStructureViewView viewItemCodeStructureView;			
		#endregion
		
		#region links
		#endregion
		
		#region properties
		#endregion
		#endregion

		#region property
		public ItemCodeStructureViewView ItemCodeStructureView
		{
			get { return (ItemCodeStructureViewView)this["ItemCodeStructureView"]; }
		}
		
		#region RealViews
		#endregion
		
	
		#endregion

		#region function
		private void InitClass()
		{
			this.viewItemCodeStructureView = new ItemCodeStructureViewView(this);
			this.viewItemCodeStructureView.SetResourceInfo("b4fa9bb6-0bcf-4e54-9361-46ac2577ef10");
			this.Views.Add(this.viewItemCodeStructureView);			

			
		}

		public override string AssemblyName
		{
			get { return "UFIDA.U9.Cust.HanYu.HanYuUI"; }
		}
		
		#endregion
		private void OnValidate_DefualtImpl()
    {
    }

	}


	[Serializable]
	public partial class ItemCodeStructureViewView : UIView
	{
		#region Constructor
		public ItemCodeStructureViewView(IUIModel model) : base(model,"ItemCodeStructureView","", true)
		{
			InitClass();
		}
		//构造空实例,不进行初始化.目前为Clone使用.
		private ItemCodeStructureViewView():base(null,"ItemCodeStructureView","", true)
		{
		}
		protected override IUIView CreateCloneInstance()
		{
			return new ItemCodeStructureViewView();
		}
		#endregion

		#region fiels property filter
		public IUIField FieldID
		{
			get { return this.Fields["ID"]; }
		}
		public IUIField FieldCreatedOn
		{
			get { return this.Fields["CreatedOn"]; }
		}
		public IUIField FieldCreatedBy
		{
			get { return this.Fields["CreatedBy"]; }
		}
		public IUIField FieldModifiedOn
		{
			get { return this.Fields["ModifiedOn"]; }
		}
		public IUIField FieldModifiedBy
		{
			get { return this.Fields["ModifiedBy"]; }
		}
		public IUIField FieldSysVersion
		{
			get { return this.Fields["SysVersion"]; }
		}
		public IUIField FieldLargeDefineCode
		{
			get { return this.Fields["LargeDefineCode"]; }
		}
		public IUIField FieldLargeCategory
		{
			get { return this.Fields["LargeCategory"]; }
		}
		public IUIField FieldLargeCategoryCode
		{
			get { return this.Fields["LargeCategoryCode"]; }
		}
		public IUIField FieldLargeCategoryName
		{
			get { return this.Fields["LargeCategoryName"]; }
		}
		public IUIField FieldMiddleDefineCode
		{
			get { return this.Fields["MiddleDefineCode"]; }
		}
		public IUIField FieldMiddleCategory
		{
			get { return this.Fields["MiddleCategory"]; }
		}
		public IUIField FieldMiddleCategoryCode
		{
			get { return this.Fields["MiddleCategoryCode"]; }
		}
		public IUIField FieldMiddleCategoryName
		{
			get { return this.Fields["MiddleCategoryName"]; }
		}
		public IUIField FieldSmallDefineCode
		{
			get { return this.Fields["SmallDefineCode"]; }
		}
		public IUIField FieldSmallCategory
		{
			get { return this.Fields["SmallCategory"]; }
		}
		public IUIField FieldSmallCategoryCode
		{
			get { return this.Fields["SmallCategoryCode"]; }
		}
		public IUIField FieldSmallCategoryName
		{
			get { return this.Fields["SmallCategoryName"]; }
		}
		public IUIField FieldPipelinedCode
		{
			get { return this.Fields["PipelinedCode"]; }
		}


		[Obsolete("请使用CurrentFilter属性，这个方法有可能会导致强弱类型转换出错")]
		public ItemCodeStructureViewDefaultFilterFilter DefaultFilter
		{
			get { return (ItemCodeStructureViewDefaultFilterFilter)this.CurrentFilter; }
		}
		#endregion

		#region Init
		private void InitClass()
		{
			UIModelRuntimeFactory.AddNewUIField(this,"ID", typeof(Int64), false,"","System.Int64", "", false,false, false, "",false,(UIFieldType)1,"ba391065-6c27-4c82-acc8-b52b1c93a910","b856d853-04af-46e1-becf-e454b26ee1d8");
			UIModelRuntimeFactory.AddNewUIField(this,"CreatedOn", typeof(DateTime), false,"","System.DateTime", "", false,false, false, "",false,(UIFieldType)1,"3834a958-120f-4ac9-8d60-1a7be6d3f12f","cc0be008-7898-42b6-adfd-dc13502b2a4f");
			UIModelRuntimeFactory.AddNewUIField(this,"CreatedBy", typeof(String), false,"","System.String", "", false,false, false, "",false,(UIFieldType)1,"3d174255-fd12-47f7-8844-3b5e4fae9e8c","5c756106-d24f-44ee-8e81-08688aee3289");
			UIModelRuntimeFactory.AddNewUIField(this,"ModifiedOn", typeof(DateTime), false,"","System.DateTime", "", false,false, false, "",false,(UIFieldType)1,"3834a958-120f-4ac9-8d60-1a7be6d3f12f","d101468d-a670-444d-ba78-ceaaa248e533");
			UIModelRuntimeFactory.AddNewUIField(this,"ModifiedBy", typeof(String), false,"","System.String", "", false,false, false, "",false,(UIFieldType)1,"3d174255-fd12-47f7-8844-3b5e4fae9e8c","020d9223-ab24-4433-aba3-868aa5fa8709");
			UIModelRuntimeFactory.AddNewUIField(this,"SysVersion", typeof(Int64), false,"","System.Int64", "", false,false, false, "",false,(UIFieldType)1,"ba391065-6c27-4c82-acc8-b52b1c93a910","a618b1cb-dfb0-4b09-98a2-93006311380f");
			UIModelRuntimeFactory.AddNewUIField(this,"LargeDefineCode", typeof(String), true,"","System.String", "", false,false, false, "",false,(UIFieldType)1,"3d174255-fd12-47f7-8844-3b5e4fae9e8c","e9f09def-2e9f-4434-9a8b-e419d47b3f35");
			UIModelRuntimeFactory.AddNewUIField(this,"LargeCategory", typeof(Int64), true,"","UFIDA.U9.Base.FlexField.ValueSet.DefineValue", "", false,false, false, "",false,(UIFieldType)4,"f52b36dc-e642-4513-a0e6-8bddd4f9e7fc","de2c8908-3b4d-4c80-b740-1998ae5cbc55");
			UIModelRuntimeFactory.AddNewUIField(this,"LargeCategoryCode", typeof(String), true,"","System.String", "", false,false, false, "",false,(UIFieldType)1,"3d174255-fd12-47f7-8844-3b5e4fae9e8c","3e846479-d29f-441d-bac5-749b637db920");
			UIModelRuntimeFactory.AddNewUIField(this,"LargeCategoryName", typeof(String), true,"","System.String", "", false,false, false, "",false,(UIFieldType)1,"3d174255-fd12-47f7-8844-3b5e4fae9e8c","d3b7d4e7-86df-4222-8102-97191fff609c");
			UIModelRuntimeFactory.AddNewUIField(this,"MiddleDefineCode", typeof(String), true,"","System.String", "", false,false, false, "",false,(UIFieldType)1,"3d174255-fd12-47f7-8844-3b5e4fae9e8c","9441840f-6d0b-42cc-9429-b2165d34bf05");
			UIModelRuntimeFactory.AddNewUIField(this,"MiddleCategory", typeof(Int64), true,"","UFIDA.U9.Base.FlexField.ValueSet.DefineValue", "", false,false, false, "",false,(UIFieldType)4,"f52b36dc-e642-4513-a0e6-8bddd4f9e7fc","368c60bb-a239-4081-acb5-7a843142072a");
			UIModelRuntimeFactory.AddNewUIField(this,"MiddleCategoryCode", typeof(String), true,"","System.String", "", false,false, false, "",false,(UIFieldType)1,"3d174255-fd12-47f7-8844-3b5e4fae9e8c","647fdb70-14b6-405a-9596-116a2a0e454c");
			UIModelRuntimeFactory.AddNewUIField(this,"MiddleCategoryName", typeof(String), true,"","System.String", "", false,false, false, "",false,(UIFieldType)1,"3d174255-fd12-47f7-8844-3b5e4fae9e8c","6a88e540-cf7c-45d8-abc3-3063d6e32a0d");
			UIModelRuntimeFactory.AddNewUIField(this,"SmallDefineCode", typeof(String), true,"","System.String", "", false,false, false, "",false,(UIFieldType)1,"3d174255-fd12-47f7-8844-3b5e4fae9e8c","95678d65-2ac9-45a6-9d40-1c30753b970b");
			UIModelRuntimeFactory.AddNewUIField(this,"SmallCategory", typeof(Int64), true,"","UFIDA.U9.Base.FlexField.ValueSet.DefineValue", "", false,false, false, "",false,(UIFieldType)4,"f52b36dc-e642-4513-a0e6-8bddd4f9e7fc","1cc49841-74f2-490a-ada4-b1090fa36de9");
			UIModelRuntimeFactory.AddNewUIField(this,"SmallCategoryCode", typeof(String), true,"","System.String", "", false,false, false, "",false,(UIFieldType)1,"3d174255-fd12-47f7-8844-3b5e4fae9e8c","fafd8a3e-c364-42a9-9f13-2d332a75f938");
			UIModelRuntimeFactory.AddNewUIField(this,"SmallCategoryName", typeof(String), true,"","System.String", "", false,false, false, "",false,(UIFieldType)1,"3d174255-fd12-47f7-8844-3b5e4fae9e8c","63cb16d8-26b5-4c14-be73-df9149a7b893");
			UIModelRuntimeFactory.AddNewUIField(this,"PipelinedCode", typeof(Int64), true,"","System.Int64", "", false,false, false, "",false,(UIFieldType)1,"ba391065-6c27-4c82-acc8-b52b1c93a910","024f954d-baef-45a3-a82f-b259e9fd835d");


			this.CurrentFilter = new ItemCodeStructureViewDefaultFilterFilter(this);
		}
		#endregion
		
		#region override method
		protected override IUIRecord BuildNewRecord(IUIRecordBuilder builder)
		{
			return new ItemCodeStructureViewRecord(builder);
		}
		#endregion

		#region new method
		public new ItemCodeStructureViewRecord FocusedRecord
		{
			get { return (ItemCodeStructureViewRecord)base.FocusedRecord ; }
			set { base.FocusedRecord = value ; }
		}
		public new ItemCodeStructureViewRecord AddNewUIRecord()
		{	
			return (ItemCodeStructureViewRecord)base.AddNewUIRecord();
		}
		public new ItemCodeStructureViewRecord NewUIRecord()
		{	
			return (ItemCodeStructureViewRecord)base.NewUIRecord();
		}
		#endregion 

	}

	[Serializable]
	public class ItemCodeStructureViewRecord : UIRecord
	{
		#region Constructor
		public ItemCodeStructureViewRecord(IUIRecordBuilder builder):base(builder)
		{
		}
		private ItemCodeStructureViewView uiviewItemCodeStructureView
		{
			get { return (ItemCodeStructureViewView)this.ContainerView; }
		}
		protected override IUIRecord CreateCloneInstance(IUIRecordBuilder builder)
		{
			return new ItemCodeStructureViewRecord(builder);
		}
		#endregion

		#region property
		
		
		public  Int64 ID
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldID] ;
				//return (Int64)value;
				return GetValue<Int64>(this.uiviewItemCodeStructureView.FieldID);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldID] = value;
			}
		}
		
		
		public  DateTime CreatedOn
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldCreatedOn] ;
				//return (DateTime)value;
				return GetValue<DateTime>(this.uiviewItemCodeStructureView.FieldCreatedOn);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldCreatedOn] = value;
			}
		}
		
		
		public  String CreatedBy
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldCreatedBy] ;
				//return (String)value;
				return GetValue<String>(this.uiviewItemCodeStructureView.FieldCreatedBy);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldCreatedBy] = value;
			}
		}
		
		
		public  DateTime ModifiedOn
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldModifiedOn] ;
				//return (DateTime)value;
				return GetValue<DateTime>(this.uiviewItemCodeStructureView.FieldModifiedOn);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldModifiedOn] = value;
			}
		}
		
		
		public  String ModifiedBy
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldModifiedBy] ;
				//return (String)value;
				return GetValue<String>(this.uiviewItemCodeStructureView.FieldModifiedBy);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldModifiedBy] = value;
			}
		}
		
		
		public new Int64 SysVersion
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldSysVersion] ;
				//return (Int64)value;
				return GetValue<Int64>(this.uiviewItemCodeStructureView.FieldSysVersion);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldSysVersion] = value;
			}
		}
		
		
		public  String LargeDefineCode
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldLargeDefineCode] ;
				//return (String)value;
				return GetValue<String>(this.uiviewItemCodeStructureView.FieldLargeDefineCode);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldLargeDefineCode] = value;
			}
		}
		
		
		public  Int64? LargeCategory
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldLargeCategory] ;
				//return (Int64?)value;
				return GetValue<Int64?>(this.uiviewItemCodeStructureView.FieldLargeCategory);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldLargeCategory] = value;
			}
		}
		
		
		public  String LargeCategoryCode
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldLargeCategoryCode] ;
				//return (String)value;
				return GetValue<String>(this.uiviewItemCodeStructureView.FieldLargeCategoryCode);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldLargeCategoryCode] = value;
			}
		}
		
		
		public  String LargeCategoryName
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldLargeCategoryName] ;
				//return (String)value;
				return GetValue<String>(this.uiviewItemCodeStructureView.FieldLargeCategoryName);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldLargeCategoryName] = value;
			}
		}
		
		
		public  String MiddleDefineCode
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldMiddleDefineCode] ;
				//return (String)value;
				return GetValue<String>(this.uiviewItemCodeStructureView.FieldMiddleDefineCode);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldMiddleDefineCode] = value;
			}
		}
		
		
		public  Int64? MiddleCategory
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldMiddleCategory] ;
				//return (Int64?)value;
				return GetValue<Int64?>(this.uiviewItemCodeStructureView.FieldMiddleCategory);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldMiddleCategory] = value;
			}
		}
		
		
		public  String MiddleCategoryCode
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldMiddleCategoryCode] ;
				//return (String)value;
				return GetValue<String>(this.uiviewItemCodeStructureView.FieldMiddleCategoryCode);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldMiddleCategoryCode] = value;
			}
		}
		
		
		public  String MiddleCategoryName
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldMiddleCategoryName] ;
				//return (String)value;
				return GetValue<String>(this.uiviewItemCodeStructureView.FieldMiddleCategoryName);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldMiddleCategoryName] = value;
			}
		}
		
		
		public  String SmallDefineCode
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldSmallDefineCode] ;
				//return (String)value;
				return GetValue<String>(this.uiviewItemCodeStructureView.FieldSmallDefineCode);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldSmallDefineCode] = value;
			}
		}
		
		
		public  Int64? SmallCategory
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldSmallCategory] ;
				//return (Int64?)value;
				return GetValue<Int64?>(this.uiviewItemCodeStructureView.FieldSmallCategory);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldSmallCategory] = value;
			}
		}
		
		
		public  String SmallCategoryCode
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldSmallCategoryCode] ;
				//return (String)value;
				return GetValue<String>(this.uiviewItemCodeStructureView.FieldSmallCategoryCode);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldSmallCategoryCode] = value;
			}
		}
		
		
		public  String SmallCategoryName
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldSmallCategoryName] ;
				//return (String)value;
				return GetValue<String>(this.uiviewItemCodeStructureView.FieldSmallCategoryName);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldSmallCategoryName] = value;
			}
		}
		
		
		public  Int64? PipelinedCode
		{
			get{
				//object value = this[this.uiviewItemCodeStructureView.FieldPipelinedCode] ;
				//return (Int64?)value;
				return GetValue<Int64?>(this.uiviewItemCodeStructureView.FieldPipelinedCode);
			}
			set{
				this[this.uiviewItemCodeStructureView.FieldPipelinedCode] = value;
			}
		}
		#endregion
	}
	
	[Serializable]
	public class ItemCodeStructureViewDefaultFilterFilter : UIFilter
	{
		#region Constructor
		public ItemCodeStructureViewDefaultFilterFilter(IUIView view) 
			: base("DefaultFilter",view,@"",@"")
		{
			InitClass();
		}
		//for Clone Constructor
		private ItemCodeStructureViewDefaultFilterFilter()
			: base("DefaultFilter",null,"","")
		{}
		protected override IUIFilter CreateCloneInstance()
		{
			return new ItemCodeStructureViewDefaultFilterFilter();
		}
		#endregion

		#region property
		private IUIParameter @LargeDefineCode;
		private IUIParameter @MiddleDefineCode;
		private IUIParameter @SmallDefineCode;
		#endregion
		
		#region function
		private void InitClass()
		{
			this.@LargeDefineCode = new UIParameter("@LargeDefineCode",System.Data.DbType.String);
			this.Parameters.Add(this.@LargeDefineCode);
			this.@MiddleDefineCode = new UIParameter("@MiddleDefineCode",System.Data.DbType.String);
			this.Parameters.Add(this.@MiddleDefineCode);
			this.@SmallDefineCode = new UIParameter("@SmallDefineCode",System.Data.DbType.String);
			this.Parameters.Add(this.@SmallDefineCode);
		}
		#endregion

	}



}