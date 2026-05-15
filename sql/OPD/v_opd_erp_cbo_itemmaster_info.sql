 

/****** Object:  View [dbo].[v_opd_erp_cbo_itemmaster_info]    Script Date: 2021/11/19 10:13:47 ******/
DROP VIEW [dbo].[v_opd_erp_cbo_itemmaster_info]
GO

/****** Object:  View [dbo].[v_opd_erp_cbo_itemmaster_info]    Script Date: 2021/11/19 10:13:47 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO 
CREATE view [dbo].[v_opd_erp_cbo_itemmaster_info]    
as    
-- [v_opd_erp_cbo_itemmaster_info] 料品档案 
 select
  A.ID as ItemID     --料品ID
 ,A.Code as ItemCode --料号
 ,A.Code1            --参考料号
 ,A.Name as ItemName --料品
 ,A.SPECS as SPECS   --规格
 ,B.ID as UOMID      --单位ID
 ,B.Code as UOMCode  --单位编码
 ,B1.Name as UOMName --单位
 ,C.ID as OrgID      --组织编码
 ,C.Code as OrgCode  --组织编码
 ,C1.Name as OrgName --组织
 ,A.RefrenceCost as RefrenceCost--参考成本
 ,I.code AS MainItemCategory           --主分类编码
 ,I1.Name AS MainItemCategoryName      --主分类  
 ,U.code AS AssetCategory              --财务分类编码
 ,U1.Name AS AssetCategoryName         --财务分类  
 ,Y.code AS CostCategory               --成本分类编码
 ,Y1.Name AS CostCategoryName          --成本分类  
 ,T.code AS CreditCategory             --信用分类编码
 ,T1.Name AS CreditCategoryName        --信用分类
 ,R.code AS MRPCategory                --MRP分类编码
 ,R1.Name AS MRPCategoryName           --MRP分类
 ,E.code AS PriceCategory              --价格分类编码
 ,E1.Name AS PriceCategoryName         --价格分类
 ,W.code AS ProductionCategory         --生产分类编码
 ,W1.Name AS ProductionCategoryName    --生产分类
 ,Q.code AS PurchaseCategory           --采购分类编码
 ,Q1.Name AS PurchaseCategoryName      --采购分类 
 ,P.code AS SaleCategory               --销售分类编码
 ,P1.Name AS SaleCategoryName          --销售分类  
,A.Effective_IsEffective as IsEffective --是否生效
,A.Effective_DisableDate as DisableDate --失效日期
,A.Effective_EffectiveDate as EffectiveDate --生效日期
,A.DescFlexField_PrivateDescSeg1 as U9PrivateDescSeg1 	--私有扩展字段1
,A.Status                         --状态 
,[dbo].[SN_FN_GetEnumName] (1002006072100009,'UFIDA.U9.CBO.SCM.Item.ItemStateEnum',A.Status) AS StatusName --状态名称
 from  CBO_ItemMaster A    
left join  Base_UOM B ON B.ID=A.InventoryUOM     
left join  Base_UOM_Trl B1 on B1.ID=B.ID and  B1.SysMLFlag = 'zh-CN'    
left join Base_Organization C ON C.ID=A.ORG    
left join Base_Organization_Trl C1 ON C1.ID=C.ID and  C1.SysMLFlag = 'zh-CN'
left join CBO_Category I ON I.ID=A.MainItemCategory    
left join CBO_Category_Trl I1 ON I.ID=I1.ID and I1.SysMLFlag = 'zh-CN'  
left join CBO_Category U ON U.ID=A.AssetCategory    
left join CBO_Category_Trl U1 ON U.ID=U1.ID and U1.SysMLFlag = 'zh-CN'  
left join CBO_Category Y ON Y.ID=A.CostCategory    
left join CBO_Category_Trl Y1 ON Y.ID=Y1.ID and Y1.SysMLFlag = 'zh-CN'
left join CBO_Category T ON T.ID=A.CreditCategory    
left join CBO_Category_Trl T1 ON T.ID=T1.ID and T1.SysMLFlag = 'zh-CN'  
left join CBO_Category R ON R.ID=A.MRPCategory    
left join CBO_Category_Trl R1 ON R.ID=R1.ID and R1.SysMLFlag = 'zh-CN' 
left join CBO_Category E ON E.ID=A.PriceCategory    
left join CBO_Category_Trl E1 ON E.ID=E1.ID and E1.SysMLFlag = 'zh-CN' 
left join CBO_Category W ON W.ID=A.ProductionCategory    
left join CBO_Category_Trl W1 ON W.ID=W1.ID and W1.SysMLFlag = 'zh-CN'  
left join CBO_Category Q ON Q.ID=A.PurchaseCategory    
left join CBO_Category_Trl Q1 ON Q.ID=Q1.ID and Q1.SysMLFlag = 'zh-CN'  
left join CBO_Category P ON P.ID=A.SaleCategory    
left join CBO_Category_Trl P1 ON P.ID=P1.ID and P1.SysMLFlag = 'zh-CN'  
--where  A.Effective_IsEffective = 1 and A.State=2     
--  and  cast(A.Effective_EffectiveDate as date) <= cast(getdate() as date)    
--  and  (A.Effective_DisableDate is null or cast(A.Effective_DisableDate as date) >= cast(getdate() as date))     
   		 				 	 				 		 		 			 

GO


