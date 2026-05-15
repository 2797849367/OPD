 
/****** Object:  View [dbo].[v_opd_erp_base_organization_info]    Script Date: 2021/11/19 10:18:50 ******/
DROP VIEW [dbo].[v_opd_erp_base_organization_info]
GO 
/****** Object:  View [dbo].[[v_opd_erp_base_organization_info]]    Script Date: 2021/11/19 10:18:50 ******/
SET ANSI_NULLS ON
GO 
SET QUOTED_IDENTIFIER ON
GO 
CREATE view [dbo].[v_opd_erp_base_organization_info]
as 
--组织 Base_Organization

	Select 
		A.ID as OrgID,--组织编码,  
		A.Code as OrgCode,--组织编码,  
		A1.Name  as OrgName --组织   
	from Base_Organization A
	left join Base_Organization_Trl A1 On A1.ID = A.ID and A1.SysMLFlag = 'zh-CN'
	where IsPortalOrg = 0 and  A.Effective_IsEffective = 1
	 and  cast(A.Effective_EffectiveDate as date) <= cast(getdate() as date)
	 and  (A.Effective_DisableDate is null or cast(A.Effective_DisableDate as date) >= cast(getdate() as date)) 
	  
GO


