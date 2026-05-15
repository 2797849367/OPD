 
/****** Object:  StoredProcedure [dbo].[PROC_HYBOM_Middle_IsCharge]    Script Date: 2024-08-29 14:28:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO




CREATE proc [dbo].[PROC_HYBOM_Middle_IsCharge]
@ItemMaster bigint,----ÁÏÆ·
@IsPurchase nvarchar(30) ,
@IsReplace int,
@IsConsiderLoss int,
@IsCharge int 
as
begin
 

declare @Org bigint; 
declare @BOMMaster bigint; 
select @Org=max(Org),@BOMMaster=max(ID) from CBO_BOMMaster where DisableDate>=GETDATE() AND EffectiveDate<=GETDATE() AND ItemMaster=@ItemMaster;
set @Org=isnull(@Org,0);
set @BOMMaster=isnull(@BOMMaster,0);

insert into #Temp_BLBom(BOMMaster,BOMVersionCode,Component,Org,ItemType,iLevel,ilevelNew,MasterItem,Item,ItemCode,ItemName,Uom,
         FormType,Fixqty,StdQty,RealQty,scrapQty,ParentQty,scrap,issuestyle,OperationNum,TuoItem,ComponentType)
 select top 1 id,BOMVersionCode,0,Org,'Ä¸Ïî', 0,1,0 ,@ItemMaster,'','',0,
 -1,1 ,1,1,0,1,0 ,-1,OperationNum,BOMMasterItem,0 from HY_V_BOM_New  where ID=@BOMMaster   and Org=@Org 

exec  PROC_HYBOM_HREnd_IsCharge @org,'',@BOMMaster,1,'1',1,@ItemMaster,@IsPurchase,0,@IsReplace,@IsConsiderLoss,@IsCharge; 
 


--select * from  #Temp_BLBom

end



GO


