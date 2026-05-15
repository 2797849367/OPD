using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFSoft.UBF.UI.ControlModel;
using UFSoft.UBF.UI.Engine.Builder;
using UFSoft.UBF.UI.MD.Runtime;
using UFSoft.UBF.Util.DataAccess;
using UFSoft.UBF.UI.WebControlAdapter;

namespace UFIDA.U9.Cust.OPD.PlugUI
{
    /// <summary>
    /// 料品
    /// </summary>
    public class ItemMainUIFormWebPart : UFSoft.UBF.UI.Custom.ExtendedPartBase
    {
        private ItemUIModel.ItemMainUIFormWebPart part;
        //配置文件XX.config文件拷贝到portal下，dll文件放置到portal/UILib下
        //配置文件以WebPartExtend开头
        public override void AfterInit(UFSoft.UBF.UI.IView.IPart Part, EventArgs args)
        {
            //首先调用原来的事件
            base.AfterInit(Part, args);
            part = Part as ItemUIModel.ItemMainUIFormWebPart;

            if (part == null)
                return;
             
            #region 1.Toobar上添加按钮：页面扩展-加按钮
            // （1）、实例化按钮
            IUFButton btnSubmitOA = new UFWebButtonAdapter();
            //（2）、加入功能栏Card中
            IUFToolbar toolbar = (IUFToolbar)part.GetUFControlByName(part.TopLevelContainer, "Toolbar2");
            if (toolbar != null)
            {
                string guid = "047FC9F5-46C0-449A-83C2-2822BCF24012";// 在数据库生成下GUID，或者修改下这里的值。SELECT NEWID()
                btnSubmitOA = UIControlBuilder.BuilderToolbarButton(toolbar, "True", "btnStructure", "True", "True", 70, 28, "7", "", true, false,
                    guid, guid, guid);
                UIControlBuilder.SetButtonAccessKey(btnSubmitOA);
                btnSubmitOA.Text = "提交OA审批";
                btnSubmitOA.ID = "BtnSubmitOA";
                btnSubmitOA.AutoPostBack = true;
                btnSubmitOA.UIModel = part.Model.ElementID;
                ((UFWebToolbarAdapter)toolbar).Items.Add(btnSubmitOA as System.Web.UI.WebControls.WebControl);
                btnSubmitOA.Click += new EventHandler(btnSubmitOA_Click);


                IUFButton btnItemCategory = new UFWebButtonAdapter();
                btnItemCategory = UIControlBuilder.BuilderToolbarButton(toolbar, "True", "btnItemCategory", "True", "True", 90, 28, "7", "", true, false,
                   guid, guid, guid);
                UIControlBuilder.SetButtonAccessKey(btnItemCategory);
                btnItemCategory.Text = "提交料品分类";
                btnItemCategory.ID = "btnItemCategory";
                btnItemCategory.AutoPostBack = true;
                btnItemCategory.UIModel = part.Model.ElementID;
                ((UFWebToolbarAdapter)toolbar).Items.Add(btnItemCategory as System.Web.UI.WebControls.WebControl);
                btnItemCategory.Click += new EventHandler(ItemCategory_Click);

                IUFButton btnWarehouse = new UFWebButtonAdapter();
                btnWarehouse = UIControlBuilder.BuilderToolbarButton(toolbar, "True", "btnWarehouse", "True", "True", 70, 28, "7", "", true, false,
                   guid, guid, guid);
                UIControlBuilder.SetButtonAccessKey(btnWarehouse);
                btnWarehouse.Text = "提交存储地点";
                btnWarehouse.ID = "btnWarehouse";
                btnWarehouse.AutoPostBack = true;
                btnWarehouse.UIModel = part.Model.ElementID;
                ((UFWebToolbarAdapter)toolbar).Items.Add(btnWarehouse as System.Web.UI.WebControls.WebControl);
                btnWarehouse.Click += new EventHandler(btnWarehouse_Click);

                IUFButton btnItemAll = new UFWebButtonAdapter();
                btnItemAll = UIControlBuilder.BuilderToolbarButton(toolbar, "True", "btnItemAll", "True", "True", 70, 28, "7", "", true, false,
                   guid, guid, guid);
                UIControlBuilder.SetButtonAccessKey(btnItemAll);
                btnItemAll.Text = "All料品";
                btnItemAll.ID = "btnItemAll";
                btnItemAll.AutoPostBack = true;
                btnItemAll.UIModel = part.Model.ElementID;
                ((UFWebToolbarAdapter)toolbar).Items.Add(btnItemAll as System.Web.UI.WebControls.WebControl);
                btnItemAll.Click += new EventHandler(ItemAll_Click);


                IUFButton btnMOAll = new UFWebButtonAdapter();
                btnMOAll = UIControlBuilder.BuilderToolbarButton(toolbar, "True", "btnMOAll", "True", "True", 70, 28, "7", "", true, false,
                   guid, guid, guid);
                UIControlBuilder.SetButtonAccessKey(btnItemAll);
                btnMOAll.Text = "All工单";
                btnMOAll.ID = "btnMOAll";
                btnMOAll.AutoPostBack = true;
                btnMOAll.UIModel = part.Model.ElementID;
                ((UFWebToolbarAdapter)toolbar).Items.Add(btnMOAll as System.Web.UI.WebControls.WebControl);
                btnMOAll.Click += new EventHandler(MOAll_Click);

                //IUFButton btnCustItemAll = new UFWebButtonAdapter();
                //btnCustItemAll = UIControlBuilder.BuilderToolbarButton(toolbar, "True", "btnCustItemAll", "True", "True", 70, 28, "7", "", true, false,
                //   guid, guid, guid);
                //UIControlBuilder.SetButtonAccessKey(btnCustItemAll);
                //btnCustItemAll.Text = "All客户料品";
                //btnCustItemAll.ID = "btnCustItemAll";
                //btnCustItemAll.AutoPostBack = true;
                //btnCustItemAll.UIModel = part.Model.ElementID;
                //((UFWebToolbarAdapter)toolbar).Items.Add(btnCustItemAll as System.Web.UI.WebControls.WebControl);
                //btnCustItemAll.Click += new EventHandler(CustItemAll_Click);

                IUFButton btnCustAll = new UFWebButtonAdapter();
                btnCustAll = UIControlBuilder.BuilderToolbarButton(toolbar, "True", "btnCustAll", "True", "True", 70, 28, "7", "", true, false,
                   guid, guid, guid);
                UIControlBuilder.SetButtonAccessKey(btnCustAll);
                btnCustAll.Text = "All客户";
                btnCustAll.ID = "btnCustAll";
                btnCustAll.AutoPostBack = true;
                btnCustAll.UIModel = part.Model.ElementID;
                ((UFWebToolbarAdapter)toolbar).Items.Add(btnCustAll as System.Web.UI.WebControls.WebControl);
                btnCustAll.Click += new EventHandler(btnCustAll_Click);
                //IUFButton btnAPBillBP = new UFWebButtonAdapter();
                //btnAPBillBP = UIControlBuilder.BuilderToolbarButton(toolbar, "True", "btnWarehouse", "True", "True", 90, 28, "7", "", true, false, guid, guid, guid);
                //UIControlBuilder.SetButtonAccessKey(btnAPBillBP);
                //btnAPBillBP.Text = "提交应付";
                //btnAPBillBP.ID = "btnAPBillBP";
                //btnAPBillBP.AutoPostBack = true;
                //btnAPBillBP.UIModel = part.Model.ElementID;
                //((UFWebToolbarAdapter)toolbar).Items.Add(btnAPBillBP as System.Web.UI.WebControls.WebControl);
                //btnAPBillBP.Click += new EventHandler(btnAPBillBP_Click);
            }
            #endregion 
            //2.Card里面增加按钮
            //设置按钮在容器中的位置 

        }
         

