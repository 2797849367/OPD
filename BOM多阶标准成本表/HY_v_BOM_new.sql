 
/****** Object:  View [dbo].[HY_v_BOM_new]    Script Date: 2024-08-29 14:28:56 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO




CREATE view [dbo].[HY_v_BOM_new]
as
SELECT dbo.CBO_BOMComponent.OperationNum , dbo.CBO_BOMComponent.ID Component,dbo.CBO_BOMComponent.Sequence,
dbo.CBO_BOMComponent.IssueStyle  , a.id,A.BOMVersionCode,a.Org, A.ItemMaster AS BOMMasterItem,
i.Code AS BOMMasterItemCode,i.Name AS BOMMasterItemName,a.ProductUOM,dbo.CBO_BOMComponent.ItemMaster AS BOMComponentItem,  
ic.Code AS BOMComponentItemCode ,ic.Name  BOMComponentItemName , dbo.CBO_BOMComponent.UsageQty AS qty, 
i.ItemFormAttribute AS muxt, ic.ItemFormAttribute AS zixt,IssueUOM,Scrap ,CostElement,ParentQty,FixedScrap,   
ic.Effective_IsEffective,ic.Effective_EffectiveDate,ic.Effective_DisableDate,dbo.CBO_BOMComponent.ComponentType,dbo.CBO_BOMComponent.IsCharge
FROM dbo.CBO_BOMMaster A 
LEFT OUTER JOIN dbo.CBO_ItemMaster AS i ON i.ID = A.ItemMaster 
INNER JOIN dbo.CBO_BOMComponent ON A.ID = dbo.CBO_BOMComponent.BOMMaster 
INNER JOIN dbo.CBO_ItemMaster AS ic ON ic.ID = dbo.CBO_BOMComponent.ItemMaster
WHERE dbo.CBO_BOMComponent.Effectivedate<getdate() and dbo.CBO_BOMComponent.DisableDate>getdate() and dbo.CBO_BOMComponent.iseffective=1 









GO


