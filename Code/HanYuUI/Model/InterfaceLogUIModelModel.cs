#region Using directives

using System;
using System.Collections;
using System.Data;
using UFSoft.UBF.UI.MD.Runtime;
using UFSoft.UBF.UI.MD.Runtime.Implement;

#endregion

namespace InterfaceLogUIModel
{
	[Serializable]
	public partial class InterfaceLogUIModelModel : UIModel
	{
		#region Constructor
		public InterfaceLogUIModelModel() : base("InterfaceLogUIModel")
		{
			InitClass();
			this.SetResourceInfo("b715d88d-635e-459d-9d40-df4f59d7f18a");
            try{
			    AfterInitModel();
            }catch(Exception exception){
              IUIModel model = this;
		      this.ErrorMessage.SetErrorMessage(ref model,exception);
			}
		}

		//just for Clone 
		private InterfaceLogUIModelModel(bool isInit) : base("InterfaceLogUIModel")
		{}
		protected override IUIModel CreateCloneInstance()
		{
			return new InterfaceLogUIModelModel(false);
		}
		#endregion
		#region member
		#region views
		#endregion
		
		#region links
		#endregion
		
		#region properties
		#endregion
		#endregion

		#region property
		
		#region RealViews
		#endregion
		
	
		#endregion

		#region function
		private void InitClass()
		{

			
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


}