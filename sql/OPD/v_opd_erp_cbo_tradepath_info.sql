 
/****** Object:  View [dbo].[v_opd_erp_cbo_tradepath_info]    Script Date: 2021/11/19 10:14:06 ******/
DROP VIEW [dbo].[v_opd_erp_cbo_tradepath_info]
GO

/****** Object:  View [dbo].[v_opd_erp_cbo_tradepath_info]    Script Date: 2021/11/19 10:14:06 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE view [dbo].[v_opd_erp_cbo_tradepath_info]
as
--贸易路径档案
select A.ID AS TradePathID--贸易路径ID
,A.Code AS TradePathCode  --贸易路径编码
,A1.Name as TradePathName --贸易路径
,B.Code as OrgID    --组织ID
,B.Code as OrgCode  --组织编码
,B1.Name as OrgName --组织
,D.Code as TradePathOrgID    --贸易组织ID
,D.Code as TradePathOrgCode  --贸易组织编码
,D1.Name as TradePathOrgName --贸易组织 
,A.Effective_IsEffective as IsEffective --是否生效
,A.Effective_DisableDate as DisableDate --失效日期
,A.Effective_EffectiveDate as EffectiveDate --生效日期
from  CBO_TradePath A
LEFT JOIN  CBO_TradePath_Trl A1 ON A1.ID=A.ID and A1.SysMLFlag = 'zh-CN'
Left join Base_Organization B on B.ID=A.Org
left join Base_Organization_Trl B1 on B1.ID=B.ID and B1.SysMLFlag = 'zh-CN' 
left join CBO_TradePathLine C on  C.TradePath=A.ID
Left join Base_Organization D on D.ID=C.Org
left join Base_Organization_Trl D1 on D1.ID=D.ID and D1.SysMLFlag = 'zh-CN' 
--WHERE A.Effective_IsEffective = 1
--	 and  cast(A.Effective_EffectiveDate as date) <= cast(getdate() as date)
--	 and  (A.Effective_DisableDate is null or cast(A.Effective_DisableDate as date) >= cast(getdate() as date))  
--	 and A.FirstSetRange=0 


GO


