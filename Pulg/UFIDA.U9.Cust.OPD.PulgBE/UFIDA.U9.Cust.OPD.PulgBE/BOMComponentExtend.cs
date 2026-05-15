using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UFIDA.U9.CBO.MFG.BOM;
using UFIDA.U9.CBO.SCM.Item;
using UFSoft.UBF.Business;
using UFSoft.UBF.Eventing;
using UFSoft.UBF.PL;

namespace UFIDA.U9.Cust.OPD.PlugBE
{
    /// <summary>
    /// BOM子项默认值
    /// </summary>
    public class BOMComponentSetDefaltValueExtend : UFSoft.UBF.Eventing.IEventSubscriber
    {
        //配置XX.sub.xml文件放置到portal/bin下，dll文件放置到portal/ApplicationServer/Libs下
        public void Notify(params object[] args)
        {
            if (args != null && args.Length != 0 && args[0] is EntityEvent)
            {
                BusinessEntity.EntityKey key = ((EntityEvent)args[0]).EntityKey;
                UFIDA.U9.CBO.MFG.BOM.BOMComponent head = key.GetEntity() as UFIDA.U9.CBO.MFG.BOM.BOMComponent;
                if (head == null)
                    return;
                string EventName = ((EntityEvent)(args[0])).Name; 
                if (head.SysState == UFSoft.UBF.PL.Engine.ObjectState.Inserted)
                {
                    //UPDATE A SET A.MaterialType = 0,A.IsOverIssue = 1 FROM CBO_BOMComponent A INNER JOIN INSERTED AS I ON A.ID = I.ID  where A.IsOverIssue = 0
                    if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg1))
                    {
                        if(head.BOMMaster.ItemMaster.MainItemCategory.Code.StartsWith("20"))
                        {

                        }
                        else
                        {

                        }
                    }

                    #region 新增默认值 
                    head.IssueStyle = CBO.MFG.Enums.IssueStyleEnum.GetFromValue(Tools.uInt(head.ItemMaster.DescFlexField.PrivateDescSeg1)); 
                    if(Tools.uInt(head.ItemMaster.DescFlexField.PrivateDescSeg1) ==0)
                    {
                        head.SetChkAtComplete = true;
                        head.IsWholeSetIssue = true;
                    }else
                    {
                        head.SetChkAtComplete = false;
                        head.IsWholeSetIssue = false;
                    }

                    if (string.IsNullOrWhiteSpace(head.DescFlexField.PrivateDescSeg1))
                    {
                        head.DescFlexField.PrivateDescSeg1 = head.Remark;
                    }
                    else
                    {
                        head.Remark = head.DescFlexField.PrivateDescSeg1;
                    }

                    if (!head.IsOverIssue)
                    {
                        head.MaterialType = IsSueOverTypeEnum.Rate;
                        head.IsOverIssue = true;
                    }
                    #endregion 新增默认值
                }
            }
        }
    }


}
