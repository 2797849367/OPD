 
/****** Object:  View [dbo].[v_opd_erp_cbo_customer_info]    Script Date: 2021/11/19 10:13:33 ******/
DROP VIEW [dbo].[v_opd_erp_cbo_customer_info]
GO

/****** Object:  View [dbo].[v_opd_erp_cbo_customer_info]    Script Date: 2021/11/19 10:13:33 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE view [dbo].[v_opd_erp_cbo_customer_info]
as
--客户档案
select 
 A.ID as CustomerID  --客户ID
,A.Code as CustomerCode  --客户编码
,A1.Name as CustomerName --客户
,A.ShortName as CustomerShortName --客户简称
,C.ID as TCID            --交易币种ID 
,C.Code as TCCode        --交易币种编码  
,C1.Name as TCName       --交易币种  
,D.Code as TaxID         --税种ID
,D.Code as TaxCode       --税种编码
,D1.Name as TaxName      --税种
,F.TaxRate AS TaxRate    --税率
,G.ID as ARConfirmID     --立账条件ID
,G.Code as ARConfirmCode --立账条件编码
,G1.Name as ARConfirmName--立账条件
,J.ID as RecTermID       --收款条件ID
,J.Code as RecTermCode   --收款条件编码
,J1.Name as RecTermName  --收款条件
,I.ID AS OperID          --业务员ID
,I.CODE AS OperCode      --业务员编码
,I1.Name as OperName     --业务员 
,K.ID as DepID           --部门ID
,K.Code as DepCode       --部门编码
,K1.Name as DepName      --部门
,B.ID as OrgID           --组织ID
,B.Code as OrgCode       --组织编码
,B1.Name as OrgName      --组织
,A.Effective_IsEffective as IsEffective --是否生效
,A.Effective_DisableDate as DisableDate --失效日期
,A.Effective_EffectiveDate as EffectiveDate --生效日期
,A.State	                         --状态 
,[dbo].[SN_FN_GetEnumName] (1002006072100009,'UFIDA.U9.CBO.SCM.Customer.CustomerStatesEnum',A.State) AS StatusName --状态名称
,A.DescFlexField_PrivateDescSeg1 as SrcID --来源单据ID
,A.DescFlexField_PrivateDescSeg2 as CustomerType --客户类型
,A.DescFlexField_PrivateDescSeg3 as Nation --国家
,A.DescFlexField_PrivateDescSeg4 as Province --省
,A.DescFlexField_PrivateDescSeg5 as City --市
,A.DescFlexField_PrivateDescSeg6 as ContactUser --联系人
,A.DescFlexField_PrivateDescSeg7 as ContactTel --联系电话
,A.DescFlexField_PrivateDescSeg8 as Shipaddress --送货地址
,A.DescFlexField_PrivateDescSeg9 as Email --邮箱
,A.DescFlexField_PrivateDescSeg10 as BelongingGroup --所属集团   
,R.ID AS Territory            --地区ID
,R.Code AS TerritoryCode      --地区编码
,R1.Name as TerritoryName     --地区 
,A.TradeCategory	                         --行业 
,[dbo].[SN_FN_GetEnumName] (1002006072100009,'UFIDA.U9.CBO.Enums.TradeCategoriesEnum',A.TradeCategory) AS TradeCategoryName --行业名称
,A.StateTaxNo --纳税人识别号 
,A.RegisterCapital	--资本额
,A.Turnover     	--营业额 
,T.ID AS Register            --注册地址ID
,T.CODE AS RegisterCode      --注册地址编码
,T1.Name as RegisterName     --注册地址 
,Y.ID AS Official            --发票地址ID
,Y.CODE AS OfficialCode      --发票地址编码
,Y1.Name as OfficialName     --发票地址   
from CBO_Customer A 
left join CBO_Customer_Trl A1 ON A1.ID=A.ID and A1.SysMLFlag = 'zh-CN' 
left join Base_Organization B on B.ID=A.Org
left join Base_Organization_Trl B1 on B1.ID=B.ID and B1.SysMLFlag = 'zh-CN' 
left join Base_Currency C On C.ID = A.TradeCurrency
left join Base_Currency_Trl C1 On C1.ID = A.TradeCurrency and C1.SysMLFlag = 'zh-CN'
left join CBO_TaxSchedule D ON D.ID=A.TaxSchedule
left join CBO_TaxSchedule_Trl D1 on D1.ID=D.ID and D1.SysMLFlag = 'zh-CN'
left join CBO_TaxScheduleTax E on E.TaxSchedule=A.TaxSchedule
left join CBO_Tax F ON F.ID=E.Tax
left join CBO_ARConfirmTerm G ON G.ID=A.ARConfirmTerm
left join CBO_ARConfirmTerm_Trl G1 ON G1.ID=G.ID and G1.SysMLFlag = 'zh-CN' 
left join CBO_ReceivalTerm J ON J.ID=A.RecervalTerm
left join CBO_ReceivalTerm_Trl J1 ON J1.ID=J.ID and J1.SysMLFlag = 'zh-CN' 
left join CBO_Operators I  on I.ID=A.Saleser
left join CBO_Operators_Trl I1 ON I1.ID=I.ID AND I1.SysMLFlag = 'zh-CN'
left join CBO_Department K On K.ID = A.Department
left join CBO_Department_Trl K1 On K1.ID = K.ID and K1.SysMLFlag = 'zh-CN' 
left join Base_Territory as R On R.ID = A.Territory
left join Base_Territory_Trl as R1 On R1.ID = R.ID and R1.SysMLFlag = 'zh-CN'
left join Base_Location T On T.ID = A.RegisterLocation
left join Base_Location_Trl T1 On T1.ID = T.ID and T1.SysMLFlag = 'zh-CN'
left join Base_Location Y On Y.ID = A.OfficialLocation
left join Base_Location_Trl Y1 On Y1.ID = Y.ID and Y1.SysMLFlag = 'zh-CN'
--where A.Effective_IsEffective = 1
--	 and  cast(A.Effective_EffectiveDate as date) <= cast(getdate() as date)
--	 and  (A.Effective_DisableDate is null or cast(A.Effective_DisableDate as date) >= cast(getdate() as date))  



GO


