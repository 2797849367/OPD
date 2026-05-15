///////////////////////////////////////////////////////////////////////////////////
// 软件版权：用友软件股份有限公司
// 系统名称：UFIDA.U9.ReportCommand
// 模块名称：
// 功能说明：
// 相关文档：
// 创建日期：
// 作    者：
// 修改日期：
////////////////////////////////////////////////////////////////////////////////////
using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using UFSoft.UBF.Report.Interface;
using UFIDA.UBF.Report.App.Data;
using UFIDA.UBF.Report.App.Data.Parse.Interface;
using UFSoft.UBF.View.Query;
using UFSoft.UBF.Business;
using UFSoft.UBF.Report.Filter.FilterModel;

namespace UFIDA.U9.Cust.Demo.Report.DataCommand
{
	public partial class SaleOrderDS
	{

		#region 实体字段别名定义

		#endregion

		#region 初始化实体Map定义

		private static void AddaliasMap()
		{

		}

		#endregion

		#region 初始化列栏目名称

		private static void AddFieldMap()
		{

		}
		
		#endregion

		
		#region 添加用户指定报表参数
        /// <summary>
        /// 添加用户指定报表参数
        /// </summary>
        public override void AddFilterDefines()
        {
            //FilterDefine filter = new FilterDefine();
            //this.Parameters.Add(filter);
        }

        #endregion 添加用户指定报表参数

        #region 添加用户指定结果字段信息
        /// <summary>
        /// 添加用户指定结果字段信息
        /// </summary>
        public override void AddFieldsInfo()
        {
            //this.Fields.Add(xx);
        }

        #endregion 添加用户指定结果字段信息

        #region 添加用户指定缺省模板列

        /// <summary>
        /// 添加用户指定缺省模板列
        /// </summary>
        public override void AddDefaultColumnsInfo()
        {
            //DefaultColumnList.Add("FieldName");
        }

        #endregion 添加用户指定缺省模板列
        
        
        #region  临时表定义部分
        /// <summary>
        /// 定义结果临时表的结构 ResultTempTable
        /// </summary>
        public void DefineResultTempTableSchema(EntityViewQuery viewQuery)
        {
     　	   Column[] cols = new Column[]
		   {
			   new Column("SaleOrderDoc_DocNo", "nvarchar(50)"),
		   };
		   viewQuery.DefineTempCollection("SaleOrderDSTempTable", cols);								
        }
    
        #endregion 
        

	}
}
