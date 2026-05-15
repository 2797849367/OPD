 

/****** Object:  Trigger [Cust_TG_SM_ForecastOrderLine_INSERT_01]    Script Date: 2022/2/14 15:46:55 ******/
DROP TRIGGER [dbo].[Cust_TG_SM_ForecastOrderLine_INSERT_01]
GO

/****** Object:  Trigger [dbo].[Cust_TG_SM_ForecastOrderLine_INSERT_01]    Script Date: 2022/2/14 15:46:56 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE TRIGGER [dbo].[Cust_TG_SM_ForecastOrderLine_INSERT_01] ON [dbo].[SM_ForecastOrderLine] 
FOR INSERT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;  

    -- Insert statements for trigger here
	--1.往枚举里写麻烦一些

	declare @DemandCodeID bigint
	declare @DemandCodeUID uniqueidentifier
	select @DemandCodeID = ID, @DemandCodeUID = UID 
		from ubf_sys_extenumtype WHERE CODE ='UFIDA.U9.CBO.Enums.DemandCodeEnum'

	declare @EValue int
	select @EValue = Isnull(max(EValue), 2001) from UBF_Sys_ExtEnumValue where ExtEnumType = @DemandCodeID 

	declare @Date datetime
	set @Date = getdate()

	Declare @AllocCount int
	Declare @StartSN bigint
	Declare @RowCount BigInt

	
	-------生成U9全局唯一主键ID----------------begin
	Select @AllocCount = count(*) 
	from (
		select distinct DemandCode = C.DocNo + '_' + cast(A.DocLineNo as nvarchar(10))
		From inserted A 
		left join SM_ForecastOrder C On C.ID = A.ForecastOrder
		left join UBF_Sys_ExtEnumValue E1 On E1.ExtEnumType = @DemandCodeID and E1.Code = C.DocNo + '_' + cast(A.DocLineNo as nvarchar(10))
		where E1.ID is null --and  C.SOSrcType = 0
		) AA
			
	Execute AllocSerials @AllocCount, @StartSN output
	Set @StartSN = @StartSN - 1
	-------生成U9全局唯一主键ID----------------end

	insert into UBF_Sys_ExtEnumValue (ID, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy, SysVersion, ExtEnumType, 
		Code, EValue, IsSystem, ExtEnumTypeUID)
	Select  ID = @StartSN + row_number()over(order by @@spid), @Date, 'admin', null, '', 0, @DemandCodeID, 
		AA.DemandCode, @EValue + row_number()over(order by @@spid), 0, @DemandCodeUID
	from (
		select distinct DemandCode = C.DocNo + '_' + cast(A.DocLineNo as nvarchar(10))
		From inserted A 
		left join SM_ForecastOrder C On C.ID = A.ForecastOrder
		left join UBF_Sys_ExtEnumValue E1 On E1.ExtEnumType = @DemandCodeID and E1.Code = C.DocNo + '_' + cast(A.DocLineNo as nvarchar(10))
		where E1.ID is null --and  C.SOSrcType = 0  
		) AA

	insert into UBF_Sys_ExtEnumValue_Trl (ID, SysMLFlag, Name)
	Select  ID = @StartSN + row_number()over(order by @@spid), 'zh-CN', AA.DemandCode
	from (
		select distinct DemandCode = C.DocNo + '_' + cast(A.DocLineNo as nvarchar(10))
		From inserted A
		left join SM_ForecastOrder C On C.ID = A.ForecastOrder
		left join UBF_Sys_ExtEnumValue E1 On E1.ExtEnumType = @DemandCodeID and E1.Code = C.DocNo + '_' + cast(A.DocLineNo as nvarchar(10))
		left join UBF_Sys_ExtEnumValue_Trl E11 On E11.ID = E1.ID
		where E11.ID is null --and  C.SOSrcType = 0 
		) AA

	--2.往SOShipLine里写
	Update A set DemandType = E1.EValue
	From SM_ForecastOrderLine A
	inner join inserted I On I.ID = A.ID
	left join SM_ForecastOrder C On C.ID = A.ForecastOrder
	left join UBF_Sys_ExtEnumValue E1 On E1.ExtEnumType = @DemandCodeID and E1.Code = C.DocNo + '_' + cast(A.DocLineNo as nvarchar(10))
	--where C.SOSrcType = 0
	
	Set   nocount   off   
END

GO


