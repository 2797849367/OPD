 

/****** Object:  View [dbo].[v_opd_erp_cbo_cashaccount_info]    Script Date: 2021/11/19 10:13:27 ******/
DROP VIEW [dbo].[v_opd_erp_cbo_cashaccount_info]
GO

/****** Object:  View [dbo].[v_opd_erp_cbo_cashaccount_info]    Script Date: 2021/11/19 10:13:27 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE view [dbo].[v_opd_erp_cbo_cashaccount_info]
as
--现金账号档案CBO_CashAccount
select  A.ID AS BankAccountID --现金账号ID
,A.Code as BankAccount        --现金账号
,A1.NAME AS BankAccountName   --现金账号全称  
,B.ID as OrgID                --拥有组织ID
,B.Code as OrgCode            --拥有组织编码
,B1.Name as OrgName           --拥有组织 
,A.Effective_IsEffective as IsEffective --是否生效
,A.Effective_DisableDate as DisableDate --失效日期
,A.Effective_EffectiveDate as EffectiveDate --生效日期
from CBO_CashAccount A
LEFT JOIN CBO_CashAccount_Trl A1 ON A1.ID = A.ID and A1.SysMLFlag = 'zh-CN'
LEFT JOIN  Base_Organization B ON B.ID=A.Org
left join Base_Organization_Trl B1 On B1.ID = B.ID and B1.SysMLFlag = 'zh-CN' 
--where A.Effective_IsEffective = 1
--	 and  cast(A.Effective_EffectiveDate as date) <= cast(getdate() as date)
--	 and  (A.Effective_DisableDate is null or cast(A.Effective_DisableDate as date) >= cast(getdate() as date)) 




GO


