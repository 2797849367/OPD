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
using UFSoft.UBF.Report.Filter.FilterModel;
using UFSoft.UBF.Report.Entity;
using UFSoft.UBF.Report;


namespace UFIDA.U9.Cust.Demo.Report.DataCommand
{
public partial class SaleOrderDS : UFIDA.UBF.Report.App.Data.DataSource
{

		#region 定义别名映射
		
		// 别名和实体字段映射    
        private static IDictionary<String, String> map = new Dictionary<String, String>();
        // 实体别名和实体全称映射
        private static IDictionary<String, String> aliasMap = new Dictionary<String, String>();
        
       
        #endregion 
        
        #region 实体字段别名定义
             
            #region 实体属性对应的别名定义
            
		       #region SaleOrderDoc		       
		       ///<summary>		       
		       /// 促销订单.单号   String		       
		       ///</summary>		       
		       public readonly static string SaleOrderDoc_DocNo="SaleOrderDoc_DocNo";		       
		       #endregion SaleOrderDoc		       
		         		       
                     
            #endregion 

       #endregion 
       
        #region 主驱动实体全称定义
        
        static string _origin = "UFIDA::U9::Cust::Demo::SaleOrderDocBE::SaleOrderDoc";    
        
        #endregion 

        #region 静态构造函数
        
        static SaleOrderDS()
        {
     	 	 AddaliasMap();
             AddFieldMap();
             #region 初始化实体Map定义
             		
		       aliasMap.Add("SaleOrderDoc" , "UFIDA::U9::Cust::Demo::SaleOrderDocBE::SaleOrderDoc");
                        
             #endregion 
             
             #region 初始化列栏目名称	
             
		       #region SaleOrderDoc
		       // 促销订单.单号   String
		       map.Add(SaleOrderDoc_DocNo , "SaleOrderDoc.DocNo");
		       #endregion SaleOrderDoc
		         
            
            #endregion 
        }   
    
      #endregion
            
 	    #region 实例构造函数
 	   
        public SaleOrderDS()
			: base()
		{
			this.AddDefaultSelect();
		}
		
		#endregion
		
		#region 其他函数
		
        /// <summary>
        /// 添加公共列
        /// </summary>
        protected virtual void AddDefaultSelect()
        {
            
        }
        
		/// <summary>
        /// 添加公共查询条件 
        /// </summary>
        public void AddDefaultCondition()
        {
            
        }
        /// <summary>
        /// 获取列栏目名称映射字典
        /// </summary>
        /// <returns>参数映射字典</returns>
        public override IDictionary<string, string> GetFieldMap()
        {
            return map;
        }

        /// <summary>
        /// //获得该DataSource的主实体名称
        /// </summary>
        /// <returns></returns>
        public override string GetOrigin()
        {
            return _origin;
        }
        /// <summary>
        /// 获取实体Map
        /// </summary>
        /// <returns></returns>
        public override IDictionary<string, string> GetAliasMap()
        {
            return aliasMap;
        }
        #endregion 
        
        #region 为报表设计器提供的方法
        
         /// <summary>
        /// 获取和改实体相关的报表参数定义.
        /// </summary>
        /// <returns></returns>
        public override void InitFilterDefines()
        {
			//添加用户指定报表参数
			 this.AddFilterDefines();
		}
		/// <summary>
        /// 初始化栏目信息
        /// </summary>
		public override void InitFieldsInfo()
        {
			
			 //fieldItem.ReferenceCommand = "{ReferenceEntityAttribute:}";
			  //fieldItem.ReferenceCommand = "{ReferenceEntityAttribute:,}";
			  UFSoft.UBF.Report.Entity.FieldItem fieldItem=null;
              //AddFieldsInfo();                       
              //"SaleOrderDoc_DocNo"
			  fieldItem = new UFSoft.UBF.Report.Entity.FieldItem();
			  fieldItem.DataType = "System.String";
			  fieldItem.DefaultLabel = "促销订单_单号";
			  fieldItem.Enabled = true;
			  fieldItem.FieldName = "SaleOrderDoc_DocNo";
			  fieldItem.Name ="SaleOrderDoc_DocNo";
			  fieldItem.ParentFieldFullName ="SaleOrderDoc";
			  fieldItem.OrderEnable = false;
			  fieldItem.ReferenceCommand = "{ReferenceEntityAttribute:75e0754a-969e-4aed-a5d1-51e58a57868d,d3edefd2-2a24-46d6-8778-ff4a4e5f4537}";
			  fieldItem.Statue = EnumModifyType.AddNew;
			   	
			  fieldItem.SelectEnable=true;
			   			   			  	
			  fieldItem.ResultColumnFlag="1";
			  			  this.Fields.Add(fieldItem);			
           
           //添加用户添加的栏目信息
            this.AddFieldsInfo();
     
        }
        
        /// <summary>
        /// 初始化缺省列信息
        /// </summary>
        public override void InitDefaultColumnsInfo()
        {
            //添加用户指定缺省模板列
            this.AddDefaultColumnsInfo();
        }
        
        
        #endregion
	}// public class
}// namespace