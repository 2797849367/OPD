using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using UFSoft.UBF.UI.JMF.Controls;
using UFSoft.UBF.UI.JMF.Controls.Adapters;
using UFSoft.UBF.UI.JMF.Interface.View;
using System.Data.SqlClient;
using System.Collections.Specialized;
using UFSoft.UBF.Util.DataAccess; 
using UFSoft.UBF.UI.ControlModel;
using UFSoft.UBF.UI;

namespace UFIDA.U9.Cust.OPD.PlugUI
{ 
    public class BOMBatchChangeMainUIForm : UFSoft.UBF.UI.JMF.Forms.Extend.ExtendedPartBase
    {
        private IPart curPart;
        private UFIDA.U9.CBO.MFG.BOM.BOMBatchChangeUIModel.BOMBatchChangeMainUIFormWebPart part;  
        UFButton btnTagInsertion = new UFWebButtonAdapter();
        //配置文件XX.config文件拷贝到portal下，dll文件放置到portal/UILib下
        //配置文件以WebPartExtend开头
        public override void AfterInit(UFSoft.UBF.UI.JMF.Interface.View.IPart Part, EventArgs args)
        {
            //首先调用原来的事件
            base.AfterInit(Part, args);
            part = Part as UFIDA.U9.CBO.MFG.BOM.BOMBatchChangeUIModel.BOMBatchChangeMainUIFormWebPart;

            if (part == null)
                return;


            //2.Card里面增加按钮
            //设置按钮在容器中的位置
            #region 增加按钮 
            //实例化按钮
            btnTagInsertion.Text = "提交OA";
            btnTagInsertion.ID = "BtnSubmitDataOA";
            btnTagInsertion.Width = 100;
            //UFButton btnTagInsert = (UFButton)Part.GetUFControlByName(Part.TopLevelContainer, "btnTagInsertion");


            //加入Card容器
            UFCard card = (UFCard)Part.GetUFControlByName(Part.TopLevelContainer, "Container18");
            card.Controls.Add(btnTagInsertion);
            //  card.Controls.Add(btnLoad);
            UIJMFPlugHelper.Layout(card, btnTagInsertion, 8, 0);
            btnTagInsertion.Click += new EventHandler(btnSubmitDataOA_Click);
            base.AfterInit(Part, args);
            curPart = Part;
            #endregion
             
        }
        void btnSubmitDataOA_Click(object sender, EventArgs e)
        {
            //part.DataCollect();
            //part.IsDataBinding = true;
            //part.IsConsuming = false;
            string err = "";

            try
            {
                UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy proxy = new UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy();
                proxy.EntityID = 0;
                proxy.EntityType = "BOMMaster";
                err = proxy.Do();
            }
            catch (System.Exception ex)
            {
                err = ex.Message;// + ",  出错位置: " + ex.StackTrace;
            }
            finally
            {
                if (!err.Equals(""))
                {
                    UFSoft.UBF.UI.MD.Runtime.UIErrorMessage message = new UFSoft.UBF.UI.MD.Runtime.UIErrorMessage(err);
                    ShowAlert.ShowAlertMessage(part, message.Message);
                    //IUIModel model = part.Model;
                    //part.Model.ErrorMessage.SetErrorMessage(ref model, err);
                }
            }
        }

    }
}
