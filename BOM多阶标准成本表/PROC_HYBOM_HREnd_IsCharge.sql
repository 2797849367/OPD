 

/****** Object:  StoredProcedure [dbo].[PROC_HYBOM_HREnd_IsCharge]    Script Date: 2024-08-29 14:28:31 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE proc [dbo].[PROC_HYBOM_HREnd_IsCharge]
@Org bigint, --组织
@itemCode varchar(50),----料品
@BOMMaster bigint,----BOM料品
@ilevel int ,----层次,
@ilevelStr nvarchar(70), ----层次
@parent  decimal(18,4),
@TuoItem bigint,
@IsPurchase nvarchar(30) ,
@coType int,
@IsReplace int,
@IsConsiderLoss int,
@IsCharge int
as

begin 
declare @bomVersionCode nvarchar(50) 
declare @ilevelnew nvarchar(50)
set @ilevelnew=CAST(@ilevel as nvarchar(50))
declare @Component bigint 
declare @BomMasterItem bigint 
declare @bomcomponentitem bigint 
declare @bomcomponentiTEMCode nvarchar(50)
declare @bomcomponentiTEMName nvarchar(50)
declare @issueuom bigint 
declare @zixt int 
declare @componentType int
declare @Qty  decimal(18,4)
declare @scrap  decimal(18,4)
declare @parentqty  decimal(18,4)
declare @fixedScrap  decimal(18,4)
declare @issuestyle  nvarchar(50) 
declare @i int 
set @i=0;
declare @NextiLevel int 
declare @NextlevelStr nvarchar(500)
declare @OperationNum nvarchar(500)
declare @oldparent decimal(18,4)
declare @nextparent decimal(18,4)
declare @LossRate decimal(18,4)
--select @BOMMaster=MAX(id) from CBO_BOMMaster where ItemMaster=@BOMMaster

			--set @parent=1;
	if(@ilevel=1)--第一层根据BOM版本取数
	begin 
		if exists( select * from HY_V_BOM_New where ID=@BOMMaster   and Org=@org   and muxt!=@IsPurchase  and @coType=0)
		begin
			Declare  BOMCursor   cursor local for
			select ID,BOMVersionCode,Component, BOMMasterItem ,bomcomponentitem,bomcomponentiTEMCode,bomcomponentiTEMName,issueuom,zixt,qty ,scrap,parentqty,fixedscrap,IssueStyle,OperationNum,ComponentType from HY_V_BOM_New  where ID=@BOMMaster and Org=@Org and muxt!=@IsPurchase and ComponentType<=@IsReplace and (@IsCharge=0 or IsCharge=1) order by Sequence,ID
			OPEN BOMCursor 
			fetch next from BOMCursor into @BOMMaster,@bomVersionCode,@Component, @BomMasterItem,@bomcomponentitem,@bomcomponentiTEMCode,@bomcomponentiTEMName,@issueuom ,@zixt,@Qty ,@scrap, @parentqty,@fixedScrap,@issuestyle,@OperationNum ,@componentType
				  
			set @oldparent=@parent 
			set @parent=@parent*@qty	 
			set @fixedScrap=@fixedScrap --wq 230208
	   
			while @@fetch_status=0	 
			begin 	
				set @i=@i+1; 
					print @IsConsiderLoss 
				if LEN(@IsConsiderLoss)=0 or ISNUMERIC(@IsConsiderLoss)!=1or @IsConsiderLoss = 0
				BEGIN
					set @LossRate=1 ; SET @fixedScrap=0--20230208 wq
				END
				ELSE 
				BEGIN
					SET @LossRate=1 + isnull(@scrap,0);SET @fixedScrap=@fixedScrap--20230208 wq
				END
		        update a set a.[BOMMaster]=@BOMMaster,a.ItemType='母项' from #Temp_BLBom a where ilevelNew=@ilevelStr and Item =@BOMMasterItem
				insert into #Temp_BLBom(BOMMaster,BOMVersionCode,Component,Org,ItemType,iLevel,ilevelNew,MasterItem,Item,ItemCode,ItemName,Uom,FormType,Fixqty,StdQty,RealQty,SumQty
				,scrapQty,ParentQty,scrap,issuestyle,OperationNum,TuoItem,ComponentType)
				values(@BOMMaster,@bomVersionCode,@Component, @org,'子项' ,@ilevel ,@ilevelStr+'.'+cast(@i as nvarchar(3)),@BOMMasterItem ,@bomcomponentitem,@bomcomponentiTEMCode,@bomcomponentiTEMName,@issueuom,@zixt,(@qty),(@qty) , (@qty/@parentqty* @LossRate+@fixedScrap), (@parent/@parentqty* @LossRate+@fixedScrap)
				,@fixedScrap ,@parentqty,@scrap,@issuestyle,@OperationNum,@TuoItem ,@componentType )--20230208 wq
				set @NextiLevel=@ilevel+1
				set @NextlevelStr=@ilevelStr+'.'+cast(@i as nvarchar(3))
				set @nextparent=@parent/@parentqty * @LossRate+@fixedScrap --20230208 wq
					print @bomcomponentiTEMCode 
					print  convert(varchar,@parent) +'/'+ convert(varchar,@parentqty)+'*'+ convert(varchar,@LossRate)
					print @LossRate 
					print @nextparent 
				
				exec  PROC_HYBOM_HREnd_IsCharge @org,@bomcomponentiTEMCode,0,@NextiLevel,@NextlevelStr,@nextparent,@TuoItem,@IsPurchase,@componentType,@IsReplace,@IsConsiderLoss,@IsCharge
				fetch next from BOMCursor  into  @BOMMaster,@bomVersionCode,@Component, @BomMasterItem,@bomcomponentitem,@bomcomponentiTEMCode,@bomcomponentiTEMName,@issueuom ,@zixt,@Qty ,@scrap, @parentqty,@fixedScrap,@issuestyle,@OperationNum  ,@componentType
				set @parent=@oldparent;
			    set @parent=@parent*@qty ;  
			end
   
			close BOMCursor 
			deallocate BOMCursor  
		end 
	end  

	else--后面各层按照最新BOM取
	begin
	if exists( select * from HY_V_BOM_New where bomMasterItemCode=@itemCode  and Org=@org  and muxt!=@IsPurchase and @coType=0  and (@IsCharge=0 or IsCharge=1) )
    begin
		Declare  BOMCursor   cursor local for

		select ID,BOMVersionCode,Component,BOMMasterItem ,bomcomponentitem,bomcomponentiTEMCode,bomcomponentiTEMName,issueuom,zixt,qty ,scrap,parentqty,fixedscrap,issuestyle,OperationNum,ComponentType from HY_V_BOM_New where bomMasterItemCode=@itemCode  and Org=@Org and muxt!=@IsPurchase and ComponentType<=@IsReplace and (@IsCharge=0 or IsCharge=1)  order by Sequence,ID
		OPEN BOMCursor 
		fetch next from BOMCursor into @BOMMaster,@bomVersionCode, @Component,@BomMasterItem,@bomcomponentitem,@bomcomponentiTEMCode,@bomcomponentiTEMName,@issueuom ,@zixt,@Qty ,@scrap, @parentqty,@fixedScrap ,@issuestyle,@OperationNum,@componentType
		 
		set @oldparent=@parent 
		set @parent=@parent*@qty	 
		set @fixedScrap=@fixedScrap --20230208 wq

		while @@fetch_status=0	 
		begin 	 
				set @i=@i+1	 
				if LEN(@IsConsiderLoss)=0 or ISNUMERIC(@IsConsiderLoss)!=1 or @IsConsiderLoss = 0
				BEGIN
					set @LossRate=1 ;SET @fixedScrap=0;--20230208 wq
				END
				ELSE 
				BEGIN
					SET @LossRate=1 + isnull(@scrap,0);SET @fixedScrap=@fixedScrap--20230208 wq
				END
		        update a set a.[BOMMaster]=@BOMMaster,a.ItemType='母项' from #Temp_BLBom a where ilevelNew=@ilevelStr and Item =@BOMMasterItem;
				insert into #Temp_BLBom(BOMMaster,BOMVersionCode,Component,Org,ItemType,iLevel,ilevelNew,MasterItem,Item,ItemCode,ItemName,Uom,FormType,Fixqty,StdQty,RealQty,SumQty
				,scrapQty,ParentQty,scrap,issuestyle,OperationNum,TuoItem,ComponentType )
				values(@BOMMaster,@bomVersionCode,@Component, @org,'子项' ,@ilevel ,@ilevelStr+'.'+cast(@i as nvarchar(3)),@BOMMasterItem ,@bomcomponentitem,@bomcomponentiTEMCode,@bomcomponentiTEMName,@issueuom,@zixt,@qty,@qty, (@qty/@parentqty* @LossRate+@fixedScrap), (@parent/@parentqty* @LossRate+@fixedScrap)
				,@fixedScrap,@parentqty,@scrap,@issuestyle,@OperationNum ,@TuoItem ,@componentType )--20230208 wq
				set @NextiLevel=@ilevel+1
				set @NextlevelStr=@ilevelStr+'.'+cast(@i as nvarchar(3))
				set @nextparent=@parent/@parentqty  * @LossRate+@fixedScrap--20230208 wq
				
					print @bomcomponentiTEMCode 
					print  convert(varchar,@parent) +'/'+ convert(varchar,@parentqty)+'*'+ convert(varchar,@LossRate)
					print @LossRate  
					print @nextparent 
				exec  PROC_HYBOM_HREnd_IsCharge @org,@bomcomponentiTEMCode,0,@NextiLevel,@NextlevelStr,@nextparent,@TuoItem,@IsPurchase,@componentType,@IsReplace,@IsConsiderLoss,@IsCharge
			  fetch next from BOMCursor  into @BOMMaster,@bomVersionCode,@Component,@BomMasterItem,@bomcomponentitem,@bomcomponentiTEMCode,@bomcomponentiTEMName,@issueuom ,@zixt,@Qty ,@scrap, @parentqty,@fixedScrap,@issuestyle ,@OperationNum ,@componentType
			 set @parent=@oldparent
			 set @parent=@parent*@qty   
		end 
   
		close BOMCursor 
		deallocate BOMCursor 
			  
			   
			 
	end 
end 	   	   	   
    
   
   
   
   
   end


GO


