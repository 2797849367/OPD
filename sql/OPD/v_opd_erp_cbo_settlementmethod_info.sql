 
/****** Object:  View [dbo].[v_opd_erp_cbo_settlementmethod_info]    Script Date: 2021/11/19 10:14:00 ******/
DROP VIEW [dbo].[v_opd_erp_cbo_settlementmethod_info]
GO

/****** Object:  View [dbo].[v_opd_erp_cbo_settlementmethod_info]    Script Date: 2021/11/19 10:14:00 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO 
CREATE view [dbo].[v_opd_erp_cbo_settlementmethod_info]
as
--结算方式档案
select A.ID AS SettlementID--结算方式ID
,A.Code AS SettlementCode  --结算方式编码
,A1.Name as SettlementName --结算方式
,A.SettlementClass as SettlementClass --结算方式类	
,[dbo].[SN_FN_GetEnumName] (1002006072100009,'UFIDA.U9.CBO.FI.SettlementMethod.SettlementClassEnum',A.SettlementClass) AS SettlementClassName --结算方式类名称
,A.CashBankAttribute as CashBankAttribute --业务属性
,[dbo].[SN_FN_GetEnumName] (1002006072100009,'UFIDA.U9.CBO.FI.SettlementMethod.CashBankEnum',A.CashBankAttribute) AS CashBankAttributeName --业务属性名称	
,B.Code as OrgID    --组织ID
,B.Code as OrgCode  --组织编码
,B1.Name as OrgName --组织
,A.Effective_IsEffective as IsEffective --是否生效
,A.Effective_DisableDate as DisableDate --失效日期
,A.Effective_EffectiveDate as EffectiveDate --生效日期
from  CBO_SettlementMethod A
LEFT JOIN  CBO_SettlementMethod_Trl A1 ON A1.ID=A.ID and A1.SysMLFlag = 'zh-CN'
Left join Base_Organization B on B.ID=A.Org
left join Base_Organization_Trl B1 on B1.ID=B.ID and B1.SysMLFlag = 'zh-CN'    
--WHERE A.Effective_IsEffective = 1
--	 and  cast(A.Effective_EffectiveDate as date) <= cast(getdate() as date)
--	 and  (A.Effective_DisableDate is null or cast(A.Effective_DisableDate as date) >= cast(getdate() as date))  
--	 and A.FirstSetRange=0 



GO


