 
/****** Object:  View [dbo].[v_opd_erp_cbo_category_info]    Script Date: 2021/11/19 10:18:50 ******/
DROP VIEW [dbo].[v_opd_erp_cbo_category_info]
GO 
/****** Object:  View [dbo].[v_opd_erp_cbo_category_info]    Script Date: 2021/11/19 10:18:50 ******/
SET ANSI_NULLS ON
GO 
SET QUOTED_IDENTIFIER ON
GO 
CREATE view [dbo].[v_opd_erp_cbo_category_info]
as 
--料品主分类 UBF_Sys_ExtEnumValue
 
select 
A.ID as CategoryID--分类ID
,A.Code as CategoryCode--分类编码  
,A1.Name as CategoryName--分类名称
,C.ID as OrgID--组织ID
,C.Code as OrgCode--组织编码  
,C1.Name as OrgName--组织名称 
from CBO_Category A 
left join CBO_Category_Trl A1 on a.id=a1.id AND A1.SysMLFlag = 'zh-CN'
left join CBO_CategoryType B ON B.ID=CategorySystem
left join Base_Organization C ON A.Org=C.ID
left join Base_Organization_Trl C1 ON C1.ID=C.ID AND C1.SysMLFlag = 'zh-CN'
where IsStock=1 and masterorg  is null
 
 GO 