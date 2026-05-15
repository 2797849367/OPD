 
DROP VIEW [dbo].[v_opd_erp_cbo_operators_info]
GO
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE view [dbo].[v_opd_erp_cbo_operators_info]
as
--业务员档案
  SELECT  A.ID AS OperID  --业务员ID
  , A1.Name AS OperName   --业务员名称
  ,A.Code as OperCode     --业务员编码  
  ,D.ID as DepID          --部门ID
  ,D.Code as DepCode      --部门编码
  ,D1.Name  as DepName    --部门
  ,C.ID as OrgID          --组织ID 
  ,C.Code as OrgCode      --组织编码 
  ,C1.Name as OrgName      --组织 
  ,E.OperatorType as OperatorType--业务类型
  ,[dbo].[SN_FN_GetEnumName] (1002006072100009,'UFIDA.U9.CBO.HR.Operator.OperatorTypeEnum',E.OperatorType) AS OperatorTypeName --业务类型名称
  
,A.Effective_IsEffective as IsEffective --是否生效
,A.Effective_DisableDate as DisableDate --失效日期
,A.Effective_EffectiveDate as EffectiveDate --生效日期
FROM  CBO_Operators  A
left join CBO_Operators_Trl A1 ON A.ID=A1.ID and A1.SysMLFlag = 'zh-CN' 
left join Base_Organization  C ON  C.ID = A.Org
left join Base_Organization_Trl C1 on C1.ID=C.ID and C1.SysMLFlag = 'zh-CN' 
left join CBO_Department D On D.ID = A.Dept
left join CBO_Department_Trl D1 On D1.ID = A.Dept and D1.SysMLFlag = 'zh-CN'
inner join CBO_OperatorLine E On E.Operators = A.ID
--WHERE A.Effective_IsEffective=1 AND   cast(A.Effective_EffectiveDate as date) <= cast(getdate() as date)
--	 and  (A.Effective_DisableDate is null or cast(A.Effective_DisableDate as date) >= cast(getdate() as date));

GO
  