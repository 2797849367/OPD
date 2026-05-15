 
/****** Object:  View [dbo].[v_opd_erp_base_uom_info]    Script Date: 2021/11/19 10:13:15 ******/
DROP VIEW [dbo].[v_opd_erp_base_uom_info]
GO

/****** Object:  View [dbo].[v_opd_erp_base_uom_info]    Script Date: 2021/11/19 10:13:15 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE view [dbo].[v_opd_erp_base_uom_info]
AS
		Select 
		  A.ID AS UOMID --计量单位ID
		, A.Code AS UOMCode --计量单位编码
		, A1.Name as UOMName --计量单位
		,A.Effective_IsEffective as IsEffective --是否生效
		,A.Effective_DisableDate as DisableDate --失效日期
		,A.Effective_EffectiveDate as EffectiveDate --生效日期
		from Base_UOM A
		left join Base_UOM_Trl A1 On A1.ID = A.ID and A1.SysMLFlag = 'zh-CN'
		--where A.Effective_IsEffective = 1
		-- and  cast(A.Effective_EffectiveDate as date) <= cast(getdate() as date)
		-- and  (A.Effective_DisableDate is null or cast(A.Effective_DisableDate as date) >= cast(getdate() as date))


GO


