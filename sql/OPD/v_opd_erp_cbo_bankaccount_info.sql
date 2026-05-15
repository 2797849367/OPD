 

/****** Object:  View [dbo].[v_opd_erp_cbo_bankaccount_info]    Script Date: 2021/11/19 10:13:21 ******/
DROP VIEW [dbo].[v_opd_erp_cbo_bankaccount_info]
GO

/****** Object:  View [dbo].[v_opd_erp_cbo_bankaccount_info]    Script Date: 2021/11/19 10:13:21 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE view [dbo].[v_opd_erp_cbo_bankaccount_info]
as
--银行账号档案CBO_BankAccount
select  A.ID AS BankAccountID --银行账号ID
,A.Code as BankAccount        --银行账号
,A1.NAME AS BankAccountName   --银行账户全称 
,C.ID AS DepositBankID        --开户银行ID
,C.CODE AS DepositBankCode    --开户银行编码
,C1.Name as DepositBank       --开户银行
,E.Code as Currency           --币别编码
,E1.Name as CurrencyName      --币别
,B.ID as OrgID                --组织ID
,B.Code as OrgCode            --组织编码
,B1.Name as OrgName           --组织 
,A.Effective_IsEffective as IsEffective --是否生效
,A.Effective_DisableDate as DisableDate --失效日期
,A.Effective_EffectiveDate as EffectiveDate --生效日期
from CBO_BankAccount A
LEFT JOIN CBO_BankAccount_Trl A1 ON A1.ID = A.ID and A1.SysMLFlag = 'zh-CN'
LEFT JOIN  Base_Organization B ON B.ID=A.Org
left join Base_Organization_Trl B1 On B1.ID = B.ID and B1.SysMLFlag = 'zh-CN'
left join CBO_Bank C on C.id=A.Bank
left join CBO_Bank_Trl C1 on  C1.ID=C.ID and C1.SysMLFlag = 'zh-CN'
left join CBO_BankAccountCurrencyRelation D ON D.BankAccount=A.ID
LEFT JOIN Base_Currency E ON E.ID=D.Currency
LEFT JOIN Base_Currency_Trl E1 on E1.ID=E.ID  and E1.SysMLFlag = 'zh-CN'
--where A.Effective_IsEffective = 1
--	 and  cast(A.Effective_EffectiveDate as date) <= cast(getdate() as date)
--	 and  (A.Effective_DisableDate is null or cast(A.Effective_DisableDate as date) >= cast(getdate() as date)) 




GO


