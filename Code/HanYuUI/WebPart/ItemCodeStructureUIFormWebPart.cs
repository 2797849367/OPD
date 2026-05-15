


using System;
using System.Text;
using System.Collections;
using System.Xml;
using System.Data;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Resources;
using System.Reflection;
using System.Globalization;
using System.Threading;

using Telerik.WebControls;
using UFSoft.UBF.UI.WebControls;
using UFSoft.UBF.UI.WebControls.InterActionComponenet;
using UFSoft.UBF.Util.Log;
using UFSoft.UBF.Util.Context;

//using MagicAjax.UI.Controls;
using UFSoft.UBF.Report.UI.ReportView.Web;
using UFSoft.UBF.UI.WebControlAdapter;
using UFSoft.UBF.UI.FormProcess;
using UFSoft.UBF.UI.IView;
using UFSoft.UBF.UI.Engine;
using UFSoft.UBF.UI.Engine.Builder;
using UFSoft.UBF.UI.Engine.Authorization;
using UFSoft.UBF.UI.MD.Runtime;
using UFSoft.UBF.UI.ActionProcess;
using UFSoft.UBF.UI.ControlModel;
using UFSoft.UBF.UI.Controls;
using UFSoft.UBF.UI.WebControls.Association;
using UFSoft.UBF.UI.WebControls.ClientCallBack;
using System.Web.UI;
using UFSoft.UBF.UI.UIFormPersonalization;
using System.Collections.Specialized;


/***********************************************************************************************
 * Form ID:c53d073c-5d92-492f-a973-65f6f7e2c77b 
 * Form Name:ItemCodeStructureUIForm
 * UIFactory Auto Generator
 ***********************************************************************************************/
namespace UFIDA.U9.Cust.HanYu.HanYuUI.ItemCodeStructureUIModel
{
	[FormRegister("UFIDA.U9.Cust.HanYu.HanYuUI","UFIDA.U9.Cust.HanYu.HanYuUI.ItemCodeStructureUIModel.ItemCodeStructureUIFormWebPart", "UFIDA.U9.Cust.HanYu.HanYuUI.WebPart", "c53d073c-5d92-492f-a973-65f6f7e2c77b","WebPart", "True", 315, 275)] 
	///insert into aspnet_Parts (SysVersion, Path, ClassName, [Assembly], FormId) values (0, 'UFIDA.U9.Cust.HanYu.HanYuUI', 'UFIDA.U9.Cust.HanYu.HanYuUI.ItemCodeStructureUIModel.ItemCodeStructureUIFormWebPart', 'UFIDA.U9.Cust.HanYu.HanYuUI.WebPart', 'c53d073c-5d92-492f-a973-65f6f7e2c77b')
	///<siteMapNode url="~/erp/simple.aspx?lnk=c53d073c-5d92-492f-a973-65f6f7e2c77b" title="ItemCodeStructureUIForm"/>
    public partial class ItemCodeStructureUIFormWebPart : UFSoft.UBF.UI.FormProcess.BaseWebForm
    {
		#region Page Controller/Code Behind
        private static readonly ILogger logger = LoggerManager.GetLogger(typeof(ItemCodeStructureUIFormWebPart));
        private string assemblyName = System.Reflection.Assembly.GetExecutingAssembly().FullName;
        //private string displayNamePostfix = "displayName";

