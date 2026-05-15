 
/****** Object:  View [dbo].[v_opd_erp_cbo_department_info]    Script Date: 2021/11/19 10:13:39 ******/
DROP VIEW [dbo].[v_opd_erp_cbo_department_info]
GO

/****** Object:  View [dbo].[v_opd_erp_cbo_department_info]    Script Date: 2021/11/19 10:13:39 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE view [dbo].[v_opd_erp_cbo_department_info]
as
--部门档案
  SELECT  A.ID AS OperID  --部门ID
  , A1.Name AS OperName   --部门名称
  ,A.Code as OperCode     --部门编码   
  ,C.ID as OrgID          --组织ID 
  ,C.Code as OrgCode      --组织编码 
  ,C1.Name as OrgName      --组织  
,A.Effective_IsEffective as IsEffective --是否生效
,A.Effective_DisableDate as DisableDate --失效日期
,A.Effective_EffectiveDate as EffectiveDate --生效日期
FROM  CBO_Department  A
left join CBO_Department_Trl A1 ON A.ID=A1.ID and A1.SysMLFlag = 'zh-CN' 
left join Base_Organization  C ON  C.ID = A.Org
left join Base_Organization_Trl C1 on C1.ID=C.ID and C1.SysMLFlag = 'zh-CN'  
--WHERE   cast(A.Effective_EffectiveDate as date) <= cast(getdate() as date)
--	 and  (A.Effective_DisableDate is null or cast(A.Effective_DisableDate as date) >= cast(getdate() as date))




GO


