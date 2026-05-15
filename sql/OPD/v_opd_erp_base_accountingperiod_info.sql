 
/****** Object:  View [dbo].[v_opd_erp_base_accountingperiod_info]    Script Date: 2021/11/19 10:12:58 ******/
DROP VIEW [dbo].[v_opd_erp_base_accountingperiod_info]
GO

/****** Object:  View [dbo].[v_opd_erp_base_accountingperiod_info]    Script Date: 2021/11/19 10:12:58 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE view [dbo].[v_opd_erp_base_accountingperiod_info]
as 
--记账期间档案Base_AccountingPeriod
select  A.ID AS AccountingPeriodID --会计期间ID
,A.Year             --会计年度
,A.Number        --SOB期间号  
,A.FromDate        --起始日期  
,A.ToDate        --结束日期 
,A.DisplayName 
,A.Quarter
from Base_AccountingPeriod A    


GO


