








namespace UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.IO;
	using System.ServiceModel;
	using System.Runtime.Serialization;
	using UFSoft.UBF;
	using UFSoft.UBF.Exceptions;
	using UFSoft.UBF.Util.Context;
	using UFSoft.UBF.Service;
	using UFSoft.UBF.Service.Base ;

    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateProject
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String code, System.String name, System.String projextMaster, System.String department, System.String customer, System.String projectType, System.String startDate, System.String endDate, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String currency, System.String description, System.String status, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String costORG, System.String isAccepted, System.String acceptDate, System.String accepter);
    }

    [Serializable]    
    public class CreateProjectProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateProject
    {
	#region Fields	
				private System.String code ;
						private System.String name ;
						private System.String projextMaster ;
						private System.String department ;
						private System.String customer ;
						private System.String projectType ;
						private System.String startDate ;
						private System.String endDate ;
						private System.String isEffective ;
						private System.String effectiveDate ;
						private System.String disableDate ;
						private System.String currency ;
						private System.String description ;
						private System.String status ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private System.String costORG ;
						private System.String isAccepted ;
						private System.String acceptDate ;
						private System.String accepter ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 项目编号 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.项目编号
		/// </summary>
		/// <value>System.String</value>
		public System.String Code
		{
			get	
			{	
				return this.code;
			}

			set	
			{	
				this.code = value;	
			}
		}		
						

		/// <summary>
		/// 项目名称 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.项目名称
		/// </summary>
		/// <value>System.String</value>
		public System.String Name
		{
			get	
			{	
				return this.name;
			}

			set	
			{	
				this.name = value;	
			}
		}		
						

		/// <summary>
		/// 项目经理编号 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.项目经理编号
		/// </summary>
		/// <value>System.String</value>
		public System.String ProjextMaster
		{
			get	
			{	
				return this.projextMaster;
			}

			set	
			{	
				this.projextMaster = value;	
			}
		}		
						

		/// <summary>
		/// 负责部门编号 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.负责部门编号
		/// </summary>
		/// <value>System.String</value>
		public System.String Department
		{
			get	
			{	
				return this.department;
			}

			set	
			{	
				this.department = value;	
			}
		}		
						

		/// <summary>
		/// 客户编号 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.客户编号
		/// </summary>
		/// <value>System.String</value>
		public System.String Customer
		{
			get	
			{	
				return this.customer;
			}

			set	
			{	
				this.customer = value;	
			}
		}		
						

		/// <summary>
		/// 项目分类 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.项目分类
		/// </summary>
		/// <value>System.String</value>
		public System.String ProjectType
		{
			get	
			{	
				return this.projectType;
			}

			set	
			{	
				this.projectType = value;	
			}
		}		
						

		/// <summary>
		/// 计划开始日期 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.计划开始日期
		/// </summary>
		/// <value>System.String</value>
		public System.String StartDate
		{
			get	
			{	
				return this.startDate;
			}

			set	
			{	
				this.startDate = value;	
			}
		}		
						

		/// <summary>
		/// 计划结束日期 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.计划结束日期
		/// </summary>
		/// <value>System.String</value>
		public System.String EndDate
		{
			get	
			{	
				return this.endDate;
			}

			set	
			{	
				this.endDate = value;	
			}
		}		
						

		/// <summary>
		/// 生效 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.生效
		/// </summary>
		/// <value>System.String</value>
		public System.String IsEffective
		{
			get	
			{	
				return this.isEffective;
			}

			set	
			{	
				this.isEffective = value;	
			}
		}		
						

		/// <summary>
		/// 生效日期 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.生效日期
		/// </summary>
		/// <value>System.String</value>
		public System.String EffectiveDate
		{
			get	
			{	
				return this.effectiveDate;
			}

			set	
			{	
				this.effectiveDate = value;	
			}
		}		
						

		/// <summary>
		/// 失效日期 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.失效日期
		/// </summary>
		/// <value>System.String</value>
		public System.String DisableDate
		{
			get	
			{	
				return this.disableDate;
			}

			set	
			{	
				this.disableDate = value;	
			}
		}		
						

		/// <summary>
		/// 币种 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.币种
		/// </summary>
		/// <value>System.String</value>
		public System.String Currency
		{
			get	
			{	
				return this.currency;
			}

			set	
			{	
				this.currency = value;	
			}
		}		
						

		/// <summary>
		/// 描述 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.描述
		/// </summary>
		/// <value>System.String</value>
		public System.String Description
		{
			get	
			{	
				return this.description;
			}

			set	
			{	
				this.description = value;	
			}
		}		
						

		/// <summary>
		/// 状态 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.状态
		/// </summary>
		/// <value>System.String</value>
		public System.String Status
		{
			get	
			{	
				return this.status;
			}

			set	
			{	
				this.status = value;	
			}
		}		
						

		/// <summary>
		/// SrcID (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.SrcID
		/// </summary>
		/// <value>System.String</value>
		public System.String SrcID
		{
			get	
			{	
				return this.srcID;
			}

			set	
			{	
				this.srcID = value;	
			}
		}		
						

		/// <summary>
		/// 实体扩展字段集合 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.实体扩展字段集合
		/// </summary>
		/// <value>UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTO</value>
		public UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData DescFlexFieldInfo
		{
			get	
			{	
				return this.descFlexFieldInfo;
			}

			set	
			{	
				this.descFlexFieldInfo = value;	
			}
		}		
						

		/// <summary>
		/// 成本组织 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.成本组织
		/// </summary>
		/// <value>System.String</value>
		public System.String CostORG
		{
			get	
			{	
				return this.costORG;
			}

			set	
			{	
				this.costORG = value;	
			}
		}		
						

		/// <summary>
		/// 验收 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.验收
		/// </summary>
		/// <value>System.String</value>
		public System.String IsAccepted
		{
			get	
			{	
				return this.isAccepted;
			}

			set	
			{	
				this.isAccepted = value;	
			}
		}		
						

		/// <summary>
		/// 验收日期 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.验收日期
		/// </summary>
		/// <value>System.String</value>
		public System.String AcceptDate
		{
			get	
			{	
				return this.acceptDate;
			}

			set	
			{	
				this.acceptDate = value;	
			}
		}		
						

		/// <summary>
		/// 验收人 (该属性可为空,且无默认值)
		/// 创建项目档案服务.Misc.验收人
		/// </summary>
		/// <value>System.String</value>
		public System.String Accepter
		{
			get	
			{	
				return this.accepter;
			}

			set	
			{	
				this.accepter = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public CreateProjectProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateProject>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateProject>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreateProject>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreateProject channel = oChannel as ICreateProject;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , code, name, projextMaster, department, customer, projectType, startDate, endDate, isEffective, effectiveDate, disableDate, currency, description, status, srcID, descFlexFieldInfo, costORG, isAccepted, acceptDate, accepter);

	    }
            return  null;
        }
		#endregion
		
		//处理由于序列化导致的返回值接口变化，而进行返回值的实际类型转换处理．
		private UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData GetRealResult(UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result)
		{

				return result ;
		}
		#region  Init KeyList 
		//初始化SKey集合--由于接口不一样.BP.SV都要处理
		private void InitKeyList()
		{
			System.Collections.Hashtable dict = new System.Collections.Hashtable() ;
																																																																																	{
				if (DescFlexFieldInfo != null)
				{
					DescFlexFieldInfo.DoSerializeKeyList(dict);
				}
			}
																						
		}
		#endregion 

    }
}

