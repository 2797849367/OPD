 

/****** Object:  StoredProcedure [dbo].[PROC_HYBOM_Cost]    Script Date: 2025/4/10 10:20:25 ******/
DROP PROCEDURE [dbo].[PROC_HYBOM_Cost]
GO

/****** Object:  StoredProcedure [dbo].[PROC_HYBOM_Cost]    Script Date: 2025/4/10 10:20:25 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROC [dbo].[PROC_HYBOM_Cost]
@Org NVARCHAR(200), --组织
@ID NVARCHAR(MAX),
@Qty INT,
@IsPurchase INT,
@IsReplace INT,
@IsConsiderLoss INT  --是否考虑损耗
,@IsCharge INT  --	计算成本
AS
BEGIN
 --
 
declare @endate DateTime;
SET @endate=GETDATE();
--if LEN(@Org)=0 
--begin
--	set @Org=1002111150002438;
--end
 
if LEN(@Qty)=0 or ISNUMERIC(@Qty)!=1
begin
	set @qty=1;
end
ELSE
BEGIN
	SET @Qty=CAST(@Qty AS DECIMAL(18,2)) ;
END


declare @IsPur nvarchar(20);
if LEN(@IsPurchase)=0 or ISNUMERIC(@IsPurchase)!=1
begin
	set @IsPur='9' ;
end
ELSE IF @IsPur = 1
begin 
	set @IsPur='99';
end 
ELSE 
BEGIN
	SET @IsPur='9' ;
END
 
if LEN(@IsReplace)=0 or ISNUMERIC(@IsReplace)!=1
begin
	set @IsReplace=0 ;
end
ELSE IF @IsReplace = 1
begin 
	set @IsReplace=2;
end 
ELSE 
BEGIN
	SET @IsReplace=0 ;
END


if LEN(@IsConsiderLoss)=0 or ISNUMERIC(@IsConsiderLoss)!=1 or @IsConsiderLoss != 1
begin
	set @IsConsiderLoss=0;
end 
ELSE 
BEGIN
	SET @IsConsiderLoss=1 ;
END
 
if LEN(@IsCharge)=0 or ISNUMERIC(@IsCharge)!=1 or @IsCharge != 1
begin
	set @IsCharge=0;
end 
ELSE 
BEGIN
	SET @IsCharge=1 ;
END

CREATE TABLE [dbo].[#Temp_BLBom](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Org] [bigint] NULL,
	[TuoItem] [bigint] NULL,
	[TuoCode] [nvarchar](255) NULL,
	[TuoName] [nvarchar](555) NULL,
	[TuoSpecs] [nvarchar](555) NULL,
	[TuoUOM] [nvarchar](50) NULL,
	[TuoItemForm] [nvarchar](50) NULL,
	[TuoQty] [decimal](18, 6) NULL,
	[Component] [bigint] NULL,
	[OrgCode] [nvarchar](50) NULL,
	[OrgName] [nvarchar](150) NULL,
	[ItemType] [nvarchar](50) NULL,
	[MasterItem] [bigint] NULL,
	[iLevel] [nvarchar](255) NULL,
	[iLevelNew] [nvarchar](255) NULL,
	[iLevelMemo] [nvarchar](255) NULL,
	[Item] [bigint] NULL,
	[ItemCode] [nvarchar](50) NULL,
	[ItemName] [nvarchar](255) NULL,
	[ItemSpecs] [nvarchar](255) NULL,
	[BOMVersionCode] [nvarchar](255) NULL,--版本号
	[UOM] [bigint] NULL,
	[UOMName] [nvarchar](50) NULL,
	[Style] [nvarchar](255) NULL,
	[FixQty] [decimal](18, 6) NULL,
	[stdqty] [decimal](18, 6) NULL,
	[RealQty] [decimal](18, 6) NULL,
	[SumQty] [decimal](18, 6) NULL,--总用量
	[ScrapQty] [decimal](18, 6) NULL,--固定损耗
	[ParentQty] [decimal](18, 6) NULL,
	[Scrap] [decimal](18, 6) NULL,--变动损耗
	[OperationNum] [nvarchar](max) NULL,
	[IssueStyle] [nvarchar](50) NULL,
	[NetWeight]  [decimal](18, 6) NULL,--净重KG
	[IssueStyleName] [nvarchar](255) NULL,--发料方式名称
	[Positions] [nvarchar](max) NULL,--插件位置 
	[Remark] [nvarchar](max) NULL,--备注 
	[Craft] [nvarchar](max) NULL,--工艺 
	[IsControlSupplier] [nvarchar](255) NULL,--是否厂牌 
	[SubstituteStyle] [nvarchar](255) NULL,--是否有替代 
	[EffectiveDate] datetime NULL,--生效日期
	[BOMMaster] [bigint] NULL,  --BOMMasterID
	[FormType] [int] NULL,
	[itemForm] [nvarchar](50) NULL,
	[PriceSource] [nvarchar](50) NULL, --价格来源
	[ComponentType] [int] NULL,
	[ComponentTypeName] [nvarchar](255) NULL,

	[ForecastQty] [decimal](18, 6) NULL,--产出数量
	[CostPercent] [decimal](18, 6) NULL,--成本产出比例

	[StandardMaterial] [decimal](18, 6) NULL,--标准材料
	[StandardArtificial] [decimal](18, 6) NULL,--标准人工
	[StageArtificial] [decimal](18, 6) NULL,--标准人工 
	[StandardMakePartFee] [decimal](18, 6) NULL,--标准制费
	[StageMakePartFee] [decimal](18, 6) NULL,--本阶制费
	[StandardSubcontractPart] [decimal](18, 6) NULL,--标准加工
	[StageSubcontractPart] [decimal](18, 6) NULL,--本阶加工
	[StandardCost] [decimal](18, 6) NULL,--标准成本
	[StageSubCost] [decimal](18, 6) NULL,--本阶成本

	[PurchaseQty] [decimal](18, 6) NULL,--采购用量
	[PurchaseUOM] [bigint] NULL,         --采购单位
	[PurchaseUOMName] [nvarchar](50) NULL,--采购单位
 )
 
	declare @ItemMaster bigint 

	--以下处理查询条件
	declare @Sql nvarchar (MAX)

	--set @Sql=N' select  DISTINCT A.ItemMaster from CBO_BOMMaster a left join CBO_ItemMaster  b on a.ItemMaster=b.ID where a.DisableDate>=GETDATE() AND a.EffectiveDate<=GETDATE() '
	set @Sql=N' select  DISTINCT A.ItemMaster from CBO_BOMMaster a where a.DisableDate>=GETDATE() AND a.EffectiveDate<=GETDATE() '
	if(@ID!='')
	begin
		set @Sql=@Sql+N' and '+ @ID+N''
		--set @Sql=@Sql + @ID+N''
	end

	if(LEN(@Org)>0)
	begin	print @Org
		set @Sql=@Sql+N' AND A.Org= '''+ CAST(@Org AS nvarchar(30)) +N''' '
		--set @Sql=@Sql + @ID+N''
			PRINT @sql
	END
	set @sql=N' Declare SupplierCount INSENSITIVE  cursor for select top 500000000  * from ('+@Sql+N') s '
	print @sql
	exec sp_executesql @sql--输出结果


	/*

	   Declare SupplierCount INSENSITIVE  cursor for
	select top 50 * from 
	(
	select  DISTINCT A.ItemMaster from CBO_BOMMaster a  where  a.DisableDate>=GETDATE() AND a.EffectiveDate<=GETDATE() 
	)s
	*/
	 OPEN SupplierCount
		   fetch next from SupplierCount into @ItemMaster
			while @@fetch_status=0
			begin
			exec PROC_HYBOM_Middle_IsCharge @ItemMaster,@IsPur,@IsReplace,@IsConsiderLoss,@IsCharge
					FETCH NEXT FROM SupplierCount INTO @ItemMaster
			END 
	close SupplierCount
	deallocate SupplierCount

	--母件料品
	update a set 
				TuoCode=b.code,TuoName=b.Name,TuoItemForm=d.Name,TuoSpecs=b.SPECS,TuoUOM=c.Name,TuoQty=@Qty,SumQty=SumQty*@Qty
	from #Temp_BLBom a 
	left join CBO_ItemMaster  b on a.tuoItem=b.id 
	left join (select * from base_uom_trl where SysMLFlag='zh-CN')c on b.ManufactureUOM=c.id 
	left join (
	select a.EValue,b.Name  from UBF_Sys_ExtEnumValue a left join (select * from UBF_Sys_ExtEnumValue_trl where SysMLFlag='zh-CN')b on a.id=b.id 
	left join UBF_Sys_ExtEnumType c on a.ExtEnumType=c.id where c.code='UFIDA.U9.CBO.SCM.Item.ItemTypeAttributeEnum'
	)d on b.ItemFormAttribute=d.EValue 

	--子件料品 净重KG-
	update a set ItemSpecs=b.SPECS,UOMName=c.Name,itemForm=d.name   
			  --,NetWeight = (case when isnull(b.DescFlexField_PrivateDescSeg17,'')= '' then 0 else CAST(b.DescFlexField_PrivateDescSeg17 AS [decimal](18, 6))*(a.RealQty*@Qty)  end)  
	from #Temp_BLBom a 
	left join CBO_ItemMaster  b on a.Item=b.id 
	left join (select * from base_uom_trl where SysMLFlag='zh-CN')c on a.UOM=c.id 
	left join (
	select a.EValue,b.Name  from UBF_Sys_ExtEnumValue a left join (select * from UBF_Sys_ExtEnumValue_trl where SysMLFlag='zh-CN')b on a.id=b.id 
	left join UBF_Sys_ExtEnumType c on a.ExtEnumType=c.id where c.code='UFIDA.U9.CBO.SCM.Item.ItemTypeAttributeEnum'
	)d on b.ItemFormAttribute=d.EValue 
	WHERE a.iLevel!=0

	--子件
	update a set a.Positions=isnull(b1.Remark,''),a.Remark=isnull(b.DescFlexField_PrivateDescSeg3,''),a.IssueStyleName=d.name ,a.EffectiveDate=b.EffectiveDate
				,a.IsControlSupplier=(case isnull(b.IsControlSupplier,0) when 0 then '否' else '是' end) ,a.SubstituteStyle=(case isnull(b.SubstituteStyle,0) when 0 then '否' else '是' end)  
			   ,a.Craft= [dbo].[Cust_Fun_GetDefineValueName]( 'Z0002',b.DescFlexField_PrivateDescSeg2,'zh-CN')
	from #Temp_BLBom a 
	inner join CBO_BOMComponent  b on a.Component=b.id  
	inner join CBO_BOMComponent_Trl as b1 on b1.ID=a.Component    
	inner join (
	select a.EValue,b.Name  from UBF_Sys_ExtEnumValue a left join (select * from UBF_Sys_ExtEnumValue_trl where SysMLFlag='zh-CN')b on a.id=b.id 
	left join UBF_Sys_ExtEnumType c on a.ExtEnumType=c.id where c.code='UFIDA.U9.CBO.MFG.Enums.IssueStyleEnum'
	)d on b.IssueStyle=d.EValue 
    --更新 产出数量 成本产出比例
	update a set a.ForecastQty=isnull(H.ForecastQty,0.0)*(a.RealQty*@Qty),a.CostPercent=isnull(H.CostPercent,0.0) 
	from #Temp_BLBom a 
	inner join  ( select BOMMaster,sum(ForecastQty)as ForecastQty,sum(CostPercent) as CostPercent from CBO_DegreePercent WHERE ProductType!=0 GROUP BY BOMMaster) H ON A.BOMMaster=H.BOMMaster
	where a.ItemType='母项' 
	
	--标准材料[StandardMaterial]	标准人工[StandardArtificial]	本阶人工[StageArtificial]	
	--标准制费[StandardMakePartFee]	本阶制费[StageMakePartFee]	标准加工[StandardSubcontractPart]	
	--本阶加工[StageSubcontractPart]	标准成本[StandardCost]	本阶成本[StageSubCost]
	--2. [材料]仅取料品形态属性为采购件 9，料品档案私有段10；需考虑单位用量 
	--3. [制费]仅取料品形态属性为制造件 10，料品档案私有段2；[人工]仅取料品形态属性为制造件，料品档案私有段3； 需考虑单位用量
	--4. [加工]仅取料品形态属性为委外加工件 4，料品档案私有段19； 需考虑单位用量
	--本阶成本=本阶人工+本阶制费+本阶加工
	update A set 
	      -- A.StandardMaterial = (case when B.ItemFormAttribute != 9 OR isnull(b.DescFlexField_PrivateDescSeg10,'')= '' then 0 else CAST(B.DescFlexField_PrivateDescSeg10 AS [decimal](18, 6))*(a.RealQty)  end)  
	      --,
		   --A.StageMakePartFee = (case when A.ComponentType!=0 Or B.ItemFormAttribute != 10 OR isnull(b.DescFlexField_PrivateDescSeg2,'')= '' then 0 else CAST(B.DescFlexField_PrivateDescSeg2 AS [decimal](18, 6))*(a.RealQty)  end)  
	    --  ,A.StageArtificial = (case when A.ComponentType!=0 Or  B.ItemFormAttribute != 10 OR isnull(b.DescFlexField_PrivateDescSeg3,'')= '' then 0 else CAST(B.DescFlexField_PrivateDescSeg3 AS [decimal](18, 6))*(a.RealQty)  end)  
	    --  ,A.StageSubcontractPart = (case when A.ComponentType!=0 Or B.ItemFormAttribute != 4 OR isnull(b.DescFlexField_PrivateDescSeg19,'')= '' then 0 else CAST(B.DescFlexField_PrivateDescSeg19 AS [decimal](18, 6))*(a.RealQty)  end)  
	    -- ,A.StageSubCost =  (case when A.ComponentType!=0 Or B.ItemFormAttribute != 10 OR isnull(b.DescFlexField_PrivateDescSeg2,'')= '' then 0 else CAST(B.DescFlexField_PrivateDescSeg2 AS [decimal](18, 6))*(a.RealQty)  end)  
	    --                   + (case when A.ComponentType!=0 Or B.ItemFormAttribute != 10 OR isnull(b.DescFlexField_PrivateDescSeg3,'')= '' then 0 else CAST(B.DescFlexField_PrivateDescSeg3 AS [decimal](18, 6))*(a.RealQty)  end)  
	    --                   + (case when A.ComponentType!=0 Or B.ItemFormAttribute != 4 OR isnull(b.DescFlexField_PrivateDescSeg19,'')= '' then 0 else CAST(B.DescFlexField_PrivateDescSeg19 AS [decimal](18, 6))*(a.RealQty)  end)
		  A.StandardArtificial=0,A.StandardMakePartFee=0,A.StandardSubcontractPart=0,A.StandardCost=0
		  ,A.ComponentTypeName =(case when A.ComponentType = 0 then '标准'   when A.ComponentType = 1 then '替换' else '替代' end) 
		  ,A.PurchaseUOM = b.PurchaseUOM
		  ,A.PurchaseUOMName = d.Name
		  ,A.PurchaseQty = (case 
							when B.PriceUOM =  B.ManufactureUOM then 1 
							when (B.PriceUOM=C.FromUOM and B.ManufactureUOM=C.ToUOM) then 1/C.Ratio 
							when (B.PriceUOM=C.ToUOM and B.ManufactureUOM=C.FromUOM ) then 1*C.Ratio 
							else 1 end ) * a.RealQty
	from #Temp_BLBom a 
	left join CBO_ItemMaster b on (a.Item=b.id) 
	LEFT  JOIN CBO_ItemConvertRatioOverClass C ON B.ID=C.ItemMaster
	LEFT  JOIN Base_UOM_Trl d ON d.ID=b.PurchaseUOM and d.SysMLFlag='zh-CN'
 
	UPDATE A SET A.StandardMaterial=C.Price*(A.RealQty)*isnull(D.CostPercent,1),A.PriceSource='价目表'
	from #Temp_BLBom A 
	inner join CBO_ItemMaster B on (A.Item=B.ID)  inner join 
	(
		---------------------- 
		SELECT max([dbo].[fn_IC_GetExchangeRate](D.Currency,1,2, GETDATE()) *(case 
		when B.PriceUOM =  B.ManufactureUOM then Price 
		when (B.PriceUOM=C.FromUOM and B.ManufactureUOM=C.ToUOM) then Price/C.Ratio 
		when (B.PriceUOM=C.ToUOM and B.ManufactureUOM=C.FromUOM ) then Price*C.Ratio 
		else Price end )) as Price,ItemInfo_ItemID as ItemInfo_ItemID 
		FROM PPR_PurPriceLine A
		INNER JOIN CBO_ItemMaster B ON A.ItemInfo_ItemID=B.ID
		INNER JOIN PPR_PurPriceList D ON D.ID=A.PurPriceList
		LEFT  JOIN CBO_ItemConvertRatioOverClass C ON A.ItemInfo_ItemID=C.ItemMaster
		WHERE Active=1 and @endate >=FromDate and ToDate >= @endate GROUP BY ItemInfo_ItemID  
		-------------------------
	) C ON A.Item=C.ItemInfo_ItemID 
	LEFT JOIN CBO_DegreePercent D ON D.BOMMaster=A.BOMMaster AND ProductType=0
	where 
	  A.ItemType='子项' and ----没有下一层的非采购件的也要取价格 B.ItemFormAttribute = 9 AND
	 isnull(A.StandardMaterial,0) <= 0 and C.Price is not null  and A.ComponentType=0  
	
 
 	UPDATE A SET A.StandardMaterial=C.Price*(A.RealQty),A.PriceSource='上月结存'
	from #Temp_BLBom A 
	inner join CBO_ItemMaster B on (A.Item=B.ID)  inner join 
	(
		----------------------
		select  H.ItemInfo_ItemID,[dbo].[fn_IC_GetExchangeRate](H.Currency,1,2, GETDATE()) *(case when sum(H.BalQty)>0 then sum(H.BalAmt)/sum(H.BalQty) else 0 end) Price
		FROM InvTrans_InvMonTotal H 
		INNER JOIN Base_AccountingPeriod K ON H.AccountPeriod=K.ID
		WHERE DATEDIFF(mm,0,K.FromDate)=DATEDIFF(mm,0,@endate)-1  
		GROUP BY H.Currency,H.ItemInfo_ItemID
		-------------------------
	) C ON A.Item=C.ItemInfo_ItemID 
	where 
	  A.ItemType='子项' and ----没有下一层的非采购件的也要取价格 B.ItemFormAttribute = 9 AND
	ISNULL(A.StandardMaterial,0) <= 0 and isnull(C.Price,0) > 0  and A.ComponentType=0  
	  
	UPDATE A SET A.StandardMaterial=C.Price*(A.RealQty),A.PriceSource='最近一次入库成本'
	FROM #Temp_BLBom A 
	INNER JOIN CBO_ItemMaster B ON (A.Item=B.ID)  INNER JOIN 
	(
		----------------------
		SELECT t2.*,t1.TotalNetMnyFC/t1.ArriveQtyPU Price   FROM PM_RcvLine t1 LEFT JOIN 
		(
			SELECT A.ItemInfo_ItemID,MAX(a.id) id FROM PM_RcvLine a LEFT JOIN PM_Receivement b ON a.Receivement=b.id 
			WHERE  CAST(b.BusinessDate AS DATE)<=@endate AND b.ReceivementType=0 AND a.TotalNetMnyFC>0  AND b.Status=5 AND a.splitflag IN (0,2) GROUP BY ItemInfo_ItemID
		)t2 ON t1.ItemInfo_ItemID=t2.ItemInfo_ItemID  AND t1.id=t2.id 
		WHERE t2.ItemInfo_ItemID  IS NOT NULL  AND t1.ArriveQtyPU>0  AND t1.Status=5 AND t1.splitflag IN (0,2)
		-------------------------
	) C ON A.Item=C.ItemInfo_ItemID 
	WHERE 
	  A.ItemType='子项' and ----没有下一层的非采购件的也要取价格 B.ItemFormAttribute = 9 AND
	ISNULL(A.StandardMaterial,0) <= 0 AND ISNULL(C.Price,0) > 0   AND A.ComponentType=0  
	UPDATE A SET A.StandardMaterial=C.Price*(A.RealQty),A.PriceSource='参考成本'
	from #Temp_BLBom A 
	inner join CBO_ItemMaster B on (A.Item=B.ID)  inner join 
	(
		----------------------
		SELECT RefrenceCost as Price,ID as ItemInfo_ItemID FROM CBO_ItemMaster 
		-------------------------
	) C ON A.Item=C.ItemInfo_ItemID 
	where 
	  A.ItemType='子项' and ----没有下一层的非采购件的也要取价格 B.ItemFormAttribute = 9 AND
	ISNULL(A.StandardMaterial,0) <= 0 and C.Price is not null  and A.ComponentType=0  
	
 

	--where B.ItemFormAttribute != 9 and A.StandardMaterial is null and C.Price is not null 
 

	DECLARE @maxLevel INT  ----最大层次  
	SELECT @maxLevel =MAX(convert(INT,iLevel) ) FROM #Temp_BLBom 
	  --SELECT distinct  iLevel FROM #Temp_BLBom
	    PRINT '最大层次'+ convert(varchar,@maxLevel) 
	WHILE @maxLevel>=0	 
	BEGIN 	
		UPDATE A SET 
		 A.StandardMaterial = ISNULL(H.StandardMaterial,0)*a.RealQty+ ISNULL(A.StandardMaterial,0)   --(case when B.ItemFormAttribute != 9 OR isnull(b.DescFlexField_PrivateDescSeg10,'')= '' then 0 else CAST(B.DescFlexField_PrivateDescSeg10 AS [decimal](18, 6))*(a.RealQty)  end)  
		--,A.StandardArtificial =ISNULL(H.StandardArtificial,0)+(CASE WHEN B.ItemFormAttribute != 10 OR ISNULL(b.DescFlexField_PrivateDescSeg3,'')= '' THEN 0 ELSE CAST(B.DescFlexField_PrivateDescSeg3 AS [DECIMAL](18, 6))*(a.RealQty)  END)  
		--,A.StandardMakePartFee =ISNULL(H.StandardMakePartFee,0)+(CASE WHEN B.ItemFormAttribute != 10 OR ISNULL(b.DescFlexField_PrivateDescSeg2,'')= '' THEN 0 ELSE CAST(B.DescFlexField_PrivateDescSeg2 AS [DECIMAL](18, 6))*(a.RealQty) END)  
		--,A.StandardSubcontractPart =ISNULL(H.StandardSubcontractPart,0)+(CASE WHEN B.ItemFormAttribute != 4 OR ISNULL(b.DescFlexField_PrivateDescSeg19,'')= '' THEN 0 ELSE CAST(B.DescFlexField_PrivateDescSeg19 AS [DECIMAL](18, 6))*(a.RealQty)*(1-a.CostPercent)  END)  
		FROM #Temp_BLBom A 
	    LEFT JOIN CBO_ItemMaster b ON  a.Item=b.id  
		LEFT JOIN (SELECT E.TuoItem,E.MasterItem,SUBSTRING(E.iLevelNew,1,LEN(E.iLevelNew)- CHARINDEX('.',REVERSE(E.iLevelNew))) AS iLevelNew 
		,SUM(E.StandardMaterial) AS StandardMaterial,SUM(E.StandardArtificial) AS StandardArtificial,SUM(E.StandardMakePartFee) AS StandardMakePartFee
	    ,SUM(E.StandardSubcontractPart) AS StandardSubcontractPart
		FROM #Temp_BLBom E WHERE E.iLevel=@maxLevel GROUP BY E.TuoItem,E.MasterItem,SUBSTRING(E.iLevelNew,1,LEN(E.iLevelNew)- CHARINDEX('.',REVERSE(E.iLevelNew)))) H ON H.iLevelNew=A.iLevelNew AND A.TuoItem=H.TuoItem AND A.Item = H.MasterItem
		WHERE A.iLevel = @maxLevel-1;
		--标准成本=标准材料+标准人工+标准制费+标准加工；
		--本阶成本=本阶人工+本阶制费+本阶加工
		UPDATE A SET 
		 A.StandardCost = ISNULL(A.StandardMaterial,0)+ ISNULL(A.StandardArtificial,0)+ ISNULL(A.StandardMakePartFee,0)+ ISNULL(A.StandardSubcontractPart,0)
		 FROM #Temp_BLBom A  
		WHERE A.iLevel = @maxLevel-1 ;--and A.ItemType='母项'
		  
	    PRINT @maxLevel
		SET @maxLevel=@maxLevel-1; 
	END
	   
	--标准材料[StandardMaterial]	标准人工[StandardArtificial]	本阶人工[StageArtificial]	
	--标准制费[StandardMakePartFee]	本阶制费[StageMakePartFee]	标准加工[StandardSubcontractPart]	
	--本阶加工[StageSubcontractPart]	标准成本[StandardCost]	本阶成本[StageSubCost]
	SELECT A.*
	FROM #Temp_BLBom A   
	--WHERE (@IsCharge=0 OR A.ID not in (SELECT C.ID FROM #Temp_BLBom C inner join CBO_BOMComponent b on C.Component=b.id where B.IsCharge=0))
	--WHERE ItemCode='610210070'
    ORDER BY A.id  
		--select * from #Temp_BLBom   order by id  
		 
END
 
GO


