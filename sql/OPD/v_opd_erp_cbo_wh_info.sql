 
/****** Object:  View [dbo].[v_opd_erp_cbo_wh_info]    Script Date: 2021/11/19 10:14:00 ******/
DROP VIEW [dbo].[v_opd_erp_cbo_wh_info]
GO

/****** Object:  View [dbo].[v_opd_erp_cbo_wh_info]    Script Date: 2021/11/19 10:14:00 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO 
CREATE view [dbo].[v_opd_erp_cbo_wh_info]
as
--存储地点档案
select A.ID AS WarehouseID--存储地点ID
,A.Code AS WarehouseCode  --存储地点编码
,A1.Name as WarehouseName --存储地点
,I.ID AS OperID          --业务员ID
,I.CODE AS OperCode      --业务员编码
,I1.Name as OperName     --业务员 
,K.ID as DepID           --部门ID
,K.Code as DepCode       --部门编码
,K1.Name as DepName      --部门
,B.Code as OrgID    --组织ID
,B.Code as OrgCode  --组织编码
,B1.Name as OrgName --组织
,A.Effective_IsEffective as IsEffective --是否生效
,A.Effective_DisableDate as DisableDate --失效日期
,A.Effective_EffectiveDate as EffectiveDate --生效日期
from  CBO_Wh A
LEFT JOIN CBO_Wh_Trl A1 ON A1.ID=A.ID and A1.SysMLFlag = 'zh-CN'
Left join Base_Organization B on B.ID=A.Org
left join Base_Organization_Trl B1 on B1.ID=B.ID and B1.SysMLFlag = 'zh-CN' 
left join CBO_Operators I  on I.ID=A.Manager
left join CBO_Operators_Trl I1 ON I1.ID=I.ID AND I1.SysMLFlag = 'zh-CN'
left join CBO_Department K On K.ID = A.Department
left join CBO_Department_Trl K1 On K1.ID = K.ID and K1.SysMLFlag = 'zh-CN' 
--WHERE A.Effective_IsEffective = 1
--	 and  cast(A.Effective_EffectiveDate as date) <= cast(getdate() as date)
--	 and  (A.Effective_DisableDate is null or cast(A.Effective_DisableDate as date) >= cast(getdate() as date))  
--	 and A.FirstSetRange=0 



GO


