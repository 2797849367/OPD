 
/****** Object:  View [dbo].[v_opd_erp_sys_extenum_info]    Script Date: 2021/11/19 10:18:50 ******/
DROP VIEW [dbo].[v_opd_erp_sys_extenum_info]
GO 
/****** Object:  View [dbo].[v_opd_erp_sys_extenum_info]    Script Date: 2021/11/19 10:18:50 ******/
SET ANSI_NULLS ON
GO 
SET QUOTED_IDENTIFIER ON
GO 
CREATE view [dbo].[v_opd_erp_sys_extenum_info]
as 
--枚举 UBF_Sys_ExtEnumValue

SELECT  A.Code as EnumType --枚举类型
,C.EValue --默认值
,C.Code as EnumCode --名称
,D.Name --显示名称
FROM UBF_Sys_ExtEnumType AS A
INNER JOIN UBF_Sys_ExtEnumType_Trl AS B ON A.ID = B.ID AND B.SysMLFlag='zh-CN'
INNER JOIN UBF_Sys_ExtEnumValue AS C ON A.ID = C.ExtEnumType
INNER JOIN UBF_Sys_ExtEnumValue_Trl AS D ON D.ID = C.ID AND D.SysMLFlag='zh-CN'
 
 GO

 SELECT * FROM v_opd_erp_sys_extenum_info WHERE EnumType='UFIDA.U9.CBO.SCM.Item.ItemTypeAttributeEnum'


