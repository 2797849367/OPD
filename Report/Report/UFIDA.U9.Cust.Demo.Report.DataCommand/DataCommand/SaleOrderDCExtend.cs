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
using UFSoft.UBF.Report.Interface;
using UFSoft.UBF.Report;
using UFSoft.UBF.Business;
using UFSoft.UBF.View.Query;
using UFIDA.UBF.Report.App.Data;
using UFIDA.UBF.Report.App.Data.Util;
using UFIDA.UBF.Report.App.Data.Parse.Interface;
namespace UFIDA.U9.Cust.Demo.Report.DataCommand
{
    public partial class SaleOrderDC
    {
        #region 常量定义

        /// <summary>
        ///Example 添加其他的常量声明
        /// </summary>

        #endregion

        #region 私有变量定义

        private string Oql = "";
        private string Sql = "";

        #endregion

        #region 定义数据源

		private SaleOrderDS Ds = new SaleOrderDS();
		
        #endregion

        #region 临时表名定义部分

        private const string ResultTempTable = "ResultTempTable";

        #endregion
        
        #region 函数扩展部分
        
        /// <summary>
        /// 构建其它的数据源
        /// </summary>
        /// <returns></returns>
        protected override void BuildDataSourceList()
        {
           
            //手工添加其它数据源
        }
        
        /// <summary>
        /// 添加用户选择列集合
        /// </summary>
        private void AddSelectedFieldList()
        {
             // 地址.默认地址   Boolean
            //AllSelectFieldList.Add(MyDs.Address_IsDefault);
        }
        
         /// <summary>
        /// 添加报表参数
        /// </summary>
        private void AddFilterDefines()
        {
           
        }
        /// <summary>
        /// 添加控制参数
        /// </summary>
        private void AddCustomerControlParams()
        {

        }

        /// <summary>
        /// 添加结果字段信息
        /// </summary>
        public  void AddFieldsInfo()
        {

        }
        /// <summary>
        /// 添加缺省模板列
        /// </summary>
        public void AddDefaultColumnsInfo()
        {
			 //DefaultColumnList.Add("FieldName");
        }
        
        #endregion
        
        #region 业务逻辑处理部分 
        
        /// <summary>
        /// 报表业务处理过程,以下是默认代码，请根据具体业务逻辑修改
        /// </summary>
        private void ProcessData()
        {
			
			foreach (string field in this.AllSelectFieldList)
            {
                Ds.AddSelect(field);
            }
			if(base.QueryConditions.Count> 0) Ds.AddCondition( base.QueryConditions.ToString());
            if(base.Groups.Count >0) Ds.AddGroup(base.Groups.ToString());
			this.Oql = Ds.GetOqlString();
            //查看转换后Sql
            this.Sql = OqlToSqlUtil.GetSql(Oql);
            //将Oql执行的结果存入结果临时表中
            TempTableUtil.AppendNonQueryForTempTable(ResultTempTable, Oql, viewQuery);
        }
        
        #endregion
        
        #region  临时表定义部分
          /// <summary>
          /// 定义结果临时表的结构 ResultTempTable
          /// </summary>
          private void DefineResultTempTableSchema()
          {
         　	 Column[] cols = new Column[]
			 {
				 new Column("SaleOrderDoc_DocNo", "nvarchar(50)"),
                 new Column("Customer", "nvarchar(50)"),
                new Column("Qty", "decimal")
             };
			 viewQuery.DefineTempCollection(ResultTempTable, cols);								
          }
        
          #endregion 
    }
}