        public UFSoft.UBF.UI.ControlModel.IUFControl FindControl(UFSoft.UBF.UI.IView.IPart part, string control)
        {
            try
            {
                UFSoft.UBF.UI.ControlModel.IUFControl ctrl = part.GetUFControlByName(part.TopLevelContainer, control);
                return ctrl;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public DataSet Query(string SQLString)
        {
            string connectionString = DataAccessor.GetConn().ConnectionString;
            DataSet result;
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                DataSet dataSet = new DataSet();
                try
                {
                    sqlConnection.Open();
                    SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(SQLString, sqlConnection);
                    sqlDataAdapter.Fill(dataSet, "ds");
                }
                catch (SqlException ex)
                {
                    throw new Exception(ex.Message);
                }
                finally
                {
                    sqlConnection.Close();
                }
                result = dataSet;
            }
            return result;
        }


        /// <summary>
        /// 提交存储地点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnWarehouse_Click(object sender, EventArgs e)
        {
            UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy proxy = new UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy();
            proxy.EntityID = 0;
            proxy.EntityType = "Warehouse";
            string rns = proxy.Do();
            ShowAlert.ShowAlertMessage(part, "提交待审批成功!" + rns);

        }

        /// <summary>
        /// 提交生产订单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MOAll_Click(object sender, EventArgs e)
        {
            UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy proxy = new UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy();
            proxy.EntityID = 0;
            proxy.EntityType = "MO";
            string rns = proxy.Do();
            ShowAlert.ShowAlertMessage(part, "提交待审批成功!" + rns);

        }

        /// <summary>
        /// 提交料品分类
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ItemCategory_Click(object sender, EventArgs e)
        {
            UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy proxy = new UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy();
            proxy.EntityID = 0;
            proxy.EntityType = "ItemCategory";
            string rns = proxy.Do();
            ShowAlert.ShowAlertMessage(part, "提交待审批成功!" + rns);

        }

        /// <summary>
        /// 提交All料品
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ItemAll_Click(object sender, EventArgs e)
        {
            UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy proxy = new UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy();
            proxy.EntityID = 0;
            proxy.EntityType = "AllItemMaster";
            string rns = proxy.Do();
            ShowAlert.ShowAlertMessage(part, "提交待审批成功!" + rns);

        }

        /// <summary>
        /// 提交All客户-料品
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CustItemAll_Click(object sender, EventArgs e)
        {
            UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy proxy = new UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy();
            proxy.EntityID = 0;
            proxy.EntityType = "AllCustItem";
            string rns = proxy.Do();
            ShowAlert.ShowAlertMessage(part, "提交待审批成功!" + rns);

        }

        /// <summary>
        /// 提交All客户
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCustAll_Click(object sender, EventArgs e)
        {
            UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy proxy = new UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy();
            proxy.EntityID = 0;
            proxy.EntityType = "AllCust";
            string rns = proxy.Do();
            ShowAlert.ShowAlertMessage(part, "提交待审批成功!" + rns);

        }
         

        /// <summary>
        /// 提交BPM审批按键
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSubmitOA_Click(object sender, EventArgs e)
        {

            part.DataCollect();
            part.IsDataBinding = true;
            part.IsConsuming = false;
            ItemUIModel.ItemMasterRecord headR1 = part.Model.ItemMaster.FocusedRecord;
            if (headR1 == null)
            {
                IUIModel model = part.Model;
                part.Model.ErrorMessage.SetErrorMessage(ref model, "请查询要审批的单据");
            }
            else
            {
                string err = "";
                try
                {
                    if (headR1.ID <= 0)
                    {
                        throw new Exception("请先保存单据!");
                    }

                    UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy proxy = new UFIDA.U9.Cust.HanYu.InterfaceLogBP.Proxy.SubmitDataBPProxy();
                    proxy.EntityID = headR1.ID;
                    proxy.EntityType = "ItemMaster";
                    proxy.Do();
                    ShowAlert.ShowAlertMessage(part, "提交待审批成功!");
                }
                catch (System.Exception ex)
                {
                    err = ex.Message;// + ",  出错位置: " + ex.StackTrace;
                }
                finally
                {
                    if (!err.Equals(""))
                    {
                        IUIModel model = part.Model;
                        part.Model.ErrorMessage.SetErrorMessage(ref model, err);
                    }
                }
            }
        }
    }
}
