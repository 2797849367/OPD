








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
    public interface ICreatePerson
    {
		[OperationContract()]
		UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String firstName, System.String nationality, System.String certificateType, System.String personID, System.String occupationDate, System.String workingOrg, System.String businessOrg, System.String personCategory, System.String employeeCode, System.String entranceDate, System.String dept, System.String job, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String lastName, System.String position, System.String sex, System.String dimissionDate);
    }

    [Serializable]    
    public class CreatePersonProxy : ServiceProxyBase//, UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreatePerson
    {
	#region Fields	
				private System.String firstName ;
						private System.String nationality ;
						private System.String certificateType ;
						private System.String personID ;
						private System.String occupationDate ;
						private System.String workingOrg ;
						private System.String businessOrg ;
						private System.String personCategory ;
						private System.String employeeCode ;
						private System.String entranceDate ;
						private System.String dept ;
						private System.String job ;
						private System.String srcID ;
						private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo ;
						private System.String lastName ;
						private System.String position ;
						private System.String sex ;
						private System.String dimissionDate ;
			
	#endregion	
		
	#region Properties
	
				

		/// <summary>
		/// 名 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.名
		/// </summary>
		/// <value>System.String</value>
		public System.String FirstName
		{
			get	
			{	
				return this.firstName;
			}

			set	
			{	
				this.firstName = value;	
			}
		}		
						

		/// <summary>
		/// 国籍 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.国籍
		/// </summary>
		/// <value>System.String</value>
		public System.String Nationality
		{
			get	
			{	
				return this.nationality;
			}

			set	
			{	
				this.nationality = value;	
			}
		}		
						

		/// <summary>
		/// 证件类别 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.证件类别
		/// </summary>
		/// <value>System.String</value>
		public System.String CertificateType
		{
			get	
			{	
				return this.certificateType;
			}

			set	
			{	
				this.certificateType = value;	
			}
		}		
						

		/// <summary>
		/// 证件号码 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.证件号码
		/// </summary>
		/// <value>System.String</value>
		public System.String PersonID
		{
			get	
			{	
				return this.personID;
			}

			set	
			{	
				this.personID = value;	
			}
		}		
						

		/// <summary>
		/// 就业日期 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.就业日期
		/// </summary>
		/// <value>System.String</value>
		public System.String OccupationDate
		{
			get	
			{	
				return this.occupationDate;
			}

			set	
			{	
				this.occupationDate = value;	
			}
		}		
						

		/// <summary>
		/// 工作组织 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.工作组织
		/// </summary>
		/// <value>System.String</value>
		public System.String WorkingOrg
		{
			get	
			{	
				return this.workingOrg;
			}

			set	
			{	
				this.workingOrg = value;	
			}
		}		
						

		/// <summary>
		/// 现任业务组织 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.现任业务组织
		/// </summary>
		/// <value>System.String</value>
		public System.String BusinessOrg
		{
			get	
			{	
				return this.businessOrg;
			}

			set	
			{	
				this.businessOrg = value;	
			}
		}		
						

		/// <summary>
		/// 员工类别 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.员工类别
		/// </summary>
		/// <value>System.String</value>
		public System.String PersonCategory
		{
			get	
			{	
				return this.personCategory;
			}

			set	
			{	
				this.personCategory = value;	
			}
		}		
						

		/// <summary>
		/// 员工编号 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.员工编号
		/// </summary>
		/// <value>System.String</value>
		public System.String EmployeeCode
		{
			get	
			{	
				return this.employeeCode;
			}

			set	
			{	
				this.employeeCode = value;	
			}
		}		
						

		/// <summary>
		/// 入职日期 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.入职日期
		/// </summary>
		/// <value>System.String</value>
		public System.String EntranceDate
		{
			get	
			{	
				return this.entranceDate;
			}

			set	
			{	
				this.entranceDate = value;	
			}
		}		
						

		/// <summary>
		/// 现任部门 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.现任部门
		/// </summary>
		/// <value>System.String</value>
		public System.String Dept
		{
			get	
			{	
				return this.dept;
			}

			set	
			{	
				this.dept = value;	
			}
		}		
						

		/// <summary>
		/// 现任职务 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.现任职务
		/// </summary>
		/// <value>System.String</value>
		public System.String Job
		{
			get	
			{	
				return this.job;
			}

			set	
			{	
				this.job = value;	
			}
		}		
						

		/// <summary>
		/// SrcID (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.SrcID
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
		/// 实体扩展字段数据集合 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.实体扩展字段数据集合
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
		/// 姓 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.姓
		/// </summary>
		/// <value>System.String</value>
		public System.String LastName
		{
			get	
			{	
				return this.lastName;
			}

			set	
			{	
				this.lastName = value;	
			}
		}		
						

		/// <summary>
		/// 现任岗位 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.现任岗位
		/// </summary>
		/// <value>System.String</value>
		public System.String Position
		{
			get	
			{	
				return this.position;
			}

			set	
			{	
				this.position = value;	
			}
		}		
						

		/// <summary>
		/// 性别 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.性别
		/// </summary>
		/// <value>System.String</value>
		public System.String Sex
		{
			get	
			{	
				return this.sex;
			}

			set	
			{	
				this.sex = value;	
			}
		}		
						

		/// <summary>
		/// 离职日期 (该属性可为空,且无默认值)
		/// 增加人员基本信息服务.Misc.离职日期
		/// </summary>
		/// <value>System.String</value>
		public System.String DimissionDate
		{
			get	
			{	
				return this.dimissionDate;
			}

			set	
			{	
				this.dimissionDate = value;	
			}
		}		
			
	#endregion	


	#region Constructors
        public CreatePersonProxy()
        {
        }
        #endregion
        
        #region 跨site调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(string targetSite)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeBySite<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreatePerson>(targetSite);
			return GetRealResult(result);
        }
        #endregion end跨site调用

		#region 跨组织调用
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(long targetOrgId)
        {
  			InitKeyList() ;
			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeByOrg<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreatePerson>(targetOrgId);
			return GetRealResult(result);
        }
		#endregion end跨组织调用

		#region Public Method
		
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
        {
  			InitKeyList() ;
 			UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)InvokeAgent<UFIDA.U9.Cust.HanYu.InterfaceSV.Proxy.ICreatePerson>();
			return GetRealResult(result);
        }
        
		protected override object InvokeImplement<T>(T oChannel)
        {
			IContext context = ContextManager.Context;			

            ICreatePerson channel = oChannel as ICreatePerson;
            if (channel != null)
            {
			UFSoft.UBF.Service.ISVContext isvContext =  GetISVContext(context);
			return channel.Do(isvContext , firstName, nationality, certificateType, personID, occupationDate, workingOrg, businessOrg, personCategory, employeeCode, entranceDate, dept, job, srcID, descFlexFieldInfo, lastName, position, sex, dimissionDate);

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

