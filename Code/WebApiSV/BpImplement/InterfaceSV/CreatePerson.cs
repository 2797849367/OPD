





namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Reflection;
	using UFSoft.UBF.AopFrame; 	

	/// <summary>
	/// 增加人员基本信息服务 business operation
	/// 
	/// </summary>
	[Serializable]	
	public partial class CreatePerson
	{
	    #region Fields
		private System.String firstName;
		private System.String nationality;
		private System.String certificateType;
		private System.String personID;
		private System.String occupationDate;
		private System.String workingOrg;
		private System.String businessOrg;
		private System.String personCategory;
		private System.String employeeCode;
		private System.String entranceDate;
		private System.String dept;
		private System.String job;
		private System.String srcID;
		private UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo;
		private System.String lastName;
		private System.String position;
		private System.String sex;
		private System.String dimissionDate;
		
	    #endregion
		
	    #region constructor
		/// <summary>
		/// Constructor
		/// </summary>
		public CreatePerson()
		{}
		
	    #endregion

	    #region member		
		/// <summary>
		/// 名	
		/// 增加人员基本信息服务.Misc.名
		/// </summary>
		/// <value></value>
		public System.String FirstName
		{
			get
			{
				return this.firstName;
			}
			set
			{
				firstName = value;
			}
		}
		/// <summary>
		/// 国籍	
		/// 增加人员基本信息服务.Misc.国籍
		/// </summary>
		/// <value></value>
		public System.String Nationality
		{
			get
			{
				return this.nationality;
			}
			set
			{
				nationality = value;
			}
		}
		/// <summary>
		/// 证件类别	
		/// 增加人员基本信息服务.Misc.证件类别
		/// </summary>
		/// <value></value>
		public System.String CertificateType
		{
			get
			{
				return this.certificateType;
			}
			set
			{
				certificateType = value;
			}
		}
		/// <summary>
		/// 证件号码	
		/// 增加人员基本信息服务.Misc.证件号码
		/// </summary>
		/// <value></value>
		public System.String PersonID
		{
			get
			{
				return this.personID;
			}
			set
			{
				personID = value;
			}
		}
		/// <summary>
		/// 就业日期	
		/// 增加人员基本信息服务.Misc.就业日期
		/// </summary>
		/// <value></value>
		public System.String OccupationDate
		{
			get
			{
				return this.occupationDate;
			}
			set
			{
				occupationDate = value;
			}
		}
		/// <summary>
		/// 工作组织	
		/// 增加人员基本信息服务.Misc.工作组织
		/// </summary>
		/// <value></value>
		public System.String WorkingOrg
		{
			get
			{
				return this.workingOrg;
			}
			set
			{
				workingOrg = value;
			}
		}
		/// <summary>
		/// 现任业务组织	
		/// 增加人员基本信息服务.Misc.现任业务组织
		/// </summary>
		/// <value></value>
		public System.String BusinessOrg
		{
			get
			{
				return this.businessOrg;
			}
			set
			{
				businessOrg = value;
			}
		}
		/// <summary>
		/// 员工类别	
		/// 增加人员基本信息服务.Misc.员工类别
		/// </summary>
		/// <value></value>
		public System.String PersonCategory
		{
			get
			{
				return this.personCategory;
			}
			set
			{
				personCategory = value;
			}
		}
		/// <summary>
		/// 员工编号	
		/// 增加人员基本信息服务.Misc.员工编号
		/// </summary>
		/// <value></value>
		public System.String EmployeeCode
		{
			get
			{
				return this.employeeCode;
			}
			set
			{
				employeeCode = value;
			}
		}
		/// <summary>
		/// 入职日期	
		/// 增加人员基本信息服务.Misc.入职日期
		/// </summary>
		/// <value></value>
		public System.String EntranceDate
		{
			get
			{
				return this.entranceDate;
			}
			set
			{
				entranceDate = value;
			}
		}
		/// <summary>
		/// 现任部门	
		/// 增加人员基本信息服务.Misc.现任部门
		/// </summary>
		/// <value></value>
		public System.String Dept
		{
			get
			{
				return this.dept;
			}
			set
			{
				dept = value;
			}
		}
		/// <summary>
		/// 现任职务	
		/// 增加人员基本信息服务.Misc.现任职务
		/// </summary>
		/// <value></value>
		public System.String Job
		{
			get
			{
				return this.job;
			}
			set
			{
				job = value;
			}
		}
		/// <summary>
		/// SrcID	
		/// 增加人员基本信息服务.Misc.SrcID
		/// </summary>
		/// <value></value>
		public System.String SrcID
		{
			get
			{
				return this.srcID;
			}
			set
			{
				srcID = value;
			}
		}
		/// <summary>
		/// 实体扩展字段数据集合	
		/// 增加人员基本信息服务.Misc.实体扩展字段数据集合
		/// </summary>
		/// <value></value>
		public UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData DescFlexFieldInfo
		{
			get
			{
				return this.descFlexFieldInfo;
			}
			set
			{
				descFlexFieldInfo = value;
			}
		}
		/// <summary>
		/// 姓	
		/// 增加人员基本信息服务.Misc.姓
		/// </summary>
		/// <value></value>
		public System.String LastName
		{
			get
			{
				return this.lastName;
			}
			set
			{
				lastName = value;
			}
		}
		/// <summary>
		/// 现任岗位	
		/// 增加人员基本信息服务.Misc.现任岗位
		/// </summary>
		/// <value></value>
		public System.String Position
		{
			get
			{
				return this.position;
			}
			set
			{
				position = value;
			}
		}
		/// <summary>
		/// 性别	
		/// 增加人员基本信息服务.Misc.性别
		/// </summary>
		/// <value></value>
		public System.String Sex
		{
			get
			{
				return this.sex;
			}
			set
			{
				sex = value;
			}
		}
		/// <summary>
		/// 离职日期	
		/// 增加人员基本信息服务.Misc.离职日期
		/// </summary>
		/// <value></value>
		public System.String DimissionDate
		{
			get
			{
				return this.dimissionDate;
			}
			set
			{
				dimissionDate = value;
			}
		}
	    #endregion
		
	    #region do method 
		[Transaction(UFSoft.UBF.Transactions.TransactionOption.Supported)]
		[Logger]
		[Authorize]
		public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do()
		{	
		    BaseStrategy selector = Select();	
				UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result =  (UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData)selector.Execute(this);	
		    
			return result ; 
		}			
	    #endregion 					
	} 		
}
