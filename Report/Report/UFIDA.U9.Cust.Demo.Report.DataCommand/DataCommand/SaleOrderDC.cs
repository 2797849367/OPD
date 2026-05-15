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
using UFSoft.UBF.Report.Filter.FilterModel;
using UFSoft.UBF.Report.Filter;
namespace UFIDA.U9.Cust.Demo.Report.DataCommand
{
	public  partial class SaleOrderDC : AbsReportDataCommand
	{		
	
		   /// <summary>
           /// 构造函数
           /// </summary>
           public SaleOrderDC()
           {
               //生成代码时生成
               dataSourceList.Add(Ds);
               BuildDataSourceList();
           }
        
		  #region 用户选择列列表
		  
		   private void InitFieldList()
			{
            List<string> dataSourceFieldList = Ds.GetAllFieldList();
            foreach (string field in dataSourceFieldList)
            {
                this.AllSelectFieldList.Add(field);
            }

            //添加用户添加列表
            AddSelectedFieldList();

			}

		  
		  #endregion 
		  
	      #region 处理控制参数
	      
		  //控制参数声明		   
             
           /// <summary>
		   /// 分析控制参数
           /// </summary>
		  private void AnalyseParams()
		  {
		     AddCustomerControlParams();			
             			
                         
             //分析出查询参数
             foreach(IQueryParameter parameter in Parameters )
             {
                 if(!ControlParams.Contains(parameter))
                 {
                     this.QueryConditions.Add(parameter);
                 }               
             } 
		   }		  
		  #endregion	
		  
		  #region 业务处理部分
		   
		  /// <summary>
		  /// 返回结果Oql给前台
		  /// </summary>
		  protected override string GetOqlString()
		  { 		    		    
            //定义结果临时表,该表结构必须和最后的Oql栏目一致
            DefineResultTempTableSchema();
            // 返回 空集
            if (string.IsNullOrEmpty(ShowMode) || ShowMode == "0")
            {
                return GetResultOql(ResultTempTable,ShowMode);
            }
            //分析控制参数
            AnalyseParams();
            //初始化用户选择列表
			InitFieldList();
			//业务处理过程
            ProcessData();
            
            return GetResultOql(ResultTempTable,ShowMode);
		  }//end GetOqlString

		   #endregion 
 　
          #region DataCommonInfo 信息
          
		  /// <summary>
          /// 将控制参数转换成 条件项
          /// </summary>
		 private void AddControlToFilterDefines()
		 {
		 }
		 
        /// <summary>
        /// 获取所有报表参数
        /// </summary>
        /// <returns></returns>
        public override FilterDefines GetFilterDefines()
        {
            FilterDefines = base.GetFilterDefines();

            //添加手工添加的参数
            AddFilterDefines();
            //添加控制参数
            AddControlToFilterDefines();
            //设置ID
            UpdateFilterDefineID(FilterDefines);
            return FilterDefines;

        }


        /// <summary>
        /// 获取字段(栏目)信息
        /// </summary>
        /// <returns></returns>
        public override UFSoft.UBF.Report.Entity.FieldCollection GetFieldsInfo()
        {
            FieldCollection = base.GetFieldsInfo();
            //添加手工添加的栏目信息
            AddFieldsInfo();

            return FieldCollection;
        }

        /// <summary>
        /// 获取缺省模板列
        /// </summary>
        public override List<string> GetDefaultColumnsInfo()
        {
            DefaultColumnList = base.GetDefaultColumnsInfo();
            //添加手工添加的缺省列
            AddDefaultColumnsInfo();
            return DefaultColumnList;
        }

        #endregion

        
	 }// public class
}// namespac