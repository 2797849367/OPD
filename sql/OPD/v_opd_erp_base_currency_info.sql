 

/****** Object:  View [dbo].[v_opd_erp_base_currency_info]    Script Date: 2021/11/19 10:13:05 ******/
DROP VIEW [dbo].[v_opd_erp_base_currency_info]
GO

/****** Object:  View [dbo].[v_opd_erp_base_currency_info]    Script Date: 2021/11/19 10:13:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE view [dbo].[v_opd_erp_base_currency_info]  
as  
--币种档案
  select 
  A.ID AS CurrencyID--币种ID
  ,A.Code AS CurrencyCode--币种编码
  ,A1.Name as CurrencyName --币种 
,A.Effective_IsEffective as IsEffective --是否生效
,A.Effective_DisableDate as DisableDate --失效日期
,A.Effective_EffectiveDate as EffectiveDate --生效日期
from  Base_Currency A  
left join Base_Currency_Trl A1 ON A.ID=A1.ID AND A1.SysMLFlag='zh-CN'  
--WHERE A.Effective_IsEffective=1 AND   cast(A.Effective_EffectiveDate as date) <= cast(getdate() as date)  
--  and  (A.Effective_DisableDate is null or cast(A.Effective_DisableDate as date) >= cast(getdate() as date))


GO