		#region 强类型化基类属性.
		public new ItemCodeStructureUIModelAction Action
		{
			get { return (ItemCodeStructureUIModelAction)base.Action; }
			set { base.Action = value; }
		}
		ItemCodeStructureUIModelModel _uimodel=null;
		public new ItemCodeStructureUIModelModel Model
		{
			get 
			{
			     if(_uimodel == null){
			          _uimodel = new ItemCodeStructureUIModelModel();
			     }
			     return _uimodel; 
			}
			set { _uimodel = value; }
		}
        protected override IUIModel UIModel{
            get{
                return this.Model;
            }
            set{
                this.Model = value as ItemCodeStructureUIModelModel;
            }
        }
		#endregion 
		public FormAdjust adjust;
        #region variable declaration
        IUFCard Card0;
        IUFLabel lblLargeCategory80;
        IUFFldReference LargeCategory80;
        IUFLabel lblID89;
        IUFFldNumberControl ID89;
        IUFLabel lblSysVersion137;
        IUFFldNumberControl SysVersion137;
        IUFLabel lblMiddleCategory137;
        IUFFldReference MiddleCategory137;
        IUFLabel lblSmallCategory104;
        IUFFldReference SmallCategory104;
        IUFLabel lblPipelinedCode122;
        IUFFldNumberControl PipelinedCode122;
        IUFLabel lblLargeDefineCode140;
        IUFFldTextBox LargeDefineCode140;
        IUFLabel lblMiddleDefineCode134;
        IUFFldTextBox MiddleDefineCode134;
        IUFLabel lblSmallDefineCode120;
        IUFFldTextBox SmallDefineCode120;
        IUFCard Card1;
        IUFButton BtnClose;
        IUFButton BtnOk;
        IUFButton BtnClear;
		UpdatePanel updatePanel;
		HiddenField wpFindID;
		IUFContainer topLevelPanel;     
        IUFSeparator SeparatorInFavorites;
        IUFButton BtnDefaultValues;
        #endregion
        
        #region constructor
        public ItemCodeStructureUIFormWebPart()
        {
            FormID = "c53d073c-5d92-492f-a973-65f6f7e2c77b";
            IsAutoSize = bool.Parse("True");
        }
        #endregion


	
            
	//获取档案版型结果: 

        #region eventBind and databind
        private void EventBind()
        {
			//事件绑定模板
							
							
							
							
							
							
							
				//Button控件事件
			this.BtnClose.Click += new EventHandler(BtnClose_Click);		
						
				//Button控件事件
			this.BtnOk.Click += new EventHandler(BtnOk_Click);		
						
				//Button控件事件
			this.BtnClear.Click += new EventHandler(BtnClear_Click);		
						

	
            AfterEventBind();
        }
        #endregion            
        
