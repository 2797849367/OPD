using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFSoft.UBF.UI.ControlModel;
using UFSoft.UBF.UI.WebControlAdapter;

namespace UFIDA.U9.Cust.OPD.PlugUI
{
    /// <summary>
    /// 物料清单
    /// </summary>
    public class BomMainUIFormExtend : UFSoft.UBF.UI.Custom.ExtendedPartBase
    {
        private UFIDA.U9.CBO.MFG.BOM.BOMUIModel.BomMainUIFormWebPart part; 
        //配置文件XX.config文件拷贝到portal下，dll文件放置到portal/UILib下
        //配置文件以WebPartExtend开头
        public override void AfterInit(UFSoft.UBF.UI.IView.IPart Part, EventArgs args)
        {
            //首先调用原来的事件
            base.AfterInit(Part, args);
            part = Part as UFIDA.U9.CBO.MFG.BOM.BOMUIModel.BomMainUIFormWebPart;

            if (part == null)
                return;
              
            //2.Card里面增加按钮
            //设置按钮在容器中的位置
            #region 2.Card里面增加按钮
            IUFCard card = (IUFCard)part.GetUFControlByName(part.TopLevelContainer, "Card0");
            IUFButton btnPRToPM2 = new UFWebButtonAdapter();
            btnPRToPM2.Text = "BOM提交PLM";
            btnPRToPM2.ID = "BtnSubmitDataOA";
            btnPRToPM2.AutoPostBack = true;
            btnPRToPM2.Click += new EventHandler(btnSubmitDataOA_Click);
            card.Controls.Add(btnPRToPM2);
            CommonFunction.Layout(card, btnPRToPM2, 16, 0);   //一般为从左往右按钮个数乘以2
            #endregion


            UFIDA.U9.CBO.MFG.BOM.BOMUIModel.BOMMasterRecord headR1 = part.Model.BOMMaster.FocusedRecord;

            System.Web.UI.Control c = part.FindControl("BtnSave");
            System.Web.UI.Control D = part.FindControl("BtnUndoApprove");
            if (headR1 != null && headR1.ID > 0 && GetAttachmentQty(headR1.ID) > 0)
            { 
                if (c != null)
                {
                    UFSoft.UBF.UI.WebControlAdapter.UFWebButton4ToolbarAdapter btnSave = (UFSoft.UBF.UI.WebControlAdapter.UFWebButton4ToolbarAdapter)c;
                    btnSave.Enabled = false;
                }
                if (D != null)
                {
                    UFSoft.UBF.UI.WebControlAdapter.UFWebButton4ToolbarAdapter btnDelete = (UFSoft.UBF.UI.WebControlAdapter.UFWebButton4ToolbarAdapter)D;
                    btnDelete.Enabled = false;
                }
            }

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
                if (!string.IsNullOrWhiteSpace(err))
                {
                    UFSoft.UBF.UI.MD.Runtime.UIErrorMessage message = new UFSoft.UBF.UI.MD.Runtime.UIErrorMessage(err);
                    ShowAlert.ShowAlertMessage(part, message.Message);
                    //IUIModel model = part.Model;
                    //part.Model.ErrorMessage.SetErrorMessage(ref model, err);
                }
            }
        }

        /// <summary>
        /// 渲染后
        /// </summary>
        /// <param name="Part"></param>
        /// <param name="args"></param>
        public override void AfterRender(UFSoft.UBF.UI.IView.IPart Part, EventArgs args)
        {
            base.AfterRender(Part, args);
             
            UFIDA.U9.CBO.MFG.BOM.BOMUIModel.BOMMasterRecord headR1 = part.Model.BOMMaster.FocusedRecord;
             
            System.Web.UI.Control c = part.FindControl("BtnSave");
            System.Web.UI.Control D = part.FindControl("BtnUndoApprove");
            if (headR1!=null&& headR1.ID > 0 && GetAttachmentQty(headR1.ID) > 0)
            {
                if (c != null)
                {
                    UFSoft.UBF.UI.WebControlAdapter.UFWebButton4ToolbarAdapter btnSave = (UFSoft.UBF.UI.WebControlAdapter.UFWebButton4ToolbarAdapter)c;
                    btnSave.Enabled = false; 
                }
                if (D != null)
                {
                    UFSoft.UBF.UI.WebControlAdapter.UFWebButton4ToolbarAdapter btnDelete = (UFSoft.UBF.UI.WebControlAdapter.UFWebButton4ToolbarAdapter)D;
                    btnDelete.Enabled = false;
                }
            }
        }


        /// <summary>
        /// 查询当前BOM生产订单个数
        /// </summary>
        /// <param name="EntityID"></param>
        /// <param name="EntityFullName"></param>
        /// <returns></returns>
        public int GetAttachmentQty(long BOMMaster)
        {
            int Qty = 0;
            StringBuilder str = new StringBuilder();
            str.Append(@"SELECT ISNULL(SUM(1),0) AS Qty FROM [dbo].[MO_MO] AS A
                        INNER JOIN [dbo].[CBO_BOMMaster] AS B ON B.ID=A.BOMMaster
                        INNER JOIN [dbo].[CBO_ItemMaster] AS C ON C.ID=B.ItemMaster
                        INNER JOIN [dbo].[CBO_ItemMaster] AS D ON D.Code=C.Code
                        INNER JOIN [dbo].[CBO_BOMMaster] AS F ON D.ID=F.ItemMaster AND B.BOMVersionCode=F.BOMVersionCode
                        WHERE F.ID='" + BOMMaster + "';");
            DataSet dt = new DataSet();
            UFSoft.UBF.Util.DataAccess.DataAccessor.RunSQL(UFSoft.UBF.Util.DataAccess.DataAccessor.GetConn(), str.ToString(), null, out dt);
          
            if (dt != null && dt.Tables[0] != null && dt.Tables[0].Rows.Count > 0)
            { 
                foreach (DataRow row in dt.Tables[0].Rows)
                {
                    Qty = int.Parse(row["Qty"].ToString());
                }
            }

            return Qty;
        }
    }
}
