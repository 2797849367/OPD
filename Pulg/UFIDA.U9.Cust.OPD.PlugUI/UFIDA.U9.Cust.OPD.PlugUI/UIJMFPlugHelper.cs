using System;
using System.Collections.Generic;
using System.Text;
using UFSoft.UBF.UI.ControlModel;
using System.Web.UI.WebControls;
using UFSoft.UBF.UI.IView;
using System.Web.UI;
using UFSoft.UBF.UI.JMF.Controls;
using System.ComponentModel;

namespace UFIDA.U9.Cust.OPD.PlugUI
{
    class UIJMFPlugHelper
    {
        /// <summary>
        /// 设置控件在卡片容器中的布局
        /// </summary>
        /// <param name="container">卡片容器</param>
        /// <param name="ctrl">增加的控件</param>
        /// <param name="x">布局横坐标</param>
        /// <param name="y">布局纵坐标</param>
        public static void Layout(UFSoft.UBF.UI.JMF.Controls.UFCard container, UFSoft.UBF.UI.JMF.Controls.UFButton ctrl, uint x, uint y)
        {

            Layout(container, ctrl, x, y, 1, 1, Unit.Pixel(0), Unit.Pixel(0), true);
        }

        /// <summary>
        /// 设置控件在卡片容器中的布局
        /// </summary>
        /// <param name="container">卡片容器</param>
        /// <param name="ctrl">增加的控件</param>
        /// <param name="x">布局横坐标</param>
        /// <param name="y">布局纵坐标</param>
        /// <param name="width">控件宽</param>
        /// <param name="height">控件高</param>
        public static void Layout(UFSoft.UBF.UI.JMF.Controls.UFCard container, UFSoft.UBF.UI.JMF.Controls.UFButton ctrl, uint x, uint y, int width, int height)
        {
            Layout(container, ctrl, x, y, 1, 1, Unit.Pixel(width), Unit.Pixel(height), false);
        }

        /// <summary>
        /// 设置控件在卡片容器中的布局
        /// </summary>
        /// <param name="container">卡片容器</param>
        /// <param name="ctrl">增加的控件</param>
        /// <param name="x">布局横坐标</param>
        /// <param name="y">布局纵坐标</param>
        /// <param name="xspan">单元格横向跨度</param>
        /// <param name="yspan">单元格纵向跨度</param>
        /// <param name="width">控件宽</param>
        /// <param name="height">控件高</param>
        /// <param name="isAutoSize">是否自适应大小</param>
        public static void Layout(UFSoft.UBF.UI.JMF.Controls.UFCard container, UFSoft.UBF.UI.JMF.Controls.UFButton ctrl, uint x, uint y, int xspan, int yspan,
            Unit width, Unit height, bool isAutoSize)
        {
            UFSoft.UBF.UI.JMF.Controls.GridLayout gl = container.Layout as UFSoft.UBF.UI.JMF.Controls.GridLayout;
            if (gl == null) return;
            UFSoft.UBF.UI.JMF.Controls.GridLayoutInfo glInfo = new UFSoft.UBF.UI.JMF.Controls.GridLayoutInfo((uint)x, (uint)y, (uint)xspan, (uint)yspan, width, height);
            glInfo.AutoSize = isAutoSize;
            gl.Controls.Add((Control)ctrl, glInfo);

        }

        /// <summary>
        /// 在父容器中查找控件
        /// </summary>
        /// <param name="part"></param>
        /// <param name="parentControl">父容器</param>
        /// <param name="control">控件</param>
        /// <returns>找到的控件</returns>
        //public static UFSoft.UBF.UI.JMF.Controls.Association.AsscDefineLib.AsscXMLAttrValue.UFControl FindControl(IPart part, string parentControl, string control)
        //{ 
        //    Container container = (Container)part.GetUIFieldBindingControl(part.TopLevelContainer, parentControl);
        //    if (container == null)
        //        return null;

        //    foreach (UFSoft.UBF.UI.JMF.Controls.Association.AsscDefineLib.AsscXMLAttrValue.UFControl ctrl in container.Components)
        //    {
        //        if (ctrl != null)
        //        {
        //            return ctrl;
        //        }
        //        else if (ctrl is UFDropDownButton)
        //        {
        //            UFDropDownButton ddBtn = ctrl as UFDropDownButton;

        //            if (ddBtn != null && ddBtn.MenuItems != null)
        //            {
        //                //int i = 0;
        //                //IUFMenu curMenu = ddBtn.MenuItems[i];
        //                //while (curMenu != null)
        //                //{
        //                //    if (curMenu.ID != null && curMenu.ID.Equals(control, StringComparison.OrdinalIgnoreCase))
        //                //    {
        //                //        return curMenu;
        //                //    }
        //                //    i++;
        //                //    curMenu = ddBtn.MenuItems[i];
        //                //}

        //                if (ddBtn.MenuItems is UFWebMenuCollectionAdapter)
        //                {
        //                    UFWebMenuCollectionAdapter menuBtns = ddBtn.MenuItems as UFWebMenuCollectionAdapter;

        //                    if (menuBtns != null && menuBtns.Count > 0)
        //                    {
        //                        for (int i = 0; i <= menuBtns.Count - 1; i++)
        //                        {
        //                            UFMenu menu = ddBtn.MenuItems[i];

        //                            if (menu.ID != null && menu.ID.Equals(control, StringComparison.OrdinalIgnoreCase))
        //                            {
        //                                return menu;
        //                            }

        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    return null;
        //}
    }
}