		#region override method
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad2(e);
		}
		protected override void OnLoadDataDo(EventArgs e)
		{
		    adjust.ProcessAdjustBeforeOnLoad(this);
			if (UIEngineHelper.IsDataBind(PageStatus, this))
			{
				if(this.Model==null){				        
					this.Model = new ItemCodeStructureUIModelModel();
				}
				OnLoadConsumer(new InParameterModel[]{new InParameterModel("ItemCodeStructureView"),},new InParameterModel[]{new InParameterModel("ItemCodeStructureView","@LargeDefineCode","@LargeDefineCode"),new InParameterModel("ItemCodeStructureView","@MiddleDefineCode","@MiddleDefineCode"),new InParameterModel("ItemCodeStructureView","@SmallDefineCode","@SmallDefineCode"),});
				OnLoadData(this);
				this.IsDataBinding = true ; //加载完数据要绑定一次.目前加这.
			}
			else
			{
				//去除.已经移入到OnInit()中.
				//this.Model = (ItemCodeStructureUIModelModel)this.CurrentState[this.TaskId.ToString()];
			}
			adjust.ProcessAdjustAfterOnLoadData(this);
		            AfterOnLoad();
            
            adjust.ProcessAdjustAfterOnLoad(this);
		}
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender2(e);
		}
        protected override void OnPreRenderDo(EventArgs e)
        {
            adjust.ProcessAdjustBeforeOnPreRender(this);
			base.OnPreRender(e);
    		if(this.Consumer.Count > 0 && this.IsConsuming)
			{
				OnPreRenderConsumer(new InParameterModel[]{new InParameterModel("ItemCodeStructureView"),},new InParameterModel[]{new InParameterModel("ItemCodeStructureView","@LargeDefineCode","@LargeDefineCode"),new InParameterModel("ItemCodeStructureView","@MiddleDefineCode","@MiddleDefineCode"),new InParameterModel("ItemCodeStructureView","@SmallDefineCode","@SmallDefineCode"),});
				OnLoadData(this);//对吗？
			}
			this.CurrentState[this.TaskId.ToString()] = this.Model;
			RegisterClearWebPartPadding();
            UFIDA.U9.UI.PDHelper.FormAuthorityHelper.SetWebPartAuthorization(this);
            
			if (IsDataBinding) //2006-9-7 可由开发人员控制
			{
				BeforeUIModelBinding();
								if(!Page.IsPostBack)
				{
					EnumTypeBinding.BindEnumControls(this);
				}
				UFIDA.U9.UI.Commands.CommandHelper.BindFlexData(this);
				adjust.ProcessAdjustBeforeDataBinding(this);
				if (this.IsOnlyDataBinding)
				{
					this.DataBinding();
				}
				adjust.ProcessAdjustAfterDataBinding(this);

				AfterUIModelBinding();
			}
			adjust.ProcessAdjustAfterOnPreRender(this);
        }
		protected override void OnInit(EventArgs e)
		{
			base.OnInit2(e);
		}
		protected override void OnInitDo(EventArgs e)
		{			 
			this.Page.InitComplete += new EventHandler(Page_InitComplete);
			WebPartBuilder.InitWebPart(this);
            this.Action = new ItemCodeStructureUIModelAction(this);
            adjust = new FormAdjust();
		    CreateFormChildControls();
		}
        void Page_InitComplete(object sender, EventArgs e)
        {

            adjust.ProcessInit(this);
        }
        #endregion

      
        
        #endregion

	
		/// <summary>
        /// WebPart View
        /// </summary>
        #region view Create Contorls
        private void CreateFormChildControls()
        {
            IUFContainer _panel = UIControlBuilder.BuildTopLevelContainer(this,"ItemCodeStructureUIForm",true,315,275);
            CommonBuilder.ContainerGridLayoutPropBuilder(_panel, 1, 2, 0, 10, 10, 10, 10, 10);
			InitViewBindingContainer(this, _panel,  null, "", "", null, 1, "");
			UIControlBuilder.BuildContainerGridLayout(_panel, 10,new GridColumnDef[]{new GridColumnDef(295,bool.Parse("True")),},new GridRowDef[]{new GridRowDef(220,bool.Parse("True")),new GridRowDef(25,bool.Parse("True")),});
            //???还有用么?
            topLevelPanel = _panel;    
            
            UIControlBuilder.BuildCommonControls(this,ref updatePanel,ref wpFindID);
            





	
			_BuilderControl_Card0(_panel);

		
			UIControlBuilder.BuilderUFControl(this.Card0, "1");		


	
			_BuilderControl_Card1(_panel);

		
			UIControlBuilder.BuilderUFControl(this.Card1, "2");		



		
     
			
			
            EventBind();
            AfterCreateChildControls();
            
        }        







	                   
        private IUFCard _BuilderControl_Card0(IUFContainer container)
        {
            IUFCard _UFCard = UIControlBuilder.BuildCard(container,"Card0",false,"none", true, true, "1","de2c8908-3b4d-4c80-b740-1998ae5cbc55","c19bc680-8b9a-4d69-9801-ba068ae53ab4");
			CommonBuilder.GridLayoutPropBuilder(container, _UFCard, 295, 220, 0, 0, 1, 1, "100");
            CommonBuilder.ContainerGridLayoutPropBuilder(_UFCard, 3, 9, 0, 5, 0, 0, 0, 0);
			InitViewBindingContainer(this, _UFCard,  this.Model.ItemCodeStructureView, "ItemCodeStructureView", "", null, 1, "");
			UIControlBuilder.BuildContainerGridLayout(_UFCard, 5,new GridColumnDef[]{new GridColumnDef(145,bool.Parse("True")),new GridColumnDef(5,bool.Parse("True")),new GridColumnDef(145,bool.Parse("True")),},new GridRowDef[]{new GridRowDef(20,bool.Parse("True")),new GridRowDef(20,bool.Parse("True")),new GridRowDef(20,bool.Parse("True")),new GridRowDef(20,bool.Parse("True")),new GridRowDef(20,bool.Parse("True")),new GridRowDef(20,bool.Parse("True")),new GridRowDef(20,bool.Parse("True")),new GridRowDef(20,bool.Parse("True")),new GridRowDef(20,bool.Parse("True")),});
            this.Card0 = _UFCard;

            ///foreach UFCard下的所有控件，增加到此容器





				this.lblLargeCategory80 = UIControlBuilder.BuilderUFLabel(_UFCard, "lblLargeCategory80", "", "True", "True", "Right", 145, 20, 0, 0, 1, 1, "100","de2c8908-3b4d-4c80-b740-1998ae5cbc55","bba733b9-873a-4c4e-8142-353cad495a50");


								

		
			UIControlBuilder.BuilderUFControl(this.lblLargeCategory80, "0");		


				this.LargeCategory80 = UIControlBuilder.BuilderRefrenceControl(_UFCard,"LargeCategory80",true,true, true,145, 20, 2, 0, 1, 1, "100","1",false,false,true,"lblLargeCategory80","de2c8908-3b4d-4c80-b740-1998ae5cbc55","3ca7af7b-fd05-49b7-9038-a8fd1ab4dc0f");
			UIControlBuilder.BuilderUIFieldBindingControl(this, this.LargeCategory80, "False", "LargeCategory", this.Model.ItemCodeStructureView, this.Model.ItemCodeStructureView.FieldLargeCategory, "ItemCodeStructureView");
			UIControlBuilder.SetReferenceControlRefInfo(this.LargeCategory80,"bf8005ab-e125-4cfa-8c76-e5574d621a99", 580,408, "Name","Code","ID", this.Model.ItemCodeStructureView.FieldLargeCategoryCode,this.Model.ItemCodeStructureView.FieldLargeCategoryName);
            //foreach Reference's input filter parameter
            //foreach Reference's output set data, columnID锛屽弬鐓ц繑鍥炲垪鐨凢ieldID
			ScriptBuilder.BuildReferenceControlOuputScript(this.LargeCategory80,"LargeCategory80",new ReferenceOutputParam[]{new ReferenceOutputParam("LargeCategory80","ID","Key"),new ReferenceOutputParam("LargeCategory80","Code","Value"),new ReferenceOutputParam("LargeCategory80","Name","Text"),new ReferenceOutputParam("","ShortName",""),new ReferenceOutputParam("","Description",""),});
		
			this.LargeCategory80.ContentChanged += new EventHandler(LargeCategory80_TextChanged);
			this.LargeCategory80.AutoPostBack = true;
		

		
			UIControlBuilder.BuilderUFControl(this.LargeCategory80, "1");		
		 

				this.lblID89 = UIControlBuilder.BuilderUFLabel(_UFCard, "lblID89", "", "False", "True", "Right", 145, 20, 0, 0, 1, 1, "100","b856d853-04af-46e1-becf-e454b26ee1d8","9ac54819-d414-411e-8b68-1e97c12475f0");


								

		
			UIControlBuilder.BuilderUFControl(this.lblID89, "2");		


				this.ID89 = UIControlBuilder.BuilderNumberControl(_UFCard, "ID89", "False", "False", "True", "Left", 7, 60, 0, 145, 20, 0, 0, 1, 1, NumbericType.Numberic, "100",79228162514264337593543950335m, -79228162514264337593543950335m
			,TextAlign.Right,0,true,false,true,"lblID89","","b856d853-04af-46e1-becf-e454b26ee1d8","f4bc7d05-4090-472d-b03a-c8e876d9cc25",null,null,null, null);
			UIControlBuilder.BuilderUIFieldBindingControl(this, this.ID89, "False", "ID", this.Model.ItemCodeStructureView, this.Model.ItemCodeStructureView.FieldID, "ItemCodeStructureView");
	
		
			UIControlBuilder.BuilderUFControl(this.ID89, "3");		
		 

				this.lblSysVersion137 = UIControlBuilder.BuilderUFLabel(_UFCard, "lblSysVersion137", "", "False", "True", "Right", 145, 20, 0, 0, 1, 1, "100","a618b1cb-dfb0-4b09-98a2-93006311380f","b72a0907-8ebf-43c3-a740-647fd42c4266");


								

		
			UIControlBuilder.BuilderUFControl(this.lblSysVersion137, "4");		


				this.SysVersion137 = UIControlBuilder.BuilderNumberControl(_UFCard, "SysVersion137", "False", "False", "True", "Left", 7, 60, 0, 145, 20, 0, 0, 1, 1, NumbericType.Numberic, "100",79228162514264337593543950335m, -79228162514264337593543950335m
			,TextAlign.Right,0,true,false,true,"lblSysVersion137","","a618b1cb-dfb0-4b09-98a2-93006311380f","f425e9de-d7cf-4b0f-86cb-d6e49494a6a0",null,null,null, null);
			UIControlBuilder.BuilderUIFieldBindingControl(this, this.SysVersion137, "False", "SysVersion", this.Model.ItemCodeStructureView, this.Model.ItemCodeStructureView.FieldSysVersion, "ItemCodeStructureView");
	
		
			UIControlBuilder.BuilderUFControl(this.SysVersion137, "5");		
		 

				this.lblMiddleCategory137 = UIControlBuilder.BuilderUFLabel(_UFCard, "lblMiddleCategory137", "", "True", "True", "Right", 145, 20, 0, 1, 1, 1, "100","368c60bb-a239-4081-acb5-7a843142072a","79d182c7-bc64-4939-b4cc-6f2eabed5664");


								

		
			UIControlBuilder.BuilderUFControl(this.lblMiddleCategory137, "6");		


				this.MiddleCategory137 = UIControlBuilder.BuilderRefrenceControl(_UFCard,"MiddleCategory137",true,true, true,145, 20, 2, 1, 1, 1, "100","7",false,false,true,"lblMiddleCategory137","368c60bb-a239-4081-acb5-7a843142072a","80d62c9d-5b60-433d-be30-59bc3ae2e4ff");
			UIControlBuilder.BuilderUIFieldBindingControl(this, this.MiddleCategory137, "False", "MiddleCategory", this.Model.ItemCodeStructureView, this.Model.ItemCodeStructureView.FieldMiddleCategory, "ItemCodeStructureView");
			UIControlBuilder.SetReferenceControlRefInfo(this.MiddleCategory137,"b0284cfe-cd22-4d0e-9892-2f7f040904d5", 580,408, "Name","Code","ID", this.Model.ItemCodeStructureView.FieldMiddleCategoryCode,this.Model.ItemCodeStructureView.FieldMiddleCategoryName);
            //foreach Reference's input filter parameter
			ScriptBuilder.BuildReferenceControlInputScript(this.MiddleCategory137,"MiddleCategory137",new ReferenceInputParam[]{new ReferenceInputParam("Property","","Value","LargeCategory80",1),});
 			//for personal
		 
			adjust.Store.Add(new ActionDetail("MiddleCategory137", "Property", "LargeCategory80", "Value", ActionDetail.ActionType.RefenceAddParams));                     		
            //foreach Reference's output set data, columnID锛屽弬鐓ц繑鍥炲垪鐨凢ieldID
			ScriptBuilder.BuildReferenceControlOuputScript(this.MiddleCategory137,"MiddleCategory137",new ReferenceOutputParam[]{new ReferenceOutputParam("MiddleCategory137","ID","Key"),new ReferenceOutputParam("MiddleCategory137","Code","Value"),new ReferenceOutputParam("","ShortName",""),new ReferenceOutputParam("MiddleCategory137","Name","Text"),new ReferenceOutputParam("","Description",""),});
		
			this.MiddleCategory137.ContentChanged += new EventHandler(MiddleCategory137_TextChanged);
			this.MiddleCategory137.AutoPostBack = true;
		

		
			UIControlBuilder.BuilderUFControl(this.MiddleCategory137, "7");		
		 

				this.lblSmallCategory104 = UIControlBuilder.BuilderUFLabel(_UFCard, "lblSmallCategory104", "", "True", "True", "Right", 145, 20, 0, 2, 1, 1, "100","1cc49841-74f2-490a-ada4-b1090fa36de9","b832a6cc-00d8-4aff-84d9-04dba077c724");


								

		
			UIControlBuilder.BuilderUFControl(this.lblSmallCategory104, "8");		


				this.SmallCategory104 = UIControlBuilder.BuilderRefrenceControl(_UFCard,"SmallCategory104",true,true, true,145, 20, 2, 2, 1, 1, "100","9",false,false,true,"lblSmallCategory104","1cc49841-74f2-490a-ada4-b1090fa36de9","2cbb9486-a55f-49bd-a191-6c5e33d43230");
			UIControlBuilder.BuilderUIFieldBindingControl(this, this.SmallCategory104, "False", "SmallCategory", this.Model.ItemCodeStructureView, this.Model.ItemCodeStructureView.FieldSmallCategory, "ItemCodeStructureView");
			UIControlBuilder.SetReferenceControlRefInfo(this.SmallCategory104,"3ead7010-dedc-43f9-b2f5-56f1c580417b", 580,408, "Name","Code","ID", this.Model.ItemCodeStructureView.FieldSmallCategoryCode,this.Model.ItemCodeStructureView.FieldSmallCategoryName);
            //foreach Reference's input filter parameter
			ScriptBuilder.BuildReferenceControlInputScript(this.SmallCategory104,"SmallCategory104",new ReferenceInputParam[]{new ReferenceInputParam("Property","","Value","MiddleCategory137",1),});
 			//for personal
		 
			adjust.Store.Add(new ActionDetail("SmallCategory104", "Property", "MiddleCategory137", "Value", ActionDetail.ActionType.RefenceAddParams));                     		
            //foreach Reference's output set data, columnID锛屽弬鐓ц繑鍥炲垪鐨凢ieldID
			ScriptBuilder.BuildReferenceControlOuputScript(this.SmallCategory104,"SmallCategory104",new ReferenceOutputParam[]{new ReferenceOutputParam("SmallCategory104","ID","Key"),new ReferenceOutputParam("SmallCategory104","Code","Value"),new ReferenceOutputParam("SmallCategory104","Name","Text"),new ReferenceOutputParam("","ShortName",""),new ReferenceOutputParam("","Description",""),});
		
			this.SmallCategory104.ContentChanged += new EventHandler(SmallCategory104_TextChanged);
			this.SmallCategory104.AutoPostBack = true;
		

		
			UIControlBuilder.BuilderUFControl(this.SmallCategory104, "9");		
		 

				this.lblPipelinedCode122 = UIControlBuilder.BuilderUFLabel(_UFCard, "lblPipelinedCode122", "", "True", "True", "Right", 145, 20, 0, 3, 1, 1, "100","024f954d-baef-45a3-a82f-b259e9fd835d","e1006a0e-956a-40b6-a643-9c8061b1dfc4");


								

		
			UIControlBuilder.BuilderUFControl(this.lblPipelinedCode122, "10");		


				this.PipelinedCode122 = UIControlBuilder.BuilderNumberControl(_UFCard, "PipelinedCode122", "True", "True", "True", "Left", 7, 60, 0, 145, 20, 2, 3, 1, 1, NumbericType.Numberic, "100",79228162514264337593543950335m, -79228162514264337593543950335m
			,TextAlign.Right,0,true,false,true,"lblPipelinedCode122","19.0","024f954d-baef-45a3-a82f-b259e9fd835d","19ad6614-4340-4299-be95-8750c9334e99",null,null,null, null);
			UIControlBuilder.BuilderUIFieldBindingControl(this, this.PipelinedCode122, "False", "PipelinedCode", this.Model.ItemCodeStructureView, this.Model.ItemCodeStructureView.FieldPipelinedCode, "ItemCodeStructureView");
			this.PipelinedCode122.ContentChanged += new EventHandler(PipelinedCode122_TextChanged);
			this.PipelinedCode122.AutoPostBack = true;
	
		
			UIControlBuilder.BuilderUFControl(this.PipelinedCode122, "11");		
		 

				this.lblLargeDefineCode140 = UIControlBuilder.BuilderUFLabel(_UFCard, "lblLargeDefineCode140", "", "False", "True", "Right", 145, 20, 0, 0, 1, 1, "100","e9f09def-2e9f-4434-9a8b-e419d47b3f35","71316af4-e9fd-4bb7-bd4a-261bb1fdf64c");


								

		
			UIControlBuilder.BuilderUFControl(this.lblLargeDefineCode140, "12");		


				this.LargeDefineCode140 = UIControlBuilder.BuilderTextBox(_UFCard, "LargeDefineCode140", "True", "False", "True", "False", "Left", 0, 60, 0, 145, 20, 0, 0, 1, 1, "False", "100"
			,"",TextBoxMode.SingleLine,TextAlign.Left, true,false,"lblLargeDefineCode140","","50","e9f09def-2e9f-4434-9a8b-e419d47b3f35","e5108432-3cdf-4f56-90de-74e1031739b6");
			UIControlBuilder.BuilderUIFieldBindingControl(this, this.LargeDefineCode140, "False", "LargeDefineCode", this.Model.ItemCodeStructureView, this.Model.ItemCodeStructureView.FieldLargeDefineCode, "ItemCodeStructureView");


		
			UIControlBuilder.BuilderUFControl(this.LargeDefineCode140, "13");		
		 

				this.lblMiddleDefineCode134 = UIControlBuilder.BuilderUFLabel(_UFCard, "lblMiddleDefineCode134", "", "False", "True", "Right", 145, 20, 0, 0, 1, 1, "100","9441840f-6d0b-42cc-9429-b2165d34bf05","033eeb53-ede8-4f43-ab5b-061fbe143b36");


								

		
			UIControlBuilder.BuilderUFControl(this.lblMiddleDefineCode134, "14");		


				this.MiddleDefineCode134 = UIControlBuilder.BuilderTextBox(_UFCard, "MiddleDefineCode134", "True", "False", "True", "False", "Left", 0, 60, 0, 145, 20, 0, 0, 1, 1, "False", "100"
			,"",TextBoxMode.SingleLine,TextAlign.Left, true,false,"lblMiddleDefineCode134","","50","9441840f-6d0b-42cc-9429-b2165d34bf05","7d8ebf04-2b64-414a-bf63-338d7e46098d");
			UIControlBuilder.BuilderUIFieldBindingControl(this, this.MiddleDefineCode134, "False", "MiddleDefineCode", this.Model.ItemCodeStructureView, this.Model.ItemCodeStructureView.FieldMiddleDefineCode, "ItemCodeStructureView");


		
			UIControlBuilder.BuilderUFControl(this.MiddleDefineCode134, "15");		
		 

				this.lblSmallDefineCode120 = UIControlBuilder.BuilderUFLabel(_UFCard, "lblSmallDefineCode120", "", "False", "True", "Right", 145, 20, 0, 0, 1, 1, "100","95678d65-2ac9-45a6-9d40-1c30753b970b","cfdaede4-114d-4a98-a897-855cf54f0cd1");


								

		
			UIControlBuilder.BuilderUFControl(this.lblSmallDefineCode120, "16");		


				this.SmallDefineCode120 = UIControlBuilder.BuilderTextBox(_UFCard, "SmallDefineCode120", "True", "False", "True", "False", "Left", 0, 60, 0, 145, 20, 0, 0, 1, 1, "False", "100"
			,"",TextBoxMode.SingleLine,TextAlign.Left, true,false,"lblSmallDefineCode120","","50","95678d65-2ac9-45a6-9d40-1c30753b970b","06bd01e6-a1fd-40b8-9074-7d0a00cdb5c6");
			UIControlBuilder.BuilderUIFieldBindingControl(this, this.SmallDefineCode120, "False", "SmallDefineCode", this.Model.ItemCodeStructureView, this.Model.ItemCodeStructureView.FieldSmallDefineCode, "ItemCodeStructureView");


		
			UIControlBuilder.BuilderUFControl(this.SmallDefineCode120, "17");		
		 


		
			this.LargeCategory80.IsMultiOrg  = false ;
			this.lblLargeCategory80.SetMultiOrgInfo(this.LargeCategory80,false);
			
						
			this.MiddleCategory137.IsMultiOrg  = false ;
			this.lblMiddleCategory137.SetMultiOrgInfo(this.MiddleCategory137,false);
			
		
			this.SmallCategory104.IsMultiOrg  = false ;
			this.lblSmallCategory104.SetMultiOrgInfo(this.SmallCategory104,false);
			
								

            
            container.Controls.Add(_UFCard);
            return _UFCard;
        }

				

				

				

	                   
        private IUFCard _BuilderControl_Card1(IUFContainer container)
        {
            IUFCard _UFCard = UIControlBuilder.BuildCard(container,"Card1",false,"FunctionBar", true, true, "2","","625725db-3309-4527-aaf1-8c317b27005b");
			CommonBuilder.GridLayoutPropBuilder(container, _UFCard, 295, 25, 0, 1, 1, 1, "100");
            CommonBuilder.ContainerGridLayoutPropBuilder(_UFCard, 6, 1, 0, 0, 0, 0, 10, 0);
			InitViewBindingContainer(this, _UFCard,  null, "", "", null, 1, "");
			UIControlBuilder.BuildContainerGridLayout(_UFCard, 0,new GridColumnDef[]{new GridColumnDef(5,bool.Parse("True")),new GridColumnDef(80,bool.Parse("True")),new GridColumnDef(30,bool.Parse("True")),new GridColumnDef(80,bool.Parse("True")),new GridColumnDef(10,bool.Parse("True")),new GridColumnDef(80,bool.Parse("True")),},new GridRowDef[]{new GridRowDef(20,bool.Parse("False")),});
            this.Card1 = _UFCard;

            ///foreach UFCard下的所有控件，增加到此容器





				this.BtnClose = UIControlBuilder.BuilderUFButton(_UFCard, true, "BtnClose", true, true, 80, 20, 5, 0, 1, 1, "100","Z", this.Model.ElementID,"OnClose",false,"020a5365-8f12-4970-b8df-17ce3ae60a68","020a5365-8f12-4970-b8df-17ce3ae60a68","1f124504-46f3-442a-9a41-77e3b0788983");
	

		
			UIControlBuilder.BuilderUFControl(this.BtnClose, "3");		


				this.BtnOk = UIControlBuilder.BuilderUFButton(_UFCard, true, "BtnOk", true, true, 80, 20, 3, 0, 1, 1, "100","", this.Model.ElementID,"OnOk",false,"626ebf9b-f65a-4dd5-8f32-96f84919878c","626ebf9b-f65a-4dd5-8f32-96f84919878c","e6fe8fd8-866d-4d3f-bdc1-b57346a4d02c");
	

		
			UIControlBuilder.BuilderUFControl(this.BtnOk, "2");		


				this.BtnClear = UIControlBuilder.BuilderUFButton(_UFCard, true, "BtnClear", true, true, 80, 20, 1, 0, 1, 1, "100","", this.Model.ElementID,"",false,"6ac671d4-6527-45e6-accc-cc1342244f0a","6ac671d4-6527-45e6-accc-cc1342244f0a","90735a81-1650-4652-8f94-4074fb1acf67");
	

		
			UIControlBuilder.BuilderUFControl(this.BtnClear, "1");		



			

            
            container.Controls.Add(_UFCard);
            return _UFCard;
        }





		#endregion
		

	}
}
