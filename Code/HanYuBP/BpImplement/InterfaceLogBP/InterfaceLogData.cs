


using System;
using System.Collections.Generic;
using System.Collections;
using System.Runtime.Serialization;

namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP
{
	/// <summary>
	/// 接口日志数据 DTO :自定义的数据传输类型 
	/// 
	/// </summary>
	public  partial class InterfaceLogData  : UFSoft.UBF.Business.DTOBase
	{
		#region Constructor
		
		/// <summary>
		/// Constructor
		/// </summary>
		public InterfaceLogData(){
			initData();
		}
		private void initData()
		{
		
		
		
		
					InterfaceType =UFIDA.U9.Cust.HanYu.InterfaceLogBE.InterfaceTypeEnum.GetFromValue(0); 
		
		
		
		
		
		
		
		
		
		
					DealCount = 0; 
		
		
					ID = 0; 

		}

		#endregion
		
		#region Properties
			/// <summary>
		/// 企业编号 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.企业编号
		/// </summary>
		/// <value>System.String</value>
		public System.String EntCode
		{
			get	
			{	
				return (System.String)base.GetValue("EntCode",typeof(System.String));
			}

			 set	
			{
				base.SetValue("EntCode",value);
			}
		}
				/// <summary>
		/// 系统语言 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.系统语言
		/// </summary>
		/// <value>System.String</value>
		public System.String CultureName
		{
			get	
			{	
				return (System.String)base.GetValue("CultureName",typeof(System.String));
			}

			 set	
			{
				base.SetValue("CultureName",value);
			}
		}
				/// <summary>
		/// 组织编号 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.组织编号
		/// </summary>
		/// <value>System.String</value>
		public System.String OrgCode
		{
			get	
			{	
				return (System.String)base.GetValue("OrgCode",typeof(System.String));
			}

			 set	
			{
				base.SetValue("OrgCode",value);
			}
		}
				/// <summary>
		/// U9用户编号 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.U9用户编号
		/// </summary>
		/// <value>System.String</value>
		public System.String UserCode
		{
			get	
			{	
				return (System.String)base.GetValue("UserCode",typeof(System.String));
			}

			 set	
			{
				base.SetValue("UserCode",value);
			}
		}
				/// <summary>
		/// 接口操作类型 (该属性可为空,但有默认值)
		/// 接口日志数据.Misc.接口操作类型
		/// </summary>
		/// <value>UFIDA.U9.Cust.HanYu.InterfaceLogBE.InterfaceTypeEnum</value>
		public UFIDA.U9.Cust.HanYu.InterfaceLogBE.InterfaceTypeEnum InterfaceType
		{
			get	
			{	
				return (UFIDA.U9.Cust.HanYu.InterfaceLogBE.InterfaceTypeEnum)base.GetValue("InterfaceType",typeof(UFIDA.U9.Cust.HanYu.InterfaceLogBE.InterfaceTypeEnum));
			}

			 set	
			{
				base.SetValue("InterfaceType",value);
			}
		}
				/// <summary>
		/// 来源系统 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.来源系统
		/// </summary>
		/// <value>System.String</value>
		public System.String SourceSystem
		{
			get	
			{	
				return (System.String)base.GetValue("SourceSystem",typeof(System.String));
			}

			 set	
			{
				base.SetValue("SourceSystem",value);
			}
		}
				/// <summary>
		/// 目标系统 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.目标系统
		/// </summary>
		/// <value>System.String</value>
		public System.String TargetSystem
		{
			get	
			{	
				return (System.String)base.GetValue("TargetSystem",typeof(System.String));
			}

			 set	
			{
				base.SetValue("TargetSystem",value);
			}
		}
				/// <summary>
		/// 队列名称 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.队列名称
		/// </summary>
		/// <value>System.String</value>
		public System.String QueueName
		{
			get	
			{	
				return (System.String)base.GetValue("QueueName",typeof(System.String));
			}

			 set	
			{
				base.SetValue("QueueName",value);
			}
		}
				/// <summary>
		/// 接口编码 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.接口编码
		/// </summary>
		/// <value>System.String</value>
		public System.String InterfaceCode
		{
			get	
			{	
				return (System.String)base.GetValue("InterfaceCode",typeof(System.String));
			}

			 set	
			{
				base.SetValue("InterfaceCode",value);
			}
		}
				/// <summary>
		/// 接口名称 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.接口名称
		/// </summary>
		/// <value>System.String</value>
		public System.String InterfaceName
		{
			get	
			{	
				return (System.String)base.GetValue("InterfaceName",typeof(System.String));
			}

			 set	
			{
				base.SetValue("InterfaceName",value);
			}
		}
				/// <summary>
		/// 接口URL (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.接口URL
		/// </summary>
		/// <value>System.String</value>
		public System.String InterfaceUrl
		{
			get	
			{	
				return (System.String)base.GetValue("InterfaceUrl",typeof(System.String));
			}

			 set	
			{
				base.SetValue("InterfaceUrl",value);
			}
		}
				/// <summary>
		/// 接口描述 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.接口描述
		/// </summary>
		/// <value>System.String</value>
		public System.String InterfaceDesc
		{
			get	
			{	
				return (System.String)base.GetValue("InterfaceDesc",typeof(System.String));
			}

			 set	
			{
				base.SetValue("InterfaceDesc",value);
			}
		}
				/// <summary>
		/// 接口JSON数据串 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.接口JSON数据串
		/// </summary>
		/// <value>System.String</value>
		public System.String DataJson
		{
			get	
			{	
				return (System.String)base.GetValue("DataJson",typeof(System.String));
			}

			 set	
			{
				base.SetValue("DataJson",value);
			}
		}
				/// <summary>
		/// 是否已处理 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.是否已处理
		/// </summary>
		/// <value>System.String</value>
		public System.String IsDeal
		{
			get	
			{	
				return (System.String)base.GetValue("IsDeal",typeof(System.String));
			}

			 set	
			{
				base.SetValue("IsDeal",value);
			}
		}
				/// <summary>
		/// 处理时间 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.处理时间
		/// </summary>
		/// <value>System.DateTime</value>
		public System.DateTime DealTime
		{
			get	
			{	
				return (System.DateTime)base.GetValue("DealTime",typeof(System.DateTime));
			}

			 set	
			{
				base.SetValue("DealTime",value);
			}
		}
				/// <summary>
		/// 处理次数 (该属性可为空,但有默认值)
		/// 接口日志数据.Misc.处理次数
		/// </summary>
		/// <value>System.Int32</value>
		public System.Int32 DealCount
		{
			get	
			{	
				return (System.Int32)base.GetValue("DealCount",typeof(System.Int32));
			}

			 set	
			{
				base.SetValue("DealCount",value);
			}
		}
				/// <summary>
		/// 处理结果 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.处理结果
		/// </summary>
		/// <value>System.String</value>
		public System.String DealMsg
		{
			get	
			{	
				return (System.String)base.GetValue("DealMsg",typeof(System.String));
			}

			 set	
			{
				base.SetValue("DealMsg",value);
			}
		}
				/// <summary>
		/// 失败原因 (该属性可为空,且无默认值)
		/// 接口日志数据.Misc.失败原因
		/// </summary>
		/// <value>System.String</value>
		public System.String FailMsg
		{
			get	
			{	
				return (System.String)base.GetValue("FailMsg",typeof(System.String));
			}

			 set	
			{
				base.SetValue("FailMsg",value);
			}
		}
				/// <summary>
		/// ID (该属性可为空,但有默认值)
		/// 接口日志数据.Misc.ID
		/// </summary>
		/// <value>System.Int64</value>
		public System.Int64 ID
		{
			get	
			{	
				return (System.Int64)base.GetValue("ID",typeof(System.Int64));
			}

			 set	
			{
				base.SetValue("ID",value);
			}
		}
		
		#endregion	
		#region Multi_Fields
																			
		#endregion 

		#region ModelResource
		/// <summary>
		/// 接口日志数据的显示名称资源--已经废弃，不使用.
		/// </summary>
		public string Res_TypeName {	get {return "" ;}	}
		/// <summary>
		/// 企业编号的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_EntCode　{ get { return "";　}　}
		/// <summary>
		/// 系统语言的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_CultureName　{ get { return "";　}　}
		/// <summary>
		/// 组织编号的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_OrgCode　{ get { return "";　}　}
		/// <summary>
		/// U9用户编号的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_UserCode　{ get { return "";　}　}
		/// <summary>
		/// 接口操作类型的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_InterfaceType　{ get { return "";　}　}
		/// <summary>
		/// 来源系统的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_SourceSystem　{ get { return "";　}　}
		/// <summary>
		/// 目标系统的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_TargetSystem　{ get { return "";　}　}
		/// <summary>
		/// 队列名称的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_QueueName　{ get { return "";　}　}
		/// <summary>
		/// 接口编码的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_InterfaceCode　{ get { return "";　}　}
		/// <summary>
		/// 接口名称的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_InterfaceName　{ get { return "";　}　}
		/// <summary>
		/// 接口URL的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_InterfaceUrl　{ get { return "";　}　}
		/// <summary>
		/// 接口描述的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_InterfaceDesc　{ get { return "";　}　}
		/// <summary>
		/// 接口JSON数据串的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_DataJson　{ get { return "";　}　}
		/// <summary>
		/// 是否已处理的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_IsDeal　{ get { return "";　}　}
		/// <summary>
		/// 处理时间的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_DealTime　{ get { return "";　}　}
		/// <summary>
		/// 处理次数的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_DealCount　{ get { return "";　}　}
		/// <summary>
		/// 处理结果的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_DealMsg　{ get { return "";　}　}
		/// <summary>
		/// 失败原因的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_FailMsg　{ get { return "";　}　}
		/// <summary>
		/// ID的显示名称资源 -- 已经废弃，不使用.
		/// </summary>
		public string Res_ID　{ get { return "";　}　}
		#endregion 




		#region EntityData exchange
		
		#region  Do SerializeKey -ForDTOType
		//反序化Key到Data的ID中　－－由FromEntityData自动调用，不处理层次关系
		private void DeSerializeKey(InterfaceLogDataData data)
		{
		



















		}

		#endregion 
		
		/// <summary>
		/// Copy Entity From EntityData
		/// </summary>
		public void FromEntityData(InterfaceLogDataData data)
		{
			this.FromEntityData(data,new Hashtable());
		}
		//used by ubf..
		public void FromEntityData(InterfaceLogDataData data,IDictionary dict)
		{
			if (data == null)
				return;
			if (dict == null ) dict = new Hashtable() ;
			dict[data] = this;
			DeSerializeKey(data);
		
			this.EntCode = data.EntCode;

			this.CultureName = data.CultureName;

			this.OrgCode = data.OrgCode;

			this.UserCode = data.UserCode;

			this.InterfaceType = UFIDA.U9.Cust.HanYu.InterfaceLogBE.InterfaceTypeEnum.GetFromValue(data.InterfaceType);

			this.SourceSystem = data.SourceSystem;

			this.TargetSystem = data.TargetSystem;

			this.QueueName = data.QueueName;

			this.InterfaceCode = data.InterfaceCode;

			this.InterfaceName = data.InterfaceName;

			this.InterfaceUrl = data.InterfaceUrl;

			this.InterfaceDesc = data.InterfaceDesc;

			this.DataJson = data.DataJson;

			this.IsDeal = data.IsDeal;

			this.DealTime = data.DealTime;

			this.DealCount = data.DealCount;

			this.DealMsg = data.DealMsg;

			this.FailMsg = data.FailMsg;

			this.ID = data.ID;

		}

		/// <summary>
		/// Create EntityData From Entity
		/// </summary>
		public InterfaceLogDataData ToEntityData()
		{
			return ToEntityData(null,new Hashtable());
		}
		/// <summary>
		/// Create EntityData From Entity - used by ubf 
		/// </summary>
		public InterfaceLogDataData ToEntityData(InterfaceLogDataData data, IDictionary dict){
			if (data == null)
				data = new InterfaceLogDataData();
			if (dict == null ) 
				dict = new Hashtable() ;
			else
            {
                if (dict.Contains(this))
                {
                    data = (InterfaceLogDataData)dict[this];
                    return data;
                }
            }
			dict[this] = data;
		
			data.EntCode = this.EntCode;

			data.CultureName = this.CultureName;

			data.OrgCode = this.OrgCode;

			data.UserCode = this.UserCode;

			if (this.InterfaceType!=null)
			{
				data.InterfaceType = this.InterfaceType.Value;
			}

			data.SourceSystem = this.SourceSystem;

			data.TargetSystem = this.TargetSystem;

			data.QueueName = this.QueueName;

			data.InterfaceCode = this.InterfaceCode;

			data.InterfaceName = this.InterfaceName;

			data.InterfaceUrl = this.InterfaceUrl;

			data.InterfaceDesc = this.InterfaceDesc;

			data.DataJson = this.DataJson;

			data.IsDeal = this.IsDeal;

			data.DealTime = this.DealTime;

			data.DealCount = this.DealCount;

			data.DealMsg = this.DealMsg;

			data.FailMsg = this.FailMsg;

			data.ID = this.ID;

			return data ;
		}

		#endregion	
	}	
	
}